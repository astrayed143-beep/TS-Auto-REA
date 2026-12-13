using System;
using System.Collections.Generic;
using System.Threading;

namespace TTDAuto;

internal class CAuto
{
	private CNearestEnemy NearestEnemy = new CNearestEnemy();

	public int WriteAdd;

	public bool Start;

	private int OldChienThuID;

	private int OldModID;

	private int CurTargetID;

	private int CurChienThuID;

	public CMemAdd MemAdd = new CMemAdd();

	public Thread thMain;

	public CClient Client = new CClient();

	public CPlayer Player = new CPlayer();

	public List<CMod> lMod = new List<CMod>();

	public CCoordinates ToaDoTrain = new CCoordinates();

	private CTD ToaDoClick = new CTD();

	private CTD ToaDoClickTemp = new CTD();

	public CSkillEx KyNang1 = new CSkillEx
	{
		Key = 49,
		Delay = 500
	};

	public CSkillEx KyNang2 = new CSkillEx
	{
		Key = 50,
		Delay = 500
	};

	public CSkillEx KyNang3 = new CSkillEx
	{
		Key = 51,
		Delay = 500
	};

	public CSkillEx HoTro1 = new CSkillEx
	{
		Delay = 60000
	};

	public CSkillEx HoTro2 = new CSkillEx
	{
		Delay = 1200000
	};

	public CSkillEx MaxTime = new CSkillEx
	{
		Key = 1,
		Delay = 15000
	};

	public CRecover Mau1 = new CRecover
	{
		Danger = 50
	};

	public CRecover Mana1 = new CRecover
	{
		Danger = 50
	};

	public CRecover Mau2 = new CRecover
	{
		Key = 115,
		Danger = 20,
		Delay = 5000
	};

	public CRecover Mana2 = new CRecover
	{
		Key = 116,
		Danger = 20,
		Delay = 5000
	};

	public CRecover SinhTanQuyet = new CRecover
	{
		Danger = 50,
		Delay = 9000
	};

	public CSkill KyHoangQuyet = new CSkill();

	public int KyHoangQuyet_Count = 1;

	public CCheckEx QuanhDiem = new CCheckEx
	{
		Value = 1000
	};

	public string ToaDo = string.Empty;

	public int m = -1;

	public CCheck QuayLaiBai = new CCheck();

	public CCheck HoiMauQLB = new CCheck();

	public CCheck TAB = new CCheck
	{
		Checked = true
	};

	public CSkill LenNgua = new CSkill();

	public CSkill GoiThuanThu = new CSkill();

	public CSkill ChienThuTanCong = new CSkill();

	public CRecover MauChienThu = new CRecover
	{
		Danger = 50,
		Delay = 5000
	};

	public CSkillEx HoTroChienThu = new CSkillEx
	{
		Delay = 600000
	};

	public CCheckEx MauThoatGame = new CCheckEx();

	public CCheckEx PKThoatGame = new CCheckEx
	{
		Value = 400
	};

	public CCheck DungTheThan = new CCheck();

	private int Hp => _Memory.ReadInt(Client.hProcess, MemAdd.HpAdd);

	private int Mp => _Memory.ReadInt(Client.hProcess, MemAdd.MpAdd);

	private int PKPoint => _Memory.ReadInt(Client.hProcess, MemAdd.DiemPKAdd);

	public float X => _Memory.ReadFloat(Client.hProcess, MemAdd.XAdd);

	public float Y => _Memory.ReadFloat(Client.hProcess, MemAdd.YAdd);

	private int TargetId => _Memory.ReadInt(Client.hProcess, Base.TargetId);

	private int NguaId => _Memory.ReadInt(Client.hProcess, MemAdd.NguaIdAdd);

	private int ChienThuId => _Memory.ReadInt(Client.hProcess, MemAdd.ChienThuIdAdd);

	private int ThuanThuId => _Memory.ReadInt(Client.hProcess, MemAdd.ThuanThuIdAdd);

	private bool TT => _Memory.ReadBool(Client.hProcess, Base.TT);

	private bool Fight => _Memory.ReadBool(Client.hProcess, MemAdd.FightingAdd);

	private bool Cast => _Memory.ReadBool(Client.hProcess, MemAdd.CastingAdd);

