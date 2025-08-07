using System;
using DTXLite;
using Il2CppDummyDll;

// Token: 0x0200002F RID: 47
[Token(Token = "0x200002F")]
public class MuseScore
{
	// Token: 0x060000D7 RID: 215 RVA: 0x00002400 File Offset: 0x00000600
	[Token(Token = "0x60000D7")]
	[Address(RVA = "0x1CD640", Offset = "0x1CC640", VA = "0x101CD640")]
	public static EChannel MidiToEChannel(byte c)
	{
		return (EChannel)0;
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000D8")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public MuseScore()
	{
	}

	// Token: 0x02000030 RID: 48
	[Token(Token = "0x2000030")]
	public enum MuseScoreMidiChannel
	{
		// Token: 0x04000107 RID: 263
		[Token(Token = "0x4000107")]
		BassDrum1 = 35,
		// Token: 0x04000108 RID: 264
		[Token(Token = "0x4000108")]
		BassDrum2,
		// Token: 0x04000109 RID: 265
		[Token(Token = "0x4000109")]
		SnareStick,
		// Token: 0x0400010A RID: 266
		[Token(Token = "0x400010A")]
		Snare1,
		// Token: 0x0400010B RID: 267
		[Token(Token = "0x400010B")]
		Snare2 = 40,
		// Token: 0x0400010C RID: 268
		[Token(Token = "0x400010C")]
		FloorTom1,
		// Token: 0x0400010D RID: 269
		[Token(Token = "0x400010D")]
		HiHatClose,
		// Token: 0x0400010E RID: 270
		[Token(Token = "0x400010E")]
		FloorTom2,
		// Token: 0x0400010F RID: 271
		[Token(Token = "0x400010F")]
		LeftPedal,
		// Token: 0x04000110 RID: 272
		[Token(Token = "0x4000110")]
		LowTom,
		// Token: 0x04000111 RID: 273
		[Token(Token = "0x4000111")]
		HiHatOpen,
		// Token: 0x04000112 RID: 274
		[Token(Token = "0x4000112")]
		HighTom1,
		// Token: 0x04000113 RID: 275
		[Token(Token = "0x4000113")]
		HighTom2,
		// Token: 0x04000114 RID: 276
		[Token(Token = "0x4000114")]
		CrashCymbal1,
		// Token: 0x04000115 RID: 277
		[Token(Token = "0x4000115")]
		HighTom3,
		// Token: 0x04000116 RID: 278
		[Token(Token = "0x4000116")]
		RideCymbal,
		// Token: 0x04000117 RID: 279
		[Token(Token = "0x4000117")]
		Cymbal,
		// Token: 0x04000118 RID: 280
		[Token(Token = "0x4000118")]
		CrashCymbal2 = 57
	}
}
