using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace TransportMobileClient.Utils;

public static class ResourceHelper
{
	public static void WriteResourceTo(this Type @namespace, string resourceName, string fileName)
	{
		byte[] resourceAsBytes = @namespace.GetResourceAsBytes(resourceName);
		File.WriteAllBytes(fileName, resourceAsBytes);
	}

	public static byte[] GetResourceAsBytes(this Type @namespace, string resourceName)
	{
		Stream manifestResourceStream = @namespace.Assembly.GetManifestResourceStream(@namespace, resourceName);
		return ExtractResource(resourceName, manifestResourceStream);
	}

	public static void WriteResourceTo(this Assembly assembly, string resourcePath, string fileName)
	{
		byte[] resourceAsBytes = assembly.GetResourceAsBytes(resourcePath);
		File.WriteAllBytes(fileName, resourceAsBytes);
	}

	public static byte[] GetResourceAsBytes(this Assembly assembly, string resourcePath)
	{
		Stream manifestResourceStream = assembly.GetManifestResourceStream(resourcePath);
		return ExtractResource(resourcePath, manifestResourceStream);
	}

	private static byte[] ExtractResource(string resourceName, Stream stream)
	{
		if (stream == null)
		{
			throw new ApplicationException("Resource [" + resourceName + "] was not found");
		}
		using (stream)
		{
			byte[] array = new byte[stream.Length];
			stream.Read(array, 0, (int)stream.Length);
			return array;
		}
	}

	public static string GetResourceUtf8(this Type @namespace, string resourceName)
	{
		byte[] array = @namespace.GetResourceAsBytes(resourceName);
		if (array[0] == 239 && array[1] == 187 && array[2] == 191)
		{
			byte[] array2 = new byte[array.Length - 3];
			Array.Copy(array, 3, array2, 0, array2.Length);
			array = array2;
		}
		return Encoding.UTF8.GetString(array);
	}

	public static string GetResourceUtf8(this Assembly assembly, string resourceName)
	{
		byte[] array = assembly.GetResourceAsBytes(resourceName);
		if (array[0] == 239 && array[1] == 187 && array[2] == 191)
		{
			byte[] array2 = new byte[array.Length - 3];
			Array.Copy(array, 3, array2, 0, array2.Length);
			array = array2;
		}
		return Encoding.UTF8.GetString(array);
	}
}
