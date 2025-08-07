using System;
using System.IO;
using AudioSynthesis.Sf2;
using AudioSynthesis.Wave;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank
{
	// Token: 0x02000253 RID: 595
	[Token(Token = "0x2000253")]
	public class SampleDataAsset
	{
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001AA")]
		public string Name
		{
			[Token(Token = "0x6000DC4")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x00005160 File Offset: 0x00003360
		[Token(Token = "0x170001AB")]
		public int Channels
		{
			[Token(Token = "0x6000DC5")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x00005178 File Offset: 0x00003378
		[Token(Token = "0x170001AC")]
		public int SampleRate
		{
			[Token(Token = "0x6000DC6")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x00005190 File Offset: 0x00003390
		[Token(Token = "0x170001AD")]
		public short RootKey
		{
			[Token(Token = "0x6000DC7")]
			[Address(RVA = "0x1F8D00", Offset = "0x1F7D00", VA = "0x101F8D00")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x000051A8 File Offset: 0x000033A8
		[Token(Token = "0x170001AE")]
		public short Tune
		{
			[Token(Token = "0x6000DC8")]
			[Address(RVA = "0x1F8D20", Offset = "0x1F7D20", VA = "0x101F8D20")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x000051C0 File Offset: 0x000033C0
		[Token(Token = "0x170001AF")]
		public double Start
		{
			[Token(Token = "0x6000DC9")]
			[Address(RVA = "0x1F0100", Offset = "0x1EF100", VA = "0x101F0100")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x000051D8 File Offset: 0x000033D8
		[Token(Token = "0x170001B0")]
		public double End
		{
			[Token(Token = "0x6000DCA")]
			[Address(RVA = "0x1F00F0", Offset = "0x1EF0F0", VA = "0x101F00F0")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x000051F0 File Offset: 0x000033F0
		[Token(Token = "0x170001B1")]
		public double LoopStart
		{
			[Token(Token = "0x6000DCB")]
			[Address(RVA = "0x1F8CF0", Offset = "0x1F7CF0", VA = "0x101F8CF0")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x00005208 File Offset: 0x00003408
		[Token(Token = "0x170001B2")]
		public double LoopEnd
		{
			[Token(Token = "0x6000DCC")]
			[Address(RVA = "0x1F8CE0", Offset = "0x1F7CE0", VA = "0x101F8CE0")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001B3")]
		public PcmData SampleData
		{
			[Token(Token = "0x6000DCD")]
			[Address(RVA = "0x1F8D10", Offset = "0x1F7D10", VA = "0x101F8D10")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DCE")]
		[Address(RVA = "0x1F8940", Offset = "0x1F7940", VA = "0x101F8940")]
		public SampleDataAsset(int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DCF")]
		[Address(RVA = "0x1F8AA0", Offset = "0x1F7AA0", VA = "0x101F8AA0")]
		public SampleDataAsset(string name, WaveFile wave)
		{
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DD0")]
		[Address(RVA = "0x1F8890", Offset = "0x1F7890", VA = "0x101F8890")]
		public SampleDataAsset(SampleHeader sample, SoundFontSampleData sampleData)
		{
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DD1")]
		[Address(RVA = "0x1F8800", Offset = "0x1F7800", VA = "0x101F8800", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000D9A RID: 3482
		[Token(Token = "0x4000D9A")]
		[FieldOffset(Offset = "0x8")]
		private string assetName;

		// Token: 0x04000D9B RID: 3483
		[Token(Token = "0x4000D9B")]
		[FieldOffset(Offset = "0xC")]
		private int audioChannels;

		// Token: 0x04000D9C RID: 3484
		[Token(Token = "0x4000D9C")]
		[FieldOffset(Offset = "0x10")]
		private int sampleRate;

		// Token: 0x04000D9D RID: 3485
		[Token(Token = "0x4000D9D")]
		[FieldOffset(Offset = "0x14")]
		private short rootKey;

		// Token: 0x04000D9E RID: 3486
		[Token(Token = "0x4000D9E")]
		[FieldOffset(Offset = "0x16")]
		private short tune;

		// Token: 0x04000D9F RID: 3487
		[Token(Token = "0x4000D9F")]
		[FieldOffset(Offset = "0x18")]
		private double start;

		// Token: 0x04000DA0 RID: 3488
		[Token(Token = "0x4000DA0")]
		[FieldOffset(Offset = "0x20")]
		private double end;

		// Token: 0x04000DA1 RID: 3489
		[Token(Token = "0x4000DA1")]
		[FieldOffset(Offset = "0x28")]
		private double loopStart;

		// Token: 0x04000DA2 RID: 3490
		[Token(Token = "0x4000DA2")]
		[FieldOffset(Offset = "0x30")]
		private double loopEnd;

		// Token: 0x04000DA3 RID: 3491
		[Token(Token = "0x4000DA3")]
		[FieldOffset(Offset = "0x38")]
		private PcmData sampleData;
	}
}
