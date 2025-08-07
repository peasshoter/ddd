using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000A9 RID: 169
[Token(Token = "0x20000A9")]
public class TopNav : ProgressListener
{
	// Token: 0x17000050 RID: 80
	// (get) Token: 0x0600040A RID: 1034 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000050")]
	public static TopNav Instance
	{
		[Token(Token = "0x600040A")]
		[Address(RVA = "0x2532E0", Offset = "0x2522E0", VA = "0x102532E0")]
		get
		{
			return null;
		}
	}

	// Token: 0x0600040B RID: 1035 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600040B")]
	[Address(RVA = "0x2513B0", Offset = "0x2503B0", VA = "0x102513B0")]
	private void Awake()
	{
	}

	// Token: 0x0600040C RID: 1036 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600040C")]
	[Address(RVA = "0x252B00", Offset = "0x251B00", VA = "0x10252B00")]
	private void Start()
	{
	}

	// Token: 0x0600040D RID: 1037 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600040D")]
	[Address(RVA = "0x2520F0", Offset = "0x2510F0", VA = "0x102520F0")]
	private void OnNavButton(int idx)
	{
	}

	// Token: 0x0600040E RID: 1038 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600040E")]
	[Address(RVA = "0x251D70", Offset = "0x250D70", VA = "0x10251D70")]
	private void InvokeCheckStaff()
	{
	}

	// Token: 0x0600040F RID: 1039 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600040F")]
	[Address(RVA = "0x251EA0", Offset = "0x250EA0", VA = "0x10251EA0")]
	private void OnChangeView(ScrollViewType type, string genre = "")
	{
	}

	// Token: 0x06000410 RID: 1040 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000410")]
	[Address(RVA = "0x2525E0", Offset = "0x2515E0", VA = "0x102525E0")]
	public void RefreshInfo()
	{
	}

