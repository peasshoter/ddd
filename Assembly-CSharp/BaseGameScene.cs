using System;
using System.Collections;
using System.Collections.Generic;
using DTXLite;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x0200004B RID: 75
[Token(Token = "0x200004B")]
public class BaseGameScene : BaseScene
{
	// Token: 0x0600018E RID: 398 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600018E")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "14")]
	public virtual void CreateChipGameObject(CChip pChip)
	{
	}

	// Token: 0x0600018F RID: 399 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600018F")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "15")]
	public virtual void MoveChipGameObject(CChip pChip)
	{
	}

	// Token: 0x06000190 RID: 400 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000190")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "16")]
	public virtual void DestoryChipGameObject(CChip chip)
	{
	}

	// Token: 0x06000191 RID: 401 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000191")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "17")]
	public virtual void ResetAllChipsGameObjectPos()
	{
	}

	// Token: 0x06000192 RID: 402 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000192")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "18")]
	public virtual void DestoryAllChipsGameObject()
	{
	}

	// Token: 0x06000193 RID: 403 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000193")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "19")]
	public virtual void CreateEffects(System.Collections.Generic.List<CChip> list)
	{
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000194")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "20")]
	public virtual void PlayEffect(CChip pChip)
	{
	}

	// Token: 0x06000195 RID: 405 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000195")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "21")]
	public virtual void Flip(bool flip)
	{
	}

	// Token: 0x06000196 RID: 406 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000196")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "22")]
	public virtual void OnChangeGameViewMode(GameViewMode mode, bool fever, float duration)
	{
	}

	// Token: 0x06000197 RID: 407 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000197")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "23")]
	public virtual void OnHitEvent(EInputDevice type, HitEvent evt)
	{
	}

	// Token: 0x06000198 RID: 408 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000198")]
	[Address(RVA = "0x1D35A0", Offset = "0x1D25A0", VA = "0x101D35A0", Slot = "13")]
	public override System.Collections.IEnumerator LoadSkin(string skin, string keyNumber)
	{
		return null;
	}

	// Token: 0x06000199 RID: 409 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000199")]
	[Address(RVA = "0x1D3610", Offset = "0x1D2610", VA = "0x101D3610")]
	public BaseGameScene()
	{
	}

	// Token: 0x04000179 RID: 377
	[Token(Token = "0x4000179")]
	[FieldOffset(Offset = "0x10")]
	protected System.Collections.Generic.List<ELane> openLanes;

	// Token: 0x0400017A RID: 378
	[Token(Token = "0x400017A")]
	[FieldOffset(Offset = "0x14")]
	public GameObject[] noteTemp;

	// Token: 0x0400017B RID: 379
	[Token(Token = "0x400017B")]
	[FieldOffset(Offset = "0x18")]
	public SpriteRenderer[] m_Pads;

	// Token: 0x0400017C RID: 380
	[Token(Token = "0x400017C")]
	[FieldOffset(Offset = "0x1C")]
	public SpriteRenderer[] m_Pads_R;

	// Token: 0x0400017D RID: 381
	[Token(Token = "0x400017D")]
	[FieldOffset(Offset = "0x20")]
	public SpriteRenderer judgeLine;

	// Token: 0x0400017E RID: 382
	[Token(Token = "0x400017E")]
	[FieldOffset(Offset = "0x24")]
	public SpriteRenderer judgeLineChild;

	// Token: 0x0400017F RID: 383
	[Token(Token = "0x400017F")]
	[FieldOffset(Offset = "0x28")]
	public SpriteRenderer judgeLine_R;

	// Token: 0x04000180 RID: 384
	[Token(Token = "0x4000180")]
	[FieldOffset(Offset = "0x2C")]
	public SpriteRenderer judgeLineChild_R;
}
