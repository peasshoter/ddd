using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using LitJson;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000153 RID: 339
[Token(Token = "0x2000153")]
public class SettlementUI : BaseUI
{
	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x060008A6 RID: 2214 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000B1")]
	public static SettlementUI Instance
	{
		[Token(Token = "0x60008A6")]
		[Address(RVA = "0x2AAB80", Offset = "0x2A9B80", VA = "0x102AAB80")]
		get
		{
			return null;
		}
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008A7")]
	[Address(RVA = "0x2A91A0", Offset = "0x2A81A0", VA = "0x102A91A0")]
	public void RestartGame()
	{
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008A8")]
	[Address(RVA = "0x2A86D0", Offset = "0x2A76D0", VA = "0x102A86D0")]
	public void BackToHome()
	{
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008A9")]
	[Address(RVA = "0x2A7CC0", Offset = "0x2A6CC0", VA = "0x102A7CC0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008AA")]
	[Address(RVA = "0x2A91D0", Offset = "0x2A81D0", VA = "0x102A91D0")]
	public void SetSongRankList(JsonData rankList)
	{
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60008AB")]
	[Address(RVA = "0x2A98E0", Offset = "0x2A88E0", VA = "0x102A98E0")]
	private System.Collections.IEnumerator ShowItem()
	{
		return null;
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008AC")]
	[Address(RVA = "0x2A8FB0", Offset = "0x2A7FB0", VA = "0x102A8FB0")]
	public void RefreshInfo(float getCoinNum, float getDeviceEarn, int songID)
	{
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60008AD")]
	[Address(RVA = "0x2A8700", Offset = "0x2A7700", VA = "0x102A8700")]
	private string GetGradeStr(int score, int fullCredit)
	{
		return null;
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008AE")]
	[Address(RVA = "0x2A8990", Offset = "0x2A7990", VA = "0x102A8990")]
	private void InitScoreText()
	{
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008AF")]
	[Address(RVA = "0x2A9940", Offset = "0x2A8940", VA = "0x102A9940")]
	public void Show(PlayerData playerData, SettlementUI.callbackDelegate restart = null, SettlementUI.callbackDelegate back = null)
	{
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008B0")]
	[Address(RVA = "0x2AA2D0", Offset = "0x2A92D0", VA = "0x102AA2D0")]
	public void Show(JsonData data, SettlementUI.callbackDelegate back = null)
	{
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008B1")]
	[Address(RVA = "0x2A8F20", Offset = "0x2A7F20", VA = "0x102A8F20")]
	private void OnSelect(int idx)
	{
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008B2")]
	[Address(RVA = "0x2A8D70", Offset = "0x2A7D70", VA = "0x102A8D70", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060008B3 RID: 2227 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008B3")]
	[Address(RVA = "0x2A8EC0", Offset = "0x2A7EC0", VA = "0x102A8EC0", Slot = "6")]
	protected override void OnPadEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060008B4 RID: 2228 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60008B4")]
	[Address(RVA = "0x2AAAD0", Offset = "0x2A9AD0", VA = "0x102AAAD0")]
	public SettlementUI()
	{
	}

	// Token: 0x0400086A RID: 2154
	[Token(Token = "0x400086A")]
	[FieldOffset(Offset = "0x14")]
	public Text m_Version;

	// Token: 0x0400086B RID: 2155
	[Token(Token = "0x400086B")]
	[FieldOffset(Offset = "0x18")]
	public Transform m_NormalPanel;

	// Token: 0x0400086C RID: 2156
	[Token(Token = "0x400086C")]
	[FieldOffset(Offset = "0x1C")]
	public Transform m_VSPanel;

	// Token: 0x0400086D RID: 2157
	[Token(Token = "0x400086D")]
	[FieldOffset(Offset = "0x20")]
	public GameObject[] m_SelectedPic;

	// Token: 0x0400086E RID: 2158
	[Token(Token = "0x400086E")]
	[FieldOffset(Offset = "0x24")]
	public Animation m_AnimNormalGrade;

	// Token: 0x0400086F RID: 2159
	[Token(Token = "0x400086F")]
	[FieldOffset(Offset = "0x28")]
	public GameObject m_RankItemTemp;

	// Token: 0x04000870 RID: 2160
	[Token(Token = "0x4000870")]
	[FieldOffset(Offset = "0x2C")]
	public Transform m_RankContent;

	// Token: 0x04000871 RID: 2161
	[Token(Token = "0x4000871")]
	[FieldOffset(Offset = "0x30")]
	public GameObject m_ScorePanel;

	// Token: 0x04000872 RID: 2162
	[Token(Token = "0x4000872")]
	[FieldOffset(Offset = "0x34")]
	public GameObject m_RankPanel;

	// Token: 0x04000873 RID: 2163
	[Token(Token = "0x4000873")]
	[FieldOffset(Offset = "0x38")]
	public Toggle NavButton1;

	// Token: 0x04000874 RID: 2164
	[Token(Token = "0x4000874")]
	[FieldOffset(Offset = "0x3C")]
	public Toggle NavButton2;

	// Token: 0x04000875 RID: 2165
	[Token(Token = "0x4000875")]
	[FieldOffset(Offset = "0x40")]
	private Text songNameText;

	// Token: 0x04000876 RID: 2166
	[Token(Token = "0x4000876")]
	[FieldOffset(Offset = "0x44")]
	private Text scoreText;

	// Token: 0x04000877 RID: 2167
	[Token(Token = "0x4000877")]
	[FieldOffset(Offset = "0x48")]
	private TextMeshProUGUI feverScoreText;

	// Token: 0x04000878 RID: 2168
	[Token(Token = "0x4000878")]
	[FieldOffset(Offset = "0x4C")]
	private Text perfectText;

	// Token: 0x04000879 RID: 2169
	[Token(Token = "0x4000879")]
	[FieldOffset(Offset = "0x50")]
	private Text goodText;

	// Token: 0x0400087A RID: 2170
	[Token(Token = "0x400087A")]
	[FieldOffset(Offset = "0x54")]
	private Text missText;

	// Token: 0x0400087B RID: 2171
	[Token(Token = "0x400087B")]
	[FieldOffset(Offset = "0x58")]
	private Text maxComboText;

	// Token: 0x0400087C RID: 2172
	[Token(Token = "0x400087C")]
	[FieldOffset(Offset = "0x5C")]
	private Text accurateText;

	// Token: 0x0400087D RID: 2173
	[Token(Token = "0x400087D")]
	[FieldOffset(Offset = "0x60")]
	private Text stableText;

	// Token: 0x0400087E RID: 2174
	[Token(Token = "0x400087E")]
	[FieldOffset(Offset = "0x64")]
	private Image gradeImg;

	// Token: 0x0400087F RID: 2175
	[Token(Token = "0x400087F")]
	[FieldOffset(Offset = "0x68")]
	private Text songNameText_VS;

	// Token: 0x04000880 RID: 2176
	[Token(Token = "0x4000880")]
	[FieldOffset(Offset = "0x6C")]
	private Text playerName_L;

	// Token: 0x04000881 RID: 2177
	[Token(Token = "0x4000881")]
	[FieldOffset(Offset = "0x70")]
	private Text scoreText_L;

	// Token: 0x04000882 RID: 2178
	[Token(Token = "0x4000882")]
	[FieldOffset(Offset = "0x74")]
	private Text perfectText_L;

	// Token: 0x04000883 RID: 2179
	[Token(Token = "0x4000883")]
	[FieldOffset(Offset = "0x78")]
	private Text goodText_L;

	// Token: 0x04000884 RID: 2180
	[Token(Token = "0x4000884")]
	[FieldOffset(Offset = "0x7C")]
	private Text missText_L;

	// Token: 0x04000885 RID: 2181
	[Token(Token = "0x4000885")]
	[FieldOffset(Offset = "0x80")]
	private Text maxComboText_L;

	// Token: 0x04000886 RID: 2182
	[Token(Token = "0x4000886")]
	[FieldOffset(Offset = "0x84")]
	private Image gradeImg_L;

	// Token: 0x04000887 RID: 2183
	[Token(Token = "0x4000887")]
	[FieldOffset(Offset = "0x88")]
	private GameObject m_WinFlag_L;

	// Token: 0x04000888 RID: 2184
	[Token(Token = "0x4000888")]
	[FieldOffset(Offset = "0x8C")]
	private Text playerName_R;

	// Token: 0x04000889 RID: 2185
	[Token(Token = "0x4000889")]
	[FieldOffset(Offset = "0x90")]
	private Text scoreText_R;

	// Token: 0x0400088A RID: 2186
	[Token(Token = "0x400088A")]
	[FieldOffset(Offset = "0x94")]
	private Text perfectText_R;

	// Token: 0x0400088B RID: 2187
	[Token(Token = "0x400088B")]
	[FieldOffset(Offset = "0x98")]
	private Text goodText_R;

	// Token: 0x0400088C RID: 2188
	[Token(Token = "0x400088C")]
	[FieldOffset(Offset = "0x9C")]
	private Text missText_R;

	// Token: 0x0400088D RID: 2189
	[Token(Token = "0x400088D")]
	[FieldOffset(Offset = "0xA0")]
	private Text maxComboText_R;

	// Token: 0x0400088E RID: 2190
	[Token(Token = "0x400088E")]
	[FieldOffset(Offset = "0xA4")]
	private Image gradeImg_R;

	// Token: 0x0400088F RID: 2191
	[Token(Token = "0x400088F")]
	[FieldOffset(Offset = "0xA8")]
	private GameObject m_WinFlag_R;

	// Token: 0x04000890 RID: 2192
	[Token(Token = "0x4000890")]
	[FieldOffset(Offset = "0xAC")]
	private int m_SongID;

	// Token: 0x04000891 RID: 2193
	[Token(Token = "0x4000891")]
	[FieldOffset(Offset = "0xB0")]
	private SettlementUI.callbackDelegate backFun;

	// Token: 0x04000892 RID: 2194
	[Token(Token = "0x4000892")]
	[FieldOffset(Offset = "0xB4")]
	private SettlementUI.callbackDelegate restartFun;

	// Token: 0x04000893 RID: 2195
	[Token(Token = "0x4000893")]
	[FieldOffset(Offset = "0x0")]
	public static SettlementUI m_Instance;

	// Token: 0x04000894 RID: 2196
	[Token(Token = "0x4000894")]
	[FieldOffset(Offset = "0xB8")]
	private Coroutine m_CoroutineHandle;

	// Token: 0x04000895 RID: 2197
	[Token(Token = "0x4000895")]
	[FieldOffset(Offset = "0xBC")]
	private System.Collections.Generic.List<GameObject> m_RankList;

	// Token: 0x04000896 RID: 2198
	[Token(Token = "0x4000896")]
	[FieldOffset(Offset = "0xC0")]
	private Color m_Color1;

	// Token: 0x04000897 RID: 2199
	[Token(Token = "0x4000897")]
	[FieldOffset(Offset = "0xD0")]
	private Color m_Color2;

	// Token: 0x04000898 RID: 2200
	[Token(Token = "0x4000898")]
	[FieldOffset(Offset = "0xE0")]
	private int m_CurSelected;

	// Token: 0x02000154 RID: 340
	// (Invoke) Token: 0x060008B8 RID: 2232
	[Token(Token = "0x2000154")]
	public delegate void callbackDelegate();
}
