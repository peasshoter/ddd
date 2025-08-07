using System;
using System.Collections.Generic;
using DTXLite;
using Il2CppDummyDll;
using MidiParser;

// Token: 0x02000031 RID: 49
[Token(Token = "0x2000031")]
public class SongFile
{
	// Token: 0x060000D9 RID: 217 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000D9")]
	[Address(RVA = "0x1CE900", Offset = "0x1CD900", VA = "0x101CE900")]
	public SongFile(Folder song)
	{
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000DA")]
	[Address(RVA = "0x1CE470", Offset = "0x1CD470", VA = "0x101CE470")]
	public void Load(Folder song)
	{
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000DB")]
	[Address(RVA = "0x1CD900", Offset = "0x1CC900", VA = "0x101CD900")]
	private void Fill(DTXLoader dtx)
	{
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000DC")]
	[Address(RVA = "0x1CD950", Offset = "0x1CC950", VA = "0x101CD950")]
	private void Fill(MidiFile midi, Folder song)
	{
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000DD")]
	[Address(RVA = "0x1CD790", Offset = "0x1CC790", VA = "0x101CD790")]
	public void CombineCY2LC()
	{
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000DE")]
	[Address(RVA = "0x1CE7C0", Offset = "0x1CD7C0", VA = "0x101CE7C0")]
	public void SetOffsetForClick(int offset)
	{
	}

	// Token: 0x04000119 RID: 281
	[Token(Token = "0x4000119")]
	[FieldOffset(Offset = "0x8")]
	public InstrumentType instrumentType;

	// Token: 0x0400011A RID: 282
	[Token(Token = "0x400011A")]
	[FieldOffset(Offset = "0x10")]
	public double BPM;

	// Token: 0x0400011B RID: 283
	[Token(Token = "0x400011B")]
	[FieldOffset(Offset = "0x18")]
	public System.Collections.Generic.List<CChip> listChip;

	// Token: 0x0400011C RID: 284
	[Token(Token = "0x400011C")]
	[FieldOffset(Offset = "0x1C")]
	public System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<CChip>> listChipOfPosition;

	// Token: 0x0400011D RID: 285
	[Token(Token = "0x400011D")]
	[FieldOffset(Offset = "0x20")]
	public System.Collections.Generic.Dictionary<int, DTXLoader.CAVIBase> listAVI;

	// Token: 0x0400011E RID: 286
	[Token(Token = "0x400011E")]
	[FieldOffset(Offset = "0x24")]
	public System.Collections.Generic.Dictionary<int, DTXLoader.CBMPbase> listBMP;

	// Token: 0x0400011F RID: 287
	[Token(Token = "0x400011F")]
	[FieldOffset(Offset = "0x28")]
	public System.Collections.Generic.Dictionary<int, DTXLoader.CBPM> listBPM;

	// Token: 0x04000120 RID: 288
	[Token(Token = "0x4000120")]
	[FieldOffset(Offset = "0x2C")]
	public System.Collections.Generic.Dictionary<int, DTXLoader.CWAVBase> listWAV;
}
