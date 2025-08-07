using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000D7 RID: 215
[Token(Token = "0x20000D7")]
public class ScoreAnim : MonoBehaviour
{
	// Token: 0x0600057F RID: 1407 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600057F")]
	[Address(RVA = "0x27EA40", Offset = "0x27DA40", VA = "0x1027EA40")]
	private void Awake()
	{
	}

	// Token: 0x06000580 RID: 1408 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000580")]
	[Address(RVA = "0x27F660", Offset = "0x27E660", VA = "0x1027F660")]
	public void Init(string initNum)
	{
	}

	// Token: 0x06000581 RID: 1409 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000581")]
	[Address(RVA = "0x27EA70", Offset = "0x27DA70", VA = "0x1027EA70")]
	public void ChangeNum(string GiveNum)
	{
	}

	// Token: 0x06000582 RID: 1410 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000582")]
	[Address(RVA = "0x27EAA0", Offset = "0x27DAA0", VA = "0x1027EAA0")]
	public void ComboPlayingState(bool isJump)
	{
	}

	// Token: 0x06000583 RID: 1411 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000583")]
	[Address(RVA = "0x27F6A0", Offset = "0x27E6A0", VA = "0x1027F6A0")]
	public ScoreAnim()
	{
	}

	// Token: 0x04000573 RID: 1395
	[Token(Token = "0x4000573")]
	[FieldOffset(Offset = "0xC")]
	public string testNum;

	// Token: 0x04000574 RID: 1396
	[Token(Token = "0x4000574")]
	[FieldOffset(Offset = "0x10")]
	public float fontSpacing;

	// Token: 0x04000575 RID: 1397
	[Token(Token = "0x4000575")]
	[FieldOffset(Offset = "0x14")]
	private System.Collections.Generic.List<SpriteRenderer> numList;

	// Token: 0x04000576 RID: 1398
	[Token(Token = "0x4000576")]
	[FieldOffset(Offset = "0x18")]
	public float DGTime;

	// Token: 0x04000577 RID: 1399
	[Token(Token = "0x4000577")]
	[FieldOffset(Offset = "0x1C")]
	public float DGHeight;

	// Token: 0x04000578 RID: 1400
	[Token(Token = "0x4000578")]
	[FieldOffset(Offset = "0x20")]
	private char[] ns;

	// Token: 0x04000579 RID: 1401
	[Token(Token = "0x4000579")]
	[FieldOffset(Offset = "0x24")]
	public GameObject m_NumTemp;

	// Token: 0x0400057A RID: 1402
	[Token(Token = "0x400057A")]
	[FieldOffset(Offset = "0x28")]
	public Sprite[] m_NumSprite;
}
