using System.Runtime.InteropServices;
using System.Text;

namespace TTDAuto;

public class _Ini
{
	public static string Read(string filename, string section, string key, string defaultValue)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		if (GetPrivateProfileString(section, key, string.Empty, stringBuilder, 256, filename) != 0)
		{
			defaultValue = stringBuilder.ToString();
		}
		return defaultValue;
	}

	public static bool Write(string filename, string section, string key, string value)
	{
		return WritePrivateProfileString(section, key, value, filename);
	}

	[DllImport("kernel32.dll")]
	private static extern int GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, StringBuilder lpReturnedString, int nSize, string lpFileName);

	[DllImport("kernel32.dll")]
	private static extern bool WritePrivateProfileString(string lpAppName, string lpKeyName, string lpString, string lpFileName);
}
