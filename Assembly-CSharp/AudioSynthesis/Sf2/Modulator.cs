using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000229 RID: 553
	[Token(Token = "0x2000229")]
	public class Modulator
	{
		// Token: 0x06000CEA RID: 3306 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CEA")]
		[Address(RVA = "0x1F4370", Offset = "0x1F3370", VA = "0x101F4370")]
		public Modulator(System.IO.BinaryReader reader)
		{
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000CEB")]
		[Address(RVA = "0x1F4310", Offset = "0x1F3310", VA = "0x101F4310", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000CBA RID: 3258
		[Token(Token = "0x4000CBA")]
		[FieldOffset(Offset = "0x8")]
		private ModulatorType sourceModulationData;

		// Token: 0x04000CBB RID: 3259
		[Token(Token = "0x4000CBB")]
		[FieldOffset(Offset = "0xC")]
		private GeneratorEnum destinationGenerator;

		// Token: 0x04000CBC RID: 3260
		[Token(Token = "0x4000CBC")]
		[FieldOffset(Offset = "0x10")]
		private short amount;

		// Token: 0x04000CBD RID: 3261
		[Token(Token = "0x4000CBD")]
		[FieldOffset(Offset = "0x14")]
		private ModulatorType sourceModulationAmount;

		// Token: 0x04000CBE RID: 3262
		[Token(Token = "0x4000CBE")]
		[FieldOffset(Offset = "0x18")]
		private TransformEnum sourceTransform;
	}
}
