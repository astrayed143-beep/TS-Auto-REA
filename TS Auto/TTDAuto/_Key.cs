using System;
using System.Runtime.InteropServices;

namespace TTDAuto;

public class _Key
{
	private const int WM_KEYDOWN = 256;

	private const int VK_0 = 48;

	private const int VK_1 = 49;

	private const int VK_2 = 50;

	private const int VK_3 = 51;

	private const int VK_4 = 52;

	private const int VK_5 = 53;

	private const int VK_6 = 54;

	private const int VK_7 = 55;

	private const int VK_8 = 56;

	private const int VK_9 = 57;

	private const int VK_F1 = 112;

	private const int VK_F2 = 113;

	private const int VK_F3 = 114;

	private const int VK_F4 = 115;

	private const int VK_F5 = 116;

	private const int VK_F6 = 117;

	private const int VK_F7 = 118;

	private const int VK_F8 = 119;

	public static void Post(IntPtr hWnd, int Key)
	{
		PostMessage(hWnd, 256u, Key, 0);
	}

	public static void Send(IntPtr hWnd, int Key)
	{
		SendMessage(hWnd, 256, Key, 0);
	}

	public static int ToInt(string Key)
	{
		return Key switch
		{
			"0" => 48, 
			"1" => 49, 
			"2" => 50, 
			"3" => 51, 
			"4" => 52, 
			"5" => 53, 
			"6" => 54, 
			"7" => 55, 
			"8" => 56, 
			"9" => 57, 
			"F1" => 112, 
			"F2" => 113, 
			"F3" => 114, 
			"F4" => 115, 
			"F5" => 116, 
			"F6" => 117, 
			"F7" => 118, 
			"F8" => 119, 
			_ => -1, 
		};
	}

	public static string ToString(int Key)
	{
		return Key switch
		{
			48 => "0", 
			49 => "1", 
			50 => "2", 
			51 => "3", 
			52 => "4", 
			53 => "5", 
			54 => "6", 
			55 => "7", 
			56 => "8", 
			57 => "9", 
			113 => "F2", 
			114 => "F3", 
			115 => "F4", 
			116 => "F5", 
			117 => "F6", 
			118 => "F7", 
			119 => "F8", 
			_ => "----", 
		};
	}

	[DllImport("User32.dll", CharSet = CharSet.Auto)]
	private static extern bool PostMessage(IntPtr hWnd, uint msg, int wParam, int lParam);

	[DllImport("User32.dll", CharSet = CharSet.Auto)]
	private static extern bool SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
}
