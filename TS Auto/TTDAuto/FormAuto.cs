using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace TTDAuto;

public class FormAuto : Form
{
	private const int SW_HIDE = 0;

	private const int SW_SHOWMINIMIZED = 2;

	private const int SW_RESTORE = 9;

	private ColumnSorter m_lstColumnSorter = new ColumnSorter();

	private List<CAuto> lAuto = new List<CAuto>();

	public static List<CMap> lMap = new List<CMap>();

	private int c = -4;

	private Thread thGetLic;

	private Thread thGetMap;

	private string[] Map;

	private IContainer components;

	private ListView listViewNhanVat;

	private ColumnHeader columnHeaderNhanVat;

	private ColumnHeader columnHeaderServer;

	private TabControl tabControlDieuKhien;

	private TabPage tabPageChienDau;

	private TabPage tabPage1;

	private TabPage tabPage3;

	private GroupBox groupBox1;

	private Label label6;

	private Label label5;

	private Label label4;

	private TextBox textBoxKyNang1;

	private GroupBox groupBox2;

	private CheckBox checkBoxQuayLaiBai;

	private TextBox textBoxBanKinh;

	private Label label10;

	private Label labelToaDoTrain;

	private CheckBox checkBoxQuanhDiem;

	private Label label3;

	private Label label2;

	private Label label1;

	private GroupBox groupBoxLocQuai;

	private ListView listViewQuai;

	private ColumnHeader columnHeader1;

	private GroupBox groupBox4;

	private TextBox textBoxMana1;

	private PictureBox pictureBox2;

	private PictureBox pictureBox1;

	private TextBox textBoxMau1;

	private GroupBox grpBachHoa;

	private NumericUpDown UpDownKyHoangQuyet;

	private PictureBox pictureBox4;

	private PictureBox pictureBox3;

	private GroupBox groupBox6;

	private Label label8;

	private Label label9;

	private Label label11;

	private Label label12;

	private TabPage tabPage2;

	private Label label15;

	private Label label14;

	private GroupBox groupBox7;

	private PictureBox pictureBox6;

	private PictureBox pictureBox5;

	private Label label13;

	private Label label16;

	private TextBox textBoxMana2;

	private TextBox textBoxMau2;

	private Label label18;

	private Label label17;

	private TextBox textBoxSinhTanQuyet;

	private TextBox textBoxHoTro2;

	private Label label20;

	private TextBox textBoxHoTro1;

	private Label label19;

	private ComboBox comboBoxMana2;

	private ComboBox comboBoxMau2;

	private ComboBox comboBoxHoTro2;

	private ComboBox comboBoxHoTro1;

	private ComboBox comboBoxMana1;

	private ComboBox comboBoxMau1;

	private ComboBox comboBoxKyHoangQuyet;

	private ComboBox comboBoxSinhTanQuyet;

	private TextBox textBoxKyNang3;

	private TextBox textBoxKyNang2;

	private Label label23;

	private Label label22;

	private Label label21;

	private ComboBox comboBoxKyNang3;

	private ComboBox comboBoxKyNang2;

	private ComboBox comboBoxKyNang1;

	private GroupBox groupBox5;

	private TextBox textBoxPKThoatGame;

	private TextBox textBoxMauThoatGame;

	private CheckBox checkBoxPKThoatGame;

	private CheckBox checkBoxMauThoatGame;

	private GroupBox groupBox8;

	private ComboBox comboBoxGoiThuanThu;

	private Label label25;

	private ComboBox comboBoxLenNgua;

	private Label label26;

	private CheckBox checkBoxDungTheThan;

	private GroupBox grpTienCam;

	private PictureBox pictureBox8;

	private PictureBox pictureBox7;

	private TextBox textBoxMauChienThu;

	private Label label29;

	private Label label28;

	private ComboBox comboBoxHoTroChienThu;

	private ComboBox comboBoxMauChienThu;

	private ComboBox comboBoxChienThuTanCong;

	private GroupBox groupBoxDoPhanGiai;

	private Button buttonThoatGame;

	private RadioButton radioButton1024;

	private RadioButton radioButton800;

	private Label label27;

	private Label label30;

	private LinkLabel linkLabelHomePage;

	private RichTextBox richTextBoxInfo;

	private TextBox textBoxMaDangKy;

	private Button buttonMaDangKy;

	private Label labelHanSuDung;

	private Label label32;

	private Label label33;

	private PictureBox pictureBox9;

	private ContextMenuStrip contextMenuStrip;

	private ToolStripMenuItem menuItemThoatToanBoGame;

	private ToolStripMenuItem menuItemThoatAuto;

	private NotifyIcon notifyIcon;

	private Label label31;

	private Label label7;

	private TextBox textBoxMaxTime;

	private CheckBox checkBoxHoiMauQLB;

	private CheckBox checkBoxTAB;

	public FormAuto()
	{
		InitializeComponent();
	}

	private void FormAuto_Load(object sender, EventArgs e)
	{
		StartThread();
		Wait();
		thGetMap = new Thread(UpdateListClient);
		thGetMap.Start();
		SetGUI();
	}

