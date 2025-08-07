using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000FF RID: 255
[Token(Token = "0x20000FF")]
public class BlockchainActive : MonoBehaviour
{
	// Token: 0x0600069A RID: 1690 RVA: 0x00002E68 File Offset: 0x00001068
	[Token(Token = "0x600069A")]
	[Address(RVA = "0x277DA0", Offset = "0x276DA0", VA = "0x10277DA0")]
	public static bool IsNumber(string input)
	{
		return default(bool);
	}

	// Token: 0x0600069B RID: 1691 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600069B")]
	[Address(RVA = "0x279320", Offset = "0x278320", VA = "0x10279320")]
	private void Awake()
	{
	}

	// Token: 0x0600069C RID: 1692 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600069C")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public BlockchainActive()
	{
	}

	// Token: 0x0400062C RID: 1580
	[Token(Token = "0x400062C")]
	[FieldOffset(Offset = "0xC")]
	public InputField m_InputEmail;

	// Token: 0x0400062D RID: 1581
	[Token(Token = "0x400062D")]
	[FieldOffset(Offset = "0x10")]
	public InputField m_InputAddress;

	// Token: 0x0400062E RID: 1582
	[Token(Token = "0x400062E")]
	[FieldOffset(Offset = "0x14")]
	public Button m_ButActive;

	// Token: 0x0400062F RID: 1583
	[Token(Token = "0x400062F")]
	[FieldOffset(Offset = "0x18")]
	public Button m_ButCancel;
}
