using System;
using System.Runtime.InteropServices;

namespace TTDAuto;

public class _Win
{
	private struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	public static int[] GetPos(IntPtr hwnd)
	{
		int[] array = new int[4];
		if (GetWindowRect(hwnd, out var lpRect))
		{
			array[0] = lpRect.Left;
			array[1] = lpRect.Top;
			array[2] = lpRect.Right - lpRect.Left;
			array[3] = lpRect.Bottom - lpRect.Top;
		}
		return array;
	}

	public static int[] GetCaretPos(IntPtr hwnd)
	{
		int[] array = new int[4];
		if (GetClientRect(hwnd, out var lpRect))
		{
			array[0] = lpRect.Left;
			array[1] = lpRect.Top;
			array[2] = lpRect.Right - lpRect.Left;
			array[3] = lpRect.Bottom - lpRect.Top;
		}
		return array;
	}

	public static void SetState(IntPtr hwnd, int flag)
	{
		ShowWindow(hwnd, flag);
	}

	public static void SetTitle(IntPtr hwnd, string newTitle)
	{
		SetWindowText(hwnd, newTitle);
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

	[DllImport("User32.dll", CharSet = CharSet.Auto)]
	private static extern bool SetWindowText(IntPtr hWnd, string strNewWindowName);

	[DllImport("User32.dll")]
	private static extern int ShowWindow(IntPtr hwnd, int nCmdShow);
}
