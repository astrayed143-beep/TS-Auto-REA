using System;

namespace TTDAuto;

internal class CSkillEx : CSkill
{
	public int Delay;

	public DateTime Timer = new DateTime(2014, 1, 1);

	public bool Ready
	{
		get
		{
			if (Key > -1)
			{
				return _Time.Span(Timer) > (double)Delay;
			}
			return false;
		}
	}
}
