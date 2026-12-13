using System;
using System.Runtime.InteropServices;

namespace TTDAuto;

public class _Mouse
{
	private const int VK_LBUTTON = 1;

	private const int WM_LBUTTONDOWN = 513;

	private const int WM_LBUTTONUP = 514;

	private const int VK_RBUTTON = 2;

	private const int WM_RBUTTONDOWN = 516;

	private const int WM_RBUTTONUP = 517;

	private const int WM_MOUSEMOVE = 512;

	public static void LeftClick(IntPtr hWnd, int X, int Y)
	{
		int lParam = MakeLParam(X, Y);
		SendMessage(hWnd, 512, 0, lParam);
		SendMessage(hWnd, 513, 1, lParam);
		SendMessage(hWnd, 514, 1, lParam);
	}

	public static void RightClick(IntPtr hWnd, int X, int Y)
	{
		int lParam = MakeLParam(X, Y);
		SendMessage(hWnd, 512, 0, lParam);
		SendMessage(hWnd, 516, 2, lParam);
		SendMessage(hWnd, 517, 2, lParam);
	}

	private static int MakeLParam(int wLow, int wHigh)
	{
		return (wHigh * 65536) | (wLow & 0xFFFF);
	}

	[DllImport("User32.dll", CharSet = CharSet.Auto)]
	private static extern bool SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
}
