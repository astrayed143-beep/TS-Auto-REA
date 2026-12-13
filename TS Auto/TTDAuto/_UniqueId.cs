using System;
using System.Management;
using System.Security.Cryptography;
using System.Text;

namespace TTDAuto;

public class _UniqueId
{
	public static string Value()
	{
		string empty = string.Empty;
		empty = GetHDDSerial();
		empty = "Your HDD Serial is : " + empty;
		return GetHash(empty);
	}

	private static string GetHash(string s)
	{
		MD5 mD = new MD5CryptoServiceProvider();
		ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
		byte[] bytes = aSCIIEncoding.GetBytes(s);
		return GetHexString(mD.ComputeHash(bytes));
	}

	private static string GetHexString(byte[] bt)
	{
		string text = string.Empty;
		for (int i = 0; i < bt.Length; i++)
		{
			byte b = bt[i];
			int num = b;
			int num2 = num & 0xF;
			int num3 = (num >> 4) & 0xF;
			text = ((num3 <= 9) ? (text + num3) : (text + (char)(num3 - 10 + 65)));
			text = ((num2 <= 9) ? (text + num2) : (text + (char)(num2 - 10 + 65)));
			if (i + 1 != bt.Length && (i + 1) % 2 == 0)
			{
				text += "-";
			}
		}
		return text;
	}

	private static string GetHDDSerial()
	{
		string text = null;
		string text2 = null;
		string text3 = null;
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Model, DeviceID FROM Win32_DiskDrive");
		foreach (ManagementObject item in managementObjectSearcher.Get())
		{
			text = item["Model"].ToString();
			text2 = item["DeviceID"].ToString();
			if (text != null && text != string.Empty)
			{
				break;
			}
		}
		managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMedia");
		foreach (ManagementObject item2 in managementObjectSearcher.Get())
		{
			string text4 = item2["Tag"].ToString();
			if (text4 == text2)
			{
				object obj = item2["SerialNumber"];
				if (obj != null && obj.ToString() != string.Empty && obj.ToString()[0] != Convert.ToChar(31))
				{
					text3 = obj.ToString().Trim();
				}
				break;
			}
		}
		return text + text3;
	}
}
