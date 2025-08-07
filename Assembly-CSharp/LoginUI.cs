using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000100 RID: 256
[Token(Token = "0x2000100")]
public class LoginUI : BaseUI
{
	// Token: 0x17000086 RID: 134
	// (get) Token: 0x0600069F RID: 1695 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000086")]
	public static LoginUI Instance
	{
		[Token(Token = "0x600069F")]
		[Address(RVA = "0x27BD90", Offset = "0x27AD90", VA = "0x1027BD90")]
		get
		{
			return null;
		}
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x00002E80 File Offset: 0x00001080
	[Token(Token = "0x60006A0")]
	[Address(RVA = "0x277DA0", Offset = "0x276DA0", VA = "0x10277DA0")]
	public static bool IsPhone(string input)
	{
		return default(bool);
	}

	// Token: 0x060006A1 RID: 1697 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006A1")]
	[Address(RVA = "0x27B920", Offset = "0x27A920", VA = "0x1027B920", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006A2")]
	[Address(RVA = "0x27BA60", Offset = "0x27AA60", VA = "0x1027BA60")]
	private void OnEnable()
	{
	}

	// Token: 0x060006A3 RID: 1699 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006A3")]
	[Address(RVA = "0x27BD40", Offset = "0x27AD40", VA = "0x1027BD40")]
	public LoginUI()
	{
	}

	// Token: 0x04000630 RID: 1584
	[Token(Token = "0x4000630")]
	[FieldOffset(Offset = "0x0")]
	private static LoginUI m_Instance;

	// Token: 0x04000631 RID: 1585
	[Token(Token = "0x4000631")]
	[FieldOffset(Offset = "0x14")]
	public Button m_Mask2;

	// Token: 0x04000632 RID: 1586
	[Token(Token = "0x4000632")]
	[FieldOffset(Offset = "0x18")]
	public RectTransform m_Board;

	// Token: 0x04000633 RID: 1587
	[Token(Token = "0x4000633")]
	[FieldOffset(Offset = "0x1C")]
	public InputField m_InputMobile;

	// Token: 0x04000634 RID: 1588
	[Token(Token = "0x4000634")]
	[FieldOffset(Offset = "0x20")]
	public InputField m_InputEmail;

	// Token: 0x04000635 RID: 1589
	[Token(Token = "0x4000635")]
	[FieldOffset(Offset = "0x24")]
	public Button m_ButClose;

	// Token: 0x04000636 RID: 1590
	[Token(Token = "0x4000636")]
	[FieldOffset(Offset = "0x28")]
	public Button m_ButLogin;
}
