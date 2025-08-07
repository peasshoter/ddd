using System;
using System.Collections;
using Il2CppDummyDll;
using LitJson;
using UnityEngine;

// Token: 0x020000DF RID: 223
[Token(Token = "0x20000DF")]
public class AliPay
{
	// Token: 0x060005A7 RID: 1447 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60005A7")]
	[Address(RVA = "0x274780", Offset = "0x273780", VA = "0x10274780")]
	public static JsonData GetQRCode(string userID, string mobile, string goodsID)
	{
		return null;
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60005A8")]
	[Address(RVA = "0x274F90", Offset = "0x273F90", VA = "0x10274F90")]
	public static Sprite GetQR(string qrCode)
	{
		return null;
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60005A9")]
	[Address(RVA = "0x2746C0", Offset = "0x2736C0", VA = "0x102746C0")]
	private static Color32[] Encode(string textForEncoding, int width, int height)
	{
		return null;
	}

	// Token: 0x060005AA RID: 1450 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60005AA")]
	[Address(RVA = "0x275190", Offset = "0x274190", VA = "0x10275190")]
	public static System.Collections.IEnumerator StartupAlipay(string goodsID, System.Action<string> callback)
	{
		return null;
	}

	// Token: 0x060005AB RID: 1451 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005AB")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public AliPay()
	{
	}
}
