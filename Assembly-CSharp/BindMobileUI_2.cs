using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000108 RID: 264
[Token(Token = "0x2000108")]
public class BindMobileUI_2 : BaseUI
{
	// Token: 0x17000089 RID: 137
	// (get) Token: 0x060006DA RID: 1754 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000089")]
	public static BindMobileUI_2 Instance
	{
		[Token(Token = "0x60006DA")]
		[Address(RVA = "0x279260", Offset = "0x278260", VA = "0x10279260")]
		get
		{
			return null;
		}
	}

	// Token: 0x060006DB RID: 1755 RVA: 0x00002EC8 File Offset: 0x000010C8
	[Token(Token = "0x60006DB")]
	[Address(RVA = "0x277DA0", Offset = "0x276DA0", VA = "0x10277DA0")]
	public static bool IsPhone(string input)
	{
		return default(bool);
	}

	// Token: 0x060006DC RID: 1756 RVA: 0x00002EE0 File Offset: 0x000010E0
	[Token(Token = "0x60006DC")]
	[Address(RVA = "0x277D70", Offset = "0x276D70", VA = "0x10277D70")]
	public static bool IsCoupon(string input)
	{
		return default(bool);
	}

	// Token: 0x060006DD RID: 1757 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006DD")]
	[Address(RVA = "0x276BB0", Offset = "0x275BB0", VA = "0x10276BB0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x060006DE RID: 1758 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006DE")]
	[Address(RVA = "0x277490", Offset = "0x276490", VA = "0x10277490")]
	public void CreateGoodsItem(System.Collections.Generic.Dictionary<string, Goods> m_Goods)
	{
	}

	// Token: 0x060006DF RID: 1759 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006DF")]
	[Address(RVA = "0x277970", Offset = "0x276970", VA = "0x10277970")]
	private void GenerateQRCode(string goodsID, string price)
	{
	}

