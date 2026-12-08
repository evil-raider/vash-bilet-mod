#!/usr/bin/env python3
"""Repacks modified TransportMobileClient.dll + patched_android.dll into a signed .apks bundle (without manifest.json)."""
import os
import sys
import struct
import zipfile
import subprocess
import lz4.block

def is_sig_file(fn):
    u = fn.upper()
    return u.startswith("META-INF/") and (
        u.endswith(".SF")
        or u.endswith(".RSA")
        or u.endswith(".DSA")
        or u.endswith(".EC")
        or u == "META-INF/MANIFEST.MF"
    )

def repack_apk(src_apk, dst_apk, replace_map=None, skip_files=None):
    replace_map = replace_map or {}
    skip_files = skip_files or set()
    with zipfile.ZipFile(src_apk, "r") as zin, zipfile.ZipFile(dst_apk, "w") as zout:
        for info in zin.infolist():
            fn = info.filename
            if is_sig_file(fn) or fn in skip_files:
                continue
            data = replace_map[fn] if fn in replace_map else zin.read(fn)
            new_info = zipfile.ZipInfo(fn, date_time=info.date_time)
            new_info.compress_type = info.compress_type
            new_info.external_attr = info.external_attr
            zout.writestr(new_info, data, compress_type=info.compress_type)

