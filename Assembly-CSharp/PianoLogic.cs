using System;
using System.Collections.Generic;
using DTXLite;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x0200006D RID: 109
[Token(Token = "0x200006D")]
public class PianoLogic : BaseGameLogic
{
	// Token: 0x060002C5 RID: 709 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002C5")]
	[Address(RVA = "0x240390", Offset = "0x23F390", VA = "0x10240390")]
	public PianoLogic(GameRun run)
	{
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002C6")]
	[Address(RVA = "0x23EF80", Offset = "0x23DF80", VA = "0x1023EF80", Slot = "4")]
	public override void Init(MonoBehaviour scene, float scrollSpeed)
	{
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002C7")]
	[Address(RVA = "0x23FB60", Offset = "0x23EB60", VA = "0x1023FB60", Slot = "9")]
	public override void ShowPanel()
	{
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002C8")]
	[Address(RVA = "0x23ED70", Offset = "0x23DD70", VA = "0x1023ED70", Slot = "10")]
	public override void HidePanel()
	{
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002C9")]
	[Address(RVA = "0x23EB90", Offset = "0x23DB90", VA = "0x1023EB90", Slot = "5")]
	public override void Destroy()
	{
	}

	// Token: 0x060002CA RID: 714 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60002CA")]
	[Address(RVA = "0x23ECF0", Offset = "0x23DCF0", VA = "0x1023ECF0", Slot = "19")]
	public override CChip GetChipFromDtxList(int idx)
	{
		return null;
	}

	// Token: 0x060002CB RID: 715 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002CB")]
	[Address(RVA = "0x23EDA0", Offset = "0x23DDA0", VA = "0x1023EDA0")]
	private void InitGameStartData()
	{
	}

	// Token: 0x060002CC RID: 716 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002CC")]
	[Address(RVA = "0x23EC60", Offset = "0x23DC60", VA = "0x1023EC60", Slot = "13")]
	public override void GameStart()
	{
	}

	// Token: 0x060002CD RID: 717 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002CD")]
	[Address(RVA = "0x23EC90", Offset = "0x23DC90", VA = "0x1023EC90", Slot = "15")]
	public override void GameStop()
	{
	}

	// Token: 0x060002CE RID: 718 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002CE")]
	[Address(RVA = "0x23EBC0", Offset = "0x23DBC0", VA = "0x1023EBC0", Slot = "14")]
	public override void GamePause(bool pause)
	{
	}

	// Token: 0x060002CF RID: 719 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002CF")]
	[Address(RVA = "0x23FA90", Offset = "0x23EA90", VA = "0x1023FA90", Slot = "16")]
	public override void Settlement()
	{
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002D0")]
	[Address(RVA = "0x23FD20", Offset = "0x23ED20", VA = "0x1023FD20", Slot = "11")]
	public override void _FixedUpdate()
	{
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002D1")]
	[Address(RVA = "0x23FD50", Offset = "0x23ED50", VA = "0x1023FD50", Slot = "12")]
	public override void _Update()
	{
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002D2")]
	[Address(RVA = "0x23F520", Offset = "0x23E520", VA = "0x1023F520", Slot = "18")]
	public override void OnMidiEvent(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002D3")]
	[Address(RVA = "0x23F190", Offset = "0x23E190", VA = "0x1023F190")]
	private void NoteOnEvent(EInputDevice type, STInputEvent evt)
	{
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002D4")]
	[Address(RVA = "0x23F0A0", Offset = "0x23E0A0", VA = "0x1023F0A0")]
	private void NoteOffEvent(EInputDevice type, STInputEvent evt)
	{
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002D5")]
	[Address(RVA = "0x23F4F0", Offset = "0x23E4F0", VA = "0x1023F4F0", Slot = "7")]
	public override void On3D(bool perspective)
	{
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002D6")]
	[Address(RVA = "0x23F870", Offset = "0x23E870", VA = "0x1023F870")]
	public void PlayNoteOn(int note)
	{
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002D7")]
	[Address(RVA = "0x23F7D0", Offset = "0x23E7D0", VA = "0x1023F7D0")]
	public void PlayNoteOff(int note)
	{
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002D8")]
	[Address(RVA = "0x23F910", Offset = "0x23E910", VA = "0x1023F910")]
	private void PlayVideo(int nNumber)
	{
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002D9")]
	[Address(RVA = "0x23E810", Offset = "0x23D810", VA = "0x1023E810")]
	public void CalculatePlayerScore(Judge judge, bool isFever = false)
	{
	}

	// Token: 0x040002F9 RID: 761
	[Token(Token = "0x40002F9")]
	[FieldOffset(Offset = "0xC")]
	protected PianoScene m_Scene;

	// Token: 0x040002FA RID: 762
	[Token(Token = "0x40002FA")]
	[FieldOffset(Offset = "0x10")]
	public System.Collections.Generic.List<CChip> listChip;

	// Token: 0x040002FB RID: 763
	[Token(Token = "0x40002FB")]
	[FieldOffset(Offset = "0x14")]
	protected float targetScrollSpeedDrums;

	// Token: 0x040002FC RID: 764
	[Token(Token = "0x40002FC")]
	[FieldOffset(Offset = "0x18")]
	protected float scrollSpeedDrums;

	// Token: 0x040002FD RID: 765
	[Token(Token = "0x40002FD")]
	[FieldOffset(Offset = "0x1C")]
	private byte[] m_KeyPressState;
}