	private bool Sit => _Memory.ReadIntBYTE(Client.hProcess, MemAdd.SittingAdd) == 200;

	private bool Death => _Memory.ReadBool(Client.hProcess, MemAdd.DeathAdd);

	private bool VoHieu
	{
		get
		{
			int num = _Memory.ReadInt(Client.hProcess, MemAdd.VoHieuAdd);
			return (num == 22) | (num == 46);
		}
	}

	private int HpMod
	{
		get
		{
			int num = _Memory.ReadInt(Client.hProcess, MemAdd.HpModAdd);
			if (num > 100)
			{
				num = 0;
			}
			return num;
		}
	}

	private int HpChienThu
	{
		get
		{
			CurChienThuID = ChienThuId;
			if (CurChienThuID > 0)
			{
				if (CurChienThuID != OldChienThuID)
				{
					for (int i = 0; i < 100; i++)
					{
						MemAdd.BufferChienThu = MemAdd.BaseMod + 4 * i;
						MemAdd.BufferChienThu = _Memory.ReadInt(Client.hProcess, MemAdd.BufferChienThu);
						OldChienThuID = _Memory.ReadInt(Client.hProcess, MemAdd.BufferChienThu + Offset.Id);
						if (OldChienThuID == CurChienThuID)
						{
							break;
						}
					}
					MemAdd.HpChienThuAdd = MemAdd.BufferChienThu + Offset.Hp;
				}
				return _Memory.ReadInt(Client.hProcess, MemAdd.HpChienThuAdd);
			}
			OldChienThuID = 0;
			return 0;
		}
	}

	private int LvMod => _Memory.ReadInt2BYTE(Client.hProcess, MemAdd.LvModAdd);

	private int KindMod => _Memory.ReadInt(Client.hProcess, MemAdd.KindModAdd);

	private float XMod => _Memory.ReadFloat(Client.hProcess, MemAdd.XModAdd);

	private float YMod => _Memory.ReadFloat(Client.hProcess, MemAdd.YModAdd);

	private bool InRange
	{
		get
		{
			if (QuanhDiem.Checked)
			{
				float xMod = XMod;
				float yMod = YMod;
				if (Math.Sqrt((ToaDoTrain.X - xMod) * (ToaDoTrain.X - xMod) + (ToaDoTrain.Y - yMod) * (ToaDoTrain.Y - yMod)) > (double)QuanhDiem.Value)
				{
					return false;
				}
			}
			return true;
		}
	}

	private bool InList
	{
		get
		{
			if (lMod.Count <= 0)
			{
				return true;
			}
			int kindMod = KindMod;
			int num = 0;
			foreach (CMod item in lMod)
			{
				if (item.Checked)
				{
					num++;
				}
			}
			if (num == 0)
			{
				return true;
			}
			foreach (CMod item2 in lMod)
			{
				if (item2.Value == kindMod)
				{
					if (item2.Checked)
					{
						return true;
					}
					return false;
				}
			}
			return false;
		}
	}

	private CNearestEnemy FindNearestEnemy()
	{
		CNearestEnemy cNearestEnemy = new CNearestEnemy();
		float x = X;
		float y = Y;
		double num = 1000.0;
		for (int i = 0; i < 59; i++)
		{
			int num2 = _Memory.ReadInt(Client.hProcess, MemAdd.BaseMod + 4 * i);
			int num3 = _Memory.ReadInt(Client.hProcess, num2 + Offset.Hp);
			if ((num3 == 0) | (num3 > 100))
			{
				continue;
			}
			int modlv = _Memory.ReadInt2BYTE(Client.hProcess, num2 + Offset.Lv);
			int modkind = _Memory.ReadInt(Client.hProcess, num2 + Offset.Kind);
			if (!CheckInlist(modkind))
			{
				continue;
			}
			string text = _Func.FindModName(modlv, modkind);
			if (text == null)
			{
				continue;
			}
			float num4 = _Memory.ReadFloat(Client.hProcess, num2 + Offset.X);
			float num5 = _Memory.ReadFloat(Client.hProcess, num2 + Offset.Y);
			if (!CheckInRange(num4, num5))
			{
				continue;
			}
			int num6 = _Memory.ReadInt(Client.hProcess, num2 + Offset.Id);
			if (num6 != NearestEnemy.Id)
			{
				double num7 = Math.Sqrt((x - num4) * (x - num4) + (y - num5) * (y - num5));
				if (num7 < num)
				{
					num = num7;
					cNearestEnemy.Id = num6;
					cNearestEnemy.HpAdd = num2 + Offset.Hp;
				}
			}
		}
		return cNearestEnemy;
	}