def main():
    work_dir = sys.argv[1] if len(sys.argv) > 1 else "work"
    out_apks_path = sys.argv[2] if len(sys.argv) > 2 else "out/VashBilet_v2.11.7_mod.apks"
    ks_path = sys.argv[3] if len(sys.argv) > 3 else os.path.join(work_dir, "mod.keystore")

    out_dir = os.path.dirname(os.path.abspath(out_apks_path))
    os.makedirs(out_dir, exist_ok=True)
    tmp_dir = os.path.join(work_dir, "repack_tmp")
    os.makedirs(tmp_dir, exist_ok=True)

    # 1. Build new assemblies.blob
    orig_blob_path = os.path.join(work_dir, "assemblies.blob")
    with open(orig_blob_path, "rb") as f:
        blob_data = f.read()

    magic, ver, lec, gec, store_id = struct.unpack_from("<4sIIII", blob_data, 0)
    assert magic == b"XABA" and lec == 181

    entries = [list(struct.unpack_from("<IIIIII", blob_data, 20 + i * 24)) for i in range(lec)]
    first_data_off = min(e[0] for e in entries)
    hash_tables = blob_data[20 + lec * 24 : first_data_off]

    def make_xalz(orig_chunk, new_dll_bytes):
        idx, _ = struct.unpack_from("<II", orig_chunk, 4)
        compressed = lz4.block.compress(new_dll_bytes, store_size=False)
        return b"XALZ" + struct.pack("<II", idx, len(new_dll_bytes)) + compressed

    with open(os.path.join(work_dir, "patched_android.dll"), "rb") as f:
        new_android_dll = f.read()
    with open("src/TransportMobileClient/bin/Release/netstandard2.1/TransportMobileClient.dll", "rb") as f:
        new_core_dll = f.read()

    chunks = []
    for i in range(lec):
        off, sz = entries[i][0], entries[i][1]
        orig_chunk = blob_data[off : off + sz]
        if i == 0:
            chunks.append(make_xalz(orig_chunk, new_android_dll))
        elif i == 26:
            chunks.append(make_xalz(orig_chunk, new_core_dll))
        else:
            chunks.append(orig_chunk)

    cur_off = first_data_off
    new_entry_bytes = bytearray()
    for i in range(lec):
        c_len = len(chunks[i])
        new_entry_bytes += struct.pack("<IIIIII", cur_off, c_len, 0, 0, 0, 0)
        cur_off += c_len

    new_blob = bytearray()
    new_blob += struct.pack("<4sIIII", magic, ver, lec, gec, store_id)
    new_blob += new_entry_bytes
    new_blob += hash_tables
    for c in chunks:
        new_blob += c

    print(f"Built new assemblies.blob: {len(new_blob)} bytes (orig {len(blob_data)} bytes)")

    for check_idx, expected in [(0, new_android_dll), (26, new_core_dll)]:
        doff, dsz = struct.unpack_from("<II", new_blob, 20 + check_idx * 24)
        ch = bytes(new_blob[doff : doff + dsz])
        _, ulen = struct.unpack_from("<II", ch, 4)
        dec = lz4.block.decompress(ch[12:], uncompressed_size=ulen)
        assert dec == expected, f"Mismatch at {check_idx}"
    print("Verified XALZ roundtrip for idx 0 and idx 26!")

    # 2. Repack APKs
    repack_apk(
        os.path.join(work_dir, "base.apk"),
        os.path.join(tmp_dir, "base.unaligned.apk"),
        replace_map={"assemblies/assemblies.blob": bytes(new_blob)},
    )

    arm_apk = os.path.join(work_dir, "split_config.arm64_v8a.apk")
    with zipfile.ZipFile(arm_apk, "r") as z:
        xapp = bytearray(z.read("lib/arm64-v8a/libxamarin-app.so"))

    orig_67, = struct.unpack_from("<I", xapp, 0x12AC70)
    orig_68, = struct.unpack_from("<I", xapp, 0x12AC80)
    assert orig_67 == 647680, f"Unexpected size at 0x12ac70: {orig_67}"
    assert orig_68 == 6048768, f"Unexpected size at 0x12ac80: {orig_68}"

    struct.pack_into("<I", xapp, 0x12AC70, len(new_android_dll))
    struct.pack_into("<I", xapp, 0x12AC80, len(new_core_dll))
    print(f"Patched libxamarin-app.so: idx67 {orig_67}->{len(new_android_dll)}, idx68 {orig_68}->{len(new_core_dll)}")

    repack_apk(
        arm_apk,
        os.path.join(tmp_dir, "split_config.arm64_v8a.unaligned.apk"),
        replace_map={"lib/arm64-v8a/libxamarin-app.so": bytes(xapp)},
        skip_files={
            "lib/arm64-v8a/libaot-TransportMobileClient.dll.so",
            "lib/arm64-v8a/libaot-TransportMobileClient.Android.dll.so",
        },
    )

    for split in ["split_config.en.apk", "split_config.ru.apk", "split_config.xxhdpi.apk"]:
        repack_apk(os.path.join(work_dir, split), os.path.join(tmp_dir, f"{split}.unaligned.apk"))

    # 3. Ensure keystore exists
    if not os.path.exists(ks_path):
        subprocess.check_call([
            "keytool", "-genkeypair", "-v",
            "-keystore", ks_path,
            "-alias", "modkey",
            "-keyalg", "RSA", "-keysize", "2048", "-validity", "10000",
            "-storepass", "android", "-keypass", "android",
            "-dname", "CN=VashBiletMod, OU=Mod, O=Mod, L=RU, ST=RU, C=RU",
        ])

    # 4. Zipalign + apksigner sign + verify
    apks = [
        (os.path.join(tmp_dir, "base.unaligned.apk"), os.path.join(tmp_dir, "base.apk")),
        (os.path.join(tmp_dir, "split_config.arm64_v8a.unaligned.apk"), os.path.join(tmp_dir, "split_config.arm64_v8a.apk")),
        (os.path.join(tmp_dir, "split_config.en.apk.unaligned.apk"), os.path.join(tmp_dir, "split_config.en.apk")),
        (os.path.join(tmp_dir, "split_config.ru.apk.unaligned.apk"), os.path.join(tmp_dir, "split_config.ru.apk")),
        (os.path.join(tmp_dir, "split_config.xxhdpi.apk.unaligned.apk"), os.path.join(tmp_dir, "split_config.xxhdpi.apk")),
    ]

    for unaligned, final in apks:
        subprocess.check_call(["zipalign", "-p", "-f", "4", unaligned, final])
        subprocess.check_call([
            "apksigner", "sign",
            "--ks", ks_path,
            "--ks-key-alias", "modkey",
            "--ks-pass", "pass:android",
            "--key-pass", "pass:android",
            final,
        ])
        subprocess.check_call(["apksigner", "verify", final])
        os.remove(unaligned)
        print("Signed & verified:", final)

    # 5. Bundle .apks (excluding manifest.json)
    with zipfile.ZipFile(out_apks_path, "w", compression=zipfile.ZIP_STORED) as zout:
        for _, final in apks:
            zout.write(final, os.path.basename(final))
        icon_path = os.path.join(work_dir, "icon.png")
        if os.path.exists(icon_path):
            zout.write(icon_path, "icon.png")

    print("Created APKS bundle:", out_apks_path, os.path.getsize(out_apks_path), "bytes")

if __name__ == "__main__":
    main()
