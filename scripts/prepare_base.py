#!/usr/bin/env python3
"""Unpacks original Ваш_Билет_v2.11.7_1c94.apks into work/ and decompresses all XALZ DLLs into work/dlls/."""
import os
import sys
import struct
import zipfile
import lz4.block

def main():
    if len(sys.argv) < 2:
        print("Usage: prepare_base.py <path-to-original.apks> [work_dir]")
        sys.exit(1)

    apks_path = sys.argv[1]
    work_dir = sys.argv[2] if len(sys.argv) > 2 else "work"
    dlls_dir = os.path.join(work_dir, "dlls")
    os.makedirs(dlls_dir, exist_ok=True)

    with zipfile.ZipFile(apks_path, "r") as z:
        for name in z.namelist():
            if name.endswith(".apk") or name == "icon.png":
                z.extract(name, work_dir)
    print(f"Extracted APKs from {apks_path} into {work_dir}")

    base_apk = os.path.join(work_dir, "base.apk")
    with zipfile.ZipFile(base_apk, "r") as z:
        blob_data = z.read("assemblies/assemblies.blob")
        manifest_text = z.read("assemblies/assemblies.manifest").decode("utf-8")

    with open(os.path.join(work_dir, "assemblies.blob"), "wb") as f:
        f.write(blob_data)

    # Parse assemblies.manifest: columns are Hash32, Hash64, BlobId, BlobIdx, Name
    idx_to_name = {}
    for line in manifest_text.splitlines()[1:]:
        parts = line.split()
        if len(parts) >= 5:
            blob_idx = int(parts[3])
            name = parts[4]
            if not name.endswith(".dll"):
                name += ".dll"
            idx_to_name[blob_idx] = name

    magic, ver, lec, gec, store_id = struct.unpack_from("<4sIIII", blob_data, 0)
    assert magic == b"XABA", f"Unexpected blob magic: {magic}"

    count = 0
    for i in range(lec):
        off, sz, _, _, _, _ = struct.unpack_from("<IIIIII", blob_data, 20 + i * 24)
        chunk = blob_data[off : off + sz]
        if chunk[:4] == b"XALZ":
            _, ulen = struct.unpack_from("<II", chunk, 4)
            dll_bytes = lz4.block.decompress(chunk[12:], uncompressed_size=ulen)
        else:
            dll_bytes = chunk
        name = idx_to_name.get(i, f"assembly_{i}.dll")
        with open(os.path.join(dlls_dir, name), "wb") as f:
            f.write(dll_bytes)
        count += 1

    print(f"Extracted {count} DLLs into {dlls_dir}")

if __name__ == "__main__":
    main()
