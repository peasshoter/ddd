using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x02000275 RID: 629
	[Token(Token = "0x2000275")]
	public class WhiteNoiseGenerator : Generator
	{
		// Token: 0x06000E93 RID: 3731 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E93")]
		[Address(RVA = "0x20B670", Offset = "0x20A670", VA = "0x1020B670")]
		public WhiteNoiseGenerator(GeneratorDescriptor description)
		{
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x00005820 File Offset: 0x00003A20
		[Token(Token = "0x6000E94")]
		[Address(RVA = "0x20B340", Offset = "0x20A340", VA = "0x1020B340", Slot = "4")]
		public override float GetValue(double phase)
		{
			return 0f;
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E95")]
		[Address(RVA = "0x20B3D0", Offset = "0x20A3D0", VA = "0x1020B3D0", Slot = "5")]
		public override void GetValues(GeneratorParameters generatorParams, float[] blockBuffer, double increment)
		{
		}

		// Token: 0x04000E76 RID: 3702
		[Token(Token = "0x4000E76")]
		[FieldOffset(Offset = "0x0")]
		private static readonly System.Random random;
	}
}
