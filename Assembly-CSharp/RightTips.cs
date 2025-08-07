using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x0200013C RID: 316
[Token(Token = "0x200013C")]
public class RightTips : BaseUI
{
	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x06000817 RID: 2071 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000A7")]
	public static RightTips Instance
	{
		[Token(Token = "0x6000817")]
		[Address(RVA = "0x29A860", Offset = "0x299860", VA = "0x1029A860")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000818 RID: 2072 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000818")]
	[Address(RVA = "0x29A0B0", Offset = "0x2990B0", VA = "0x1029A0B0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x06000819 RID: 2073 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000819")]
	[Address(RVA = "0x29A510", Offset = "0x299510", VA = "0x1029A510")]
	public void OnItemMove()
	{
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600081A")]
	[Address(RVA = "0x29A410", Offset = "0x299410", VA = "0x1029A410")]
	public void OnItemClick(RightTipsItem item)
	{
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600081B")]
	[Address(RVA = "0x29A740", Offset = "0x299740", VA = "0x1029A740", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600081C")]
	[Address(RVA = "0x29A280", Offset = "0x299280", VA = "0x1029A280", Slot = "8")]
	public override void Hide()
	{
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600081D")]
	[Address(RVA = "0x29A340", Offset = "0x299340", VA = "0x1029A340")]
	public void InsertMsg(string title, string content, float delayHide = 0f, int msgType = 0)
	{
	}

	// Token: 0x0600081E RID: 2078 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600081E")]
	[Address(RVA = "0x29A2C0", Offset = "0x2992C0", VA = "0x1029A2C0")]
	private System.Collections.IEnumerator InsertMsgCoroutine(string title, string content, float delayHide, int msgType)
	{
		return null;
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600081F")]
	[Address(RVA = "0x29A7B0", Offset = "0x2997B0", VA = "0x1029A7B0")]
	public RightTips()
	{
	}

	// Token: 0x040007C2 RID: 1986
	[Token(Token = "0x40007C2")]
	[FieldOffset(Offset = "0x0")]
	private static RightTips m_Instance;

	// Token: 0x040007C3 RID: 1987
	[Token(Token = "0x40007C3")]
	[FieldOffset(Offset = "0x14")]
	public RectTransform m_Board;

	// Token: 0x040007C4 RID: 1988
	[Token(Token = "0x40007C4")]
	[FieldOffset(Offset = "0x18")]
	public RectTransform m_Mask;

	// Token: 0x040007C5 RID: 1989
	[Token(Token = "0x40007C5")]
	[FieldOffset(Offset = "0x1C")]
	public RectTransform m_ChatListRoot;

	// Token: 0x040007C6 RID: 1990
	[Token(Token = "0x40007C6")]
	[FieldOffset(Offset = "0x20")]
	private GameObject m_ItemTemp;

	// Token: 0x040007C7 RID: 1991
	[Token(Token = "0x40007C7")]
	[FieldOffset(Offset = "0x24")]
	private System.Collections.Generic.List<RightTipsItem> m_Temp;

	// Token: 0x040007C8 RID: 1992
	[Token(Token = "0x40007C8")]
	[FieldOffset(Offset = "0x28")]
	private System.Collections.Generic.List<RightTipsItem> m_ShowList;
}