	// Token: 0x060006E0 RID: 1760 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006E0")]
	[Address(RVA = "0x277330", Offset = "0x276330", VA = "0x10277330")]
	public void CheckPayResult()
	{
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006E1")]
	[Address(RVA = "0x278060", Offset = "0x277060", VA = "0x10278060")]
	public void ReflashQRCode()
	{
	}

	// Token: 0x060006E2 RID: 1762 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006E2")]
	[Address(RVA = "0x278160", Offset = "0x277160", VA = "0x10278160")]
	public void Reflash()
	{
	}

	// Token: 0x060006E3 RID: 1763 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006E3")]
	[Address(RVA = "0x277E00", Offset = "0x276E00", VA = "0x10277E00")]
	public void ReflashGood(string goodsID)
	{
	}

	// Token: 0x060006E4 RID: 1764 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006E4")]
	[Address(RVA = "0x2788D0", Offset = "0x2778D0", VA = "0x102788D0", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006E5")]
	[Address(RVA = "0x277DD0", Offset = "0x276DD0", VA = "0x10277DD0", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060006E6 RID: 1766 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60006E6")]
	[Address(RVA = "0x279180", Offset = "0x278180", VA = "0x10279180")]
	public BindMobileUI_2()
	{
	}

	// Token: 0x0400067C RID: 1660
	[Token(Token = "0x400067C")]
	[FieldOffset(Offset = "0x0")]
	private static BindMobileUI_2 m_Instance;

	// Token: 0x0400067D RID: 1661
	[Token(Token = "0x400067D")]
	[FieldOffset(Offset = "0x14")]
	public RectTransform m_Board;

	// Token: 0x0400067E RID: 1662
	[Token(Token = "0x400067E")]
	[FieldOffset(Offset = "0x18")]
	public Text m_Title;

	// Token: 0x0400067F RID: 1663
	[Token(Token = "0x400067F")]
	[FieldOffset(Offset = "0x1C")]
	public LanguageUIText m_Serial;

	// Token: 0x04000680 RID: 1664
	[Token(Token = "0x4000680")]
	[FieldOffset(Offset = "0x20")]
	public LanguageUIText m_ActivateSerial;

	// Token: 0x04000681 RID: 1665
	[Token(Token = "0x4000681")]
	[FieldOffset(Offset = "0x24")]
	public LanguageUIText m_PurchaseTitle;

	// Token: 0x04000682 RID: 1666
	[Token(Token = "0x4000682")]
	[FieldOffset(Offset = "0x28")]
	public Button btnQRCodeMask1;

	// Token: 0x04000683 RID: 1667
	[Token(Token = "0x4000683")]
	[FieldOffset(Offset = "0x2C")]
	public Button btnQRCodeMask2;

	// Token: 0x04000684 RID: 1668
	[Token(Token = "0x4000684")]
	[FieldOffset(Offset = "0x30")]
	public Button btnBindCoupon;

	// Token: 0x04000685 RID: 1669
	[Token(Token = "0x4000685")]
	[FieldOffset(Offset = "0x34")]
	public Button btnLoginGameCenter;

	// Token: 0x04000686 RID: 1670
	[Token(Token = "0x4000686")]
	[FieldOffset(Offset = "0x38")]
	public Button btnClose;

	// Token: 0x04000687 RID: 1671
	[Token(Token = "0x4000687")]
	[FieldOffset(Offset = "0x3C")]
	public Button btnRestore;

	// Token: 0x04000688 RID: 1672
	[Token(Token = "0x4000688")]
	[FieldOffset(Offset = "0x40")]
	public Button btnLink1;

	// Token: 0x04000689 RID: 1673
	[Token(Token = "0x4000689")]
	[FieldOffset(Offset = "0x44")]
	public Button btnLink2;

	// Token: 0x0400068A RID: 1674
	[Token(Token = "0x400068A")]
	[FieldOffset(Offset = "0x48")]
	public Button btnLink3;

	// Token: 0x0400068B RID: 1675
	[Token(Token = "0x400068B")]
	[FieldOffset(Offset = "0x4C")]
	public Button btnLink4;

	// Token: 0x0400068C RID: 1676
	[Token(Token = "0x400068C")]
	[FieldOffset(Offset = "0x50")]
	public InputField coupon;

	// Token: 0x0400068D RID: 1677
	[Token(Token = "0x400068D")]
	[FieldOffset(Offset = "0x54")]
	public GameObject m_RestoreBuyRoot;

	// Token: 0x0400068E RID: 1678
	[Token(Token = "0x400068E")]
	[FieldOffset(Offset = "0x58")]
	public GameObject m_PayRoot;

	// Token: 0x0400068F RID: 1679
	[Token(Token = "0x400068F")]
	[FieldOffset(Offset = "0x5C")]
	public GameObject m_PayMask;

	// Token: 0x04000690 RID: 1680
	[Token(Token = "0x4000690")]
	[FieldOffset(Offset = "0x60")]
	public GameObject m_GiftExchangeRoot;

	// Token: 0x04000691 RID: 1681
	[Token(Token = "0x4000691")]
	[FieldOffset(Offset = "0x64")]
	public GameObject m_GoodsRoot;

	// Token: 0x04000692 RID: 1682
	[Token(Token = "0x4000692")]
	[FieldOffset(Offset = "0x68")]
	public GameObject m_QRCodeRoot;

	// Token: 0x04000693 RID: 1683
	[Token(Token = "0x4000693")]
	[FieldOffset(Offset = "0x6C")]
	public GameObject m_ScanFlag;

	// Token: 0x04000694 RID: 1684
	[Token(Token = "0x4000694")]
	[FieldOffset(Offset = "0x70")]
	public GameObject m_GoodsTemp1;

	// Token: 0x04000695 RID: 1685
	[Token(Token = "0x4000695")]
	[FieldOffset(Offset = "0x74")]
	public GameObject m_GoodsTemp2;

	// Token: 0x04000696 RID: 1686
	[Token(Token = "0x4000696")]
	[FieldOffset(Offset = "0x78")]
	public Text m_MobileInfo;

	// Token: 0x04000697 RID: 1687
	[Token(Token = "0x4000697")]
	[FieldOffset(Offset = "0x7C")]
	public Text m_PayState;

	// Token: 0x04000698 RID: 1688
	[Token(Token = "0x4000698")]
	[FieldOffset(Offset = "0x80")]
	public Text m_Amount;

	// Token: 0x04000699 RID: 1689
	[Token(Token = "0x4000699")]
	[FieldOffset(Offset = "0x84")]
	public Image m_QRCode_ali;

	// Token: 0x0400069A RID: 1690
	[Token(Token = "0x400069A")]
	[FieldOffset(Offset = "0x88")]
	public Image m_QRCode_wx;

	// Token: 0x0400069B RID: 1691
	[Token(Token = "0x400069B")]
	[FieldOffset(Offset = "0x8C")]
	public Button btnGiftExchangeClose;

	// Token: 0x0400069C RID: 1692
	[Token(Token = "0x400069C")]
	[FieldOffset(Offset = "0x90")]
	public Sprite m_DiamondSprite;

	// Token: 0x0400069D RID: 1693
	[Token(Token = "0x400069D")]
	[FieldOffset(Offset = "0x94")]
	private System.Collections.Generic.List<GameObject> m_GoodsObjs;

	// Token: 0x0400069E RID: 1694
	[Token(Token = "0x400069E")]
	[FieldOffset(Offset = "0x98")]
	private string m_CurrentSelectedGoods;

	// Token: 0x0400069F RID: 1695
	[Token(Token = "0x400069F")]
	[FieldOffset(Offset = "0x9C")]
	private System.Collections.Generic.Dictionary<string, BindMobileUI_2.QRCodeStatus> m_QRCodeCache;

	// Token: 0x040006A0 RID: 1696
	[Token(Token = "0x40006A0")]
	[FieldOffset(Offset = "0xA0")]
	private long afterVipEnd;

	// Token: 0x040006A1 RID: 1697
	[Token(Token = "0x40006A1")]
	[FieldOffset(Offset = "0xA8")]
	private int afterDiamonds;

	// Token: 0x02000109 RID: 265
	[Token(Token = "0x2000109")]
	private class QRCodeStatus
	{
		// Token: 0x060006ED RID: 1773 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006ED")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public QRCodeStatus()
		{
		}

		// Token: 0x040006A2 RID: 1698
		[Token(Token = "0x40006A2")]
		[FieldOffset(Offset = "0x8")]
		public string orderNumber;

		// Token: 0x040006A3 RID: 1699
		[Token(Token = "0x40006A3")]
		[FieldOffset(Offset = "0xC")]
		public float expiredTime;

		// Token: 0x040006A4 RID: 1700
		[Token(Token = "0x40006A4")]
		[FieldOffset(Offset = "0x10")]
		public string ali_url;

		// Token: 0x040006A5 RID: 1701
		[Token(Token = "0x40006A5")]
		[FieldOffset(Offset = "0x14")]
		public string wx_url;
	}
}
