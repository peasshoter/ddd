using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x0200026F RID: 623
	[Token(Token = "0x200026F")]
	public class GeneratorParameters
	{
		// Token: 0x06000E7D RID: 3709 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E7D")]
		[Address(RVA = "0x206A10", Offset = "0x205A10", VA = "0x10206A10")]
		public void QuickSetup(Generator generator)
		{
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000E7E")]
		[Address(RVA = "0x206AD0", Offset = "0x205AD0", VA = "0x10206AD0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E7F")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public GeneratorParameters()
		{
		}

		// Token: 0x04000E71 RID: 3697
		[Token(Token = "0x4000E71")]
		[FieldOffset(Offset = "0x8")]
		public double phase;

		// Token: 0x04000E72 RID: 3698
		[Token(Token = "0x4000E72")]
		[FieldOffset(Offset = "0x10")]
		public double currentStart;

		// Token: 0x04000E73 RID: 3699
		[Token(Token = "0x4000E73")]
		[FieldOffset(Offset = "0x18")]
		public double currentEnd;

		// Token: 0x04000E74 RID: 3700
		[Token(Token = "0x4000E74")]
		[FieldOffset(Offset = "0x20")]
		public GeneratorStateEnum currentState;
	}
}