	private int GetHpMod()
	{
		return _Memory.ReadInt(Client.hProcess, NearestEnemy.HpAdd);
	}

	private bool CheckInRange(float xmod, float ymod)
	{
		if (QuanhDiem.Checked)
		{
			return Math.Sqrt((ToaDoTrain.X - xmod) * (ToaDoTrain.X - xmod) + (ToaDoTrain.Y - ymod) * (ToaDoTrain.Y - ymod)) <= (double)QuanhDiem.Value;
		}
		return true;
	}

	private bool CheckInlist(int modkind)
	{
		if (lMod.Count <= 0)
		{
			return true;
		}
		int num = 0;
		foreach (CMod item in lMod)
		{
			if (item.Checked)
			{
				num++;
			}
		}
		if (num == 0)
		{
			return true;
		}
		foreach (CMod item2 in lMod)
		{
			if (item2.Value == modkind)
			{
				if (item2.Checked)
				{
					return true;
				}
				return false;
			}
		}
		return false;
	}

	private void CheckHpOutGame()
	{
		if (MauThoatGame.Checked && Hp < MauThoatGame.Value)
		{
			_Process.Close(Client.Pid);
			Thread.Sleep(500);
		}
	}

	private void CheckPKOutGame()
	{
		if (PKThoatGame.Checked && PKPoint > PKThoatGame.Value)
		{
			_Process.Close(Client.Pid);
			Thread.Sleep(500);
		}
	}

	private void XuongNgua()
	{
		if (LenNgua.Key > -1 && NguaId > 0)
		{
			_Key.Send(Client.hWnd, LenNgua.Key);
			Thread.Sleep(750);
		}
	}

	private void CuoiNgua()
	{
		if (LenNgua.Key <= -1 || NguaId != 0 || Fight)
		{
			return;
		}
		_Key.Send(Client.hWnd, LenNgua.Key);
		for (int i = 0; i < 14; i++)
		{
			Thread.Sleep(500);
			if (!Start | (NguaId > 0))
			{
				break;
			}
		}
	}

	private void WaitCast()
	{
		DateTime now = DateTime.Now;
		while (Start && Cast && _Time.Span(now) < 5000.0)
		{
			Thread.Sleep(100);
		}
	}

	private void WaitHoiThu()
	{
		int hp;
		do
		{
			hp = Hp;
			Thread.Sleep(250);
		}
		while (Start && Fight && Hp >= hp);
		Thread.Sleep(500);
	}

	private void WaitHoiThu(int chienthuid)
	{
		if (chienthuid == 0)
		{
			int hp;
			do
			{
				hp = Hp;
				Thread.Sleep(250);
			}
			while (Start && Fight && Hp >= hp);
		}
		else
		{
			int hp2;
			int hpChienThu;
			do
			{
				hp2 = Hp;
				hpChienThu = HpChienThu;
				Thread.Sleep(250);
			}
			while (Start && Fight && Hp >= hp2 && HpChienThu >= hpChienThu);
		}
		Thread.Sleep(500);
	}

	private void TrieuHoiThuanThu()
	{
		if (Start && GoiThuanThu.Key > -1 && ThuanThuId == 0)
		{
			WaitCast();
			Thread.Sleep(500);
			_Key.Send(Client.hWnd, GoiThuanThu.Key);
			DateTime now = DateTime.Now;
			while (ThuanThuId == 0 && _Time.Span(now) < 4000.0)
			{
				Thread.Sleep(250);
			}
		}
	}

