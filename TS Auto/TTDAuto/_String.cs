using System.Text;

namespace TTDAuto;

public class _String
{
	public static string ToUTF8(string _string)
	{
		byte[] bytes = Encoding.Default.GetBytes(_string);
		return Encoding.UTF8.GetString(bytes);
	}

	public static bool IsInt(string stringtocheck)
	{
		int result;
		return int.TryParse(stringtocheck, out result);
	}

	public static int ToInt(string _string)
	{
		int.TryParse(_string, out var result);
		return result;
	}

	public static int ToInt(string _string, int defaultvalue)
	{
		if (!int.TryParse(_string, out var result))
		{
			return defaultvalue;
		}
		return result;
	}
}
