using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200006B RID: 107
[Token(Token = "0x200006B")]
public class GameSceneJumpNumber : MonoBehaviour
{
	// Token: 0x060002B6 RID: 694 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002B6")]
	[Address(RVA = "0x2365E0", Offset = "0x2355E0", VA = "0x102365E0")]
	private void Awake()
	{
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002B7")]
	[Address(RVA = "0x237200", Offset = "0x236200", VA = "0x10237200")]
	private void FixedUpdate()
	{
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002B8")]
	[Address(RVA = "0x237270", Offset = "0x236270", VA = "0x10237270")]
	public void Init()
	{
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002B9")]
	[Address(RVA = "0x236660", Offset = "0x235660", VA = "0x10236660")]
	public void ChangeNum(int num)
	{
	}

	// Token: 0x060002BA RID: 698 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002BA")]
	[Address(RVA = "0x2366B0", Offset = "0x2356B0", VA = "0x102366B0")]
	public void ComboPlayingState(bool isJump)
	{
	}

	// Token: 0x060002BB RID: 699 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002BB")]
	[Address(RVA = "0x2372B0", Offset = "0x2362B0", VA = "0x102372B0")]
	public GameSceneJumpNumber()
	{
	}

	// Token: 0x040002E7 RID: 743
	[Token(Token = "0x40002E7")]
	[FieldOffset(Offset = "0xC")]
	public int m_Number;

	// Token: 0x040002E8 RID: 744
	[Token(Token = "0x40002E8")]
	[FieldOffset(Offset = "0x10")]
	public float fontSpacing;

	// Token: 0x040002E9 RID: 745
	[Token(Token = "0x40002E9")]
	[FieldOffset(Offset = "0x14")]
	private System.Collections.Generic.List<Image> numList;

	// Token: 0x040002EA RID: 746
	[Token(Token = "0x40002EA")]
	[FieldOffset(Offset = "0x18")]
	public float DGTime;

	// Token: 0x040002EB RID: 747
	[Token(Token = "0x40002EB")]
	[FieldOffset(Offset = "0x1C")]
	public float DGHeight;

	// Token: 0x040002EC RID: 748
	[Token(Token = "0x40002EC")]
	[FieldOffset(Offset = "0x20")]
	public GameObject m_NumberTemp;

	// Token: 0x040002ED RID: 749
	[Token(Token = "0x40002ED")]
	[FieldOffset(Offset = "0x24")]
	public Sprite[] m_NumSprite;

	// Token: 0x040002EE RID: 750
	[Token(Token = "0x40002EE")]
	[FieldOffset(Offset = "0x28")]
	private float m_ComboTimer;
}