	private void HoiPhucChamBH(int hpdanger, int mpdanger)
	{
		if (!Start)
		{
			return;
		}
		if (((SinhTanQuyet.Key > -1) | (KyHoangQuyet.Key > -1)) && hpdanger < SinhTanQuyet.Danger)
		{
			WaitCast();
			_Key.Send(Client.hWnd, 112);
			if (SinhTanQuyet.Ready)
			{
				_Key.Send(Client.hWnd, SinhTanQuyet.Key);
				SinhTanQuyet.Timer = DateTime.Now;
				Thread.Sleep(2000);
			}
			if (KyHoangQuyet.Key > -1)
			{
				for (int i = 0; i < KyHoangQuyet_Count; i++)
				{
					_Key.Send(Client.hWnd, KyHoangQuyet.Key);
					Thread.Sleep(1500);
					WaitCast();
				}
			}
		}
		if (Mana1.Key <= -1 || mpdanger >= Mana1.Danger)
		{
			return;
		}
		WaitHoiThu();
		if (!Fight)
		{
			SitDown();
			_Key.Send(Client.hWnd, Mana1.Key);
			DateTime now = DateTime.Now;
			while (Start && !Fight && _Time.Span(now) < 15000.0)
			{
				Thread.Sleep(250);
			}
		}
	}

	private void HoiPhucChamTT(int hpdanger)
	{
		if (!Start || Mau1.Key <= -1 || hpdanger >= Mau1.Danger)
		{
			return;
		}
		WaitHoiThu();
		if (!Fight)
		{
			SitDown();
			_Key.Send(Client.hWnd, Mau1.Key);
			DateTime now = DateTime.Now;
			while (Start && !Fight && _Time.Span(now) < 15000.0)
			{
				Thread.Sleep(250);
			}
		}
	}

	private void HoiPhucCham(int hpdanger, int mpdanger)
	{
		if (!Start || !((Mau1.Key > -1 && hpdanger < Mau1.Danger) | (Mana1.Key > -1 && mpdanger < Mana1.Danger)))
		{
			return;
		}
		WaitHoiThu();
		if (!Fight)
		{
			SitDown();
			if (!Fight && Mau1.Key > -1 && hpdanger < Mau1.Danger)
			{
				_Key.Send(Client.hWnd, Mau1.Key);
				Thread.Sleep(750);
			}
			if (!Fight && Mana1.Key > -1 && mpdanger < Mana1.Danger)
			{
				_Key.Send(Client.hWnd, Mana1.Key);
			}
			DateTime now = DateTime.Now;
			while (Start && !Fight && _Time.Span(now) < 15000.0)
			{
				Thread.Sleep(250);
			}
		}
	}

	private void HoiPhucCham(int hpdanger, int mpdanger, int chienthuid)
	{
		if (!Start || !((Mau1.Key > -1 && hpdanger < Mau1.Danger) | (Mana1.Key > -1 && mpdanger < Mana1.Danger)))
		{
			return;
		}
		WaitHoiThu(chienthuid);
		if (!Fight)
		{
			SitDown();
			if (!Fight && Mau1.Key > -1 && hpdanger < Mau1.Danger)
			{
				_Key.Send(Client.hWnd, Mau1.Key);
				Thread.Sleep(750);
			}
			if (!Fight && Mana1.Key > -1 && mpdanger < Mana1.Danger)
			{
				_Key.Send(Client.hWnd, Mana1.Key);
			}
			DateTime now = DateTime.Now;
			while (Start && !Fight && _Time.Span(now) < 15000.0)
			{
				Thread.Sleep(250);
			}
		}
	}

	private void HoTro(ref CSkillEx hotro, bool F1)
	{
		if (Start && hotro.Ready)
		{
			WaitCast();
			if (F1)
			{
				_Key.Send(Client.hWnd, 112);
			}
			_Key.Send(Client.hWnd, hotro.Key);
			hotro.Timer = DateTime.Now;
			Thread.Sleep(1500);
		}
	}

	private void HoiPhucNhanh(ref CRecover recover, int danger)
	{
		if (Start && recover.Ready && danger < recover.Danger)
		{
			WaitCast();
			_Key.Send(Client.hWnd, recover.Key);
			recover.Timer = DateTime.Now;
			Thread.Sleep(1500);
		}
	}

	private void SendKey(ref CSkillEx skill)
	{
		if (Start && skill.Ready)
		{
			_Key.Send(Client.hWnd, skill.Key);
			skill.Timer = DateTime.Now;
			Thread.Sleep(50);
		}
	}

	private void ChienThuAtk()
	{
		if (Start && ChienThuTanCong.Key > -1 && ChienThuId > 0)
		{
			_Key.Send(Client.hWnd, ChienThuTanCong.Key);
			Thread.Sleep(250);
		}
	}

