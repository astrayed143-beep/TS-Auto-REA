using System;
using System.IO;
using System.Reflection;
using System.Resources;

namespace TTDAuto;

public class _Func
{
	private static ResourceManager rm = new ResourceManager("TTDAuto.Properties.Resources", Assembly.GetExecutingAssembly());

	public static string FindModName(int modlv, int modkind)
	{
		string name = "l" + modlv + "_" + modkind;
		name = rm.GetString(name);
		if (name != null)
		{
			name = name + " (" + modlv + ")";
		}
		return name;
	}

	public static int FixNumber(string number, int defaultvalue)
	{
		int num = _String.ToInt(number, defaultvalue);
		if ((num > 9999999) | (num < 0))
		{
			num = defaultvalue;
		}
		return num;
	}

	public static string[] GetLastLoginRole(string pathOfAccountFolder, string account)
	{
		string[] array = new string[3];
		pathOfAccountFolder = pathOfAccountFolder + account + "\\";
		string[] directories = Directory.GetDirectories(pathOfAccountFolder);
		DateTime dateTime = new DateTime(2000, 1, 1);
		DateTime dateTime2 = default;
		for (int i = 0; i < directories.Length; i++)
		{
			string[] directories2 = Directory.GetDirectories(directories[i]);
			for (int j = 0; j < directories2.Length; j++)
			{
				directories2[j] += "\\client_user.ini";
				dateTime2 = File.GetLastWriteTime(directories2[j]);
				if (dateTime < dateTime2)
				{
					dateTime = dateTime2;
					pathOfAccountFolder = directories2[j];
				}
			}
		}
		string[] array2 = pathOfAccountFolder.Split('\\');
		array[0] = array2[array2.Length - 2];
		array[1] = array2[array2.Length - 3];
		array[2] = pathOfAccountFolder.Replace("client_user", "Setting");
		return array;
	}
}
