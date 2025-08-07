using System;
using System.IO;
using AudioSynthesis.Bank.Components;
using AudioSynthesis.Bank.Components.Generators;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Descriptors
{
	// Token: 0x02000262 RID: 610
	[Token(Token = "0x2000262")]
	public class LfoDescriptor : IDescriptor
	{
		// Token: 0x06000E2C RID: 3628 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E2C")]
		[Address(RVA = "0x207DB0", Offset = "0x206DB0", VA = "0x10207DB0")]
		public LfoDescriptor()
		{
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E2D")]
		[Address(RVA = "0x207940", Offset = "0x206940", VA = "0x10207940", Slot = "4")]
		public void Read(string[] description)
		{
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x000054C0 File Offset: 0x000036C0
		[Token(Token = "0x6000E2E")]
		[Address(RVA = "0x2078A0", Offset = "0x2068A0", VA = "0x102078A0", Slot = "5")]
		public int Read(System.IO.BinaryReader reader)
		{
			return 0;
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x000054D8 File Offset: 0x000036D8
		[Token(Token = "0x6000E2F")]
		[Address(RVA = "0x207C20", Offset = "0x206C20", VA = "0x10207C20", Slot = "6")]
		public int Write(System.IO.BinaryWriter writer)
		{
			return 0;
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x000054F0 File Offset: 0x000036F0
		[Token(Token = "0x6000E30")]
		[Address(RVA = "0x2077A0", Offset = "0x2067A0", VA = "0x102077A0")]
		private static WaveformEnum GetWaveform(Generator gen)
		{
			return WaveformEnum.Sine;
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000E31")]
		[Address(RVA = "0x2076E0", Offset = "0x2066E0", VA = "0x102076E0")]
		private static Generator GetGenerator(WaveformEnum waveform)
		{
			return null;
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E32")]
		[Address(RVA = "0x2075E0", Offset = "0x2065E0", VA = "0x102075E0")]
		private void ApplyDefault()
		{
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E33")]
		[Address(RVA = "0x207640", Offset = "0x206640", VA = "0x10207640")]
		private void CheckValidParameters()
		{
		}

		// Token: 0x04000E17 RID: 3607
		[Token(Token = "0x4000E17")]
		public const string ID = "lfo ";

		// Token: 0x04000E18 RID: 3608
		[Token(Token = "0x4000E18")]
		public const int SIZE = 14;

		// Token: 0x04000E19 RID: 3609
		[Token(Token = "0x4000E19")]
		[FieldOffset(Offset = "0x8")]
		public float DelayTime;

		// Token: 0x04000E1A RID: 3610
		[Token(Token = "0x4000E1A")]
		[FieldOffset(Offset = "0xC")]
		public float Frequency;

		// Token: 0x04000E1B RID: 3611
		[Token(Token = "0x4000E1B")]
		[FieldOffset(Offset = "0x10")]
		public float Depth;

		// Token: 0x04000E1C RID: 3612
		[Token(Token = "0x4000E1C")]
		[FieldOffset(Offset = "0x14")]
		public Generator Generator;
	}
}
