using System;
using System.Threading;
using System.Windows.Forms;

namespace TTDAuto;

internal static class Program
{
	[STAThread]
	private static void Main()
	{
		Mutex obj = new Mutex(initiallyOwned: true, "TTDAuto", out var createdNew);
		if (createdNew)
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			Application.Run(new FormAuto());
			GC.KeepAlive(obj);
		}
	}
}
