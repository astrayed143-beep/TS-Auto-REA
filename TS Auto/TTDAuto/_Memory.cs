using System;
using System.Runtime.InteropServices;
using System.Text;

namespace TTDAuto;

public class _Memory
{
	private const int PROCESS_VM_READ = 16;

	private const int PROCESS_ALL_ACCESS = 2035711;

	public static IntPtr Open(int iProcessId)
	{
		return OpenProcess(2035711, bInheritHandle: true, iProcessId);
	}

	public static void Close(IntPtr hProcess)
	{
		CloseHandle(hProcess);
	}

	public static int ReadInt(IntPtr hProcess, int MemoryAddress)
	{
		byte[] array = new byte[4];
		ReadProcessMemory(hProcess, (IntPtr)MemoryAddress, array, 4, 0);
		return BitConverter.ToInt32(array, 0);
	}

	public static int ReadIntBYTE(IntPtr hProcess, int MemoryAddress)
	{
		byte[] array = new byte[4];
		ReadProcessMemory(hProcess, (IntPtr)MemoryAddress, array, 4, 0);
		return array[0];
	}

	public static int ReadInt2BYTE(IntPtr hProcess, int MemoryAddress)
	{
		byte[] array = new byte[4];
		ReadProcessMemory(hProcess, (IntPtr)MemoryAddress, array, 4, 0);
		return BitConverter.ToInt16(array, 0);
	}

	public static float ReadFloat(IntPtr hProcess, int MemoryAddress)
	{
		byte[] array = new byte[4];
		ReadProcessMemory(hProcess, (IntPtr)MemoryAddress, array, 4, 0);
		return BitConverter.ToSingle(array, 0);
	}

	public static string ReadString(IntPtr hProcess, int MemoryAddress, int Length)
	{
		byte[] array = new byte[Length];
		ReadProcessMemory(hProcess, (IntPtr)MemoryAddress, array, Length, 0);
		return Encoding.Default.GetString(array);
	}

	public static string ReadString(IntPtr hProcess, int MemoryAddress, int Length, bool filter)
	{
		byte[] array = new byte[Length];
		ReadProcessMemory(hProcess, (IntPtr)MemoryAddress, array, Length, 0);
		string text = Encoding.Default.GetString(array);
		if (filter)
		{
			text = Filter(text);
		}
		return text;
	}

	public static bool ReadBool(IntPtr hProcess, int MemoryAddress)
	{
		byte[] array = new byte[1];
		ReadProcessMemory(hProcess, (IntPtr)MemoryAddress, array, 4, 0);
		return BitConverter.ToBoolean(array, 0);
	}

	public static bool WriteFloat(IntPtr hProcess, int MemoryAddress, float value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		int lpNumberOfBytesWritten;
		return WriteProcessMemory(hProcess, (IntPtr)MemoryAddress, bytes, bytes.Length, out lpNumberOfBytesWritten);
	}

	public static bool WriteInt(IntPtr hProcess, int MemoryAddress, int value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		int lpNumberOfBytesWritten;
		return WriteProcessMemory(hProcess, (IntPtr)MemoryAddress, bytes, bytes.Length, out lpNumberOfBytesWritten);
	}

	private static string Filter(string sString)
	{
		for (int i = 0; i < sString.Length; i++)
		{
			if (!(char.IsLetterOrDigit(sString, i) | char.IsWhiteSpace(sString, i) | char.IsPunctuation(sString, i)))
			{
				sString = sString.Remove(i);
				break;
			}
		}
		return sString;
	}

	[DllImport("kernel32.dll")]
	private static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

	[DllImport("kernel32.dll")]
	private static extern int CloseHandle(IntPtr hObject);

	[DllImport("kernel32.dll")]
	private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, int lpNumberOfBytesRead);

	[DllImport("kernel32.dll")]
	private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out int lpNumberOfBytesWritten);
}
