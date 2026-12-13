using System;

namespace TTDAuto;

internal class CClient
{
	public int Pid;

	public IntPtr hWnd = IntPtr.Zero;

	public IntPtr hProcess = IntPtr.Zero;

	public bool Show = true;

	public string Account = string.Empty;

	public string GamePath = string.Empty;

	public string SaveFilePath = string.Empty;
}
