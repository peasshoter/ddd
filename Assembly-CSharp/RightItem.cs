using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200014E RID: 334
[Token(Token = "0x200014E")]
public class RightItem
{
	// Token: 0x06000887 RID: 2183 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000887")]
	[Address(RVA = "0x2A7C20", Offset = "0x2A6C20", VA = "0x102A7C20")]
	public RightItem(Transform trans, int id)
	{
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000888")]
	[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
	private void Init(int id)
	{
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000889")]
	[Address(RVA = "0x2A3590", Offset = "0x2A2590", VA = "0x102A3590")]
	public void RefreshRightItem(bool ison)
	{
	}

	// Token: 0x0400084E RID: 2126
	[Token(Token = "0x400084E")]
	[FieldOffset(Offset = "0x8")]
	public int ItemID;

	// Token: 0x0400084F RID: 2127
	[Token(Token = "0x400084F")]
	[FieldOffset(Offset = "0xC")]
	public Toggle toggle;

	// Token: 0x04000850 RID: 2128
	[Token(Token = "0x4000850")]
	[FieldOffset(Offset = "0x10")]
	public GameObject choose;
}