	private void HoiPhucChienThu()
	{
		if (Start && MauChienThu.Ready && ChienThuId > 0 && HpChienThu < MauChienThu.Danger)
		{
			WaitCast();
			_Key.Send(Client.hWnd, MauChienThu.Key);
			MauChienThu.Timer = DateTime.Now;
			Thread.Sleep(250);
		}
	}

	private void SitDown()
	{
		if (Start && !Fight && !Sit)
		{
			_Key.Send(Client.hWnd, 88);
			Thread.Sleep(500);
		}
	}

	private void UseTT()
	{
		if (!Auto.DTT)
		{
			return;
		}
		Thread.Sleep(2500);
		if (Death && TT)
		{
			if (DungTheThan.Checked)
			{
				_Mouse.LeftClick(Client.hWnd, TD.TT.X, TD.TT.Y);
			}
			else
			{
				_Key.Post(Client.hWnd, 27);
			}
			Thread.Sleep(1000);
		}
	}

	private void XN()
	{
		if (!TT)
		{
			Thread.Sleep(1000);
			if (Death)
			{
				_Mouse.LeftClick(Client.hWnd, TD.XN.X, TD.XN.Y);
				Thread.Sleep(1000);
			}
		}
	}

	private void MoveTo(float xdes, float ydes, int range)
	{
		if (!Start | (m == -1) | Death | !QuayLaiBai.Checked)
		{
			return;
		}
		float x = X;
		float y = Y;
		if (Math.Sqrt((xdes - x) * (xdes - x) + (ydes - y) * (ydes - y)) < (double)range)
		{
			Player.InZone = true;
			XuongNgua();
		}
		else
		{
			Player.InZone = false;
		}
		while (Start && QuayLaiBai.Checked && !Player.InZone && m != -1 && !Death)
		{
			int num = -1;
			for (int i = 0; i < FormAuto.lMap.Count - 2; i++)
			{
				if (x > (float)FormAuto.lMap[i].MinX && x < (float)FormAuto.lMap[i].MaxX && y > (float)FormAuto.lMap[i].MinY && y < (float)FormAuto.lMap[i].MaxY)
				{
					num = i;
					break;
				}
			}
			bool flag;
			if ((m == num && m < FormAuto.lMap.Count - 2) | ((m == 3) & (num == 4)) | (m == 4 && num == 3) | ((m == 14) & (num == 15)) | (m == 15 && num == 14))
			{
				flag = false;
			}
			else
			{
				for (int j = FormAuto.lMap.Count - 2; j < FormAuto.lMap.Count; j++)
				{
					if (x > (float)FormAuto.lMap[j].MinX && x < (float)FormAuto.lMap[j].MaxX && y > (float)FormAuto.lMap[j].MinY && y < (float)FormAuto.lMap[j].MaxY)
					{
						num = j;
						break;
					}
				}
				if (xdes <= (float)FormAuto.lMap[num].MinX || xdes >= (float)FormAuto.lMap[num].MaxX || ydes <= (float)FormAuto.lMap[num].MinY || ydes >= (float)FormAuto.lMap[num].MaxY)
				{
					break;
				}
				flag = true;
			}
			ToaDoClickTemp.X = FormAuto.lMap[num].TempX;
			ToaDoClickTemp.Y = FormAuto.lMap[num].TempY;
			ToaDoClick.X = (int)xdes - FormAuto.lMap[num].OX;
			ToaDoClick.X *= 100;
			ToaDoClick.X /= FormAuto.lMap[num].DeltaX;
			ToaDoClick.X = TD.O.X + ToaDoClick.X;
			ToaDoClick.Y = FormAuto.lMap[num].OY - (int)ydes;
			ToaDoClick.Y *= 100;
			ToaDoClick.Y /= FormAuto.lMap[num].DeltaY;
			ToaDoClick.Y = TD.O.Y + ToaDoClick.Y;
			CuoiNgua();
			_Key.Send(Client.hWnd, 77);
			Thread.Sleep(1500);
			if (flag)
			{
				_Mouse.LeftClick(Client.hWnd, TD.TN.X, TD.TN.Y);
				Thread.Sleep(1500);
			}
			_Mouse.RightClick(Client.hWnd, ToaDoClickTemp.X, ToaDoClickTemp.Y);
			Thread.Sleep(500);
			_Mouse.RightClick(Client.hWnd, ToaDoClick.X, ToaDoClick.Y);
			Thread.Sleep(500);
			_Mouse.RightClick(Client.hWnd, ToaDoClick.X, ToaDoClick.Y);
			Thread.Sleep(500);
			while (Start)
			{
				Thread.Sleep(750);
				if (X == x && Y == y)
				{
					break;
				}
				x = X;
				y = Y;
			}
			if (Math.Sqrt((xdes - x) * (xdes - x) + (ydes - y) * (ydes - y)) < (double)range)
			{
				Player.InZone = true;
				_Key.Send(Client.hWnd, 77);
				XuongNgua();
			}
			else
			{
				Player.InZone = false;
			}
		}
	}

