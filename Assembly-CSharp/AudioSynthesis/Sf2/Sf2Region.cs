using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x0200022D RID: 557
	[Token(Token = "0x200022D")]
	public class Sf2Region
	{
		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000D0F RID: 3343 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000166")]
		public short[] Generators
		{
			[Token(Token = "0x6000D0F")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D10")]
		[Address(RVA = "0x1FB340", Offset = "0x1FA340", VA = "0x101FB340")]
		public Sf2Region()
		{
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D11")]
		[Address(RVA = "0x1FAE50", Offset = "0x1F9E50", VA = "0x101FAE50")]
		public void ApplyDefaultValues()
		{
		}

		// Token: 0x04000CD5 RID: 3285
		[Token(Token = "0x4000CD5")]
		[FieldOffset(Offset = "0x8")]
		private short[] generators;
	}
}
