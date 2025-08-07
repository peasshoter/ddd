using System;
using DTXLite;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x02000047 RID: 71
[Token(Token = "0x2000047")]
public class BaseGameLogic
{
	// Token: 0x0600016C RID: 364 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600016C")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "4")]
	public virtual void Init(MonoBehaviour scene, float scrollSpeed)
	{
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600016D")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "5")]
	public virtual void Destroy()
	{
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600016E")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "6")]
	public virtual void OnChangeGameViewMode(GameViewMode mode)
	{
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600016F")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "7")]
	public virtual void On3D(bool perspective)
	{
	}

	// Token: 0x06000170 RID: 368 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000170")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "8")]
	public virtual void OnTest()
	{
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000171")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "9")]
	public virtual void ShowPanel()
	{
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000172")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "10")]
	public virtual void HidePanel()
	{
	}

	// Token: 0x06000173 RID: 371 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000173")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "11")]
	public virtual void _FixedUpdate()
	{
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000174")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "12")]
	public virtual void _Update()
	{
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000175")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "13")]
	public virtual void GameStart()
	{
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000176")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "14")]
	public virtual void GamePause(bool pause)
	{
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000177")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "15")]
	public virtual void GameStop()
	{
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000178")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "16")]
	public virtual void Settlement()
	{
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000179")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "17")]
	public virtual void OnPadEvent(EInputDevice type, int deviceID, EPad pad, float timeStamp = 0f, int velocity = 127)
	{
	}

	// Token: 0x0600017A RID: 378 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600017A")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "18")]
	public virtual void OnMidiEvent(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600017B")]
	[Address(RVA = "0x1C1170", Offset = "0x1C0170", VA = "0x101C1170", Slot = "19")]
	public virtual CChip GetChipFromDtxList(int idx)
	{
		return null;
	}

	// Token: 0x0600017C RID: 380 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600017C")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public BaseGameLogic()
	{
	}

	// Token: 0x0400016A RID: 362
	[Token(Token = "0x400016A")]
	[FieldOffset(Offset = "0x8")]
	public GameRun m_Run;
}
