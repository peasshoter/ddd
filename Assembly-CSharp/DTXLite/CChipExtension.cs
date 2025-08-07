using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace DTXLite
{
	// Token: 0x020002B2 RID: 690
	[Token(Token = "0x20002B2")]
	public static class CChipExtension
	{
		// Token: 0x0600111F RID: 4383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600111F")]
		[Address(RVA = "0x222140", Offset = "0x221140", VA = "0x10222140")]
		public static void AssignBPMIndex(this CChip chip, int index)
		{
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001120")]
		[Address(RVA = "0x222170", Offset = "0x221170", VA = "0x10222170")]
		public static void AssignWAVIndex(this CChip chip, int index)
		{
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001121")]
		[Address(RVA = "0x2220D0", Offset = "0x2210D0", VA = "0x102220D0")]
		public static void AdjustInternalIndex(this CChip chip, bool chipCond, int zz, int newIndex)
		{
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001122")]
		[Address(RVA = "0x2220B0", Offset = "0x2210B0", VA = "0x102220B0")]
		public static void AddPlayPositionMsForSE(this CChip chip, int increment)
		{
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001123")]
		[Address(RVA = "0x222100", Offset = "0x221100", VA = "0x10222100")]
		public static void ApplyPlaySpeed(this CChip chip, double factor)
		{
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001124")]
		[Address(RVA = "0x2221A0", Offset = "0x2211A0", VA = "0x102221A0")]
		public static void CalcDistanceFromBar(this CChip chip, float lastedTime_ms, float scrollSpeedDrums)
		{
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001125")]
		[Address(RVA = "0x2221D0", Offset = "0x2211D0", VA = "0x102221D0")]
		public static void CalculatePlayPosition(this CChip chip, double basebpm, System.Collections.Generic.Dictionary<int, DTXLoader.CBPM> listBPM, ref double bpm, ref double dbBarLength, ref int basePlayPosition, ref int ms, ref int nBar)
		{
		}
	}
}
