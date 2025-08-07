using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000135 RID: 309
[Token(Token = "0x2000135")]
public class PlayCtrlUI : BaseUI
{
	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x060007B2 RID: 1970 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000A3")]
	public static PlayCtrlUI Instance
	{
		[Token(Token = "0x60007B2")]
		[Address(RVA = "0x298440", Offset = "0x297440", VA = "0x10298440")]
		get
		{
			return null;
		}
	}

	// Token: 0x060007B3 RID: 1971 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007B3")]
	[Address(RVA = "0x294E50", Offset = "0x293E50", VA = "0x10294E50", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060007B4 RID: 1972 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007B4")]
	[Address(RVA = "0x292D90", Offset = "0x291D90", VA = "0x10292D90", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x060007B5 RID: 1973 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007B5")]
	[Address(RVA = "0x293A60", Offset = "0x292A60", VA = "0x10293A60")]
	public void BgAlphaChanged(float t)
	{
	}

	// Token: 0x060007B6 RID: 1974 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007B6")]
	[Address(RVA = "0x293B00", Offset = "0x292B00", VA = "0x10293B00")]
	private void FixedUpdate()
	{
	}

	// Token: 0x060007B7 RID: 1975 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007B7")]
	[Address(RVA = "0x2975A0", Offset = "0x2965A0", VA = "0x102975A0", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x060007B8 RID: 1976 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007B8")]
	[Address(RVA = "0x294260", Offset = "0x293260", VA = "0x10294260", Slot = "8")]
	public override void Hide()
	{
	}

	// Token: 0x060007B9 RID: 1977 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007B9")]
	[Address(RVA = "0x296BF0", Offset = "0x295BF0", VA = "0x10296BF0")]
	public void Refresh()
	{
	}

	// Token: 0x060007BA RID: 1978 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007BA")]
	[Address(RVA = "0x296960", Offset = "0x295960", VA = "0x10296960")]
	public void RefreshPlayerData()
	{
	}

	// Token: 0x060007BB RID: 1979 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007BB")]
	[Address(RVA = "0x297000", Offset = "0x296000", VA = "0x10297000")]
	private void SelectedFun(int index)
	{
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007BC")]
	[Address(RVA = "0x294340", Offset = "0x293340", VA = "0x10294340")]
	private void MoveSelectedFun(int dir)
	{
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007BD")]
	[Address(RVA = "0x2961F0", Offset = "0x2951F0", VA = "0x102961F0")]
	private void OnShowCtrl()
	{
	}

	// Token: 0x060007BE RID: 1982 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007BE")]
	[Address(RVA = "0x2945A0", Offset = "0x2935A0", VA = "0x102945A0")]
	public void OnBack()
	{
	}

	// Token: 0x060007BF RID: 1983 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007BF")]
	[Address(RVA = "0x294D20", Offset = "0x293D20", VA = "0x10294D20")]
	public void OnGamePlayButton()
	{
	}

	// Token: 0x060007C0 RID: 1984 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007C0")]
	[Address(RVA = "0x294C90", Offset = "0x293C90", VA = "0x10294C90")]
	public void OnGamePauseButton()
	{
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007C1")]
	[Address(RVA = "0x294E00", Offset = "0x293E00", VA = "0x10294E00")]
	public void OnGameStopButton()
	{
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007C2")]
	[Address(RVA = "0x296880", Offset = "0x295880", VA = "0x10296880")]
	public void RefreshButtonStatus(GameState state)
	{
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007C3")]
	[Address(RVA = "0x2964B0", Offset = "0x2954B0", VA = "0x102964B0")]
	public void OnSpeedMinus()
	{
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007C4")]
	[Address(RVA = "0x2965D0", Offset = "0x2955D0", VA = "0x102965D0")]
	public void OnSpeedPlus()
	{
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007C5")]
	[Address(RVA = "0x295C20", Offset = "0x294C20", VA = "0x10295C20")]
	public void OnScrollSpeed(int add)
	{
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007C6")]
	[Address(RVA = "0x294480", Offset = "0x293480", VA = "0x10294480")]
	public void OnAddBgmOffset(int offset)
	{
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007C7")]
	[Address(RVA = "0x298310", Offset = "0x297310", VA = "0x10298310")]
	public void VolumeChanged(float t)
	{
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007C8")]
	[Address(RVA = "0x2974F0", Offset = "0x2964F0", VA = "0x102974F0")]
	public void SetVolume(float t)
	{
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007C9")]
	[Address(RVA = "0x2947D0", Offset = "0x2937D0", VA = "0x102947D0")]
	public void OnBlind()
	{
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007CA")]
	[Address(RVA = "0x296440", Offset = "0x295440", VA = "0x10296440")]
	public void OnSolo()
	{
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007CB")]
	[Address(RVA = "0x294790", Offset = "0x293790", VA = "0x10294790")]
	public void OnBgmMute()
	{
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007CC")]
	[Address(RVA = "0x295890", Offset = "0x294890", VA = "0x10295890")]
	public void OnMute()
	{
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007CD")]
	[Address(RVA = "0x295820", Offset = "0x294820", VA = "0x10295820")]
	public void OnMetronome()
	{
	}

	// Token: 0x060007CE RID: 1998 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007CE")]
	[Address(RVA = "0x295BB0", Offset = "0x294BB0", VA = "0x10295BB0")]
	public void OnPointer()
	{
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007CF")]
	[Address(RVA = "0x295D30", Offset = "0x294D30", VA = "0x10295D30")]
	public void OnSelectSection()
	{
	}

	// Token: 0x060007D0 RID: 2000 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007D0")]
	[Address(RVA = "0x294520", Offset = "0x293520", VA = "0x10294520")]
	public void OnAutoPlay()
	{
	}

	// Token: 0x060007D1 RID: 2001 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007D1")]
	[Address(RVA = "0x294C00", Offset = "0x293C00", VA = "0x10294C00")]
	public void OnFlip()
	{
	}

	// Token: 0x060007D2 RID: 2002 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007D2")]
	[Address(RVA = "0x2967B0", Offset = "0x2957B0", VA = "0x102967B0")]
	public void OnWriting()
	{
	}

	// Token: 0x060007D3 RID: 2003 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007D3")]
	[Address(RVA = "0x294430", Offset = "0x293430", VA = "0x10294430")]
	public void On3D()
	{
	}

	// Token: 0x060007D4 RID: 2004 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007D4")]
	[Address(RVA = "0x294A00", Offset = "0x293A00", VA = "0x10294A00")]
	public void OnChangeViewMode()
	{
	}

	// Token: 0x060007D5 RID: 2005 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007D5")]
	[Address(RVA = "0x295920", Offset = "0x294920", VA = "0x10295920")]
	public void OnOpenAB()
	{
	}

	// Token: 0x060007D6 RID: 2006 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007D6")]
	[Address(RVA = "0x2971A0", Offset = "0x2961A0", VA = "0x102971A0")]
	public void SetViewModeButton(GameViewMode mode)
	{
	}

	// Token: 0x060007D7 RID: 2007 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007D7")]
	[Address(RVA = "0x2970B0", Offset = "0x2960B0", VA = "0x102970B0")]
	private void SetButtonState(Button btn, bool isActive)
	{
	}

	// Token: 0x060007D8 RID: 2008 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007D8")]
	[Address(RVA = "0x2960E0", Offset = "0x2950E0", VA = "0x102960E0")]
	public void OnSetPKScore(int score, bool left)
	{
	}

	// Token: 0x060007D9 RID: 2009 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007D9")]
	[Address(RVA = "0x296010", Offset = "0x295010", VA = "0x10296010")]
	public void OnSetPKCombo(int combo, bool left)
	{
	}

	// Token: 0x060007DA RID: 2010 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007DA")]
	[Address(RVA = "0x295DA0", Offset = "0x294DA0", VA = "0x10295DA0")]
	public void OnSetComboNum(int combo)
	{
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007DB")]
	[Address(RVA = "0x296170", Offset = "0x295170", VA = "0x10296170")]
	public void OnSetScoreNum(int score)
	{
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007DC")]
	[Address(RVA = "0x295EF0", Offset = "0x294EF0", VA = "0x10295EF0")]
	public void OnSetFeverScoreNum(int feverScore, bool isFever)
	{
	}

	// Token: 0x060007DD RID: 2013 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007DD")]
	[Address(RVA = "0x296130", Offset = "0x295130", VA = "0x10296130")]
	public void OnSetPowerProgress(float power)
	{
	}

	// Token: 0x060007DE RID: 2014 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007DE")]
	[Address(RVA = "0x2966F0", Offset = "0x2956F0", VA = "0x102966F0")]
	public void OnStopPowerProgressLight()
	{
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007DF")]
	[Address(RVA = "0x294BD0", Offset = "0x293BD0", VA = "0x10294BD0")]
	public void OnClickPowerProgressLight()
	{
	}

	// Token: 0x060007E0 RID: 2016 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007E0")]
	[Address(RVA = "0x297170", Offset = "0x296170", VA = "0x10297170")]
	public void SetDebugInfo(string str)
	{
	}

	// Token: 0x060007E1 RID: 2017 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60007E1")]
	[Address(RVA = "0x298390", Offset = "0x297390", VA = "0x10298390")]
	public PlayCtrlUI()
	{
	}

	// Token: 0x04000761 RID: 1889
	[Token(Token = "0x4000761")]
	[FieldOffset(Offset = "0x0")]
	private static PlayCtrlUI m_Instance;

	// Token: 0x04000762 RID: 1890
	[Token(Token = "0x4000762")]
	[FieldOffset(Offset = "0x4")]
	public static GameRun m_Run;

	// Token: 0x04000763 RID: 1891
	[Token(Token = "0x4000763")]
	[FieldOffset(Offset = "0x14")]
	public PlayCtrlUITouchFlag m_FingerTouchFlag;

	// Token: 0x04000764 RID: 1892
	[Token(Token = "0x4000764")]
	[FieldOffset(Offset = "0x18")]
	public GameObject m_VSRoot;

	// Token: 0x04000765 RID: 1893
	[Token(Token = "0x4000765")]
	[FieldOffset(Offset = "0x1C")]
	public GameObject m_PlayerDataRoot;

	// Token: 0x04000766 RID: 1894
	[Token(Token = "0x4000766")]
	[FieldOffset(Offset = "0x20")]
	public GameObject m_RightMovePanel;

	// Token: 0x04000767 RID: 1895
	[Token(Token = "0x4000767")]
	[FieldOffset(Offset = "0x24")]
	public GameObject m_RuntimeInfo;

	// Token: 0x04000768 RID: 1896
	[Token(Token = "0x4000768")]
	[FieldOffset(Offset = "0x28")]
	public Text m_LeftName;

	// Token: 0x04000769 RID: 1897
	[Token(Token = "0x4000769")]
	[FieldOffset(Offset = "0x2C")]
	public Text m_RightName;

	// Token: 0x0400076A RID: 1898
	[Token(Token = "0x400076A")]
	[FieldOffset(Offset = "0x30")]
	public TextMeshProUGUI m_LeftScore;

	// Token: 0x0400076B RID: 1899
	[Token(Token = "0x400076B")]
	[FieldOffset(Offset = "0x34")]
	public TextMeshProUGUI m_RightScore;

	// Token: 0x0400076C RID: 1900
	[Token(Token = "0x400076C")]
	[FieldOffset(Offset = "0x38")]
	public TextMeshProUGUI m_LeftComboNum;

	// Token: 0x0400076D RID: 1901
	[Token(Token = "0x400076D")]
	[FieldOffset(Offset = "0x3C")]
	public TextMeshProUGUI m_RightComboNum;

	// Token: 0x0400076E RID: 1902
	[Token(Token = "0x400076E")]
	[FieldOffset(Offset = "0x40")]
	public Text m_SongName;

	// Token: 0x0400076F RID: 1903
	[Token(Token = "0x400076F")]
	[FieldOffset(Offset = "0x44")]
	public RectTransform m_SelectBG;

	// Token: 0x04000770 RID: 1904
	[Token(Token = "0x4000770")]
	[FieldOffset(Offset = "0x48")]
	public RectTransform[] m_FunctionGroup;

	// Token: 0x04000771 RID: 1905
	[Token(Token = "0x4000771")]
	[FieldOffset(Offset = "0x4C")]
	public Text m_DebugInfo;

	// Token: 0x04000772 RID: 1906
	[Token(Token = "0x4000772")]
	[FieldOffset(Offset = "0x50")]
	public Text m_InfoText;

	// Token: 0x04000773 RID: 1907
	[Token(Token = "0x4000773")]
	[FieldOffset(Offset = "0x54")]
	public Button btn_Return;

	// Token: 0x04000774 RID: 1908
	[Token(Token = "0x4000774")]
	[FieldOffset(Offset = "0x58")]
	public Button btn_Play;

	// Token: 0x04000775 RID: 1909
	[Token(Token = "0x4000775")]
	[FieldOffset(Offset = "0x5C")]
	public Button btn_Pause;

	// Token: 0x04000776 RID: 1910
	[Token(Token = "0x4000776")]
	[FieldOffset(Offset = "0x60")]
	public Button btn_Stop;

	// Token: 0x04000777 RID: 1911
	[Token(Token = "0x4000777")]
	[FieldOffset(Offset = "0x64")]
	public Button btn_OffsetPlus;

	// Token: 0x04000778 RID: 1912
	[Token(Token = "0x4000778")]
	[FieldOffset(Offset = "0x68")]
	public Button btn_OffsetMinus;

	// Token: 0x04000779 RID: 1913
	[Token(Token = "0x4000779")]
	[FieldOffset(Offset = "0x6C")]
	public Text txtBgmOffset;

	// Token: 0x0400077A RID: 1914
	[Token(Token = "0x400077A")]
	[FieldOffset(Offset = "0x70")]
	public Button btn_GameSpeedPlus;

	// Token: 0x0400077B RID: 1915
	[Token(Token = "0x400077B")]
	[FieldOffset(Offset = "0x74")]
	public Button btn_GameSpeedMinus;

	// Token: 0x0400077C RID: 1916
	[Token(Token = "0x400077C")]
	[FieldOffset(Offset = "0x78")]
	public Text txtGameSpeed;

	// Token: 0x0400077D RID: 1917
	[Token(Token = "0x400077D")]
	[FieldOffset(Offset = "0x7C")]
	public Button btn_ScrollPlus;

	// Token: 0x0400077E RID: 1918
	[Token(Token = "0x400077E")]
	[FieldOffset(Offset = "0x80")]
	public Button btn_ScrollMinus;

	// Token: 0x0400077F RID: 1919
	[Token(Token = "0x400077F")]
	[FieldOffset(Offset = "0x84")]
	public Text txtScrollSpeed;

	// Token: 0x04000780 RID: 1920
	[Token(Token = "0x4000780")]
	[FieldOffset(Offset = "0x88")]
	public Slider sli_Volume;

	// Token: 0x04000781 RID: 1921
	[Token(Token = "0x4000781")]
	[FieldOffset(Offset = "0x8C")]
	public Button btn_blind;

	// Token: 0x04000782 RID: 1922
	[Token(Token = "0x4000782")]
	[FieldOffset(Offset = "0x90")]
	public Button btn_Solo;

	// Token: 0x04000783 RID: 1923
	[Token(Token = "0x4000783")]
	[FieldOffset(Offset = "0x94")]
	public Button btn_Mute;

	// Token: 0x04000784 RID: 1924
	[Token(Token = "0x4000784")]
	[FieldOffset(Offset = "0x98")]
	public Button btn_Metronome;

	// Token: 0x04000785 RID: 1925
	[Token(Token = "0x4000785")]
	[FieldOffset(Offset = "0x9C")]
	public Button btn_Pointer;

	// Token: 0x04000786 RID: 1926
	[Token(Token = "0x4000786")]
	[FieldOffset(Offset = "0xA0")]
	public Button btn_ChangeMode;

	// Token: 0x04000787 RID: 1927
	[Token(Token = "0x4000787")]
	[FieldOffset(Offset = "0xA4")]
	public Button btn_ABChange;

	// Token: 0x04000788 RID: 1928
	[Token(Token = "0x4000788")]
	[FieldOffset(Offset = "0xA8")]
	public Button btn_AutoPlay;

	// Token: 0x04000789 RID: 1929
	[Token(Token = "0x4000789")]
	[FieldOffset(Offset = "0xAC")]
	public Button btn_ShowCtrl;

	// Token: 0x0400078A RID: 1930
	[Token(Token = "0x400078A")]
	[FieldOffset(Offset = "0xB0")]
	public Button btn_Writing;

	// Token: 0x0400078B RID: 1931
	[Token(Token = "0x400078B")]
	[FieldOffset(Offset = "0xB4")]
	public Button btn_StaffLeft;

	// Token: 0x0400078C RID: 1932
	[Token(Token = "0x400078C")]
	[FieldOffset(Offset = "0xB8")]
	public Button btn_StaffRight;

	// Token: 0x0400078D RID: 1933
	[Token(Token = "0x400078D")]
	[FieldOffset(Offset = "0xBC")]
	public RectTransform m_PowerRoot;

	// Token: 0x0400078E RID: 1934
	[Token(Token = "0x400078E")]
	[FieldOffset(Offset = "0xC0")]
	public Image m_PowerProgress;

	// Token: 0x0400078F RID: 1935
	[Token(Token = "0x400078F")]
	[FieldOffset(Offset = "0xC4")]
	public Animation m_PowerLight;

	// Token: 0x04000790 RID: 1936
	[Token(Token = "0x4000790")]
	[FieldOffset(Offset = "0xC8")]
	public Sprite[] m_HeadImages;

	// Token: 0x04000791 RID: 1937
	[Token(Token = "0x4000791")]
	[FieldOffset(Offset = "0xCC")]
	public Slider m_BgAlphaSlider;

	// Token: 0x04000792 RID: 1938
	[Token(Token = "0x4000792")]
	[FieldOffset(Offset = "0xD0")]
	private float m_ShowCtrlTimer;

	// Token: 0x04000793 RID: 1939
	[Token(Token = "0x4000793")]
	[FieldOffset(Offset = "0xD4")]
	private float m_RefreshPlayerDataTimer;

	// Token: 0x04000794 RID: 1940
	[Token(Token = "0x4000794")]
	[FieldOffset(Offset = "0xD8")]
	private int m_CurrentSelectedFun;

	// Token: 0x04000795 RID: 1941
	[Token(Token = "0x4000795")]
	[FieldOffset(Offset = "0xDC")]
	private bool[] SaMactive;

	// Token: 0x04000796 RID: 1942
	[Token(Token = "0x4000796")]
	[FieldOffset(Offset = "0xE0")]
	public bool m_IsShow;

	// Token: 0x04000797 RID: 1943
	[Token(Token = "0x4000797")]
	[FieldOffset(Offset = "0xE4")]
	private System.Collections.Generic.List<GameObject> m_PlayerDataObj;

	// Token: 0x04000798 RID: 1944
	[Token(Token = "0x4000798")]
	[FieldOffset(Offset = "0xE8")]
	private float effectVolume;

	// Token: 0x04000799 RID: 1945
	[Token(Token = "0x4000799")]
	[FieldOffset(Offset = "0xEC")]
	private float musicVolume;

	// Token: 0x0400079A RID: 1946
	[Token(Token = "0x400079A")]
	[FieldOffset(Offset = "0xF0")]
	private GameViewMode oirgGameViewMode;

	// Token: 0x0400079B RID: 1947
	[Token(Token = "0x400079B")]
	[FieldOffset(Offset = "0xF4")]
	public GameObject m_ComboRoot;

	// Token: 0x0400079C RID: 1948
	[Token(Token = "0x400079C")]
	[FieldOffset(Offset = "0xF8")]
	public TextMeshProUGUI m_ComboNum;

	// Token: 0x0400079D RID: 1949
	[Token(Token = "0x400079D")]
	[FieldOffset(Offset = "0xFC")]
	public TextMeshProUGUI m_ScoreNum;

	// Token: 0x0400079E RID: 1950
	[Token(Token = "0x400079E")]
	[FieldOffset(Offset = "0x100")]
	public TextMeshProUGUI m_FeverScoreNum;

	// Token: 0x0400079F RID: 1951
	[Token(Token = "0x400079F")]
	[FieldOffset(Offset = "0x104")]
	public TextMeshProUGUI m_Combo;

	// Token: 0x040007A0 RID: 1952
	[Token(Token = "0x40007A0")]
	[FieldOffset(Offset = "0x108")]
	private bool m_IsComboShow;

	// Token: 0x040007A1 RID: 1953
	[Token(Token = "0x40007A1")]
	[FieldOffset(Offset = "0x10C")]
	private float m_ComboTimer;
}
