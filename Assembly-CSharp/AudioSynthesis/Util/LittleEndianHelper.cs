using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util
{
	// Token: 0x020001F9 RID: 505
	[Token(Token = "0x20001F9")]
	public static class LittleEndianHelper
	{
		// Token: 0x06000BED RID: 3053 RVA: 0x00004290 File Offset: 0x00002490
		[Token(Token = "0x6000BED")]
		[Address(RVA = "0x2CE7B0", Offset = "0x2CD7B0", VA = "0x102CE7B0")]
		public static short ReadInt16(byte[] input, int index)
		{
			return 0;
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x000042A8 File Offset: 0x000024A8
		[Token(Token = "0x6000BEE")]
		[Address(RVA = "0x2CE7F0", Offset = "0x2CD7F0", VA = "0x102CE7F0")]
		public static short ReadInt16(System.IO.BinaryReader reader)
		{
			return 0;
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x000042C0 File Offset: 0x000024C0
		[Token(Token = "0x6000BEF")]
		[Address(RVA = "0x2CE840", Offset = "0x2CD840", VA = "0x102CE840")]
		public static int ReadInt24(byte[] input, int index)
		{
			return 0;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x000042D8 File Offset: 0x000024D8
		[Token(Token = "0x6000BF0")]
		[Address(RVA = "0x2CE8A0", Offset = "0x2CD8A0", VA = "0x102CE8A0")]
		public static int ReadInt24(System.IO.BinaryReader reader)
		{
			return 0;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x000042F0 File Offset: 0x000024F0
		[Token(Token = "0x6000BF1")]
		[Address(RVA = "0x2CE990", Offset = "0x2CD990", VA = "0x102CE990")]
		public static int ReadInt32(byte[] input, int index)
		{
			return 0;
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00004308 File Offset: 0x00002508
		[Token(Token = "0x6000BF2")]
		[Address(RVA = "0x2CE910", Offset = "0x2CD910", VA = "0x102CE910")]
		public static int ReadInt32(System.IO.BinaryReader reader)
		{
			return 0;
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF3")]
		[Address(RVA = "0x2CEA50", Offset = "0x2CDA50", VA = "0x102CEA50")]
		public static void WriteInt16(short value, byte[] output, int index)
		{
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF4")]
		[Address(RVA = "0x2CEA00", Offset = "0x2CDA00", VA = "0x102CEA00")]
		public static void WriteInt16(short value, System.IO.BinaryWriter writer)
		{
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF5")]
		[Address(RVA = "0x2CEAF0", Offset = "0x2CDAF0", VA = "0x102CEAF0")]
		public static void WriteInt24(int value, byte[] output, int index)
		{
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF6")]
		[Address(RVA = "0x2CEA90", Offset = "0x2CDA90", VA = "0x102CEA90")]
		public static void WriteInt24(int value, System.IO.BinaryWriter writer)
		{
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF7")]
		[Address(RVA = "0x2CEB40", Offset = "0x2CDB40", VA = "0x102CEB40")]
		public static void WriteInt32(int value, byte[] output, int index)
		{
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF8")]
		[Address(RVA = "0x2CEBA0", Offset = "0x2CDBA0", VA = "0x102CEBA0")]
		public static void WriteInt32(int value, System.IO.BinaryWriter writer)
		{
		}
	}
}
