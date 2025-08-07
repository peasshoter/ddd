using System;
using System.Collections.Generic;
using DTXLite;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x0200004F RID: 79
[Token(Token = "0x200004F")]
public class GameLogic : BaseGameLogic
{
	// Token: 0x060001B3 RID: 435 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001B3")]
	[Address(RVA = "0x1D7CD0", Offset = "0x1D6CD0", VA = "0x101D7CD0")]
	public GameLogic(GameRun run)
	{
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001B4")]
	[Address(RVA = "0x1D58F0", Offset = "0x1D48F0", VA = "0x101D58F0", Slot = "4")]
	public override void Init(MonoBehaviour scene, float scrollSpeed)
	{
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001B5")]
	[Address(RVA = "0x1D7110", Offset = "0x1D6110", VA = "0x101D7110", Slot = "9")]
	public override void ShowPanel()
	{
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001B6")]
	[Address(RVA = "0x1D51B0", Offset = "0x1D41B0", VA = "0x101D51B0", Slot = "10")]
	public override void HidePanel()
	{
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001B7")]
	[Address(RVA = "0x1D4DC0", Offset = "0x1D3DC0", VA = "0x101D4DC0", Slot = "5")]
	public override void Destroy()
	{
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60001B8")]
	[Address(RVA = "0x1D5130", Offset = "0x1D4130", VA = "0x101D5130", Slot = "19")]
	public override CChip GetChipFromDtxList(int idx)
	{
		return null;
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001B9")]
	[Address(RVA = "0x1D5230", Offset = "0x1D4230", VA = "0x101D5230")]
	private void InitGameStartData()
	{
	}

	// Token: 0x060001BA RID: 442 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001BA")]
	[Address(RVA = "0x1D4E40", Offset = "0x1D3E40", VA = "0x101D4E40")]
	public void Flip(bool flip)
	{
	}

	// Token: 0x060001BB RID: 443 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001BB")]
	[Address(RVA = "0x1D69D0", Offset = "0x1D59D0", VA = "0x101D69D0")]
	public void OnWriting(bool writing)
	{
	}

	// Token: 0x060001BC RID: 444 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001BC")]
	[Address(RVA = "0x1D59A0", Offset = "0x1D49A0", VA = "0x101D59A0", Slot = "7")]
	public override void On3D(bool perspective)
	{
	}

	// Token: 0x060001BD RID: 445 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001BD")]
	[Address(RVA = "0x1D5A40", Offset = "0x1D4A40", VA = "0x101D5A40", Slot = "6")]
	public override void OnChangeGameViewMode(GameViewMode mode)
	{
	}

	// Token: 0x060001BE RID: 446 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001BE")]
	[Address(RVA = "0x1D7370", Offset = "0x1D6370", VA = "0x101D7370", Slot = "11")]
	public override void _FixedUpdate()
	{
	}

	// Token: 0x060001BF RID: 447 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001BF")]
	[Address(RVA = "0x1D73F0", Offset = "0x1D63F0", VA = "0x101D73F0", Slot = "12")]
	public override void _Update()
	{
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x000025B0 File Offset: 0x000007B0
	[Token(Token = "0x60001C0")]
	[Address(RVA = "0x1D4590", Offset = "0x1D3590", VA = "0x101D4590")]
	private bool AutoPlayOneChip(CChip pChip)
	{
		return default(bool);
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001C1")]
	[Address(RVA = "0x1D6D70", Offset = "0x1D5D70", VA = "0x101D6D70")]
	public void SetScrollSpeed(float speed)
	{
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001C2")]
	[Address(RVA = "0x1D4FF0", Offset = "0x1D3FF0", VA = "0x101D4FF0", Slot = "13")]
	public override void GameStart()
	{
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001C3")]
	[Address(RVA = "0x1D5040", Offset = "0x1D4040", VA = "0x101D5040", Slot = "15")]
	public override void GameStop()
	{
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001C4")]
	[Address(RVA = "0x1D4F10", Offset = "0x1D3F10", VA = "0x101D4F10", Slot = "14")]
	public override void GamePause(bool pause)
	{
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x000025C8 File Offset: 0x000007C8
	[Token(Token = "0x60001C5")]
	[Address(RVA = "0x1D4D50", Offset = "0x1D3D50", VA = "0x101D4D50")]
	private bool CheckStrictHH(CChip chip, EPad pad)
	{
		return default(bool);
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001C6")]
	[Address(RVA = "0x1D5AB0", Offset = "0x1D4AB0", VA = "0x101D5AB0", Slot = "17")]
	public override void OnPadEvent(EInputDevice type, int deviceID, EPad pad, float timeStamp = 0f, int velocity = 127)
	{
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001C7")]
	[Address(RVA = "0x1D6AC0", Offset = "0x1D5AC0", VA = "0x101D6AC0")]
	private void PlaySoundEffectImmediate(EInputDevice type, CChip chip, EPad pad)
	{
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001C8")]
	[Address(RVA = "0x1D6DA0", Offset = "0x1D5DA0", VA = "0x101D6DA0", Slot = "16")]
	public override void Settlement()
	{
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001C9")]
	[Address(RVA = "0x1D4D00", Offset = "0x1D3D00", VA = "0x101D4D00")]
	public void ChangeVideoSpeed(float speed)
	{
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001CA")]
	[Address(RVA = "0x1D6BE0", Offset = "0x1D5BE0", VA = "0x101D6BE0")]
	private void PlayVideo(int nNumber, float time_ms = 0f)
	{
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001CB")]
	[Address(RVA = "0x1D4A40", Offset = "0x1D3A40", VA = "0x101D4A40")]
	public void CalculatePlayerScore(int deviceID, CChip chip, Judge judge, bool isFever = false)
	{
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60001CC")]
	[Address(RVA = "0x1D4820", Offset = "0x1D3820", VA = "0x101D4820")]
	private void CalcPower(float add)
	{
	}

	// Token: 0x0400018E RID: 398
	[Token(Token = "0x400018E")]
	[FieldOffset(Offset = "0xC")]
	protected BaseGameScene m_Scene;

	// Token: 0x0400018F RID: 399
	[Token(Token = "0x400018F")]
	[FieldOffset(Offset = "0x10")]
	private float[,] m_ChipVisibleRange;

	// Token: 0x04000190 RID: 400
	[Token(Token = "0x4000190")]
	[FieldOffset(Offset = "0x14")]
	protected float m_ChipVisablePos;

	// Token: 0x04000191 RID: 401
	[Token(Token = "0x4000191")]
	[FieldOffset(Offset = "0x18")]
	protected float m_ChipDestoryPos;

	// Token: 0x04000192 RID: 402
	[Token(Token = "0x4000192")]
	[FieldOffset(Offset = "0x1C")]
	private int appearNoteIndex;

	// Token: 0x04000193 RID: 403
	[Token(Token = "0x4000193")]
	[FieldOffset(Offset = "0x20")]
	private int appearNoteIndexDTX;

	// Token: 0x04000194 RID: 404
	[Token(Token = "0x4000194")]
	[FieldOffset(Offset = "0x24")]
	private int appearNoteIndexWrite;

	// Token: 0x04000195 RID: 405
	[Token(Token = "0x4000195")]
	[FieldOffset(Offset = "0x28")]
	protected System.Collections.Generic.List<CChip> listChip;

	// Token: 0x04000196 RID: 406
	[Token(Token = "0x4000196")]
	[FieldOffset(Offset = "0x2C")]
	protected System.Collections.Generic.List<CChip> writeChipList;

	// Token: 0x04000197 RID: 407
	[Token(Token = "0x4000197")]
	[FieldOffset(Offset = "0x30")]
	protected System.Collections.Generic.List<CChip> blockPauseChipList;

	// Token: 0x04000198 RID: 408
	[Token(Token = "0x4000198")]
	[FieldOffset(Offset = "0x34")]
	protected System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<CChip>> m_ChipOfPlayPos;

	// Token: 0x04000199 RID: 409
	[Token(Token = "0x4000199")]
	[FieldOffset(Offset = "0x38")]
	protected System.Collections.Generic.List<CChip> visableChips;

	// Token: 0x0400019A RID: 410
	[Token(Token = "0x400019A")]
	[FieldOffset(Offset = "0x3C")]
	protected float targetScrollSpeedDrums;

	// Token: 0x0400019B RID: 411
	[Token(Token = "0x400019B")]
	[FieldOffset(Offset = "0x40")]
	protected float scrollSpeedDrums;

	// Token: 0x0400019C RID: 412
	[Token(Token = "0x400019C")]
	[FieldOffset(Offset = "0x0")]
	public static bool isAutoFullCombo;

	// Token: 0x0400019D RID: 413
	[Token(Token = "0x400019D")]
	[FieldOffset(Offset = "0x44")]
	private bool isFever;

	// Token: 0x0400019E RID: 414
	[Token(Token = "0x400019E")]
	[FieldOffset(Offset = "0x48")]
	private float m_Power;

	// Token: 0x0400019F RID: 415
	[Token(Token = "0x400019F")]
	[FieldOffset(Offset = "0x4C")]
	private float m_FeverTime;

	// Token: 0x040001A0 RID: 416
	[Token(Token = "0x40001A0")]
	[FieldOffset(Offset = "0x50")]
	private float m_ReduceSpeed;

	// Token: 0x040001A1 RID: 417
	[Token(Token = "0x40001A1")]
	[FieldOffset(Offset = "0x54")]
	private System.Collections.Generic.Dictionary<EPad, float> m_LaneHitTimer;

	// Token: 0x040001A2 RID: 418
	[Token(Token = "0x40001A2")]
	[FieldOffset(Offset = "0x58")]
	private System.Collections.Generic.Dictionary<EPad, bool> m_LaneHasMiss;
}