	private void GetModInfo()
	{
		CurTargetID = TargetId;
		if (CurTargetID == 0)
		{
			OldModID = 0;
			MemAdd.HpModAdd = 0;
			MemAdd.LvModAdd = 0;
			MemAdd.KindModAdd = 0;
			MemAdd.XModAdd = 0;
			MemAdd.YModAdd = 0;
		}
		if (CurTargetID == OldModID)
		{
			MemAdd.HpModAdd = MemAdd.BufferMod + Offset.Hp;
			MemAdd.LvModAdd = MemAdd.BufferMod + Offset.Lv;
			MemAdd.KindModAdd = MemAdd.BufferMod + Offset.Kind;
			MemAdd.XModAdd = MemAdd.BufferMod + Offset.X;
			MemAdd.YModAdd = MemAdd.BufferMod + Offset.Y;
			return;
		}
		bool flag = false;
		for (int i = 0; i < 255; i++)
		{
			MemAdd.BufferMod = MemAdd.BaseMod + 4 * i;
			MemAdd.BufferMod = _Memory.ReadInt(Client.hProcess, MemAdd.BufferMod);
			MemAdd.IdModAdd = MemAdd.BufferMod + Offset.Id;
			OldModID = _Memory.ReadInt(Client.hProcess, MemAdd.IdModAdd);
			if (OldModID == CurTargetID)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			MemAdd.HpModAdd = MemAdd.BufferMod + Offset.Hp;
			MemAdd.LvModAdd = MemAdd.BufferMod + Offset.Lv;
			MemAdd.KindModAdd = MemAdd.BufferMod + Offset.Kind;
			MemAdd.XModAdd = MemAdd.BufferMod + Offset.X;
			MemAdd.YModAdd = MemAdd.BufferMod + Offset.Y;
		}
		else
		{
			OldModID = 0;
			MemAdd.HpModAdd = 0;
			MemAdd.LvModAdd = 0;
			MemAdd.KindModAdd = 0;
			MemAdd.XModAdd = 0;
			MemAdd.YModAdd = 0;
		}
	}

	private void TestAttk()
	{
		if (!Start || !((KyNang1.Key > -1) | (KyNang2.Key > -1) | (KyNang3.Key > -1)))
		{
			return;
		}
		NearestEnemy = FindNearestEnemy();
		if (NearestEnemy.Id == 0)
		{
			return;
		}
		_Memory.WriteInt(Client.hProcess, WriteAdd, NearestEnemy.Id);
		MaxTime.Timer = DateTime.Now;
		while (Start && GetHpMod() > 0 && !MaxTime.Ready && !Death)
		{
			CheckHpOutGame();
			HoiPhucNhanh(ref Mau2, Hp);
			HoiPhucNhanh(ref Mana2, Mp);
			SendKey(ref KyNang1);
			SendKey(ref KyNang2);
			SendKey(ref KyNang3);
			if (VoHieu)
			{
				break;
			}
			Thread.Sleep(10);
		}
	}

