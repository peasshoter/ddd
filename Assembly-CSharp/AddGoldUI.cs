using System;
using Il2CppDummyDll;
using UnityEngine.UI;

// Token: 0x02000107 RID: 263
[Token(Token = "0x2000107")]
public class AddGoldUI : BaseUI
{
	// Token: 0x17000088 RID: 136
	// (get) Token: 0x060006D0 RID: 1744 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000088")]
	public static AddGoldUI Instance
	{
		[Token(Token = "0x60006D0")]
		[Address(RVA = "0x2745F0", Offset = "0x2735F0", VA = "0x102745F0")]
		get
		{
			return null;
		}
	}

	// Token: 0x060006D1 RID: 1745 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006D1")]
	[Address(RVA = "0x273B80", Offset = "0x272B80", VA = "0x10273B80", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x060006D2 RID: 1746 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006D2")]
	[Address(RVA = "0x273DB0", Offset = "0x272DB0", VA = "0x10273DB0", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x060006D3 RID: 1747 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006D3")]
	[Address(RVA = "0x2745A0", Offset = "0x2735A0", VA = "0x102745A0")]
	public AddGoldUI()
	{
	}

	// Token: 0x04000672 RID: 1650
	[Token(Token = "0x4000672")]
	[FieldOffset(Offset = "0x0")]
	private static AddGoldUI m_Instance;

	// Token: 0x04000673 RID: 1651
	[Token(Token = "0x4000673")]
	[FieldOffset(Offset = "0x14")]
	public Button btnExchange;

	// Token: 0x04000674 RID: 1652
	[Token(Token = "0x4000674")]
	[FieldOffset(Offset = "0x18")]
	public Button btnAdd;

	// Token: 0x04000675 RID: 1653
	[Token(Token = "0x4000675")]
	[FieldOffset(Offset = "0x1C")]
	public Button btnSub;

	// Token: 0x04000676 RID: 1654
	[Token(Token = "0x4000676")]
	[FieldOffset(Offset = "0x20")]
	public Button btnClose;

	// Token: 0x04000677 RID: 1655
	[Token(Token = "0x4000677")]
	[FieldOffset(Offset = "0x24")]
	public Button btnHelp;

	// Token: 0x04000678 RID: 1656
	[Token(Token = "0x4000678")]
	[FieldOffset(Offset = "0x28")]
	public InputField inputDiamonds;

	// Token: 0x04000679 RID: 1657
	[Token(Token = "0x4000679")]
	[FieldOffset(Offset = "0x2C")]
	public Text m_GetGoldNumberText;

	// Token: 0x0400067A RID: 1658
	[Token(Token = "0x400067A")]
	[FieldOffset(Offset = "0x30")]
	public Text m_ExchangeRateText;

	// Token: 0x0400067B RID: 1659
	[Token(Token = "0x400067B")]
	[FieldOffset(Offset = "0x4")]
	public static IntCrypto exchangeGoldRate;
}
