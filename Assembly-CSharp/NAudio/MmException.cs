using System;
using Il2CppDummyDll;

namespace NAudio
{
	// Token: 0x02000184 RID: 388
	[Token(Token = "0x2000184")]
	public class MmException : System.Exception
	{
		// Token: 0x060009DD RID: 2525 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009DD")]
		[Address(RVA = "0x2C4DF0", Offset = "0x2C3DF0", VA = "0x102C4DF0")]
		public MmException(MmResult result, string function)
		{
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60009DE")]
		[Address(RVA = "0x2C4D40", Offset = "0x2C3D40", VA = "0x102C4D40")]
		private static string ErrorMessage(MmResult result, string function)
		{
			return null;
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009DF")]
		[Address(RVA = "0x2C4DA0", Offset = "0x2C3DA0", VA = "0x102C4DA0")]
		public static void Try(MmResult result, string function)
		{
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060009E0 RID: 2528 RVA: 0x00003660 File Offset: 0x00001860
		[Token(Token = "0x170000D0")]
		public MmResult Result
		{
			[Token(Token = "0x60009E0")]
			[Address(RVA = "0x2C4EA0", Offset = "0x2C3EA0", VA = "0x102C4EA0")]
			get
			{
				return MmResult.NoError;
			}
		}

		// Token: 0x04000A4D RID: 2637
		[Token(Token = "0x4000A4D")]
		[FieldOffset(Offset = "0x48")]
		private MmResult result;

		// Token: 0x04000A4E RID: 2638
		[Token(Token = "0x4000A4E")]
		[FieldOffset(Offset = "0x4C")]
		private string function;
	}
}
