using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util
{
	// Token: 0x020001FA RID: 506
	[Token(Token = "0x20001FA")]
	public static class BigEndianHelper
	{
		// Token: 0x06000BF9 RID: 3065 RVA: 0x00004320 File Offset: 0x00002520
		[Token(Token = "0x6000BF9")]
		[Address(RVA = "0x2CCB90", Offset = "0x2CBB90", VA = "0x102CCB90")]
		public static short ReadInt16(byte[] input, int index)
		{
			return 0;
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x00004338 File Offset: 0x00002538
		[Token(Token = "0x6000BFA")]
		[Address(RVA = "0x2CCB40", Offset = "0x2CBB40", VA = "0x102CCB40")]
		public static short ReadInt16(System.IO.BinaryReader reader)
		{
			return 0;
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x00004350 File Offset: 0x00002550
		[Token(Token = "0x6000BFB")]
		[Address(RVA = "0x2CCC40", Offset = "0x2CBC40", VA = "0x102CCC40")]
		public static int ReadInt24(byte[] input, int index)
		{
			return 0;
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00004368 File Offset: 0x00002568
		[Token(Token = "0x6000BFC")]
		[Address(RVA = "0x2CCBD0", Offset = "0x2CBBD0", VA = "0x102CCBD0")]
		public static int ReadInt24(System.IO.BinaryReader reader)
		{
			return 0;
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x00004380 File Offset: 0x00002580
		[Token(Token = "0x6000BFD")]
		[Address(RVA = "0x2CCD20", Offset = "0x2CBD20", VA = "0x102CCD20")]
		public static int ReadInt32(byte[] input, int index)
		{
			return 0;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x00004398 File Offset: 0x00002598
		[Token(Token = "0x6000BFE")]
		[Address(RVA = "0x2CCCA0", Offset = "0x2CBCA0", VA = "0x102CCCA0")]
		public static int ReadInt32(System.IO.BinaryReader reader)
		{
			return 0;
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BFF")]
		[Address(RVA = "0x2CCD90", Offset = "0x2CBD90", VA = "0x102CCD90")]
		public static void WriteInt16(short value, byte[] output, int index)
		{
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C00")]
		[Address(RVA = "0x2CCDD0", Offset = "0x2CBDD0", VA = "0x102CCDD0")]
		public static void WriteInt16(short value, System.IO.BinaryWriter writer)
		{
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C01")]
		[Address(RVA = "0x2CCE20", Offset = "0x2CBE20", VA = "0x102CCE20")]
		public static void WriteInt24(int value, byte[] output, int index)
		{
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C02")]
		[Address(RVA = "0x2CCE70", Offset = "0x2CBE70", VA = "0x102CCE70")]
		public static void WriteInt24(int value, System.IO.BinaryWriter writer)
		{
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C03")]
		[Address(RVA = "0x2CCED0", Offset = "0x2CBED0", VA = "0x102CCED0")]
		public static void WriteInt32(int value, byte[] output, int index)
		{
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C04")]
		[Address(RVA = "0x2CCF30", Offset = "0x2CBF30", VA = "0x102CCF30")]
		public static void WriteInt32(int value, System.IO.BinaryWriter writer)
		{
		}
	}
}
