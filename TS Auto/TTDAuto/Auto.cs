using System.IO;

namespace TTDAuto;

public class Auto
{
	public static string LocationPath = Path.GetFullPath("Setting.ini");

	public static string Name = "TSAuto";

	public static string Version = "2.0";

	public static string LicKey = _UniqueId.Value();

	public static string Link = string.Empty;

	public static int MaxAcc = 0;

	public static int Sleep = 500;

	public static int NextTime = 3600000;

	public static bool On = true;

	public static bool Lic = false;

	public static string HSD = string.Empty;

	public static bool QLB = false;

	public static bool DTT = false;
}
