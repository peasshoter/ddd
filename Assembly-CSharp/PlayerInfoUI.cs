using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000101 RID: 257
[Token(Token = "0x2000101")]
public class PlayerInfoUI : BaseUI
{
	// Token: 0x17000087 RID: 135
	// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000087")]
	public static PlayerInfoUI Instance
	{
		[Token(Token = "0x60006A8")]
		[Address(RVA = "0x27E8F0", Offset = "0x27D8F0", VA = "0x1027E8F0")]
		get
		{
			return null;
		}
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x00002E98 File Offset: 0x00001098
	[Token(Token = "0x60006A9")]
	[Address(RVA = "0x277D70", Offset = "0x276D70", VA = "0x10277D70")]
	public static bool IsCoupon(string input)
	{
		return default(bool);
	}

	// Token: 0x060006AA RID: 1706 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006AA")]
	[Address(RVA = "0x27C4E0", Offset = "0x27B4E0", VA = "0x1027C4E0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x060006AB RID: 1707 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006AB")]
	[Address(RVA = "0x27DE40", Offset = "0x27CE40", VA = "0x1027DE40", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x060006AC RID: 1708 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006AC")]
	[Address(RVA = "0x27CEE0", Offset = "0x27BEE0", VA = "0x1027CEE0")]
	public void RefreshInfo()
	{
	}

	// Token: 0x060006AD RID: 1709 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006AD")]
	[Address(RVA = "0x27CDE0", Offset = "0x27BDE0", VA = "0x1027CDE0", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice device, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060006AE RID: 1710 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006AE")]
	[Address(RVA = "0x27E8A0", Offset = "0x27D8A0", VA = "0x1027E8A0")]
	public PlayerInfoUI()
	{
	}

	// Token: 0x04000637 RID: 1591
	[Token(Token = "0x4000637")]
	[FieldOffset(Offset = "0x0")]
	private static PlayerInfoUI m_Instance;

	// Token: 0x04000638 RID: 1592
	[Token(Token = "0x4000638")]
	[FieldOffset(Offset = "0x14")]
	public Button m_Mask;

	// Token: 0x04000639 RID: 1593
	[Token(Token = "0x4000639")]
	[FieldOffset(Offset = "0x18")]
	public GameObject m_BlockchainRoot;

	// Token: 0x0400063A RID: 1594
	[Token(Token = "0x400063A")]
	[FieldOffset(Offset = "0x1C")]
	public GameObject m_VipInfoRoot;

	// Token: 0x0400063B RID: 1595
	[Token(Token = "0x400063B")]
	[FieldOffset(Offset = "0x20")]
	public GameObject m_BlockchainActiveRoot;

	// Token: 0x0400063C RID: 1596
	[Token(Token = "0x400063C")]
	[FieldOffset(Offset = "0x24")]
	public Withdraw m_WithdrawRoot;

	// Token: 0x0400063D RID: 1597
	[Token(Token = "0x400063D")]
	[FieldOffset(Offset = "0x28")]
	public InputField m_InputNickname;

	// Token: 0x0400063E RID: 1598
	[Token(Token = "0x400063E")]
	[FieldOffset(Offset = "0x2C")]
	public Button m_ButNicknameConfirm;

	// Token: 0x0400063F RID: 1599
	[Token(Token = "0x400063F")]
	[FieldOffset(Offset = "0x30")]
	public Button m_ButLogout;

	// Token: 0x04000640 RID: 1600
	[Token(Token = "0x4000640")]
	[FieldOffset(Offset = "0x34")]
	public Button m_ButShowActive;

	// Token: 0x04000641 RID: 1601
	[Token(Token = "0x4000641")]
	[FieldOffset(Offset = "0x38")]
	public Button m_ButBCHelp;

	// Token: 0x04000642 RID: 1602
	[Token(Token = "0x4000642")]
	[FieldOffset(Offset = "0x3C")]
	public Button m_ButVIP;

	// Token: 0x04000643 RID: 1603
	[Token(Token = "0x4000643")]
	[FieldOffset(Offset = "0x40")]
	public Button m_DeleteAccount;

	// Token: 0x04000644 RID: 1604
	[Token(Token = "0x4000644")]
	[FieldOffset(Offset = "0x44")]
	public Button m_ButClose;

	// Token: 0x04000645 RID: 1605
	[Token(Token = "0x4000645")]
	[FieldOffset(Offset = "0x48")]
	public Text m_VipText;

	// Token: 0x04000646 RID: 1606
	[Token(Token = "0x4000646")]
	[FieldOffset(Offset = "0x4C")]
	public Image m_vipImg;

	// Token: 0x04000647 RID: 1607
	[Token(Token = "0x4000647")]
	[FieldOffset(Offset = "0x50")]
	public GameObject m_ActiveVipNow;

	// Token: 0x04000648 RID: 1608
	[Token(Token = "0x4000648")]
	[FieldOffset(Offset = "0x54")]
	public GameObject m_DiamondRoot;

	// Token: 0x04000649 RID: 1609
	[Token(Token = "0x4000649")]
	[FieldOffset(Offset = "0x58")]
	public Text m_GoldNum;

	// Token: 0x0400064A RID: 1610
	[Token(Token = "0x400064A")]
	[FieldOffset(Offset = "0x5C")]
	public Text m_DiamondNum;

	// Token: 0x0400064B RID: 1611
	[Token(Token = "0x400064B")]
	[FieldOffset(Offset = "0x60")]
	public Text m_CoinNum;

	// Token: 0x0400064C RID: 1612
	[Token(Token = "0x400064C")]
	[FieldOffset(Offset = "0x64")]
	public Text m_LevelText;

	// Token: 0x0400064D RID: 1613
	[Token(Token = "0x400064D")]
	[FieldOffset(Offset = "0x68")]
	public Text m_ExpText;

	// Token: 0x0400064E RID: 1614
	[Token(Token = "0x400064E")]
	[FieldOffset(Offset = "0x6C")]
	public Image m_LevelProgress;

	// Token: 0x0400064F RID: 1615
	[Token(Token = "0x400064F")]
	[FieldOffset(Offset = "0x70")]
	public Button m_AddGold;

	// Token: 0x04000650 RID: 1616
	[Token(Token = "0x4000650")]
	[FieldOffset(Offset = "0x74")]
	public Text[] m_PlayerGrade;

	// Token: 0x04000651 RID: 1617
	[Token(Token = "0x4000651")]
	[FieldOffset(Offset = "0x78")]
	public Text m_MyAddress;

	// Token: 0x04000652 RID: 1618
	[Token(Token = "0x4000652")]
	[FieldOffset(Offset = "0x7C")]
	public Text m_AccountStateText;

	// Token: 0x04000653 RID: 1619
	[Token(Token = "0x4000653")]
	[FieldOffset(Offset = "0x80")]
	public Text m_TodayEarnText;

	// Token: 0x04000654 RID: 1620
	[Token(Token = "0x4000654")]
	[FieldOffset(Offset = "0x84")]
	public Text m_AdditionTxt;

	// Token: 0x04000655 RID: 1621
	[Token(Token = "0x4000655")]
	[FieldOffset(Offset = "0x88")]
	public Button m_ButWithdraw;

	// Token: 0x04000656 RID: 1622
	[Token(Token = "0x4000656")]
	[FieldOffset(Offset = "0x8C")]
	public Button m_CopyAddress;

	// Token: 0x04000657 RID: 1623
	[Token(Token = "0x4000657")]
	[FieldOffset(Offset = "0x90")]
	public Button m_ContractAddress;

	// Token: 0x04000658 RID: 1624
	[Token(Token = "0x4000658")]
	[FieldOffset(Offset = "0x94")]
	public GameObject m_AppleReview;

	// Token: 0x04000659 RID: 1625
	[Token(Token = "0x4000659")]
	[FieldOffset(Offset = "0x98")]
	public Text m_MobileInfo;

	// Token: 0x0400065A RID: 1626
	[Token(Token = "0x400065A")]
	[FieldOffset(Offset = "0x9C")]
	public InputField coupon;

	// Token: 0x0400065B RID: 1627
	[Token(Token = "0x400065B")]
	[FieldOffset(Offset = "0xA0")]
	public Button btnBindCoupon;

	// Token: 0x0400065C RID: 1628
	[Token(Token = "0x400065C")]
	[FieldOffset(Offset = "0xA4")]
	private FilterHelper filter;
}