	private void Attack()
	{
		if (!Start || !((KyNang1.Key > -1) | (KyNang2.Key > -1) | (KyNang3.Key > -1)))
		{
			return;
		}
		if (TAB.Checked)
		{
			_Key.Send(Client.hWnd, 9);
			GetModInfo();
			if (HpMod == 0 || !InRange || !InList)
			{
				return;
			}
			MaxTime.Timer = DateTime.Now;
			while (Start && HpMod > 0 && !MaxTime.Ready && !Death)
			{
				CurTargetID = TargetId;
				if (CurTargetID != OldModID)
				{
					GetModInfo();
				}
				CheckHpOutGame();
				HoiPhucNhanh(ref Mau2, Hp);
				HoiPhucNhanh(ref Mana2, Mp);
				SendKey(ref KyNang1);
				SendKey(ref KyNang2);
				SendKey(ref KyNang3);
				if (VoHieu)
				{
					break;
				}
				Thread.Sleep(10);
			}
			return;
		}
		NearestEnemy = FindNearestEnemy();
		if (NearestEnemy.Id == 0)
		{
			return;
		}
		_Memory.WriteInt(Client.hProcess, WriteAdd, NearestEnemy.Id);
		MaxTime.Timer = DateTime.Now;
		while (Start && GetHpMod() > 0 && !MaxTime.Ready && !Death)
		{
			CheckHpOutGame();
			HoiPhucNhanh(ref Mau2, Hp);
			HoiPhucNhanh(ref Mana2, Mp);
			SendKey(ref KyNang1);
			SendKey(ref KyNang2);
			SendKey(ref KyNang3);
			if (VoHieu)
			{
				break;
			}
			Thread.Sleep(10);
		}
	}

	private void AttackTC()
	{
		if (!Start || !((KyNang1.Key > -1) | (KyNang2.Key > -1) | (KyNang3.Key > -1)))
		{
			return;
		}
		if (TAB.Checked)
		{
			_Key.Send(Client.hWnd, 9);
			Thread.Sleep(5);
			GetModInfo();
			if (HpMod == 0 || !InRange || !InList)
			{
				return;
			}
			MaxTime.Timer = DateTime.Now;
			while (Start && HpMod > 0 && !MaxTime.Ready && !Death)
			{
				CurTargetID = TargetId;
				if (CurTargetID != OldModID)
				{
					GetModInfo();
				}
				CheckHpOutGame();
				HoiPhucNhanh(ref Mau2, Hp);
				HoiPhucNhanh(ref Mana2, Mp);
				ChienThuAtk();
				SendKey(ref KyNang1);
				SendKey(ref KyNang2);
				SendKey(ref KyNang3);
				if (VoHieu)
				{
					break;
				}
				Thread.Sleep(10);
			}
			return;
		}
		NearestEnemy = FindNearestEnemy();
		if (NearestEnemy.Id == 0)
		{
			return;
		}
		_Memory.WriteInt(Client.hProcess, WriteAdd, NearestEnemy.Id);
		MaxTime.Timer = DateTime.Now;
		while (Start && GetHpMod() > 0 && !MaxTime.Ready && !Death)
		{
			CheckHpOutGame();
			HoiPhucNhanh(ref Mau2, Hp);
			HoiPhucNhanh(ref Mana2, Mp);
			ChienThuAtk();
			SendKey(ref KyNang1);
			SendKey(ref KyNang2);
			SendKey(ref KyNang3);
			if (VoHieu)
			{
				break;
			}
			Thread.Sleep(10);
		}
	}

	private void AttackTT()
	{
		if (!Start || !((KyNang1.Key > -1) | (KyNang2.Key > -1) | (KyNang3.Key > -1)))
		{
			return;
		}
		if (TAB.Checked)
		{
			_Key.Send(Client.hWnd, 9);
			GetModInfo();
			if (HpMod == 0 || !InRange || !InList)
			{
				return;
			}
			MaxTime.Timer = DateTime.Now;
			while (Start && HpMod > 0 && !MaxTime.Ready && !Death)
			{
				CurTargetID = TargetId;
				if (CurTargetID != OldModID)
				{
					GetModInfo();
				}
				CheckHpOutGame();
				HoiPhucNhanh(ref Mau2, Hp);
				SendKey(ref KyNang1);
				SendKey(ref KyNang2);
				SendKey(ref KyNang3);
				if (VoHieu)
				{
					break;
				}
				Thread.Sleep(10);
			}
			return;
		}
		NearestEnemy = FindNearestEnemy();
		if (NearestEnemy.Id == 0)
		{
			return;
		}
		_Memory.WriteInt(Client.hProcess, WriteAdd, NearestEnemy.Id);
		MaxTime.Timer = DateTime.Now;
		while (Start && GetHpMod() > 0 && !MaxTime.Ready && !Death)
		{
			CheckHpOutGame();
			HoiPhucNhanh(ref Mau2, Hp);
			SendKey(ref KyNang1);
			SendKey(ref KyNang2);
			SendKey(ref KyNang3);
			if (VoHieu)
			{
				break;
			}
			Thread.Sleep(10);
		}
	}

