using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using LitJson;
using UnityEngine;

// Token: 0x020000E3 RID: 227
[Token(Token = "0x20000E3")]
public class AppStoreHelper : MonoBehaviour
{
	// Token: 0x17000062 RID: 98
	// (get) Token: 0x060005B8 RID: 1464 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000062")]
	public static AppStoreHelper Instance
	{
		[Token(Token = "0x60005B8")]
		[Address(RVA = "0x2766B0", Offset = "0x2756B0", VA = "0x102766B0")]
		get
		{
			return null;
		}
	}

	// Token: 0x060005B9 RID: 1465 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005B9")]
	[Address(RVA = "0x2751F0", Offset = "0x2741F0", VA = "0x102751F0")]
	private void Awake()
	{
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005BA")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public void InitAppStorePay()
	{
	}

	// Token: 0x060005BB RID: 1467 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005BB")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public void GetProductInfo(string productId)
	{
	}

	// Token: 0x060005BC RID: 1468 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005BC")]
	[Address(RVA = "0x276430", Offset = "0x275430", VA = "0x10276430")]
	public void RealBuyProduct(string productId, string uid)
	{
	}

	// Token: 0x060005BD RID: 1469 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005BD")]
	[Address(RVA = "0x2765B0", Offset = "0x2755B0", VA = "0x102765B0")]
	private void WaitingForAppleServerResponse()
	{
	}

	// Token: 0x060005BE RID: 1470 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005BE")]
	[Address(RVA = "0x2764E0", Offset = "0x2754E0", VA = "0x102764E0")]
	public void RestorePurchase()
	{
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005BF")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160")]
	public void ValidateReceipt()
	{
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005C0")]
	[Address(RVA = "0x276110", Offset = "0x275110", VA = "0x10276110")]
	private void EnableRestoreButton()
	{
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005C1")]
	[Address(RVA = "0x2755E0", Offset = "0x2745E0", VA = "0x102755E0")]
	public void CallbackGetProductInfo(string data)
	{
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005C2")]
	[Address(RVA = "0x275510", Offset = "0x274510", VA = "0x10275510")]
	public void CallbackDeliverOrder(string data)
	{
	}

	// Token: 0x060005C3 RID: 1475 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005C3")]
	[Address(RVA = "0x275DB0", Offset = "0x274DB0", VA = "0x10275DB0")]
	private void DeliverOrder()
	{
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005C4")]
	[Address(RVA = "0x275A90", Offset = "0x274A90", VA = "0x10275A90")]
	public void CallbackRestorePurchase(string data)
	{
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005C5")]
	[Address(RVA = "0x275390", Offset = "0x274390", VA = "0x10275390")]
	public void CallbackCheckReceipt(string receiptData)
	{
	}

	// Token: 0x060005C6 RID: 1478 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005C6")]
	[Address(RVA = "0x275D40", Offset = "0x274D40", VA = "0x10275D40")]
	private void CheckReceipt()
	{
	}

	// Token: 0x060005C7 RID: 1479 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005C7")]
	[Address(RVA = "0x2752B0", Offset = "0x2742B0", VA = "0x102752B0")]
	public void CallbackBuyProudctFailed(string languageKey)
	{
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005C8")]
	[Address(RVA = "0x275940", Offset = "0x274940", VA = "0x10275940")]
	public void CallbackReflashState(string languageKey)
	{
	}

	// Token: 0x060005C9 RID: 1481 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005C9")]
	[Address(RVA = "0x275990", Offset = "0x274990", VA = "0x10275990")]
	public void CallbackRestoreFailed(string languageKey)
	{
	}

	// Token: 0x060005CA RID: 1482 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005CA")]
	[Address(RVA = "0x275490", Offset = "0x274490", VA = "0x10275490")]
	private void CallbackClearVIP()
	{
	}

	// Token: 0x060005CB RID: 1483 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005CB")]
	[Address(RVA = "0x2754D0", Offset = "0x2744D0", VA = "0x102754D0")]
	public void CallbackClearVIP(string str)
	{
	}

	// Token: 0x060005CC RID: 1484 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005CC")]
	[Address(RVA = "0x276350", Offset = "0x275350", VA = "0x10276350")]
	public void LoginGameCenter()
	{
	}

	// Token: 0x060005CD RID: 1485 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005CD")]
	[Address(RVA = "0x2761E0", Offset = "0x2751E0", VA = "0x102761E0")]
	private void HandleAuthenticated(bool success, string msg)
	{
	}

	// Token: 0x060005CE RID: 1486 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005CE")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public AppStoreHelper()
	{
	}

	// Token: 0x040005AC RID: 1452
	[Token(Token = "0x40005AC")]
	[FieldOffset(Offset = "0x0")]
	private static AppStoreHelper m_Instance;

	// Token: 0x040005AD RID: 1453
	[Token(Token = "0x40005AD")]
	[FieldOffset(Offset = "0x4")]
	private static System.Collections.Generic.List<JsonData> cacheTransactionInfo;

	// Token: 0x040005AE RID: 1454
	[Token(Token = "0x40005AE")]
	[FieldOffset(Offset = "0x8")]
	private static string tempReceiptData;
}
