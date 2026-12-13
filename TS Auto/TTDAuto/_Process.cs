using System;
using System.Diagnostics;

namespace TTDAuto;

public class _Process
{
	public static void Close(int ProcessId)
	{
		try
		{
			Process processById = Process.GetProcessById(ProcessId);
			processById.Kill();
		}
		catch (ArgumentException)
		{
		}
	}
}
