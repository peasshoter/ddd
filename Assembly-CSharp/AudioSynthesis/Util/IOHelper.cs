using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util
{
	// Token: 0x020001F8 RID: 504
	[Token(Token = "0x20001F8")]
	public static class IOHelper
	{
		// Token: 0x06000BE5 RID: 3045 RVA: 0x00004278 File Offset: 0x00002478
		[Token(Token = "0x6000BE5")]
		[Address(RVA = "0x2CE020", Offset = "0x2CD020", VA = "0x102CE020")]
		public static char Read8BitChar(System.IO.BinaryReader reader)
		{
			return '\0';
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BE6")]
		[Address(RVA = "0x2CE050", Offset = "0x2CD050", VA = "0x102CE050")]
		public static char[] Read8BitChars(System.IO.BinaryReader reader, int length)
		{
			return null;
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BE7")]
		[Address(RVA = "0x2CE0E0", Offset = "0x2CD0E0", VA = "0x102CE0E0")]
		public static string Read8BitString(System.IO.BinaryReader reader)
		{
			return null;
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BE8")]
		[Address(RVA = "0x2CE190", Offset = "0x2CD190", VA = "0x102CE190")]
		public static string Read8BitString(System.IO.BinaryReader reader, int length)
		{
			return null;
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BE9")]
		[Address(RVA = "0x2CE250", Offset = "0x2CD250", VA = "0x102CE250")]
		public static void Write8BitString(System.IO.BinaryWriter writer, string str, int length)
		{
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BEA")]
		[Address(RVA = "0x2CDE90", Offset = "0x2CCE90", VA = "0x102CDE90")]
		public static string GetExtension(string fileName)
		{
			return null;
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BEB")]
		[Address(RVA = "0x2CDF20", Offset = "0x2CCF20", VA = "0x102CDF20")]
		public static string GetFileNameWithExtension(string fileName)
		{
			return null;
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BEC")]
		[Address(RVA = "0x2CDF80", Offset = "0x2CCF80", VA = "0x102CDF80")]
		public static string GetFileNameWithoutExtension(string fileName)
		{
			return null;
		}
	}
}