	// Token: 0x06000411 RID: 1041 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000411")]
	[Address(RVA = "0x252490", Offset = "0x251490", VA = "0x10252490")]
	public void RefreshDownloadProgress(bool active = false, float value = 0f, string text = "")
	{
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000412")]
	[Address(RVA = "0x252410", Offset = "0x251410", VA = "0x10252410")]
	public void ReflashRedPoint(bool show)
	{
	}

	// Token: 0x06000413 RID: 1043 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000413")]
	[Address(RVA = "0x252300", Offset = "0x251300", VA = "0x10252300")]
	public void ReflashDeviceNum(int num)
	{
	}

	// Token: 0x06000414 RID: 1044 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000414")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public TopNav()
	{
	}

	// Token: 0x040004A0 RID: 1184
	[Token(Token = "0x40004A0")]
	[FieldOffset(Offset = "0x0")]
	private static TopNav m_Instance;

	// Token: 0x040004A1 RID: 1185
	[Token(Token = "0x40004A1")]
	[FieldOffset(Offset = "0x14")]
	public Text m_Ver;

	// Token: 0x040004A2 RID: 1186
	[Token(Token = "0x40004A2")]
	[FieldOffset(Offset = "0x18")]
	public GameObject m_HuaWeiFlag;

	// Token: 0x040004A3 RID: 1187
	[Token(Token = "0x40004A3")]
	[FieldOffset(Offset = "0x1C")]
	public GameObject m_VerUpdateFlag;

	// Token: 0x040004A4 RID: 1188
	[Token(Token = "0x40004A4")]
	[FieldOffset(Offset = "0x20")]
	public Image m_vipImg;

	// Token: 0x040004A5 RID: 1189
	[Token(Token = "0x40004A5")]
	[FieldOffset(Offset = "0x24")]
	public Image m_StaffImg;

	// Token: 0x040004A6 RID: 1190
	[Token(Token = "0x40004A6")]
	[FieldOffset(Offset = "0x28")]
	public Image m_MetroImg;

	// Token: 0x040004A7 RID: 1191
	[Token(Token = "0x40004A7")]
	[FieldOffset(Offset = "0x2C")]
	public RectTransform[] m_NavGroup;

	// Token: 0x040004A8 RID: 1192
	[Token(Token = "0x40004A8")]
	[FieldOffset(Offset = "0x30")]
	public Toggle NavButton1;

	// Token: 0x040004A9 RID: 1193
	[Token(Token = "0x40004A9")]
	[FieldOffset(Offset = "0x34")]
	public Toggle NavButton2;

	// Token: 0x040004AA RID: 1194
	[Token(Token = "0x40004AA")]
	[FieldOffset(Offset = "0x38")]
	public Toggle NavButton3;

	// Token: 0x040004AB RID: 1195
	[Token(Token = "0x40004AB")]
	[FieldOffset(Offset = "0x3C")]
	public Button ButtonFavorites;

	// Token: 0x040004AC RID: 1196
	[Token(Token = "0x40004AC")]
	[FieldOffset(Offset = "0x40")]
	public Button ButtonSearch;

	// Token: 0x040004AD RID: 1197
	[Token(Token = "0x40004AD")]
	[FieldOffset(Offset = "0x44")]
	public Button ButtonChat;

	// Token: 0x040004AE RID: 1198
	[Token(Token = "0x40004AE")]
	[FieldOffset(Offset = "0x48")]
	public Button rankListButton;

	// Token: 0x040004AF RID: 1199
	[Token(Token = "0x40004AF")]
	[FieldOffset(Offset = "0x4C")]
	public Button m_PKButton;

	// Token: 0x040004B0 RID: 1200
	[Token(Token = "0x40004B0")]
	[FieldOffset(Offset = "0x50")]
	public Button m_SysSet;

	// Token: 0x040004B1 RID: 1201
	[Token(Token = "0x40004B1")]
	[FieldOffset(Offset = "0x54")]
	public Button m_Blue;

	// Token: 0x040004B2 RID: 1202
	[Token(Token = "0x40004B2")]
	[FieldOffset(Offset = "0x58")]
	public Button m_Bind;

	// Token: 0x040004B3 RID: 1203
	[Token(Token = "0x40004B3")]
	[FieldOffset(Offset = "0x5C")]
	public Button m_Quit;

	// Token: 0x040004B4 RID: 1204
	[Token(Token = "0x40004B4")]
	[FieldOffset(Offset = "0x60")]
	public Button m_Staff;

	// Token: 0x040004B5 RID: 1205
	[Token(Token = "0x40004B5")]
	[FieldOffset(Offset = "0x64")]
	public Button m_Metro;

	// Token: 0x040004B6 RID: 1206
	[Token(Token = "0x40004B6")]
	[FieldOffset(Offset = "0x68")]
	public Button m_HelpButton;

	// Token: 0x040004B7 RID: 1207
	[Token(Token = "0x40004B7")]
	[FieldOffset(Offset = "0x6C")]
	public Button m_PlayerInfo;

	// Token: 0x040004B8 RID: 1208
	[Token(Token = "0x40004B8")]
	[FieldOffset(Offset = "0x70")]
	public Image m_DownloadProgressBG;

	// Token: 0x040004B9 RID: 1209
	[Token(Token = "0x40004B9")]
	[FieldOffset(Offset = "0x74")]
	public Image progressBar;

	// Token: 0x040004BA RID: 1210
	[Token(Token = "0x40004BA")]
	[FieldOffset(Offset = "0x78")]
	public Text progressText;

	// Token: 0x040004BB RID: 1211
	[Token(Token = "0x40004BB")]
	[FieldOffset(Offset = "0x7C")]
	public Text m_TodayEarnText;

	// Token: 0x040004BC RID: 1212
	[Token(Token = "0x40004BC")]
	[FieldOffset(Offset = "0x80")]
	public Text m_DeviceNum;

	// Token: 0x040004BD RID: 1213
	[Token(Token = "0x40004BD")]
	[FieldOffset(Offset = "0x84")]
	public Animation m_DeviceRedPoint;

	// Token: 0x040004BE RID: 1214
	[Token(Token = "0x40004BE")]
	[FieldOffset(Offset = "0x88")]
	public Animation m_PKRedPoint;
}
