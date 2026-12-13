using System;

namespace TTDAuto;

public class _Time
{
	public static double Span(DateTime timer)
	{
		return (DateTime.Now - timer).TotalMilliseconds;
	}
}
