using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200012C RID: 300
[Token(Token = "0x200012C")]
public class MessageBox : BaseUI
{
	// Token: 0x1700009F RID: 159
	// (get) Token: 0x06000784 RID: 1924 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x1700009F")]
	public static MessageBox Instance
	{
		[Token(Token = "0x6000784")]
		[Address(RVA = "0x290D20", Offset = "0x28FD20", VA = "0x10290D20")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000785 RID: 1925 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000785")]
	[Address(RVA = "0x28FB80", Offset = "0x28EB80", VA = "0x1028FB80", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x06000786 RID: 1926 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000786")]
	[Address(RVA = "0x290720", Offset = "0x28F720", VA = "0x10290720")]
	public static void Show(string title, string des, MessageBoxType type, System.Action confirm = null, System.Action cancel = null, int fontSize = 30)
	{
	}

	// Token: 0x06000787 RID: 1927 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000787")]
	[Address(RVA = "0x290960", Offset = "0x28F960", VA = "0x10290960")]
	private void Show(MsgData msg)
	{
	}

	// Token: 0x06000788 RID: 1928 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000788")]
	[Address(RVA = "0x28FDF0", Offset = "0x28EDF0", VA = "0x1028FDF0")]
	public static void EnableShow()
	{
	}

	// Token: 0x06000789 RID: 1929 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000789")]
	[Address(RVA = "0x28FF00", Offset = "0x28EF00", VA = "0x1028FF00", Slot = "8")]
	public override void Hide()
	{
	}

	// Token: 0x0600078A RID: 1930 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600078A")]
	[Address(RVA = "0x290340", Offset = "0x28F340", VA = "0x10290340")]
	private void ReflashUI(MsgData data)
	{
	}

	// Token: 0x0600078B RID: 1931 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600078B")]
	[Address(RVA = "0x290B30", Offset = "0x28FB30", VA = "0x10290B30")]
	public void Yes()
	{
	}

	// Token: 0x0600078C RID: 1932 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600078C")]
	[Address(RVA = "0x2900E0", Offset = "0x28F0E0", VA = "0x102900E0")]
	public void No()
	{
	}

	// Token: 0x0600078D RID: 1933 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600078D")]
	[Address(RVA = "0x28FCE0", Offset = "0x28ECE0", VA = "0x1028FCE0")]
	public void Done()
	{
	}

	// Token: 0x0600078E RID: 1934 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600078E")]
	[Address(RVA = "0x2902A0", Offset = "0x28F2A0", VA = "0x102902A0")]
	public void OnSelect(int idx)
	{
	}

	// Token: 0x0600078F RID: 1935 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600078F")]
	[Address(RVA = "0x290260", Offset = "0x28F260", VA = "0x10290260", Slot = "6")]
	protected override void OnPadEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000790 RID: 1936 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000790")]
	[Address(RVA = "0x2901E0", Offset = "0x28F1E0", VA = "0x102901E0", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000791 RID: 1937 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000791")]
	[Address(RVA = "0x290CD0", Offset = "0x28FCD0", VA = "0x10290CD0")]
	public MessageBox()
	{
	}

	// Token: 0x0400072C RID: 1836
	[Token(Token = "0x400072C")]
	[FieldOffset(Offset = "0x14")]
	public GameObject m_RootYesOrNo;

	// Token: 0x0400072D RID: 1837
	[Token(Token = "0x400072D")]
	[FieldOffset(Offset = "0x18")]
	public GameObject m_RootDone;

	// Token: 0x0400072E RID: 1838
	[Token(Token = "0x400072E")]
	[FieldOffset(Offset = "0x1C")]
	public Button m_ButtonYes;

	// Token: 0x0400072F RID: 1839
	[Token(Token = "0x400072F")]
	[FieldOffset(Offset = "0x20")]
	public Button m_ButtonNo;

	// Token: 0x04000730 RID: 1840
	[Token(Token = "0x4000730")]
	[FieldOffset(Offset = "0x24")]
	public Button m_ButtonDone;

	// Token: 0x04000731 RID: 1841
	[Token(Token = "0x4000731")]
	[FieldOffset(Offset = "0x28")]
	public Image m_YesImg;

	// Token: 0x04000732 RID: 1842
	[Token(Token = "0x4000732")]
	[FieldOffset(Offset = "0x2C")]
	public Image m_NoImg;

	// Token: 0x04000733 RID: 1843
	[Token(Token = "0x4000733")]
	[FieldOffset(Offset = "0x30")]
	public Image m_DoneImg;

	// Token: 0x04000734 RID: 1844
	[Token(Token = "0x4000734")]
	[FieldOffset(Offset = "0x34")]
	public Image m_QRCode;

	// Token: 0x04000735 RID: 1845
	[Token(Token = "0x4000735")]
	[FieldOffset(Offset = "0x38")]
	public GameObject[] m_SelectedPic;

	// Token: 0x04000736 RID: 1846
	[Token(Token = "0x4000736")]
	[FieldOffset(Offset = "0x3C")]
	public Text m_TitleText;

	// Token: 0x04000737 RID: 1847
	[Token(Token = "0x4000737")]
	[FieldOffset(Offset = "0x40")]
	public Text m_DesText;

	// Token: 0x04000738 RID: 1848
	[Token(Token = "0x4000738")]
	[FieldOffset(Offset = "0x44")]
	public Text m_DesText2;

	// Token: 0x04000739 RID: 1849
	[Token(Token = "0x4000739")]
	[FieldOffset(Offset = "0x48")]
	private MessageBoxType m_CurType;

	// Token: 0x0400073A RID: 1850
	[Token(Token = "0x400073A")]
	[FieldOffset(Offset = "0x0")]
	private static System.Collections.Generic.List<MsgData> m_MessageList;

	// Token: 0x0400073B RID: 1851
	[Token(Token = "0x400073B")]
	[FieldOffset(Offset = "0x4")]
	private static bool isEnableShow;

	// Token: 0x0400073C RID: 1852
	[Token(Token = "0x400073C")]
	[FieldOffset(Offset = "0x8")]
	private static MessageBox m_Instance;

	// Token: 0x0400073D RID: 1853
	[Token(Token = "0x400073D")]
	[FieldOffset(Offset = "0x4C")]
	private int curSelected;
}