	public void Main()
	{
		switch (Player.Class)
		{
		case 2:
			BHMain();
			break;
		case 3:
			TTMain();
			break;
		case 4:
			NMMain();
			break;
		case 6:
			TCMain();
			break;
		case 7:
			TTMain();
			break;
		case 5:
			break;
		}
	}

	private void BHMain()
	{
		while (true)
		{
			if (!Start)
			{
				Thread.Sleep(100);
				continue;
			}
			CheckHpOutGame();
			CheckPKOutGame();
			if (Death)
			{
				UseTT();
				XN();
				if (HoiMauQLB.Checked && !TT && !Death)
				{
					HoiPhucChamBH(0, Mp);
				}
			}
			else
			{
				XuongNgua();
				TrieuHoiThuanThu();
				HoiPhucChamBH(Hp, Mp);
				HoTro(ref HoTro1, F1: true);
				HoTro(ref HoTro2, F1: true);
				MoveTo(ToaDoTrain.X, ToaDoTrain.Y, QuanhDiem.Value);
				Attack();
				SitDown();
			}
			Thread.Sleep(Auto.Sleep);
		}
	}

	private void TTMain()
	{
		while (true)
		{
			if (!Start)
			{
				Thread.Sleep(100);
				continue;
			}
			CheckHpOutGame();
			CheckPKOutGame();
			if (Death)
			{
				UseTT();
				XN();
				if (HoiMauQLB.Checked && !TT && !Death)
				{
					HoiPhucChamTT(0);
				}
			}
			else
			{
				XuongNgua();
				TrieuHoiThuanThu();
				HoiPhucChamTT(Hp);
				HoTro(ref HoTro1, F1: false);
				HoTro(ref HoTro2, F1: false);
				MoveTo(ToaDoTrain.X, ToaDoTrain.Y, QuanhDiem.Value);
				AttackTT();
				SitDown();
			}
			Thread.Sleep(Auto.Sleep);
		}
	}

	private void NMMain()
	{
		while (true)
		{
			if (!Start)
			{
				Thread.Sleep(100);
				continue;
			}
			CheckHpOutGame();
			CheckPKOutGame();
			if (Death)
			{
				UseTT();
				XN();
				if (HoiMauQLB.Checked && !TT && !Death)
				{
					HoiPhucCham(0, Mp);
				}
			}
			else
			{
				XuongNgua();
				TrieuHoiThuanThu();
				HoiPhucCham(Hp, Mp);
				HoTro(ref HoTro1, F1: true);
				HoTro(ref HoTro2, F1: true);
				MoveTo(ToaDoTrain.X, ToaDoTrain.Y, QuanhDiem.Value);
				Attack();
				SitDown();
			}
			Thread.Sleep(Auto.Sleep);
		}
	}

	private void TCMain()
	{
		while (true)
		{
			if (!Start)
			{
				Thread.Sleep(100);
				continue;
			}
			CheckHpOutGame();
			CheckPKOutGame();
			if (Death)
			{
				UseTT();
				XN();
				if (HoiMauQLB.Checked && !TT && !Death)
				{
					HoiPhucCham(0, Mp, ChienThuId);
				}
			}
			else
			{
				XuongNgua();
				HoiPhucChienThu();
				TrieuHoiThuanThu();
				HoiPhucCham(Hp, Mp, ChienThuId);
				HoTro(ref HoTro1, F1: false);
				HoTro(ref HoTro2, F1: false);
				if (ChienThuId > 0)
				{
					HoTro(ref HoTroChienThu, F1: false);
				}
				MoveTo(ToaDoTrain.X, ToaDoTrain.Y, QuanhDiem.Value);
				AttackTC();
				SitDown();
			}
			Thread.Sleep(Auto.Sleep);
		}
	}
}