	private void FormAuto_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (!((c < -1) | !Auto.On) && e.CloseReason == CloseReason.UserClosing)
		{
			DialogResult dialogResult = MessageBox.Show("Want to exit bot?    ", Auto.Name + " " + Auto.Version, MessageBoxButtons.YesNo);
			if (dialogResult == DialogResult.No)
			{
				e.Cancel = true;
			}
		}
	}

	private void FormAuto_FormClosed(object sender, FormClosedEventArgs e)
	{
		if (thGetLic.IsAlive)
		{
			thGetLic.Abort();
		}
		if (thGetMap.IsAlive)
		{
			thGetMap.Abort();
		}
		ShowAllGame();
	}

	private void FormAuto_Move(object sender, EventArgs e)
	{
		int num = Location.X;
		int num2 = Location.Y;
		if (!((num < 0) | (num2 < 0)))
		{
			_Ini.Write(Auto.LocationPath, Auto.Name, "X", num.ToString());
			_Ini.Write(Auto.LocationPath, Auto.Name, "Y", num2.ToString());
		}
	}

	private void FormAuto_Resize(object sender, EventArgs e)
	{
		if (WindowState == FormWindowState.Minimized)
		{
			Hide();
		}
	}

	private void listViewNhanVat_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (listViewNhanVat.SelectedItems.Count > 0)
		{
			for (int i = 0; i < lAuto.Count; i++)
			{
				if (lAuto[i].Player.Name == listViewNhanVat.SelectedItems[0].Text && lAuto[i].Player.Server == listViewNhanVat.SelectedItems[0].SubItems[1].Text)
				{
					c = i;
					SetData(lAuto[i]);
					break;
				}
			}
			if (!tabControlDieuKhien.Enabled)
			{
				tabControlDieuKhien.Enabled = true;
			}
		}
		else
		{
			c = -1;
			tabControlDieuKhien.Enabled = false;
		}
	}

	private void listViewNhanVat_MouseClick(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Right && e.X > 22 && c > -1)
		{
			if (lAuto[c].Client.Show)
			{
				_Win.SetState(lAuto[c].Client.hWnd, 2);
				_Win.SetState(lAuto[c].Client.hWnd, 0);
				lAuto[c].Client.Show = false;
			}
			else
			{
				_Win.SetState(lAuto[c].Client.hWnd, 9);
				lAuto[c].Client.Show = true;
			}
		}
	}

	private void listViewNhanVat_ColumnClick(object sender, ColumnClickEventArgs e)
	{
		ListView listView = (ListView)sender;
		if (e.Column == m_lstColumnSorter.SortColumn)
		{
			if (m_lstColumnSorter.Order == SortOrder.Ascending)
			{
				m_lstColumnSorter.Order = SortOrder.Descending;
			}
			else
			{
				m_lstColumnSorter.Order = SortOrder.Ascending;
			}
		}
		else
		{
			m_lstColumnSorter.SortColumn = e.Column;
			m_lstColumnSorter.Order = SortOrder.Ascending;
		}
		listView.Sort();
		listView.SetSortIcon(m_lstColumnSorter.SortColumn, m_lstColumnSorter.Order);
	}

	private void listViewNhanVat_ItemChecked(object sender, ItemCheckedEventArgs e)
	{
		foreach (CAuto item in lAuto)
		{
			foreach (ListViewItem item2 in listViewNhanVat.Items)
			{
				if (item2.Text == item.Player.Name && item2.SubItems[1].Text == item.Player.Server)
				{
					if (item2.Checked)
					{
						item.Start = true;
					}
					else
					{
						item.Start = false;
					}
					break;
				}
			}
		}
	}

	private void listViewQuai_ColumnClick(object sender, ColumnClickEventArgs e)
	{
		FindAllModKind();
	}

	private void listViewQuai_ItemChecked(object sender, ItemCheckedEventArgs e)
	{
		ChooseMod();
	}

	private void buttonThoatGame_Click(object sender, EventArgs e)
	{
		if (c != -1)
		{
			DialogResult dialogResult = MessageBox.Show(lAuto[c].Player.Name + "\nWant to leave talisman?     ", Auto.Name + " " + Auto.Version, MessageBoxButtons.YesNo);
			if (dialogResult == DialogResult.Yes)
			{
				_Process.Close(lAuto[c].Client.Pid);
			}
		}
	}

	private void buttonMaDangKy_Click(object sender, EventArgs e)
	{
		Clipboard.SetText(Auto.LicKey);
		notifyIcon.ShowBalloonTip(1000, Auto.Name + "  " + Auto.Version, "Reg code copied   ", ToolTipIcon.None);
	}

	private void linkLabelHomePage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start(Auto.Link);
	}

	private void comboBoxKyNang1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].KyNang1.Key = _Key.ToInt(comboBoxKyNang1.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "KN1K", comboBoxKyNang1.Text);
		}
	}

	private void comboBoxKyNang2_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].KyNang2.Key = _Key.ToInt(comboBoxKyNang2.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "KN2K", comboBoxKyNang2.Text);
		}
	}

	private void comboBoxKyNang3_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].KyNang3.Key = _Key.ToInt(comboBoxKyNang3.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "KN3K", comboBoxKyNang3.Text);
		}
	}

	private void comboBoxLenNgua_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].LenNgua.Key = _Key.ToInt(comboBoxLenNgua.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "LNK", comboBoxLenNgua.Text);
		}
	}

	private void comboBoxMau1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].Mau1.Key = _Key.ToInt(comboBoxMau1.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "M1K", comboBoxMau1.Text);
		}
	}

	private void comboBoxMana1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].Mana1.Key = _Key.ToInt(comboBoxMana1.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "MN1K", comboBoxMana1.Text);
		}
	}

	private void comboBoxMau2_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].Mau2.Key = _Key.ToInt(comboBoxMau2.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "M2K", comboBoxMau2.Text);
		}
	}

	private void comboBoxMana2_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].Mana2.Key = _Key.ToInt(comboBoxMana2.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "MN2K", comboBoxMana2.Text);
		}
	}

	private void comboBoxSinhTanQuyet_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].SinhTanQuyet.Key = _Key.ToInt(comboBoxSinhTanQuyet.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "STQK", comboBoxSinhTanQuyet.Text);
		}
	}

	private void comboBoxKyHoangQuyet_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].KyHoangQuyet.Key = _Key.ToInt(comboBoxKyHoangQuyet.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "KHQK", comboBoxKyHoangQuyet.Text);
		}
	}

	private void comboBoxHoTro1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].HoTro1.Key = _Key.ToInt(comboBoxHoTro1.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "HT1K", comboBoxHoTro1.Text);
		}
	}

	private void comboBoxHoTro2_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].HoTro2.Key = _Key.ToInt(comboBoxHoTro2.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "HT2K", comboBoxHoTro2.Text);
		}
	}

	private void comboBoxGoiThuanThu_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].GoiThuanThu.Key = _Key.ToInt(comboBoxGoiThuanThu.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "GTTK", comboBoxGoiThuanThu.Text);
		}
	}

	private void comboBoxChienThuTanCong_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].ChienThuTanCong.Key = _Key.ToInt(comboBoxChienThuTanCong.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "CTTCK", comboBoxChienThuTanCong.Text);
		}
	}

	private void comboBoxHoTroChienThu_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].HoTroChienThu.Key = _Key.ToInt(comboBoxHoTroChienThu.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "HTCTK", comboBoxHoTroChienThu.Text);
		}
	}

	private void comboBoxMauChienThu_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].MauChienThu.Key = _Key.ToInt(comboBoxMauChienThu.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "MCTK", comboBoxMauChienThu.Text);
		}
	}

	private void textBoxKyNang1_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].KyNang1.Delay = _String.ToInt(textBoxKyNang1.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "KN1D", lAuto[c].KyNang1.Delay.ToString());
		}
	}

	private void textBoxKyNang1_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxKyNang2_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].KyNang2.Delay = _String.ToInt(textBoxKyNang2.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "KN2D", lAuto[c].KyNang2.Delay.ToString());
		}
	}

	private void textBoxKyNang2_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxKyNang3_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].KyNang3.Delay = _String.ToInt(textBoxKyNang3.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "KN3D", lAuto[c].KyNang3.Delay.ToString());
		}
	}

	private void textBoxKyNang3_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxBanKinh_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].QuanhDiem.Value = _String.ToInt(textBoxBanKinh.Text) * 20;
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "BK", (lAuto[c].QuanhDiem.Value / 20).ToString());
		}
	}

	private void textBoxBanKinh_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxMau1_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].Mau1.Danger = _String.ToInt(textBoxMau1.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "M1D", lAuto[c].Mau1.Danger.ToString());
		}
	}

	private void textBoxMau1_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxMana1_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].Mana1.Danger = _String.ToInt(textBoxMana1.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "MN1D", lAuto[c].Mana1.Danger.ToString());
		}
	}

	private void textBoxMana1_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxMau2_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].Mau2.Danger = _String.ToInt(textBoxMau2.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "M2D", lAuto[c].Mau2.Danger.ToString());
		}
	}

	private void textBoxMau2_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxMana2_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].Mana2.Danger = _String.ToInt(textBoxMana2.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "MN2D", lAuto[c].Mana2.Danger.ToString());
		}
	}

	private void textBoxMana2_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxSinhTanQuyet_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].SinhTanQuyet.Danger = _String.ToInt(textBoxSinhTanQuyet.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "STQD", lAuto[c].SinhTanQuyet.Danger.ToString());
		}
	}

	private void textBoxSinhTanQuyet_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxHoTro1_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].HoTro1.Delay = _String.ToInt(textBoxHoTro1.Text) * 1000;
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "HT1D", (lAuto[c].HoTro1.Delay / 1000).ToString());
		}
	}

	private void textBoxHoTro1_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxHoTro2_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].HoTro2.Delay = _String.ToInt(textBoxHoTro2.Text) * 1000;
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "HT2D", (lAuto[c].HoTro2.Delay / 1000).ToString());
		}
	}

	private void textBoxHoTro2_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxMauThoatGame_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].MauThoatGame.Value = _String.ToInt(textBoxMauThoatGame.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "MTGD", lAuto[c].MauThoatGame.Value.ToString());
		}
	}

	private void textBoxMauThoatGame_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxPKThoatGame_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].PKThoatGame.Value = _String.ToInt(textBoxPKThoatGame.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "PKTGD", lAuto[c].PKThoatGame.Value.ToString());
		}
	}

	private void textBoxPKThoatGame_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxMauChienThu_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].MauChienThu.Danger = _String.ToInt(textBoxMauChienThu.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "MCTD", lAuto[c].MauChienThu.Danger.ToString());
		}
	}

	private void textBoxMauChienThu_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void checkBoxQuanhDiem_MouseClick(object sender, MouseEventArgs e)
	{
		if (c == -1 || e.Button == MouseButtons.Right)
		{
			return;
		}
		if (checkBoxQuanhDiem.Checked)
		{
			checkBoxQuanhDiem.Checked = false;
			lAuto[c].m = -1;
			lAuto[c].ToaDo = string.Empty;
		}
		else
		{
			checkBoxQuanhDiem.Checked = true;
			lAuto[c].ToaDoTrain.X = lAuto[c].X;
			lAuto[c].ToaDoTrain.Y = lAuto[c].Y;
			lAuto[c].ToaDo = "[ " + (int)((lAuto[c].ToaDoTrain.X - 10f) / 20f) + " , " + (int)((lAuto[c].ToaDoTrain.Y - 10f) / 20f) + " ]";
			for (int i = 0; i < lMap.Count - 2; i++)
			{
				if (lAuto[c].ToaDoTrain.X > (float)lMap[i].MinX && lAuto[c].ToaDoTrain.X < (float)lMap[i].MaxX && lAuto[c].ToaDoTrain.Y > (float)lMap[i].MinY && lAuto[c].ToaDoTrain.Y < (float)lMap[i].MaxY)
				{
					lAuto[c].m = i;
					break;
				}
				Thread.Sleep(5);
			}
			if (lAuto[c].m == -1)
			{
				checkBoxQuayLaiBai.Checked = false;
			}
		}
		labelToaDoTrain.Text = lAuto[c].ToaDo;
	}

	private void checkBoxQuayLaiBai_MouseClick(object sender, MouseEventArgs e)
	{
		if (c != -1 && e.Button != MouseButtons.Right)
		{
			if (checkBoxQuayLaiBai.Checked)
			{
				checkBoxQuayLaiBai.Checked = false;
			}
			else if (!checkBoxQuanhDiem.Checked)
			{
				notifyIcon.ShowBalloonTip(1000, Auto.Name + " " + Auto.Version, "Error:Not selected Around Area ", ToolTipIcon.None);
			}
			else if (lAuto[c].m != -1)
			{
				checkBoxQuayLaiBai.Checked = true;
			}
			else
			{
				notifyIcon.ShowBalloonTip(1000, Auto.Name + " " + Auto.Version, "Error:This map not updated yet", ToolTipIcon.None);
			}
		}
	}

	private void notifyIcon_MouseClick(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			if (Visible)
			{
				Hide();
				return;
			}
			Show();
			WindowState = FormWindowState.Normal;
			Activate();
		}
	}

	private void menuItemThoatToanBoGame_Click(object sender, EventArgs e)
	{
		if (lAuto.Count <= 0)
		{
			return;
		}
		DialogResult dialogResult = MessageBox.Show("Exit whole game?             ", Auto.Name + " " + Auto.Version, MessageBoxButtons.YesNo);
		if (dialogResult != DialogResult.Yes)
		{
			return;
		}
		foreach (CAuto item in lAuto)
		{
			_Process.Close(item.Client.Pid);
		}
		notifyIcon.ShowBalloonTip(1000, Auto.Name + " " + Auto.Version, "\nExited game       ", ToolTipIcon.None);
	}

	private void menuItemThoatAuto_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void radioButton800_CheckedChanged(object sender, EventArgs e)
	{
		string[] array = Map[36].Split(',');
		string[] array2 = Map[37].Split(',');
		string[] array3 = Map[38].Split(',');
		string[] array4 = Map[39].Split(',');
		if (radioButton800.Checked)
		{
			TD.TT = new CTD
			{
				X = 325,
				Y = 250
			};
			TD.XN = new CTD
			{
				X = 402,
				Y = 385
			};
			TD.TN = new CTD
			{
				X = 543,
				Y = 22
			};
			for (int i = 0; i < array.Length; i++)
			{
				lMap[i].OX = int.Parse(array[i]);
				lMap[i].OY = int.Parse(array2[i]);
			}
			_Ini.Write(Auto.LocationPath, Auto.Name, "R", "800x600");
		}
		else
		{
			TD.TT = new CTD
			{
				X = 437,
				Y = 336
			};
			TD.XN = new CTD
			{
				X = 512,
				Y = 468
			};
			TD.TN = new CTD
			{
				X = 655,
				Y = 107
			};
			for (int j = 0; j < array.Length; j++)
			{
				lMap[j].OX = int.Parse(array3[j]);
				lMap[j].OY = int.Parse(array4[j]);
			}
			_Ini.Write(Auto.LocationPath, Auto.Name, "R", "1024x768");
		}
	}

	private void checkBoxMauThoatGame_CheckedChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			if (checkBoxMauThoatGame.Checked)
			{
				lAuto[c].MauThoatGame.Checked = true;
			}
			else
			{
				lAuto[c].MauThoatGame.Checked = false;
			}
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "MTG", lAuto[c].MauThoatGame.Checked.ToString());
		}
	}

	private void checkBoxPKThoatGame_CheckedChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			if (checkBoxPKThoatGame.Checked)
			{
				lAuto[c].PKThoatGame.Checked = true;
			}
			else
			{
				lAuto[c].PKThoatGame.Checked = false;
			}
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "PKTG", lAuto[c].PKThoatGame.Checked.ToString());
		}
	}

	private void checkBoxDungTheThan_CheckedChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			if (checkBoxDungTheThan.Checked)
			{
				lAuto[c].DungTheThan.Checked = true;
			}
			else
			{
				lAuto[c].DungTheThan.Checked = false;
			}
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "DTT", lAuto[c].DungTheThan.Checked.ToString());
		}
	}

	private void checkBoxQuanhDiem_CheckedChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			if (checkBoxQuanhDiem.Checked)
			{
				lAuto[c].QuanhDiem.Checked = true;
			}
			else
			{
				lAuto[c].QuanhDiem.Checked = false;
			}
		}
	}

	private void checkBoxQuayLaiBai_CheckedChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			if (checkBoxQuayLaiBai.Checked)
			{
				lAuto[c].QuayLaiBai.Checked = true;
			}
			else
			{
				lAuto[c].QuayLaiBai.Checked = false;
			}
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "QLB", lAuto[c].QuayLaiBai.Checked.ToString());
		}
	}

	private void checkBoxHoiMauQLB_CheckedChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			if (checkBoxHoiMauQLB.Checked)
			{
				lAuto[c].HoiMauQLB.Checked = true;
			}
			else
			{
				lAuto[c].HoiMauQLB.Checked = false;
			}
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "HMQLB", lAuto[c].HoiMauQLB.Checked.ToString());
		}
	}

	private void checkBoxTAB_CheckedChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			if (checkBoxTAB.Checked)
			{
				lAuto[c].TAB.Checked = true;
			}
			else
			{
				lAuto[c].TAB.Checked = false;
			}
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "TAB", lAuto[c].TAB.Checked.ToString());
		}
	}

	private void UpDownKyHoangQuyet_ValueChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].KyHoangQuyet_Count = (int)UpDownKyHoangQuyet.Value;
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "KHQC", lAuto[c].KyHoangQuyet_Count.ToString());
		}
	}

	private void textBoxMaxTime_TextChanged(object sender, EventArgs e)
	{
		if (c != -1)
		{
			lAuto[c].MaxTime.Delay = _String.ToInt(textBoxMaxTime.Text);
			_Ini.Write(lAuto[c].Client.SaveFilePath, Auto.Name, "MT", lAuto[c].MaxTime.Delay.ToString());
		}
	}

	private void textBoxMaxTime_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void GetLic()
	{
		string empty = string.Empty;
		int num = 0;
		int num2 = -1;
		while (true)
		{
			if (num == 3)
			{
				Auto.On = false;
				Invoke((MethodInvoker)(() =>
				{
					MessageBox.Show(this, "Connection error, please check connection     ", Auto.Name + " " + Auto.Version);
				}));
			}
			else
			{
				empty = _Inet.GetSource2("lic");
				if (empty == string.Empty)
				{
					num++;
					if (c < -2)
					{
						c = -5;
					}
				}
				else
				{
					string[] array = empty.Split('\n');
					for (int num3 = 0; num3 < array.Length; num3++)
					{
						array[num3] = array[num3].Trim();
						array[num3] = array[num3].Remove(0, array[num3].IndexOf("=") + 1);
						Thread.Sleep(5);
					}
					if (array[0] == Auto.Name + " " + Auto.Version)
					{
						num = 0;
						if (c < -2)
						{
							c++;
						}
						bool flag = false;
						if (array[2] == "True")
						{
							empty = array[4].Replace("\\n", "\n");
							if (Msg.Text != empty)
							{
								Msg.Caption = array[3];
								Msg.Text = empty;
								Invoke((MethodInvoker)(() =>
								{
									MessageBox.Show(this, Msg.Text, Msg.Caption);
								}));
							}
						}
						empty = array[5].Replace("\\n", "\n");
						if (Msg.RichText != empty)
						{
							Msg.RichText = empty;
							richTextBoxInfo.Invoke((MethodInvoker)(() =>
							{
								richTextBoxInfo.Text = Msg.RichText;
							}));
						}
						empty = array[1];
						if (Auto.Link != empty)
						{
							Auto.Link = empty;
							linkLabelHomePage.Invoke((MethodInvoker)(() =>
							{
								linkLabelHomePage.Text = Auto.Link;
							}));
						}
						Auto.NextTime = _Func.FixNumber(array[6], 60) * 60000;
						if (Auto.LicKey.Length == 39)
						{
							for (int num4 = 16; num4 < array.Length; num4++)
							{
								if (array[num4].Contains(Auto.LicKey))
								{
									flag = true;
									num2 = num4;
									break;
								}
							}
						}
						if (flag)
						{
							string[] array2 = array[num2].Split('.');
							num2 = int.Parse(array2[1]);
							Auto.HSD = array2[2];
							if (num2 == 0)
							{
								flag = false;
							}
							else
							{
								string[] array3 = array2[2].Split('/');
								DateTime dateTime = new DateTime(int.Parse(array3[2]), int.Parse(array3[1]), int.Parse(array3[0]));
								if (dateTime < DateTime.Now)
								{
									flag = false;
								}
								else if (c < -1 && (dateTime - DateTime.Now).TotalHours < 48.0)
								{
									notifyIcon.ShowBalloonTip(2000, Auto.Name + " " + Auto.Version, "Bot will expire on:        " + Auto.HSD, ToolTipIcon.None);
								}
							}
						}
						if (Auto.Lic != flag)
						{
							Auto.Lic = flag;
						}
						if (Auto.Lic)
						{
							if (array[14] == "True")
							{
								Auto.MaxAcc = num2;
								Auto.Sleep = _Func.FixNumber(array[15], 50);
								Auto.QLB = true;
								Auto.DTT = true;
								groupBoxLocQuai.Invoke((MethodInvoker)(() =>
								{
									groupBoxLocQuai.Enabled = true;
								}));
								checkBoxQuayLaiBai.Invoke((MethodInvoker)(() =>
								{
									checkBoxQuayLaiBai.Enabled = true;
								}));
								checkBoxDungTheThan.Invoke((MethodInvoker)(() =>
								{
									checkBoxDungTheThan.Enabled = true;
								}));
								groupBoxDoPhanGiai.Invoke((MethodInvoker)(() =>
								{
									groupBoxDoPhanGiai.Enabled = true;
								}));
							}
							else
							{
								Auto.On = false;
							}
						}
						else if (array[7] == "True")
						{
							Auto.MaxAcc = int.Parse(array[8]);
							Auto.Sleep = int.Parse(array[9]);
							if (array[10] == "True")
							{
								Auto.QLB = true;
								checkBoxQuayLaiBai.Invoke((MethodInvoker)(() =>
								{
									checkBoxQuayLaiBai.Enabled = true;
								}));
							}
							else
							{
								Auto.QLB = false;
								checkBoxQuayLaiBai.Invoke((MethodInvoker)(() =>
								{
									checkBoxQuayLaiBai.Enabled = false;
								}));
								checkBoxQuayLaiBai.Invoke((MethodInvoker)(() =>
								{
									checkBoxQuayLaiBai.Checked = false;
								}));
								if (lAuto.Count > 0)
								{
									foreach (CAuto item in lAuto)
									{
										item.QuayLaiBai.Checked = false;
									}
								}
							}
							if (array[11] == "True")
							{
								Auto.DTT = true;
								checkBoxDungTheThan.Invoke((MethodInvoker)(() =>
								{
									checkBoxDungTheThan.Enabled = true;
								}));
							}
							else
							{
								Auto.DTT = false;
								checkBoxDungTheThan.Invoke((MethodInvoker)(() =>
								{
									checkBoxDungTheThan.Enabled = false;
								}));
								checkBoxDungTheThan.Invoke((MethodInvoker)(() =>
								{
									checkBoxDungTheThan.Checked = false;
								}));
								if (lAuto.Count > 0)
								{
									foreach (CAuto item2 in lAuto)
									{
										item2.DungTheThan.Checked = false;
									}
								}
							}
							if (array[12] == "True")
							{
								groupBoxLocQuai.Invoke((MethodInvoker)(() =>
								{
									groupBoxLocQuai.Enabled = true;
								}));
							}
							else
							{
								groupBoxLocQuai.Invoke((MethodInvoker)(() =>
								{
									groupBoxLocQuai.Enabled = false;
								}));
								listViewQuai.Invoke((MethodInvoker)(() =>
								{
									listViewQuai.Items.Clear();
								}));
								if (lAuto.Count > 0)
								{
									foreach (CAuto item3 in lAuto)
									{
										item3.lMod.Clear();
									}
								}
							}
							if (array[13] == "True")
							{
								groupBoxDoPhanGiai.Invoke((MethodInvoker)(() =>
								{
									groupBoxDoPhanGiai.Enabled = true;
								}));
							}
							else
							{
								groupBoxDoPhanGiai.Invoke((MethodInvoker)(() =>
								{
									groupBoxDoPhanGiai.Enabled = false;
								}));
							}
						}
						else
						{
							Auto.On = false;
						}
					}
					else
					{
						num++;
						if (c < -2)
						{
							c = -5;
						}
					}
				}
			}
			if (!Auto.On)
			{
				Invoke((MethodInvoker)(() =>
				{
					Close();
				}));
			}
			Thread.Sleep(Auto.NextTime);
		}
	}

	private void GetMap()
	{
		string empty = string.Empty;
		empty = _Inet.GetSource2("map");
		if (empty == string.Empty)
		{
			c = -5;
			return;
		}
		Map = empty.Split('\n');
		for (int i = 0; i < Map.Length; i++)
		{
			Map[i] = Map[i].Trim();
			Map[i] = Map[i].Remove(0, Map[i].IndexOf("=") + 1);
			Thread.Sleep(5);
		}
		if (Map[0] == Auto.Name + " " + Auto.Version)
		{
			LoadBase();
			LoadMap(ref lMap);
			c++;
		}
		else
		{
			c = -5;
		}
	}

	private void LoadBase()
	{
		Base.Account = int.Parse(Map[1], NumberStyles.HexNumber);
		Base.Add = int.Parse(Map[2], NumberStyles.HexNumber);
		Base.Mod = int.Parse(Map[3], NumberStyles.HexNumber);
		Base.TargetId = int.Parse(Map[4], NumberStyles.HexNumber);
		Base.TT = int.Parse(Map[5], NumberStyles.HexNumber);
		Offset.Char = int.Parse(Map[6], NumberStyles.HexNumber);
		Offset.Casting = int.Parse(Map[7], NumberStyles.HexNumber);
		Offset.Fighting = int.Parse(Map[8], NumberStyles.HexNumber);
		Offset.Hp = int.Parse(Map[9], NumberStyles.HexNumber);
		Offset.Id = int.Parse(Map[11], NumberStyles.HexNumber);
		Offset.Lv = int.Parse(Map[12], NumberStyles.HexNumber);
		Offset.Mp = int.Parse(Map[13], NumberStyles.HexNumber);
		Offset.Class = int.Parse(Map[18], NumberStyles.HexNumber);
		Offset.Death = int.Parse(Map[19], NumberStyles.HexNumber);
		Offset.VoHieu = int.Parse(Map[20], NumberStyles.HexNumber);
		Offset.Sitting = int.Parse(Map[21], NumberStyles.HexNumber);
		Offset.ChienThuId = int.Parse(Map[22], NumberStyles.HexNumber);
		Offset.ThuanThuId = int.Parse(Map[23], NumberStyles.HexNumber);
		Offset.NguaId = int.Parse(Map[24], NumberStyles.HexNumber);
		Offset.DiemPK = int.Parse(Map[25], NumberStyles.HexNumber);
		Offset.X = int.Parse(Map[27], NumberStyles.HexNumber);
		Offset.Y = int.Parse(Map[28], NumberStyles.HexNumber);
		Offset.Kind = int.Parse(Map[29], NumberStyles.HexNumber);
		Base.TargetId2 = int.Parse(Map[44], NumberStyles.HexNumber);
		Offset.TargetId1 = int.Parse(Map[45], NumberStyles.HexNumber);
		Offset.TargetId2 = int.Parse(Map[46], NumberStyles.HexNumber);
	}

	private void LoadMap(ref List<CMap> lmap)
	{
		string[] array = Map[31].Split(',');
		string[] array2 = Map[32].Split(',');
		string[] array3 = Map[33].Split(',');
		string[] array4 = Map[34].Split(',');
		string[] array5 = Map[35].Split(',');
		string[] array6 = Map[36].Split(',');
		string[] array7 = Map[37].Split(',');
		string[] array8 = Map[38].Split(',');
		string[] array9 = Map[39].Split(',');
		string[] array10 = Map[40].Split(',');
		string[] array11 = Map[41].Split(',');
		string[] array12 = Map[42].Split(',');
		string[] array13 = Map[43].Split(',');
		string text = _Ini.Read(Auto.LocationPath, Auto.Name, "R", "800x600");
		if (text == "1024x768")
		{
			TD.TT = new CTD
			{
				X = 437,
				Y = 336
			};
			TD.XN = new CTD
			{
				X = 512,
				Y = 468
			};
			TD.TN = new CTD
			{
				X = 655,
				Y = 107
			};
			for (int i = 0; i < array.Length; i++)
			{
				CMap cMap = new CMap();
				cMap.Name = array[i];
				cMap.MinX = int.Parse(array2[i]);
				cMap.MaxX = int.Parse(array3[i]);
				cMap.MinY = int.Parse(array4[i]);
				cMap.MaxY = int.Parse(array5[i]);
				cMap.OX = int.Parse(array8[i]);
				cMap.OY = int.Parse(array9[i]);
				cMap.DeltaX = int.Parse(array10[i]);
				cMap.DeltaY = int.Parse(array11[i]);
				cMap.TempX = int.Parse(array12[i]);
				cMap.TempY = int.Parse(array13[i]);
				lmap.Add(cMap);
				Thread.Sleep(5);
			}
		}
		else
		{
			TD.TT = new CTD
			{
				X = 325,
				Y = 250
			};
			TD.XN = new CTD
			{
				X = 402,
				Y = 385
			};
			TD.TN = new CTD
			{
				X = 543,
				Y = 22
			};
			for (int j = 0; j < array.Length; j++)
			{
				CMap cMap2 = new CMap();
				cMap2.Name = array[j];
				cMap2.MinX = int.Parse(array2[j]);
				cMap2.MaxX = int.Parse(array3[j]);
				cMap2.MinY = int.Parse(array4[j]);
				cMap2.MaxY = int.Parse(array5[j]);
				cMap2.OX = int.Parse(array6[j]);
				cMap2.OY = int.Parse(array7[j]);
				cMap2.DeltaX = int.Parse(array10[j]);
				cMap2.DeltaY = int.Parse(array11[j]);
				cMap2.TempX = int.Parse(array12[j]);
				cMap2.TempY = int.Parse(array13[j]);
				lmap.Add(cMap2);
				Thread.Sleep(5);
			}
		}
	}

	private void SetData(CAuto auto)
	{
		switch (auto.Player.Class)
		{
		case 2:
			comboBoxMau1.Enabled = false;
			textBoxMau1.Enabled = false;
			grpTienCam.Enabled = false;
			grpBachHoa.Enabled = true;
			comboBoxMana1.Enabled = true;
			textBoxMana1.Enabled = true;
			comboBoxMana2.Enabled = true;
			textBoxMana2.Enabled = true;
			comboBoxMana1.Text = _Key.ToString(auto.Mana1.Key);
			comboBoxMana2.Text = _Key.ToString(auto.Mana2.Key);
			comboBoxSinhTanQuyet.Text = _Key.ToString(auto.SinhTanQuyet.Key);
			comboBoxKyHoangQuyet.Text = _Key.ToString(auto.KyHoangQuyet.Key);
			textBoxMana1.Text = auto.Mana1.Danger.ToString();
			textBoxMana2.Text = auto.Mana2.Danger.ToString();
			textBoxSinhTanQuyet.Text = auto.SinhTanQuyet.Danger.ToString();
			UpDownKyHoangQuyet.Value = auto.KyHoangQuyet_Count;
			break;
		case 3:
			comboBoxMau1.Enabled = true;
			textBoxMau1.Enabled = true;
			grpTienCam.Enabled = false;
			grpBachHoa.Enabled = false;
			comboBoxMana1.Enabled = false;
			textBoxMana1.Enabled = false;
			comboBoxMana2.Enabled = false;
			textBoxMana2.Enabled = false;
			comboBoxMau1.Text = _Key.ToString(auto.Mau1.Key);
			textBoxMau1.Text = auto.Mau1.Danger.ToString();
			break;
		case 4:
			comboBoxMau1.Enabled = true;
			textBoxMau1.Enabled = true;
			grpTienCam.Enabled = false;
			grpBachHoa.Enabled = false;
			comboBoxMana1.Enabled = true;
			textBoxMana1.Enabled = true;
			comboBoxMana2.Enabled = true;
			textBoxMana2.Enabled = true;
			comboBoxMau1.Text = _Key.ToString(auto.Mau1.Key);
			comboBoxMana1.Text = _Key.ToString(auto.Mana1.Key);
			comboBoxMana2.Text = _Key.ToString(auto.Mana2.Key);
			textBoxMau1.Text = auto.Mau1.Danger.ToString();
			textBoxMana1.Text = auto.Mana1.Danger.ToString();
			textBoxMana2.Text = auto.Mana2.Danger.ToString();
			break;
		case 6:
			comboBoxMau1.Enabled = true;
			textBoxMau1.Enabled = true;
			grpTienCam.Enabled = true;
			grpBachHoa.Enabled = false;
			comboBoxMana1.Enabled = true;
			textBoxMana1.Enabled = true;
			comboBoxMana2.Enabled = true;
			textBoxMana2.Enabled = true;
			comboBoxMau1.Text = _Key.ToString(auto.Mau1.Key);
			comboBoxMana1.Text = _Key.ToString(auto.Mana1.Key);
			comboBoxMana2.Text = _Key.ToString(auto.Mana2.Key);
			comboBoxChienThuTanCong.Text = _Key.ToString(auto.ChienThuTanCong.Key);
			comboBoxMauChienThu.Text = _Key.ToString(auto.MauChienThu.Key);
			comboBoxHoTroChienThu.Text = _Key.ToString(auto.HoTroChienThu.Key);
			textBoxMau1.Text = auto.Mau1.Danger.ToString();
			textBoxMana1.Text = auto.Mana1.Danger.ToString();
			textBoxMana2.Text = auto.Mana2.Danger.ToString();
			textBoxMauChienThu.Text = auto.MauChienThu.Danger.ToString();
			break;
		case 7:
			comboBoxMau1.Enabled = true;
			textBoxMau1.Enabled = true;
			grpTienCam.Enabled = false;
			grpBachHoa.Enabled = false;
			comboBoxMana1.Enabled = false;
			textBoxMana1.Enabled = false;
			comboBoxMana2.Enabled = false;
			textBoxMana2.Enabled = false;
			comboBoxMau1.Text = _Key.ToString(auto.Mau1.Key);
			textBoxMau1.Text = auto.Mau1.Danger.ToString();
			break;
		}
		comboBoxKyNang1.Text = _Key.ToString(auto.KyNang1.Key);
		comboBoxKyNang2.Text = _Key.ToString(auto.KyNang2.Key);
		comboBoxKyNang3.Text = _Key.ToString(auto.KyNang3.Key);
		comboBoxHoTro1.Text = _Key.ToString(auto.HoTro1.Key);
		comboBoxHoTro2.Text = _Key.ToString(auto.HoTro2.Key);
		comboBoxMau2.Text = _Key.ToString(auto.Mau2.Key);
		comboBoxLenNgua.Text = _Key.ToString(auto.LenNgua.Key);
		comboBoxGoiThuanThu.Text = _Key.ToString(auto.GoiThuanThu.Key);
		textBoxKyNang1.Text = auto.KyNang1.Delay.ToString();
		textBoxKyNang2.Text = auto.KyNang2.Delay.ToString();
		textBoxKyNang3.Text = auto.KyNang3.Delay.ToString();
		textBoxMaxTime.Text = auto.MaxTime.Delay.ToString();
		textBoxHoTro1.Text = (auto.HoTro1.Delay / 1000).ToString();
		textBoxHoTro2.Text = (auto.HoTro2.Delay / 1000).ToString();
		textBoxMau2.Text = auto.Mau2.Danger.ToString();
		textBoxBanKinh.Text = (auto.QuanhDiem.Value / 20).ToString();
		textBoxMauThoatGame.Text = auto.MauThoatGame.Value.ToString();
		textBoxPKThoatGame.Text = auto.PKThoatGame.Value.ToString();
		labelToaDoTrain.Text = auto.ToaDo;
		if (auto.QuayLaiBai.Checked)
		{
			checkBoxQuayLaiBai.Checked = true;
		}
		else
		{
			checkBoxQuayLaiBai.Checked = false;
		}
		if (auto.HoiMauQLB.Checked)
		{
			checkBoxHoiMauQLB.Checked = true;
		}
		else
		{
			checkBoxHoiMauQLB.Checked = false;
		}
		if (auto.TAB.Checked)
		{
			checkBoxTAB.Checked = true;
		}
		else
		{
			checkBoxTAB.Checked = false;
		}
		if (auto.MauThoatGame.Checked)
		{
			checkBoxMauThoatGame.Checked = true;
		}
		else
		{
			checkBoxMauThoatGame.Checked = false;
		}
		if (auto.PKThoatGame.Checked)
		{
			checkBoxPKThoatGame.Checked = true;
		}
		else
		{
			checkBoxPKThoatGame.Checked = false;
		}
		if (auto.DungTheThan.Checked)
		{
			checkBoxDungTheThan.Checked = true;
		}
		else
		{
			checkBoxDungTheThan.Checked = false;
		}
		if (auto.QuayLaiBai.Checked)
		{
			checkBoxQuayLaiBai.Checked = true;
		}
		else
		{
			checkBoxQuayLaiBai.Checked = false;
		}
		if (auto.QuanhDiem.Checked)
		{
			checkBoxQuanhDiem.Checked = true;
		}
		else
		{
			checkBoxQuanhDiem.Checked = false;
		}
		List<CMod> list = auto.lMod.ToList();
		auto.lMod.Clear();
		listViewQuai.Items.Clear();
		if (list.Count <= 0)
		{
			return;
		}
		foreach (CMod item in list)
		{
			listViewQuai.Items.Add(item.Name);
		}
		foreach (ListViewItem item2 in listViewQuai.Items)
		{
			foreach (CMod item3 in list)
			{
				if (item2.Text == item3.Name)
				{
					if (item3.Checked)
					{
						item2.Checked = true;
					}
					else
					{
						item2.Checked = false;
					}
					break;
				}
			}
		}
		auto.lMod = list.ToList();
	}

	private void SetGUI()
	{
		int num = _Func.FixNumber(_Ini.Read(Auto.LocationPath, Auto.Name, "X", "0"), 0);
		int num2 = _Func.FixNumber(_Ini.Read(Auto.LocationPath, Auto.Name, "Y", "0"), 0);
		int num3 = Screen.PrimaryScreen.Bounds.Width;
		int num4 = Screen.PrimaryScreen.Bounds.Height;
		if (num == 0 && num2 == 0)
		{
			num = num3 - ClientSize.Width - 20;
			num2 = (num4 - ClientSize.Height) / 2 - 100;
		}
		Location = new Point(num, num2);
		textBoxMaDangKy.Text = Auto.LicKey;
		if (num3 >= 1024 && num4 >= 768)
		{
			radioButton1024.Enabled = true;
		}
		string text = _Ini.Read(Auto.LocationPath, Auto.Name, "R", "800x600");
		if (text == "1024x768" && num3 >= 1024 && num4 >= 768)
		{
			radioButton1024.Checked = true;
		}
		else
		{
			radioButton800.Checked = true;
		}
		listViewNhanVat.ListViewItemSorter = m_lstColumnSorter;
	}

	private void ShowAllGame()
	{
		if (lAuto.Count <= 0)
		{
			return;
		}
		foreach (CAuto item in lAuto)
		{
			item.thMain.Abort();
			if (!item.Client.Show)
			{
				_Win.SetState(item.Client.hWnd, 2);
			}
			Thread.Sleep(10);
		}
	}

	private void StartThread()
	{
		thGetLic = new Thread(GetLic);
		thGetMap = new Thread(GetMap);
		thGetLic.Start();
		thGetMap.Start();
	}

	private void Wait()
	{
		for (int i = 0; i < 150; i++)
		{
			Thread.Sleep(100);
			if ((c == -2) | (c == -5))
			{
				break;
			}
		}
		if (c < -2)
		{
			if (Msg.Text == string.Empty)
			{
				MessageBox.Show(this, "Connection error, please check connection     ", Auto.Name + " " + Auto.Version);
			}
			Close();
		}
	}

	private void UpdateListClient()
	{
		while (true)
		{
			RemoveClient(ref lAuto);
			AddClient(ref lAuto);
			if (Auto.Lic)
			{
				labelHanSuDung.Invoke((MethodInvoker)(() =>
				{
					labelHanSuDung.Text = Auto.HSD + " [ " + lAuto.Count + "/" + Auto.MaxAcc / 10 + " ]";
				}));
			}
			else
			{
				labelHanSuDung.Invoke((MethodInvoker)(() =>
				{
					labelHanSuDung.Text = "<Unregistered> [ " + lAuto.Count + "/" + Auto.MaxAcc / 10 + " ]";
				}));
			}
			Thread.Sleep(100);
		}
	}

	private void AddClient(ref List<CAuto> lauto)
	{
		if (lauto.Count >= Auto.MaxAcc / 10)
		{
			return;
		}
		Process[] processesByName = Process.GetProcessesByName("client");
		if (processesByName.Length == 0)
		{
			return;
		}
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			Thread.Sleep(5);
			if (lauto.Count == Auto.MaxAcc / 10)
			{
				break;
			}
			bool flag = true;
			if (lauto.Count > 0)
			{
				foreach (CAuto item in lauto)
				{
					if (process.Id == item.Client.Pid)
					{
						flag = false;
						break;
					}
				}
			}
			if (!flag)
			{
				continue;
			}
			CAuto auto = new CAuto();
			auto.Client.Pid = process.Id;
			auto.Client.hProcess = _Memory.Open(auto.Client.Pid);
			auto.MemAdd.BaseAdd = _Memory.ReadInt(auto.Client.hProcess, Base.Add);
			auto.MemAdd.BaseAdd += Offset.Char;
			auto.MemAdd.BaseAdd = _Memory.ReadInt(auto.Client.hProcess, auto.MemAdd.BaseAdd);
			auto.MemAdd.ClassAdd = auto.MemAdd.BaseAdd + Offset.Class;
			auto.Player.Class = _Memory.ReadIntBYTE(auto.Client.hProcess, auto.MemAdd.ClassAdd);
			if (auto.Player.Class != 2 && auto.Player.Class != 3 && auto.Player.Class != 4 && auto.Player.Class != 6 && auto.Player.Class != 7)
			{
				_Memory.Close(auto.Client.hProcess);
				continue;
			}
			auto.Client.Account = _Memory.ReadString(auto.Client.hProcess, Base.Account, 20, filter: true);
			auto.Client.GamePath = process.MainModule.FileName;
			auto.Client.GamePath = auto.Client.GamePath.Replace("client.exe", "misc\\account\\");
			string[] lastLoginRole = _Func.GetLastLoginRole(auto.Client.GamePath, auto.Client.Account);
			auto.Player.Name = lastLoginRole[0];
			auto.Player.Server = lastLoginRole[1];
			auto.Client.SaveFilePath = lastLoginRole[2];
			auto.Client.hWnd = process.MainWindowHandle;
			if (auto.Client.hWnd == IntPtr.Zero)
			{
				auto.Client.hWnd = FindhWnd(auto.Client.SaveFilePath, auto.Client.Pid);
				if (auto.Client.hWnd == IntPtr.Zero)
				{
					continue;
				}
				auto.Client.Show = false;
			}
			_Ini.Write(auto.Client.SaveFilePath, Auto.Name, "PID", auto.Client.Pid.ToString());
			_Ini.Write(auto.Client.SaveFilePath, Auto.Name, "HWND", auto.Client.hWnd.ToString());
			auto.MemAdd.BaseMod = _Memory.ReadInt(auto.Client.hProcess, Base.Mod);
			auto.WriteAdd = _Memory.ReadInt(auto.Client.hProcess, Base.TargetId2);
			auto.WriteAdd += Offset.TargetId1;
			auto.WriteAdd = _Memory.ReadInt(auto.Client.hProcess, auto.WriteAdd);
			auto.WriteAdd += Offset.TargetId2;
			auto.WriteAdd = _Memory.ReadInt(auto.Client.hProcess, auto.WriteAdd);
			GetMemAdd(ref auto.MemAdd);
			LoadIni(ref auto);
			auto.thMain = new Thread(auto.Main);
			auto.thMain.Start();
			lauto.Add(auto);
			ListViewItem lvw_temp = new ListViewItem(auto.Player.Name);
			lvw_temp.SubItems.Add(auto.Player.Server);
			listViewNhanVat.Invoke((MethodInvoker)(() =>
			{
				listViewNhanVat.Items.Add(lvw_temp);
			}));
			_Win.SetTitle(auto.Client.hWnd, auto.Player.Name + " - " + "Bot Master ");
		}
	}

	private void RemoveClient(ref List<CAuto> lauto)
	{
		if (lauto.Count == 0)
		{
			return;
		}
		foreach (CAuto auto in lauto)
		{
			try
			{
				Process.GetProcessById(auto.Client.Pid);
			}
			catch (ArgumentException)
			{
				auto.Client.Pid = 0;
				auto.thMain.Abort();
				if (!auto.Client.Show)
				{
					_Win.SetState(auto.Client.hWnd, 2);
				}
				listViewNhanVat.Invoke((MethodInvoker)(() =>
				{
					foreach (ListViewItem item in listViewNhanVat.Items)
					{
						if (item.Text == auto.Player.Name && item.SubItems[1].Text == auto.Player.Server)
						{
							listViewNhanVat.Items.Remove(item);
							break;
						}
						Thread.Sleep(5);
					}
				}));
			}
			Thread.Sleep(5);
		}
		if (lauto.Count > Auto.MaxAcc / 10)
		{
			int num = lauto.Count;
			foreach (CAuto auto2 in lauto)
			{
				if (num == Auto.MaxAcc / 10)
				{
					break;
				}
				num--;
				auto2.Client.Pid = 0;
				auto2.thMain.Abort();
				if (!auto2.Client.Show)
				{
					_Win.SetState(auto2.Client.hWnd, 2);
				}
				listViewNhanVat.Invoke((MethodInvoker)(() =>
				{
					foreach (ListViewItem item2 in listViewNhanVat.Items)
					{
						if (item2.Text == auto2.Player.Name && item2.SubItems[1].Text == auto2.Player.Server)
						{
							listViewNhanVat.Items.Remove(item2);
							break;
						}
						Thread.Sleep(5);
					}
				}));
				Thread.Sleep(5);
			}
		}
		lauto.RemoveAll((CAuto item) => item.Client.Pid == 0);
	}

	private void LoadIni(ref CAuto auto)
	{
		auto.KyNang1.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "KN1K", "1"));
		auto.KyNang2.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "KN2K", ""));
		auto.KyNang3.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "KN3K", ""));
		auto.HoTro1.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "HT1K", ""));
		auto.HoTro2.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "HT2K", ""));
		auto.Mau1.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "M1K", ""));
		auto.Mau2.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "M2K", ""));
		auto.Mana1.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "MN1K", ""));
		auto.Mana2.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "MN2K", ""));
		auto.SinhTanQuyet.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "STQK", ""));
		auto.KyHoangQuyet.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "KHQK", ""));
		auto.LenNgua.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "LNK", ""));
		auto.GoiThuanThu.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "GTTK", ""));
		auto.ChienThuTanCong.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "CTTCK", ""));
		auto.MauChienThu.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "MCTK", ""));
		auto.HoTroChienThu.Key = _Key.ToInt(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "HTCTK", ""));
		auto.KyNang1.Delay = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "KN1D", "500"), 500);
		auto.KyNang2.Delay = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "KN2D", "500"), 500);
		auto.KyNang3.Delay = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "KN3D", "500"), 500);
		auto.MaxTime.Delay = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "MT", "15000"), 15000);
		auto.HoTro1.Delay = 1000 * _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "HT1D", "60"), 60);
		auto.HoTro2.Delay = 1000 * _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "HT2D", "1200"), 1200);
		auto.Mau1.Danger = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "M1D", "50"), 50);
		auto.Mau2.Danger = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "M2D", "20"), 20);
		auto.Mana1.Danger = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "MN1D", "50"), 50);
		auto.Mana2.Danger = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "MN2D", "20"), 20);
		auto.SinhTanQuyet.Danger = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "STQD", "50"), 50);
		auto.KyHoangQuyet_Count = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "KHQC", "1"), 1);
		if (auto.KyHoangQuyet_Count > 5)
		{
			auto.KyHoangQuyet_Count = 5;
		}
		auto.QuanhDiem.Value = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "BK", "50"), 50) * 20;
		auto.MauChienThu.Danger = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "MCTD", "50"), 50);
		auto.MauThoatGame.Value = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "MTGD", "0"), 0);
		auto.PKThoatGame.Value = _Func.FixNumber(_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "PKTGD", "400"), 400);
		if (Auto.QLB)
		{
			if (_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "QLB", "False") == "True")
			{
				auto.QuayLaiBai.Checked = true;
			}
			else
			{
				auto.QuayLaiBai.Checked = false;
			}
		}
		else
		{
			auto.QuayLaiBai.Checked = false;
		}
		if (_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "HMQLB", "False") == "True")
		{
			auto.HoiMauQLB.Checked = true;
		}
		else
		{
			auto.HoiMauQLB.Checked = false;
		}
		if (_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "TAB", "True") == "True")
		{
			auto.TAB.Checked = true;
		}
		else
		{
			auto.TAB.Checked = false;
		}
		if (_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "MTG", "False") == "True")
		{
			auto.MauThoatGame.Checked = true;
		}
		else
		{
			auto.MauThoatGame.Checked = false;
		}
		if (_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "PKTG", "False") == "True")
		{
			auto.PKThoatGame.Checked = true;
		}
		else
		{
			auto.PKThoatGame.Checked = false;
		}
		if (!Auto.DTT)
		{
			auto.DungTheThan.Checked = false;
		}
		else if (_Ini.Read(auto.Client.SaveFilePath, Auto.Name, "DTT", "False") == "True")
		{
			auto.DungTheThan.Checked = true;
		}
		else
		{
			auto.DungTheThan.Checked = false;
		}
	}

	private void GetMemAdd(ref CMemAdd memadd)
	{
		memadd.CastingAdd = memadd.BaseAdd + Offset.Casting;
		memadd.FightingAdd = memadd.BaseAdd + Offset.Fighting;
		memadd.HpAdd = memadd.BaseAdd + Offset.Hp;
		memadd.IdAdd = memadd.BaseAdd + Offset.Id;
		memadd.MpAdd = memadd.BaseAdd + Offset.Mp;
		memadd.DeathAdd = memadd.BaseAdd + Offset.Death;
		memadd.VoHieuAdd = memadd.BaseAdd + Offset.VoHieu;
		memadd.SittingAdd = memadd.BaseAdd + Offset.Sitting;
		memadd.ChienThuIdAdd = memadd.BaseAdd + Offset.ChienThuId;
		memadd.ThuanThuIdAdd = memadd.BaseAdd + Offset.ThuanThuId;
		memadd.NguaIdAdd = memadd.BaseAdd + Offset.NguaId;
		memadd.DiemPKAdd = memadd.BaseAdd + Offset.DiemPK;
		memadd.XAdd = memadd.BaseAdd + Offset.X;
		memadd.YAdd = memadd.BaseAdd + Offset.Y;
		memadd.KindAdd = memadd.BaseAdd + Offset.Kind;
	}

	private void FindAllModKind()
	{
		float num = lAuto[c].X;
		float num2 = lAuto[c].Y;
		lAuto[c].lMod.Clear();
		listViewQuai.Items.Clear();
		for (int i = 0; i < 256; i++)
		{
			int memoryAddress = lAuto[c].MemAdd.BaseMod + 4 * i;
			memoryAddress = _Memory.ReadInt(lAuto[c].Client.hProcess, memoryAddress);
			if (memoryAddress == 0)
			{
				continue;
			}
			int num3 = _Memory.ReadInt(lAuto[c].Client.hProcess, memoryAddress + Offset.Hp);
			if (num3 > 100)
			{
				continue;
			}
			float num4 = _Memory.ReadFloat(lAuto[c].Client.hProcess, memoryAddress + Offset.X);
			float num5 = _Memory.ReadFloat(lAuto[c].Client.hProcess, memoryAddress + Offset.Y);
			if (!(Math.Sqrt((num - num4) * (num - num4) + (num2 - num5) * (num2 - num5)) <= 600.0))
			{
				continue;
			}
			int num6 = _Memory.ReadInt(lAuto[c].Client.hProcess, memoryAddress + Offset.Kind);
			bool flag = true;
			if (lAuto[c].lMod.Count > 0)
			{
				foreach (CMod item in lAuto[c].lMod)
				{
					if (item.Value == num6)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				int modlv = _Memory.ReadInt2BYTE(lAuto[c].Client.hProcess, memoryAddress + Offset.Lv);
				string text = _Func.FindModName(modlv, num6);
				if (text != null)
				{
					CMod cMod = new CMod
					{
						Value = num6,
						Name = text
					};
					lAuto[c].lMod.Add(cMod);
					listViewQuai.Items.Add(cMod.Name);
				}
			}
		}
	}

	private void ChooseMod()
	{
		if (lAuto[c].lMod.Count == 0)
		{
			return;
		}
		foreach (ListViewItem item in listViewQuai.Items)
		{
			foreach (CMod item2 in lAuto[c].lMod)
			{
				if (item.Text == item2.Name)
				{
					if (item.Checked)
					{
						item2.Checked = true;
					}
					else
					{
						item2.Checked = false;
					}
					break;
				}
			}
		}
	}

	private IntPtr FindhWnd(string savefilepath, int pid)
	{
		int num = _Func.FixNumber(_Ini.Read(savefilepath, Auto.Name, "PID", "0"), 0);
		if (pid != num)
		{
			return IntPtr.Zero;
		}
		num = _String.ToInt(_Ini.Read(savefilepath, Auto.Name, "HWND", "0"), 0);
		return (IntPtr)num;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TTDAuto.FormAuto));
		this.listViewNhanVat = new System.Windows.Forms.ListView();
		this.columnHeaderNhanVat = new System.Windows.Forms.ColumnHeader();
		this.columnHeaderServer = new System.Windows.Forms.ColumnHeader();
		this.tabControlDieuKhien = new System.Windows.Forms.TabControl();
		this.tabPageChienDau = new System.Windows.Forms.TabPage();
		this.groupBoxLocQuai = new System.Windows.Forms.GroupBox();
		this.listViewQuai = new System.Windows.Forms.ListView();
		this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.checkBoxHoiMauQLB = new System.Windows.Forms.CheckBox();
		this.comboBoxLenNgua = new System.Windows.Forms.ComboBox();
		this.label26 = new System.Windows.Forms.Label();
		this.checkBoxQuayLaiBai = new System.Windows.Forms.CheckBox();
		this.textBoxBanKinh = new System.Windows.Forms.TextBox();
		this.label10 = new System.Windows.Forms.Label();
		this.labelToaDoTrain = new System.Windows.Forms.Label();
		this.checkBoxQuanhDiem = new System.Windows.Forms.CheckBox();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.checkBoxTAB = new System.Windows.Forms.CheckBox();
		this.label31 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.textBoxMaxTime = new System.Windows.Forms.TextBox();
		this.textBoxKyNang3 = new System.Windows.Forms.TextBox();
		this.textBoxKyNang2 = new System.Windows.Forms.TextBox();
		this.label23 = new System.Windows.Forms.Label();
		this.label22 = new System.Windows.Forms.Label();
		this.label21 = new System.Windows.Forms.Label();
		this.comboBoxKyNang3 = new System.Windows.Forms.ComboBox();
		this.comboBoxKyNang2 = new System.Windows.Forms.ComboBox();
		this.comboBoxKyNang1 = new System.Windows.Forms.ComboBox();
		this.label3 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.textBoxKyNang1 = new System.Windows.Forms.TextBox();
		this.tabPage1 = new System.Windows.Forms.TabPage();
		this.groupBox7 = new System.Windows.Forms.GroupBox();
		this.comboBoxMana2 = new System.Windows.Forms.ComboBox();
		this.comboBoxMau2 = new System.Windows.Forms.ComboBox();
		this.pictureBox6 = new System.Windows.Forms.PictureBox();
		this.pictureBox5 = new System.Windows.Forms.PictureBox();
		this.label13 = new System.Windows.Forms.Label();
		this.label16 = new System.Windows.Forms.Label();
		this.textBoxMana2 = new System.Windows.Forms.TextBox();
		this.textBoxMau2 = new System.Windows.Forms.TextBox();
		this.groupBox6 = new System.Windows.Forms.GroupBox();
		this.comboBoxHoTro2 = new System.Windows.Forms.ComboBox();
		this.comboBoxHoTro1 = new System.Windows.Forms.ComboBox();
		this.textBoxHoTro2 = new System.Windows.Forms.TextBox();
		this.label20 = new System.Windows.Forms.Label();
		this.textBoxHoTro1 = new System.Windows.Forms.TextBox();
		this.label19 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		this.label12 = new System.Windows.Forms.Label();
		this.groupBox4 = new System.Windows.Forms.GroupBox();
		this.comboBoxMana1 = new System.Windows.Forms.ComboBox();
		this.comboBoxMau1 = new System.Windows.Forms.ComboBox();
		this.label15 = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.textBoxMana1 = new System.Windows.Forms.TextBox();
		this.pictureBox2 = new System.Windows.Forms.PictureBox();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.textBoxMau1 = new System.Windows.Forms.TextBox();
		this.grpBachHoa = new System.Windows.Forms.GroupBox();
		this.comboBoxKyHoangQuyet = new System.Windows.Forms.ComboBox();
		this.comboBoxSinhTanQuyet = new System.Windows.Forms.ComboBox();
		this.label18 = new System.Windows.Forms.Label();
		this.label17 = new System.Windows.Forms.Label();
		this.textBoxSinhTanQuyet = new System.Windows.Forms.TextBox();
		this.UpDownKyHoangQuyet = new System.Windows.Forms.NumericUpDown();
		this.pictureBox4 = new System.Windows.Forms.PictureBox();
		this.pictureBox3 = new System.Windows.Forms.PictureBox();
		this.tabPage3 = new System.Windows.Forms.TabPage();
		this.groupBoxDoPhanGiai = new System.Windows.Forms.GroupBox();
		this.label30 = new System.Windows.Forms.Label();
		this.label27 = new System.Windows.Forms.Label();
		this.radioButton1024 = new System.Windows.Forms.RadioButton();
		this.radioButton800 = new System.Windows.Forms.RadioButton();
		this.groupBox8 = new System.Windows.Forms.GroupBox();
		this.grpTienCam = new System.Windows.Forms.GroupBox();
		this.label28 = new System.Windows.Forms.Label();
		this.comboBoxHoTroChienThu = new System.Windows.Forms.ComboBox();
		this.comboBoxMauChienThu = new System.Windows.Forms.ComboBox();
		this.comboBoxChienThuTanCong = new System.Windows.Forms.ComboBox();
		this.pictureBox8 = new System.Windows.Forms.PictureBox();
		this.pictureBox7 = new System.Windows.Forms.PictureBox();
		this.textBoxMauChienThu = new System.Windows.Forms.TextBox();
		this.label29 = new System.Windows.Forms.Label();
		this.comboBoxGoiThuanThu = new System.Windows.Forms.ComboBox();
		this.label25 = new System.Windows.Forms.Label();
		this.groupBox5 = new System.Windows.Forms.GroupBox();
		this.buttonThoatGame = new System.Windows.Forms.Button();
		this.checkBoxDungTheThan = new System.Windows.Forms.CheckBox();
		this.textBoxPKThoatGame = new System.Windows.Forms.TextBox();
		this.textBoxMauThoatGame = new System.Windows.Forms.TextBox();
		this.checkBoxPKThoatGame = new System.Windows.Forms.CheckBox();
		this.checkBoxMauThoatGame = new System.Windows.Forms.CheckBox();
		this.tabPage2 = new System.Windows.Forms.TabPage();
		this.pictureBox9 = new System.Windows.Forms.PictureBox();
		this.label33 = new System.Windows.Forms.Label();
		this.richTextBoxInfo = new System.Windows.Forms.RichTextBox();
		this.textBoxMaDangKy = new System.Windows.Forms.TextBox();
		this.buttonMaDangKy = new System.Windows.Forms.Button();
		this.labelHanSuDung = new System.Windows.Forms.Label();
		this.label32 = new System.Windows.Forms.Label();
		this.linkLabelHomePage = new System.Windows.Forms.LinkLabel();
		this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.menuItemThoatToanBoGame = new System.Windows.Forms.ToolStripMenuItem();
		this.menuItemThoatAuto = new System.Windows.Forms.ToolStripMenuItem();
		this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
		this.tabControlDieuKhien.SuspendLayout();
		this.tabPageChienDau.SuspendLayout();
		this.groupBoxLocQuai.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.groupBox1.SuspendLayout();
		this.tabPage1.SuspendLayout();
		this.groupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox5).BeginInit();
		this.groupBox6.SuspendLayout();
		this.groupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		this.grpBachHoa.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.UpDownKyHoangQuyet).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox3).BeginInit();
		this.tabPage3.SuspendLayout();
		this.groupBoxDoPhanGiai.SuspendLayout();
		this.groupBox8.SuspendLayout();
		this.grpTienCam.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox7).BeginInit();
		this.groupBox5.SuspendLayout();
		this.tabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox9).BeginInit();
		this.contextMenuStrip.SuspendLayout();
		base.SuspendLayout();
		this.listViewNhanVat.AutoArrange = false;
		this.listViewNhanVat.CheckBoxes = true;
		this.listViewNhanVat.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2] { this.columnHeaderNhanVat, this.columnHeaderServer });
		this.listViewNhanVat.FullRowSelect = true;
		this.listViewNhanVat.HideSelection = false;
		this.listViewNhanVat.Location = new System.Drawing.Point(0, 0);
		this.listViewNhanVat.Name = "listViewNhanVat";
		this.listViewNhanVat.Size = new System.Drawing.Size(235, 198);
		this.listViewNhanVat.TabIndex = 0;
		this.listViewNhanVat.UseCompatibleStateImageBehavior = false;
		this.listViewNhanVat.View = System.Windows.Forms.View.Details;
		this.listViewNhanVat.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.listViewNhanVat_ColumnClick);
		this.listViewNhanVat.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.listViewNhanVat_ItemChecked);
		this.listViewNhanVat.SelectedIndexChanged += new System.EventHandler(this.listViewNhanVat_SelectedIndexChanged);
		this.listViewNhanVat.MouseClick += new System.Windows.Forms.MouseEventHandler(this.listViewNhanVat_MouseClick);
		this.columnHeaderNhanVat.Text = "  Char  ";
		this.columnHeaderNhanVat.Width = 115;
		this.columnHeaderServer.Text = "Server";
		this.columnHeaderServer.Width = 115;
		this.tabControlDieuKhien.Controls.Add(this.tabPageChienDau);
		this.tabControlDieuKhien.Controls.Add(this.tabPage1);
		this.tabControlDieuKhien.Controls.Add(this.tabPage3);
		this.tabControlDieuKhien.Controls.Add(this.tabPage2);
		this.tabControlDieuKhien.Enabled = false;
		this.tabControlDieuKhien.Location = new System.Drawing.Point(0, 204);
		this.tabControlDieuKhien.Multiline = true;
		this.tabControlDieuKhien.Name = "tabControlDieuKhien";
		this.tabControlDieuKhien.SelectedIndex = 0;
		this.tabControlDieuKhien.Size = new System.Drawing.Size(236, 364);
		this.tabControlDieuKhien.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight;
		this.tabControlDieuKhien.TabIndex = 1;
		this.tabPageChienDau.Controls.Add(this.groupBoxLocQuai);
		this.tabPageChienDau.Controls.Add(this.groupBox2);
		this.tabPageChienDau.Controls.Add(this.groupBox1);
		this.tabPageChienDau.Location = new System.Drawing.Point(4, 22);
		this.tabPageChienDau.Name = "tabPageChienDau";
		this.tabPageChienDau.Padding = new System.Windows.Forms.Padding(3);
		this.tabPageChienDau.Size = new System.Drawing.Size(228, 338);
		this.tabPageChienDau.TabIndex = 0;
		this.tabPageChienDau.Text = " Combat  ";
		this.tabPageChienDau.UseVisualStyleBackColor = true;
		this.groupBoxLocQuai.Controls.Add(this.listViewQuai);
		this.groupBoxLocQuai.Enabled = false;
		this.groupBoxLocQuai.Location = new System.Drawing.Point(3, 235);
		this.groupBoxLocQuai.Name = "groupBoxLocQuai";
		this.groupBoxLocQuai.Size = new System.Drawing.Size(221, 103);
		this.groupBoxLocQuai.TabIndex = 2;
		this.groupBoxLocQuai.TabStop = false;
		this.groupBoxLocQuai.Text = "Fight mobs around point ";
		this.listViewQuai.CheckBoxes = true;
		this.listViewQuai.Columns.AddRange(new System.Windows.Forms.ColumnHeader[1] { this.columnHeader1 });
		this.listViewQuai.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.listViewQuai.FullRowSelect = true;
		this.listViewQuai.Location = new System.Drawing.Point(3, 19);
		this.listViewQuai.Name = "listViewQuai";
		this.listViewQuai.Size = new System.Drawing.Size(216, 80);
		this.listViewQuai.Sorting = System.Windows.Forms.SortOrder.Ascending;
		this.listViewQuai.TabIndex = 5;
		this.listViewQuai.UseCompatibleStateImageBehavior = false;
		this.listViewQuai.View = System.Windows.Forms.View.Details;
		this.listViewQuai.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.listViewQuai_ColumnClick);
		this.listViewQuai.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.listViewQuai_ItemChecked);
		this.columnHeader1.Text = "Refresh list     ";
		this.columnHeader1.Width = 212;
		this.groupBox2.Controls.Add(this.checkBoxHoiMauQLB);
		this.groupBox2.Controls.Add(this.comboBoxLenNgua);
		this.groupBox2.Controls.Add(this.label26);
		this.groupBox2.Controls.Add(this.checkBoxQuayLaiBai);
		this.groupBox2.Controls.Add(this.textBoxBanKinh);
		this.groupBox2.Controls.Add(this.label10);
		this.groupBox2.Controls.Add(this.labelToaDoTrain);
		this.groupBox2.Controls.Add(this.checkBoxQuanhDiem);
		this.groupBox2.Location = new System.Drawing.Point(3, 144);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(221, 85);
		this.groupBox2.TabIndex = 2;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "  Map ";
		this.checkBoxHoiMauQLB.AutoSize = true;
		this.checkBoxHoiMauQLB.Location = new System.Drawing.Point(21, 62);
		this.checkBoxHoiMauQLB.Name = "checkBoxHoiMauQLB";
		this.checkBoxHoiMauQLB.Size = new System.Drawing.Size(65, 17);
		this.checkBoxHoiMauQLB.TabIndex = 37;
		this.checkBoxHoiMauQLB.Text = "Healing";
		this.checkBoxHoiMauQLB.UseVisualStyleBackColor = true;
		this.checkBoxHoiMauQLB.CheckedChanged += new System.EventHandler(this.checkBoxHoiMauQLB_CheckedChanged);
		this.comboBoxLenNgua.DropDownHeight = 250;
		this.comboBoxLenNgua.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxLenNgua.FormattingEnabled = true;
		this.comboBoxLenNgua.IntegralHeight = false;
		this.comboBoxLenNgua.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxLenNgua.Location = new System.Drawing.Point(177, 60);
		this.comboBoxLenNgua.Name = "comboBoxLenNgua";
		this.comboBoxLenNgua.Size = new System.Drawing.Size(38, 21);
		this.comboBoxLenNgua.TabIndex = 36;
		this.comboBoxLenNgua.Text = "----";
		this.comboBoxLenNgua.SelectedIndexChanged += new System.EventHandler(this.comboBoxLenNgua_SelectedIndexChanged);
		this.label26.AutoSize = true;
		this.label26.Location = new System.Drawing.Point(119, 63);
		this.label26.Name = "label26";
		this.label26.Size = new System.Drawing.Size(52, 13);
		this.label26.TabIndex = 35;
		this.label26.Text = "Mount   ";
		this.checkBoxQuayLaiBai.AutoCheck = false;
		this.checkBoxQuayLaiBai.AutoSize = true;
		this.checkBoxQuayLaiBai.Enabled = false;
		this.checkBoxQuayLaiBai.Location = new System.Drawing.Point(122, 38);
		this.checkBoxQuayLaiBai.Name = "checkBoxQuayLaiBai";
		this.checkBoxQuayLaiBai.Size = new System.Drawing.Size(81, 17);
		this.checkBoxQuayLaiBai.TabIndex = 23;
		this.checkBoxQuayLaiBai.Text = "Back toPoint";
		this.checkBoxQuayLaiBai.UseVisualStyleBackColor = true;
		this.checkBoxQuayLaiBai.CheckedChanged += new System.EventHandler(this.checkBoxQuayLaiBai_CheckedChanged);
		this.checkBoxQuayLaiBai.MouseClick += new System.Windows.Forms.MouseEventHandler(this.checkBoxQuayLaiBai_MouseClick);
		this.textBoxBanKinh.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxBanKinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxBanKinh.Location = new System.Drawing.Point(75, 39);
		this.textBoxBanKinh.MaxLength = 3;
		this.textBoxBanKinh.Name = "textBoxBanKinh";
		this.textBoxBanKinh.Size = new System.Drawing.Size(31, 13);
		this.textBoxBanKinh.TabIndex = 22;
		this.textBoxBanKinh.Text = "50";
		this.textBoxBanKinh.TextChanged += new System.EventHandler(this.textBoxBanKinh_TextChanged);
		this.textBoxBanKinh.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxBanKinh_KeyPress);
		this.label10.AutoSize = true;
		this.label10.Location = new System.Drawing.Point(18, 39);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(51, 13);
		this.label10.TabIndex = 21;
		this.label10.Text = "Radius  ";
		this.labelToaDoTrain.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.labelToaDoTrain.Location = new System.Drawing.Point(105, 15);
		this.labelToaDoTrain.Name = "labelToaDoTrain";
		this.labelToaDoTrain.Size = new System.Drawing.Size(110, 20);
		this.labelToaDoTrain.TabIndex = 3;
		this.labelToaDoTrain.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.checkBoxQuanhDiem.AutoCheck = false;
		this.checkBoxQuanhDiem.AutoSize = true;
		this.checkBoxQuanhDiem.Location = new System.Drawing.Point(21, 18);
		this.checkBoxQuanhDiem.Name = "checkBoxQuanhDiem";
		this.checkBoxQuanhDiem.Size = new System.Drawing.Size(84, 17);
		this.checkBoxQuanhDiem.TabIndex = 2;
		this.checkBoxQuanhDiem.Text = "AroundArea";
		this.checkBoxQuanhDiem.UseVisualStyleBackColor = true;
		this.checkBoxQuanhDiem.CheckedChanged += new System.EventHandler(this.checkBoxQuanhDiem_CheckedChanged);
		this.checkBoxQuanhDiem.MouseClick += new System.Windows.Forms.MouseEventHandler(this.checkBoxQuanhDiem_MouseClick);
		this.groupBox1.Controls.Add(this.checkBoxTAB);
		this.groupBox1.Controls.Add(this.label31);
		this.groupBox1.Controls.Add(this.label7);
		this.groupBox1.Controls.Add(this.textBoxMaxTime);
		this.groupBox1.Controls.Add(this.textBoxKyNang3);
		this.groupBox1.Controls.Add(this.textBoxKyNang2);
		this.groupBox1.Controls.Add(this.label23);
		this.groupBox1.Controls.Add(this.label22);
		this.groupBox1.Controls.Add(this.label21);
		this.groupBox1.Controls.Add(this.comboBoxKyNang3);
		this.groupBox1.Controls.Add(this.comboBoxKyNang2);
		this.groupBox1.Controls.Add(this.comboBoxKyNang1);
		this.groupBox1.Controls.Add(this.label3);
		this.groupBox1.Controls.Add(this.label2);
		this.groupBox1.Controls.Add(this.label1);
		this.groupBox1.Controls.Add(this.label6);
		this.groupBox1.Controls.Add(this.label5);
		this.groupBox1.Controls.Add(this.label4);
		this.groupBox1.Controls.Add(this.textBoxKyNang1);
		this.groupBox1.Location = new System.Drawing.Point(3, 6);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(221, 132);
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Skills ";
		this.checkBoxTAB.AutoSize = true;
		this.checkBoxTAB.Checked = true;
		this.checkBoxTAB.CheckState = System.Windows.Forms.CheckState.Checked;
		this.checkBoxTAB.Location = new System.Drawing.Point(21, 111);
		this.checkBoxTAB.Name = "checkBoxTAB";
		this.checkBoxTAB.Size = new System.Drawing.Size(117, 17);
		this.checkBoxTAB.TabIndex = 41;
		this.checkBoxTAB.Text = "Use TAB key     ";
		this.checkBoxTAB.UseVisualStyleBackColor = true;
		this.checkBoxTAB.CheckedChanged += new System.EventHandler(this.checkBoxTAB_CheckedChanged);
		this.label31.AutoSize = true;
		this.label31.Location = new System.Drawing.Point(18, 90);
		this.label31.Name = "label31";
		this.label31.Size = new System.Drawing.Size(118, 13);
		this.label31.TabIndex = 40;
		this.label31.Text = "Max time to kill mobs  ";
		this.label7.AutoSize = true;
		this.label7.Location = new System.Drawing.Point(189, 90);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(20, 13);
		this.label7.TabIndex = 39;
		this.label7.Text = "ms";
		this.textBoxMaxTime.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxMaxTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxMaxTime.Location = new System.Drawing.Point(146, 90);
		this.textBoxMaxTime.MaxLength = 7;
		this.textBoxMaxTime.Name = "textBoxMaxTime";
		this.textBoxMaxTime.Size = new System.Drawing.Size(45, 13);
		this.textBoxMaxTime.TabIndex = 38;
		this.textBoxMaxTime.Text = "15000";
		this.textBoxMaxTime.TextChanged += new System.EventHandler(this.textBoxMaxTime_TextChanged);
		this.textBoxMaxTime.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMaxTime_KeyPress);
		this.textBoxKyNang3.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxKyNang3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxKyNang3.Location = new System.Drawing.Point(146, 70);
		this.textBoxKyNang3.MaxLength = 7;
		this.textBoxKyNang3.Name = "textBoxKyNang3";
		this.textBoxKyNang3.Size = new System.Drawing.Size(45, 13);
		this.textBoxKyNang3.TabIndex = 37;
		this.textBoxKyNang3.Text = "500";
		this.textBoxKyNang3.TextChanged += new System.EventHandler(this.textBoxKyNang3_TextChanged);
		this.textBoxKyNang3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxKyNang3_KeyPress);
		this.textBoxKyNang2.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxKyNang2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxKyNang2.Location = new System.Drawing.Point(146, 48);
		this.textBoxKyNang2.MaxLength = 7;
		this.textBoxKyNang2.Name = "textBoxKyNang2";
		this.textBoxKyNang2.Size = new System.Drawing.Size(45, 13);
		this.textBoxKyNang2.TabIndex = 36;
		this.textBoxKyNang2.Text = "500";
		this.textBoxKyNang2.TextChanged += new System.EventHandler(this.textBoxKyNang2_TextChanged);
		this.textBoxKyNang2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxKyNang2_KeyPress);
		this.label23.AutoSize = true;
		this.label23.Location = new System.Drawing.Point(85, 70);
		this.label23.Name = "label23";
		this.label23.Size = new System.Drawing.Size(54, 13);
		this.label23.TabIndex = 35;
		this.label23.Text = "time-skill ";
		this.label22.AutoSize = true;
		this.label22.Location = new System.Drawing.Point(86, 48);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(54, 13);
		this.label22.TabIndex = 34;
		this.label22.Text = "time-skill ";
		this.label21.AutoSize = true;
		this.label21.Location = new System.Drawing.Point(86, 25);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(54, 13);
		this.label21.TabIndex = 33;
		this.label21.Text = "time-skill ";
		this.comboBoxKyNang3.DropDownHeight = 250;
		this.comboBoxKyNang3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxKyNang3.FormattingEnabled = true;
		this.comboBoxKyNang3.IntegralHeight = false;
		this.comboBoxKyNang3.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxKyNang3.Location = new System.Drawing.Point(37, 67);
		this.comboBoxKyNang3.Name = "comboBoxKyNang3";
		this.comboBoxKyNang3.Size = new System.Drawing.Size(38, 21);
		this.comboBoxKyNang3.TabIndex = 32;
		this.comboBoxKyNang3.Text = "----";
		this.comboBoxKyNang3.SelectedIndexChanged += new System.EventHandler(this.comboBoxKyNang3_SelectedIndexChanged);
		this.comboBoxKyNang2.DropDownHeight = 250;
		this.comboBoxKyNang2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxKyNang2.FormattingEnabled = true;
		this.comboBoxKyNang2.IntegralHeight = false;
		this.comboBoxKyNang2.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxKyNang2.Location = new System.Drawing.Point(37, 45);
		this.comboBoxKyNang2.Name = "comboBoxKyNang2";
		this.comboBoxKyNang2.Size = new System.Drawing.Size(38, 21);
		this.comboBoxKyNang2.TabIndex = 31;
		this.comboBoxKyNang2.Text = "----";
		this.comboBoxKyNang2.SelectedIndexChanged += new System.EventHandler(this.comboBoxKyNang2_SelectedIndexChanged);
		this.comboBoxKyNang1.DropDownHeight = 250;
		this.comboBoxKyNang1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxKyNang1.FormattingEnabled = true;
		this.comboBoxKyNang1.IntegralHeight = false;
		this.comboBoxKyNang1.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxKyNang1.Location = new System.Drawing.Point(37, 22);
		this.comboBoxKyNang1.Name = "comboBoxKyNang1";
		this.comboBoxKyNang1.Size = new System.Drawing.Size(38, 21);
		this.comboBoxKyNang1.TabIndex = 30;
		this.comboBoxKyNang1.Text = "1";
		this.comboBoxKyNang1.SelectedIndexChanged += new System.EventHandler(this.comboBoxKyNang1_SelectedIndexChanged);
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(18, 70);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(13, 13);
		this.label3.TabIndex = 27;
		this.label3.Text = "3";
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(18, 48);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(13, 13);
		this.label2.TabIndex = 26;
		this.label2.Text = "2";
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(18, 25);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(13, 13);
		this.label1.TabIndex = 25;
		this.label1.Text = "1";
		this.label6.AutoSize = true;
		this.label6.Location = new System.Drawing.Point(189, 70);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(20, 13);
		this.label6.TabIndex = 24;
		this.label6.Text = "ms";
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(189, 48);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(20, 13);
		this.label5.TabIndex = 23;
		this.label5.Text = "ms";
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(189, 25);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(20, 13);
		this.label4.TabIndex = 22;
		this.label4.Text = "ms";
		this.textBoxKyNang1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxKyNang1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxKyNang1.Location = new System.Drawing.Point(146, 25);
		this.textBoxKyNang1.MaxLength = 7;
		this.textBoxKyNang1.Name = "textBoxKyNang1";
		this.textBoxKyNang1.Size = new System.Drawing.Size(45, 13);
		this.textBoxKyNang1.TabIndex = 19;
		this.textBoxKyNang1.Text = "500";
		this.textBoxKyNang1.TextChanged += new System.EventHandler(this.textBoxKyNang1_TextChanged);
		this.textBoxKyNang1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxKyNang1_KeyPress);
		this.tabPage1.Controls.Add(this.groupBox7);
		this.tabPage1.Controls.Add(this.groupBox6);
		this.tabPage1.Controls.Add(this.groupBox4);
		this.tabPage1.Controls.Add(this.grpBachHoa);
		this.tabPage1.Location = new System.Drawing.Point(4, 22);
		this.tabPage1.Name = "tabPage1";
		this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage1.Size = new System.Drawing.Size(228, 338);
		this.tabPage1.TabIndex = 2;
		this.tabPage1.Text = "HP/MP/Buff\0";
		this.tabPage1.UseVisualStyleBackColor = true;
		this.groupBox7.Controls.Add(this.comboBoxMana2);
		this.groupBox7.Controls.Add(this.comboBoxMau2);
		this.groupBox7.Controls.Add(this.pictureBox6);
		this.groupBox7.Controls.Add(this.pictureBox5);
		this.groupBox7.Controls.Add(this.label13);
		this.groupBox7.Controls.Add(this.label16);
		this.groupBox7.Controls.Add(this.textBoxMana2);
		this.groupBox7.Controls.Add(this.textBoxMau2);
		this.groupBox7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.groupBox7.ForeColor = System.Drawing.SystemColors.ControlText;
		this.groupBox7.Location = new System.Drawing.Point(3, 89);
		this.groupBox7.Name = "groupBox7";
		this.groupBox7.Size = new System.Drawing.Size(220, 77);
		this.groupBox7.TabIndex = 27;
		this.groupBox7.TabStop = false;
		this.groupBox7.Text = "Quick regen (used while fighting)    ";
		this.comboBoxMana2.DropDownHeight = 250;
		this.comboBoxMana2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxMana2.FormattingEnabled = true;
		this.comboBoxMana2.IntegralHeight = false;
		this.comboBoxMana2.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxMana2.Location = new System.Drawing.Point(53, 46);
		this.comboBoxMana2.Name = "comboBoxMana2";
		this.comboBoxMana2.Size = new System.Drawing.Size(38, 21);
		this.comboBoxMana2.TabIndex = 37;
		this.comboBoxMana2.Text = "----";
		this.comboBoxMana2.SelectedIndexChanged += new System.EventHandler(this.comboBoxMana2_SelectedIndexChanged);
		this.comboBoxMau2.DropDownHeight = 250;
		this.comboBoxMau2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxMau2.FormattingEnabled = true;
		this.comboBoxMau2.IntegralHeight = false;
		this.comboBoxMau2.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxMau2.Location = new System.Drawing.Point(53, 19);
		this.comboBoxMau2.Name = "comboBoxMau2";
		this.comboBoxMau2.Size = new System.Drawing.Size(38, 21);
		this.comboBoxMau2.TabIndex = 36;
		this.comboBoxMau2.Text = "----";
		this.comboBoxMau2.SelectedIndexChanged += new System.EventHandler(this.comboBoxMau2_SelectedIndexChanged);
		this.pictureBox6.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox6.BackgroundImage");
		this.pictureBox6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.pictureBox6.Location = new System.Drawing.Point(24, 45);
		this.pictureBox6.Name = "pictureBox6";
		this.pictureBox6.Size = new System.Drawing.Size(23, 22);
		this.pictureBox6.TabIndex = 35;
		this.pictureBox6.TabStop = false;
		this.pictureBox5.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox5.BackgroundImage");
		this.pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.pictureBox5.Location = new System.Drawing.Point(24, 18);
		this.pictureBox5.Name = "pictureBox5";
		this.pictureBox5.Size = new System.Drawing.Size(23, 22);
		this.pictureBox5.TabIndex = 34;
		this.pictureBox5.TabStop = false;
		this.label13.AutoSize = true;
		this.label13.Location = new System.Drawing.Point(95, 49);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(73, 13);
		this.label13.TabIndex = 28;
		this.label13.Text = "If MP under  ";
		this.label16.AutoSize = true;
		this.label16.Location = new System.Drawing.Point(95, 22);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(67, 13);
		this.label16.TabIndex = 27;
		this.label16.Text = "If HP under ";
		this.textBoxMana2.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxMana2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxMana2.Location = new System.Drawing.Point(168, 49);
		this.textBoxMana2.MaxLength = 7;
		this.textBoxMana2.Name = "textBoxMana2";
		this.textBoxMana2.Size = new System.Drawing.Size(47, 13);
		this.textBoxMana2.TabIndex = 25;
		this.textBoxMana2.Text = "20";
		this.textBoxMana2.TextChanged += new System.EventHandler(this.textBoxMana2_TextChanged);
		this.textBoxMana2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMana2_KeyPress);
		this.textBoxMau2.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxMau2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxMau2.Location = new System.Drawing.Point(168, 22);
		this.textBoxMau2.MaxLength = 7;
		this.textBoxMau2.Name = "textBoxMau2";
		this.textBoxMau2.Size = new System.Drawing.Size(47, 13);
		this.textBoxMau2.TabIndex = 18;
		this.textBoxMau2.Text = "20";
		this.textBoxMau2.TextChanged += new System.EventHandler(this.textBoxMau2_TextChanged);
		this.textBoxMau2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMau2_KeyPress);
		this.groupBox6.Controls.Add(this.comboBoxHoTro2);
		this.groupBox6.Controls.Add(this.comboBoxHoTro1);
		this.groupBox6.Controls.Add(this.textBoxHoTro2);
		this.groupBox6.Controls.Add(this.label20);
		this.groupBox6.Controls.Add(this.textBoxHoTro1);
		this.groupBox6.Controls.Add(this.label19);
		this.groupBox6.Controls.Add(this.label8);
		this.groupBox6.Controls.Add(this.label9);
		this.groupBox6.Controls.Add(this.label11);
		this.groupBox6.Controls.Add(this.label12);
		this.groupBox6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.groupBox6.ForeColor = System.Drawing.SystemColors.ControlText;
		this.groupBox6.Location = new System.Drawing.Point(3, 251);
		this.groupBox6.Name = "groupBox6";
		this.groupBox6.Size = new System.Drawing.Size(220, 81);
		this.groupBox6.TabIndex = 26;
		this.groupBox6.TabStop = false;
		this.groupBox6.Text = "Support (self buff)            ";
		this.comboBoxHoTro2.DropDownHeight = 250;
		this.comboBoxHoTro2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxHoTro2.FormattingEnabled = true;
		this.comboBoxHoTro2.IntegralHeight = false;
		this.comboBoxHoTro2.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxHoTro2.Location = new System.Drawing.Point(53, 49);
		this.comboBoxHoTro2.Name = "comboBoxHoTro2";
		this.comboBoxHoTro2.Size = new System.Drawing.Size(38, 21);
		this.comboBoxHoTro2.TabIndex = 35;
		this.comboBoxHoTro2.Text = "----";
		this.comboBoxHoTro2.SelectedIndexChanged += new System.EventHandler(this.comboBoxHoTro2_SelectedIndexChanged);
		this.comboBoxHoTro1.DropDownHeight = 250;
		this.comboBoxHoTro1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxHoTro1.FormattingEnabled = true;
		this.comboBoxHoTro1.IntegralHeight = false;
		this.comboBoxHoTro1.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxHoTro1.Location = new System.Drawing.Point(53, 22);
		this.comboBoxHoTro1.Name = "comboBoxHoTro1";
		this.comboBoxHoTro1.Size = new System.Drawing.Size(38, 21);
		this.comboBoxHoTro1.TabIndex = 34;
		this.comboBoxHoTro1.Text = "----";
		this.comboBoxHoTro1.SelectedIndexChanged += new System.EventHandler(this.comboBoxHoTro1_SelectedIndexChanged);
		this.textBoxHoTro2.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxHoTro2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxHoTro2.Location = new System.Drawing.Point(155, 52);
		this.textBoxHoTro2.MaxLength = 7;
		this.textBoxHoTro2.Name = "textBoxHoTro2";
		this.textBoxHoTro2.Size = new System.Drawing.Size(47, 13);
		this.textBoxHoTro2.TabIndex = 33;
		this.textBoxHoTro2.Text = "1200";
		this.textBoxHoTro2.TextChanged += new System.EventHandler(this.textBoxHoTro2_TextChanged);
		this.textBoxHoTro2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxHoTro2_KeyPress);
		this.label20.AutoSize = true;
		this.label20.Location = new System.Drawing.Point(95, 52);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(54, 13);
		this.label20.TabIndex = 32;
		this.label20.Text = "time-skill ";
		this.textBoxHoTro1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxHoTro1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxHoTro1.Location = new System.Drawing.Point(155, 25);
		this.textBoxHoTro1.MaxLength = 7;
		this.textBoxHoTro1.Name = "textBoxHoTro1";
		this.textBoxHoTro1.Size = new System.Drawing.Size(47, 13);
		this.textBoxHoTro1.TabIndex = 31;
		this.textBoxHoTro1.Text = "60";
		this.textBoxHoTro1.TextChanged += new System.EventHandler(this.textBoxHoTro1_TextChanged);
		this.textBoxHoTro1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxHoTro1_KeyPress);
		this.label19.AutoSize = true;
		this.label19.Location = new System.Drawing.Point(95, 25);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(54, 13);
		this.label19.TabIndex = 30;
		this.label19.Text = "time-skill ";
		this.label8.AutoSize = true;
		this.label8.Location = new System.Drawing.Point(199, 52);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(12, 13);
		this.label8.TabIndex = 22;
		this.label8.Text = "s";
		this.label9.AutoSize = true;
		this.label9.Location = new System.Drawing.Point(199, 25);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(12, 13);
		this.label9.TabIndex = 21;
		this.label9.Text = "s";
		this.label11.AutoSize = true;
		this.label11.Location = new System.Drawing.Point(33, 52);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(13, 13);
		this.label11.TabIndex = 13;
		this.label11.Text = "2";
		this.label12.AutoSize = true;
		this.label12.Location = new System.Drawing.Point(33, 25);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(13, 13);
		this.label12.TabIndex = 12;
		this.label12.Text = "1";
		this.groupBox4.Controls.Add(this.comboBoxMana1);
		this.groupBox4.Controls.Add(this.comboBoxMau1);
		this.groupBox4.Controls.Add(this.label15);
		this.groupBox4.Controls.Add(this.label14);
		this.groupBox4.Controls.Add(this.textBoxMana1);
		this.groupBox4.Controls.Add(this.pictureBox2);
		this.groupBox4.Controls.Add(this.pictureBox1);
		this.groupBox4.Controls.Add(this.textBoxMau1);
		this.groupBox4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.groupBox4.ForeColor = System.Drawing.SystemColors.ControlText;
		this.groupBox4.Location = new System.Drawing.Point(3, 6);
		this.groupBox4.Name = "groupBox4";
		this.groupBox4.Size = new System.Drawing.Size(220, 77);
		this.groupBox4.TabIndex = 24;
		this.groupBox4.TabStop = false;
		this.groupBox4.Text = "Slow cooldown (used while not fight) ";
		this.comboBoxMana1.DropDownHeight = 250;
		this.comboBoxMana1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxMana1.FormattingEnabled = true;
		this.comboBoxMana1.IntegralHeight = false;
		this.comboBoxMana1.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxMana1.Location = new System.Drawing.Point(53, 46);
		this.comboBoxMana1.Name = "comboBoxMana1";
		this.comboBoxMana1.Size = new System.Drawing.Size(38, 21);
		this.comboBoxMana1.TabIndex = 30;
		this.comboBoxMana1.Text = "----";
		this.comboBoxMana1.SelectedIndexChanged += new System.EventHandler(this.comboBoxMana1_SelectedIndexChanged);
		this.comboBoxMau1.DropDownHeight = 250;
		this.comboBoxMau1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxMau1.FormattingEnabled = true;
		this.comboBoxMau1.IntegralHeight = false;
		this.comboBoxMau1.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxMau1.Location = new System.Drawing.Point(53, 19);
		this.comboBoxMau1.Name = "comboBoxMau1";
		this.comboBoxMau1.Size = new System.Drawing.Size(38, 21);
		this.comboBoxMau1.TabIndex = 29;
		this.comboBoxMau1.Text = "----";
		this.comboBoxMau1.SelectedIndexChanged += new System.EventHandler(this.comboBoxMau1_SelectedIndexChanged);
		this.label15.AutoSize = true;
		this.label15.Location = new System.Drawing.Point(95, 49);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(73, 13);
		this.label15.TabIndex = 28;
		this.label15.Text = "If MP under  ";
		this.label14.AutoSize = true;
		this.label14.Location = new System.Drawing.Point(95, 22);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(67, 13);
		this.label14.TabIndex = 27;
		this.label14.Text = "If HP under ";
		this.textBoxMana1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxMana1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxMana1.Location = new System.Drawing.Point(168, 49);
		this.textBoxMana1.MaxLength = 7;
		this.textBoxMana1.Name = "textBoxMana1";
		this.textBoxMana1.Size = new System.Drawing.Size(47, 13);
		this.textBoxMana1.TabIndex = 25;
		this.textBoxMana1.Text = "50";
		this.textBoxMana1.TextChanged += new System.EventHandler(this.textBoxMana1_TextChanged);
		this.textBoxMana1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMana1_KeyPress);
		this.pictureBox2.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox2.BackgroundImage");
		this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.pictureBox2.Location = new System.Drawing.Point(25, 45);
		this.pictureBox2.Name = "pictureBox2";
		this.pictureBox2.Size = new System.Drawing.Size(22, 22);
		this.pictureBox2.TabIndex = 24;
		this.pictureBox2.TabStop = false;
		this.pictureBox1.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox1.BackgroundImage");
		this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.pictureBox1.Location = new System.Drawing.Point(25, 18);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(22, 22);
		this.pictureBox1.TabIndex = 23;
		this.pictureBox1.TabStop = false;
		this.textBoxMau1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxMau1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxMau1.Location = new System.Drawing.Point(168, 22);
		this.textBoxMau1.MaxLength = 7;
		this.textBoxMau1.Name = "textBoxMau1";
		this.textBoxMau1.Size = new System.Drawing.Size(47, 13);
		this.textBoxMau1.TabIndex = 18;
		this.textBoxMau1.Text = "50";
		this.textBoxMau1.TextChanged += new System.EventHandler(this.textBoxMau1_TextChanged);
		this.textBoxMau1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMau1_KeyPress);
		this.grpBachHoa.Controls.Add(this.comboBoxKyHoangQuyet);
		this.grpBachHoa.Controls.Add(this.comboBoxSinhTanQuyet);
		this.grpBachHoa.Controls.Add(this.label18);
		this.grpBachHoa.Controls.Add(this.label17);
		this.grpBachHoa.Controls.Add(this.textBoxSinhTanQuyet);
		this.grpBachHoa.Controls.Add(this.UpDownKyHoangQuyet);
		this.grpBachHoa.Controls.Add(this.pictureBox4);
		this.grpBachHoa.Controls.Add(this.pictureBox3);
		this.grpBachHoa.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.grpBachHoa.ForeColor = System.Drawing.SystemColors.ControlText;
		this.grpBachHoa.Location = new System.Drawing.Point(3, 172);
		this.grpBachHoa.Name = "grpBachHoa";
		this.grpBachHoa.Size = new System.Drawing.Size(220, 73);
		this.grpBachHoa.TabIndex = 23;
		this.grpBachHoa.TabStop = false;
		this.grpBachHoa.Text = "Fairy selfheal                  ";
		this.comboBoxKyHoangQuyet.DropDownHeight = 250;
		this.comboBoxKyHoangQuyet.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxKyHoangQuyet.FormattingEnabled = true;
		this.comboBoxKyHoangQuyet.IntegralHeight = false;
		this.comboBoxKyHoangQuyet.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxKyHoangQuyet.Location = new System.Drawing.Point(53, 46);
		this.comboBoxKyHoangQuyet.Name = "comboBoxKyHoangQuyet";
		this.comboBoxKyHoangQuyet.Size = new System.Drawing.Size(38, 21);
		this.comboBoxKyHoangQuyet.TabIndex = 32;
		this.comboBoxKyHoangQuyet.Text = "----";
		this.comboBoxKyHoangQuyet.SelectedIndexChanged += new System.EventHandler(this.comboBoxKyHoangQuyet_SelectedIndexChanged);
		this.comboBoxSinhTanQuyet.DropDownHeight = 250;
		this.comboBoxSinhTanQuyet.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxSinhTanQuyet.FormattingEnabled = true;
		this.comboBoxSinhTanQuyet.IntegralHeight = false;
		this.comboBoxSinhTanQuyet.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxSinhTanQuyet.Location = new System.Drawing.Point(53, 19);
		this.comboBoxSinhTanQuyet.Name = "comboBoxSinhTanQuyet";
		this.comboBoxSinhTanQuyet.Size = new System.Drawing.Size(38, 21);
		this.comboBoxSinhTanQuyet.TabIndex = 31;
		this.comboBoxSinhTanQuyet.Text = "----";
		this.comboBoxSinhTanQuyet.SelectedIndexChanged += new System.EventHandler(this.comboBoxSinhTanQuyet_SelectedIndexChanged);
		this.label18.AutoSize = true;
		this.label18.Location = new System.Drawing.Point(95, 49);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(61, 13);
		this.label18.TabIndex = 30;
		this.label18.Text = "NumberBuffs:";
		this.label17.AutoSize = true;
		this.label17.Location = new System.Drawing.Point(95, 22);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(67, 13);
		this.label17.TabIndex = 29;
		this.label17.Text = "If HP under ";
		this.textBoxSinhTanQuyet.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxSinhTanQuyet.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxSinhTanQuyet.Location = new System.Drawing.Point(168, 22);
		this.textBoxSinhTanQuyet.MaxLength = 7;
		this.textBoxSinhTanQuyet.Name = "textBoxSinhTanQuyet";
		this.textBoxSinhTanQuyet.Size = new System.Drawing.Size(47, 13);
		this.textBoxSinhTanQuyet.TabIndex = 28;
		this.textBoxSinhTanQuyet.Text = "50";
		this.textBoxSinhTanQuyet.TextChanged += new System.EventHandler(this.textBoxSinhTanQuyet_TextChanged);
		this.textBoxSinhTanQuyet.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxSinhTanQuyet_KeyPress);
		this.UpDownKyHoangQuyet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.UpDownKyHoangQuyet.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.UpDownKyHoangQuyet.Location = new System.Drawing.Point(157, 47);
		System.Windows.Forms.NumericUpDown upDownKyHoangQuyet = this.UpDownKyHoangQuyet;
		upDownKyHoangQuyet.Maximum = new decimal(new int[4] { 5, 0, 0, 0 });
		System.Windows.Forms.NumericUpDown upDownKyHoangQuyet2 = this.UpDownKyHoangQuyet;
		upDownKyHoangQuyet2.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.UpDownKyHoangQuyet.Name = "UpDownKyHoangQuyet";
		this.UpDownKyHoangQuyet.ReadOnly = true;
		this.UpDownKyHoangQuyet.Size = new System.Drawing.Size(45, 20);
		this.UpDownKyHoangQuyet.TabIndex = 22;
		this.UpDownKyHoangQuyet.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.NumericUpDown upDownKyHoangQuyet3 = this.UpDownKyHoangQuyet;
		upDownKyHoangQuyet3.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this.UpDownKyHoangQuyet.ValueChanged += new System.EventHandler(this.UpDownKyHoangQuyet_ValueChanged);
		this.pictureBox4.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox4.BackgroundImage");
		this.pictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.pictureBox4.Location = new System.Drawing.Point(24, 45);
		this.pictureBox4.Name = "pictureBox4";
		this.pictureBox4.Size = new System.Drawing.Size(22, 22);
		this.pictureBox4.TabIndex = 21;
		this.pictureBox4.TabStop = false;
		this.pictureBox3.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox3.BackgroundImage");
		this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.pictureBox3.Location = new System.Drawing.Point(24, 18);
		this.pictureBox3.Name = "pictureBox3";
		this.pictureBox3.Size = new System.Drawing.Size(22, 22);
		this.pictureBox3.TabIndex = 20;
		this.pictureBox3.TabStop = false;
		this.tabPage3.Controls.Add(this.groupBoxDoPhanGiai);
		this.tabPage3.Controls.Add(this.groupBox8);
		this.tabPage3.Controls.Add(this.groupBox5);
		this.tabPage3.Location = new System.Drawing.Point(4, 22);
		this.tabPage3.Name = "tabPage3";
		this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage3.Size = new System.Drawing.Size(228, 338);
		this.tabPage3.TabIndex = 3;
		this.tabPage3.Text = "Misc";
		this.tabPage3.UseVisualStyleBackColor = true;
		this.groupBoxDoPhanGiai.Controls.Add(this.label30);
		this.groupBoxDoPhanGiai.Controls.Add(this.label27);
		this.groupBoxDoPhanGiai.Controls.Add(this.radioButton1024);
		this.groupBoxDoPhanGiai.Controls.Add(this.radioButton800);
		this.groupBoxDoPhanGiai.Enabled = false;
		this.groupBoxDoPhanGiai.Location = new System.Drawing.Point(3, 238);
		this.groupBoxDoPhanGiai.Name = "groupBoxDoPhanGiai";
		this.groupBoxDoPhanGiai.Size = new System.Drawing.Size(221, 98);
		this.groupBoxDoPhanGiai.TabIndex = 28;
		this.groupBoxDoPhanGiai.TabStop = false;
		this.groupBoxDoPhanGiai.Text = "Resolution   ";
		this.label30.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label30.Location = new System.Drawing.Point(2, 62);
		this.label30.Name = "label30";
		this.label30.Size = new System.Drawing.Size(216, 33);
		this.label30.TabIndex = 3;
		this.label30.Text = "(go to game->preas ESC->Options -> Ajust the game resolution)     ";
		this.label30.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label27.ForeColor = System.Drawing.Color.Red;
		this.label27.Location = new System.Drawing.Point(0, 39);
		this.label27.Name = "label27";
		this.label27.Size = new System.Drawing.Size(216, 23);
		this.label27.TabIndex = 2;
		this.label27.Text = "Bot and game must have same resolution";
		this.label27.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.radioButton1024.AutoSize = true;
		this.radioButton1024.Enabled = false;
		this.radioButton1024.Location = new System.Drawing.Point(132, 19);
		this.radioButton1024.Name = "radioButton1024";
		this.radioButton1024.Size = new System.Drawing.Size(72, 17);
		this.radioButton1024.TabIndex = 1;
		this.radioButton1024.Text = "1024x768";
		this.radioButton1024.UseVisualStyleBackColor = true;
		this.radioButton800.AutoSize = true;
		this.radioButton800.Checked = true;
		this.radioButton800.Location = new System.Drawing.Point(20, 19);
		this.radioButton800.Name = "radioButton800";
		this.radioButton800.Size = new System.Drawing.Size(66, 17);
		this.radioButton800.TabIndex = 0;
		this.radioButton800.TabStop = true;
		this.radioButton800.Text = "800x600";
		this.radioButton800.UseVisualStyleBackColor = true;
		this.radioButton800.CheckedChanged += new System.EventHandler(this.radioButton800_CheckedChanged);
		this.groupBox8.Controls.Add(this.grpTienCam);
		this.groupBox8.Controls.Add(this.comboBoxGoiThuanThu);
		this.groupBox8.Controls.Add(this.label25);
		this.groupBox8.Location = new System.Drawing.Point(3, 100);
		this.groupBox8.Name = "groupBox8";
		this.groupBox8.Size = new System.Drawing.Size(221, 132);
		this.groupBox8.TabIndex = 1;
		this.groupBox8.TabStop = false;
		this.groupBox8.Text = "Pet";
		this.grpTienCam.Controls.Add(this.label28);
		this.grpTienCam.Controls.Add(this.comboBoxHoTroChienThu);
		this.grpTienCam.Controls.Add(this.comboBoxMauChienThu);
		this.grpTienCam.Controls.Add(this.comboBoxChienThuTanCong);
		this.grpTienCam.Controls.Add(this.pictureBox8);
		this.grpTienCam.Controls.Add(this.pictureBox7);
		this.grpTienCam.Controls.Add(this.textBoxMauChienThu);
		this.grpTienCam.Controls.Add(this.label29);
		this.grpTienCam.Location = new System.Drawing.Point(6, 49);
		this.grpTienCam.Name = "grpTienCam";
		this.grpTienCam.Size = new System.Drawing.Size(209, 78);
		this.grpTienCam.TabIndex = 33;
		this.grpTienCam.TabStop = false;
		this.grpTienCam.Text = "Tamer pet             ";
		this.label28.AutoSize = true;
		this.label28.Location = new System.Drawing.Point(77, 54);
		this.label28.Name = "label28";
		this.label28.Size = new System.Drawing.Size(67, 13);
		this.label28.TabIndex = 36;
		this.label28.Text = "If HP under ";
		this.comboBoxHoTroChienThu.DropDownHeight = 250;
		this.comboBoxHoTroChienThu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxHoTroChienThu.FormattingEnabled = true;
		this.comboBoxHoTroChienThu.IntegralHeight = false;
		this.comboBoxHoTroChienThu.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxHoTroChienThu.Location = new System.Drawing.Point(160, 22);
		this.comboBoxHoTroChienThu.Name = "comboBoxHoTroChienThu";
		this.comboBoxHoTroChienThu.Size = new System.Drawing.Size(38, 21);
		this.comboBoxHoTroChienThu.TabIndex = 35;
		this.comboBoxHoTroChienThu.Text = "----";
		this.comboBoxHoTroChienThu.SelectedIndexChanged += new System.EventHandler(this.comboBoxHoTroChienThu_SelectedIndexChanged);
		this.comboBoxMauChienThu.DropDownHeight = 250;
		this.comboBoxMauChienThu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxMauChienThu.FormattingEnabled = true;
		this.comboBoxMauChienThu.IntegralHeight = false;
		this.comboBoxMauChienThu.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxMauChienThu.Location = new System.Drawing.Point(37, 51);
		this.comboBoxMauChienThu.Name = "comboBoxMauChienThu";
		this.comboBoxMauChienThu.Size = new System.Drawing.Size(38, 21);
		this.comboBoxMauChienThu.TabIndex = 34;
		this.comboBoxMauChienThu.Text = "----";
		this.comboBoxMauChienThu.SelectedIndexChanged += new System.EventHandler(this.comboBoxMauChienThu_SelectedIndexChanged);
		this.comboBoxChienThuTanCong.DropDownHeight = 250;
		this.comboBoxChienThuTanCong.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxChienThuTanCong.FormattingEnabled = true;
		this.comboBoxChienThuTanCong.IntegralHeight = false;
		this.comboBoxChienThuTanCong.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxChienThuTanCong.Location = new System.Drawing.Point(65, 22);
		this.comboBoxChienThuTanCong.Name = "comboBoxChienThuTanCong";
		this.comboBoxChienThuTanCong.Size = new System.Drawing.Size(38, 21);
		this.comboBoxChienThuTanCong.TabIndex = 33;
		this.comboBoxChienThuTanCong.Text = "----";
		this.comboBoxChienThuTanCong.SelectedIndexChanged += new System.EventHandler(this.comboBoxChienThuTanCong_SelectedIndexChanged);
		this.pictureBox8.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox8.BackgroundImage");
		this.pictureBox8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.pictureBox8.Location = new System.Drawing.Point(132, 21);
		this.pictureBox8.Name = "pictureBox8";
		this.pictureBox8.Size = new System.Drawing.Size(22, 22);
		this.pictureBox8.TabIndex = 23;
		this.pictureBox8.TabStop = false;
		this.pictureBox7.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox7.BackgroundImage");
		this.pictureBox7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.pictureBox7.Location = new System.Drawing.Point(9, 50);
		this.pictureBox7.Name = "pictureBox7";
		this.pictureBox7.Size = new System.Drawing.Size(22, 22);
		this.pictureBox7.TabIndex = 21;
		this.pictureBox7.TabStop = false;
		this.textBoxMauChienThu.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxMauChienThu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxMauChienThu.Location = new System.Drawing.Point(150, 54);
		this.textBoxMauChienThu.MaxLength = 7;
		this.textBoxMauChienThu.Name = "textBoxMauChienThu";
		this.textBoxMauChienThu.Size = new System.Drawing.Size(47, 13);
		this.textBoxMauChienThu.TabIndex = 20;
		this.textBoxMauChienThu.Text = "50";
		this.textBoxMauChienThu.TextChanged += new System.EventHandler(this.textBoxMauChienThu_TextChanged);
		this.textBoxMauChienThu.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMauChienThu_KeyPress);
		this.label29.AutoSize = true;
		this.label29.Location = new System.Drawing.Point(6, 25);
		this.label29.Name = "label29";
		this.label29.Size = new System.Drawing.Size(53, 13);
		this.label29.TabIndex = 0;
		this.label29.Text = "Attack  ";
		this.comboBoxGoiThuanThu.DropDownHeight = 250;
		this.comboBoxGoiThuanThu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxGoiThuanThu.FormattingEnabled = true;
		this.comboBoxGoiThuanThu.IntegralHeight = false;
		this.comboBoxGoiThuanThu.Items.AddRange(new object[18]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
			"F2", "F3", "F4", "F5", "F6", "F7", "F8", "----"
		});
		this.comboBoxGoiThuanThu.Location = new System.Drawing.Point(156, 22);
		this.comboBoxGoiThuanThu.Name = "comboBoxGoiThuanThu";
		this.comboBoxGoiThuanThu.Size = new System.Drawing.Size(38, 21);
		this.comboBoxGoiThuanThu.TabIndex = 32;
		this.comboBoxGoiThuanThu.Text = "----";
		this.comboBoxGoiThuanThu.SelectedIndexChanged += new System.EventHandler(this.comboBoxGoiThuanThu_SelectedIndexChanged);
		this.label25.AutoSize = true;
		this.label25.Location = new System.Drawing.Point(12, 25);
		this.label25.Name = "label25";
		this.label25.Size = new System.Drawing.Size(138, 13);
		this.label25.TabIndex = 31;
		this.label25.Text = "Recall pet when fun ends    ";
		this.groupBox5.Controls.Add(this.buttonThoatGame);
		this.groupBox5.Controls.Add(this.checkBoxDungTheThan);
		this.groupBox5.Controls.Add(this.textBoxPKThoatGame);
		this.groupBox5.Controls.Add(this.textBoxMauThoatGame);
		this.groupBox5.Controls.Add(this.checkBoxPKThoatGame);
		this.groupBox5.Controls.Add(this.checkBoxMauThoatGame);
		this.groupBox5.Location = new System.Drawing.Point(3, 6);
		this.groupBox5.Name = "groupBox5";
		this.groupBox5.Size = new System.Drawing.Size(221, 88);
		this.groupBox5.TabIndex = 0;
		this.groupBox5.TabStop = false;
		this.groupBox5.Text = "Exit game when:      ";
		this.buttonThoatGame.Location = new System.Drawing.Point(165, 20);
		this.buttonThoatGame.Name = "buttonThoatGame";
		this.buttonThoatGame.Size = new System.Drawing.Size(50, 50);
		this.buttonThoatGame.TabIndex = 27;
		this.buttonThoatGame.Text = "Exit game ";
		this.buttonThoatGame.UseVisualStyleBackColor = true;
		this.buttonThoatGame.Click += new System.EventHandler(this.buttonThoatGame_Click);
		this.checkBoxDungTheThan.AutoSize = true;
		this.checkBoxDungTheThan.Enabled = false;
		this.checkBoxDungTheThan.Location = new System.Drawing.Point(5, 65);
		this.checkBoxDungTheThan.Name = "checkBoxDungTheThan";
		this.checkBoxDungTheThan.Size = new System.Drawing.Size(150, 17);
		this.checkBoxDungTheThan.TabIndex = 26;
		this.checkBoxDungTheThan.Text = "Use Substitute when dying";
		this.checkBoxDungTheThan.UseVisualStyleBackColor = true;
		this.checkBoxDungTheThan.CheckedChanged += new System.EventHandler(this.checkBoxDungTheThan_CheckedChanged);
		this.textBoxPKThoatGame.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxPKThoatGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxPKThoatGame.Location = new System.Drawing.Point(107, 43);
		this.textBoxPKThoatGame.MaxLength = 3;
		this.textBoxPKThoatGame.Name = "textBoxPKThoatGame";
		this.textBoxPKThoatGame.Size = new System.Drawing.Size(31, 13);
		this.textBoxPKThoatGame.TabIndex = 23;
		this.textBoxPKThoatGame.Text = "400";
		this.textBoxPKThoatGame.TextChanged += new System.EventHandler(this.textBoxPKThoatGame_TextChanged);
		this.textBoxPKThoatGame.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxPKThoatGame_KeyPress);
		this.textBoxMauThoatGame.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBoxMauThoatGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.textBoxMauThoatGame.Location = new System.Drawing.Point(107, 20);
		this.textBoxMauThoatGame.MaxLength = 7;
		this.textBoxMauThoatGame.Name = "textBoxMauThoatGame";
		this.textBoxMauThoatGame.Size = new System.Drawing.Size(47, 13);
		this.textBoxMauThoatGame.TabIndex = 19;
		this.textBoxMauThoatGame.Text = "0";
		this.textBoxMauThoatGame.TextChanged += new System.EventHandler(this.textBoxMauThoatGame_TextChanged);
		this.textBoxMauThoatGame.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMauThoatGame_KeyPress);
		this.checkBoxPKThoatGame.AutoSize = true;
		this.checkBoxPKThoatGame.Location = new System.Drawing.Point(6, 42);
		this.checkBoxPKThoatGame.Name = "checkBoxPKThoatGame";
		this.checkBoxPKThoatGame.Size = new System.Drawing.Size(105, 17);
		this.checkBoxPKThoatGame.TabIndex = 1;
		this.checkBoxPKThoatGame.Text = "Bigger PK score";
		this.checkBoxPKThoatGame.UseVisualStyleBackColor = true;
		this.checkBoxPKThoatGame.CheckedChanged += new System.EventHandler(this.checkBoxPKThoatGame_CheckedChanged);
		this.checkBoxMauThoatGame.AutoSize = true;
		this.checkBoxMauThoatGame.Location = new System.Drawing.Point(6, 19);
		this.checkBoxMauThoatGame.Name = "checkBoxMauThoatGame";
		this.checkBoxMauThoatGame.Size = new System.Drawing.Size(92, 17);
		this.checkBoxMauThoatGame.TabIndex = 0;
		this.checkBoxMauThoatGame.Text = "Lower HP    ";
		this.checkBoxMauThoatGame.UseVisualStyleBackColor = true;
		this.checkBoxMauThoatGame.CheckedChanged += new System.EventHandler(this.checkBoxMauThoatGame_CheckedChanged);
		this.tabPage2.Controls.Add(this.pictureBox9);
		this.tabPage2.Controls.Add(this.label33);
		this.tabPage2.Controls.Add(this.richTextBoxInfo);
		this.tabPage2.Controls.Add(this.textBoxMaDangKy);
		this.tabPage2.Controls.Add(this.buttonMaDangKy);
		this.tabPage2.Controls.Add(this.labelHanSuDung);
		this.tabPage2.Controls.Add(this.label32);
		this.tabPage2.Controls.Add(this.linkLabelHomePage);
		this.tabPage2.Location = new System.Drawing.Point(4, 22);
		this.tabPage2.Name = "tabPage2";
		this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage2.Size = new System.Drawing.Size(228, 338);
		this.tabPage2.TabIndex = 4;
		this.tabPage2.Text = "Info     ";
		this.tabPage2.UseVisualStyleBackColor = true;
		this.pictureBox9.Image = (System.Drawing.Image)resources.GetObject("pictureBox9.Image");
		this.pictureBox9.Location = new System.Drawing.Point(25, 11);
		this.pictureBox9.Name = "pictureBox9";
		this.pictureBox9.Size = new System.Drawing.Size(28, 28);
		this.pictureBox9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox9.TabIndex = 16;
		this.pictureBox9.TabStop = false;
		this.label33.AutoSize = true;
		this.label33.Location = new System.Drawing.Point(0, 74);
		this.label33.Name = "label33";
		this.label33.Size = new System.Drawing.Size(70, 13);
		this.label33.TabIndex = 15;
		this.label33.Text = "Reg code:   ";
		this.richTextBoxInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.richTextBoxInfo.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.richTextBoxInfo.ForeColor = System.Drawing.Color.Blue;
		this.richTextBoxInfo.Location = new System.Drawing.Point(3, 145);
		this.richTextBoxInfo.Name = "richTextBoxInfo";
		this.richTextBoxInfo.ReadOnly = true;
		this.richTextBoxInfo.Size = new System.Drawing.Size(222, 190);
		this.richTextBoxInfo.TabIndex = 14;
		this.richTextBoxInfo.Text = "";
		this.textBoxMaDangKy.Location = new System.Drawing.Point(3, 90);
		this.textBoxMaDangKy.Name = "textBoxMaDangKy";
		this.textBoxMaDangKy.ReadOnly = true;
		this.textBoxMaDangKy.Size = new System.Drawing.Size(222, 20);
		this.textBoxMaDangKy.TabIndex = 13;
		this.buttonMaDangKy.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.buttonMaDangKy.FlatAppearance.BorderSize = 3;
		this.buttonMaDangKy.Location = new System.Drawing.Point(59, 116);
		this.buttonMaDangKy.Name = "buttonMaDangKy";
		this.buttonMaDangKy.Size = new System.Drawing.Size(103, 23);
		this.buttonMaDangKy.TabIndex = 12;
		this.buttonMaDangKy.Text = "Copy reg code  ";
		this.buttonMaDangKy.UseVisualStyleBackColor = true;
		this.buttonMaDangKy.Click += new System.EventHandler(this.buttonMaDangKy_Click);
		this.labelHanSuDung.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.labelHanSuDung.ForeColor = System.Drawing.Color.Blue;
		this.labelHanSuDung.Location = new System.Drawing.Point(68, 51);
		this.labelHanSuDung.Name = "labelHanSuDung";
		this.labelHanSuDung.Size = new System.Drawing.Size(157, 18);
		this.labelHanSuDung.TabIndex = 11;
		this.label32.AutoSize = true;
		this.label32.Location = new System.Drawing.Point(0, 53);
		this.label32.Name = "label32";
		this.label32.Size = new System.Drawing.Size(71, 13);
		this.label32.TabIndex = 10;
		this.label32.Text = "Expire date:";
		this.linkLabelHomePage.Location = new System.Drawing.Point(58, 12);
		this.linkLabelHomePage.Name = "linkLabelHomePage";
		this.linkLabelHomePage.Size = new System.Drawing.Size(145, 32);
		this.linkLabelHomePage.TabIndex = 3;
		this.linkLabelHomePage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelHomePage_LinkClicked);
		this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.menuItemThoatToanBoGame, this.menuItemThoatAuto });
		this.contextMenuStrip.Name = "contextMenuStrip";
		this.contextMenuStrip.Size = new System.Drawing.Size(183, 48);
		this.menuItemThoatToanBoGame.Name = "menuItemThoatToanBoGame";
		this.menuItemThoatToanBoGame.Size = new System.Drawing.Size(182, 22);
		this.menuItemThoatToanBoGame.Text = "Exit whole game   ";
		this.menuItemThoatToanBoGame.Click += new System.EventHandler(this.menuItemThoatToanBoGame_Click);
		this.menuItemThoatAuto.Name = "menuItemThoatAuto";
		this.menuItemThoatAuto.Size = new System.Drawing.Size(182, 22);
		this.menuItemThoatAuto.Text = "Exit Bot  ";
		this.menuItemThoatAuto.Click += new System.EventHandler(this.menuItemThoatAuto_Click);
		this.notifyIcon.ContextMenuStrip = this.contextMenuStrip;
		this.notifyIcon.Icon = (System.Drawing.Icon)resources.GetObject("notifyIcon.Icon");
		this.notifyIcon.Text = "Bot Master ";
		this.notifyIcon.Visible = true;
		this.notifyIcon.MouseClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon_MouseClick);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(234, 567);
		base.Controls.Add(this.tabControlDieuKhien);
		base.Controls.Add(this.listViewNhanVat);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "FormAuto";
		base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
		this.Text = "Bot Master ";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormAuto_FormClosing);
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormAuto_FormClosed);
		base.Load += new System.EventHandler(this.FormAuto_Load);
		base.Move += new System.EventHandler(this.FormAuto_Move);
		base.Resize += new System.EventHandler(this.FormAuto_Resize);
		this.tabControlDieuKhien.ResumeLayout(false);
		this.tabPageChienDau.ResumeLayout(false);
		this.groupBoxLocQuai.ResumeLayout(false);
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.tabPage1.ResumeLayout(false);
		this.groupBox7.ResumeLayout(false);
		this.groupBox7.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox5).EndInit();
		this.groupBox6.ResumeLayout(false);
		this.groupBox6.PerformLayout();
		this.groupBox4.ResumeLayout(false);
		this.groupBox4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		this.grpBachHoa.ResumeLayout(false);
		this.grpBachHoa.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.UpDownKyHoangQuyet).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox3).EndInit();
		this.tabPage3.ResumeLayout(false);
		this.groupBoxDoPhanGiai.ResumeLayout(false);
		this.groupBoxDoPhanGiai.PerformLayout();
		this.groupBox8.ResumeLayout(false);
		this.groupBox8.PerformLayout();
		this.grpTienCam.ResumeLayout(false);
		this.grpTienCam.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox7).EndInit();
		this.groupBox5.ResumeLayout(false);
		this.groupBox5.PerformLayout();
		this.tabPage2.ResumeLayout(false);
		this.tabPage2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox9).EndInit();
		this.contextMenuStrip.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
