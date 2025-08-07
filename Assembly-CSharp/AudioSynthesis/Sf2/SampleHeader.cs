using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x0200022C RID: 556
	[Token(Token = "0x200022C")]
	public class SampleHeader
	{
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700015E")]
		public string Name
		{
			[Token(Token = "0x6000D05")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x00004D10 File Offset: 0x00002F10
		[Token(Token = "0x1700015F")]
		public int Start
		{
			[Token(Token = "0x6000D06")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000D07 RID: 3335 RVA: 0x00004D28 File Offset: 0x00002F28
		[Token(Token = "0x17000160")]
		public int End
		{
			[Token(Token = "0x6000D07")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x00004D40 File Offset: 0x00002F40
		[Token(Token = "0x17000161")]
		public int StartLoop
		{
			[Token(Token = "0x6000D08")]
			[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000D09 RID: 3337 RVA: 0x00004D58 File Offset: 0x00002F58
		[Token(Token = "0x17000162")]
		public int EndLoop
		{
			[Token(Token = "0x6000D09")]
			[Address(RVA = "0x1F3D60", Offset = "0x1F2D60", VA = "0x101F3D60")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x00004D70 File Offset: 0x00002F70
		[Token(Token = "0x17000163")]
		public int SampleRate
		{
			[Token(Token = "0x6000D0A")]
			[Address(RVA = "0x1F3D70", Offset = "0x1F2D70", VA = "0x101F3D70")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x00004D88 File Offset: 0x00002F88
		[Token(Token = "0x17000164")]
		public byte RootKey
		{
			[Token(Token = "0x6000D0B")]
			[Address(RVA = "0x1F8FC0", Offset = "0x1F7FC0", VA = "0x101F8FC0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x00004DA0 File Offset: 0x00002FA0
		[Token(Token = "0x17000165")]
		public short Tune
		{
			[Token(Token = "0x6000D0C")]
			[Address(RVA = "0x1F8FD0", Offset = "0x1F7FD0", VA = "0x101F8FD0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D0D")]
		[Address(RVA = "0x1F8EC0", Offset = "0x1F7EC0", VA = "0x101F8EC0")]
		public SampleHeader(System.IO.BinaryReader reader)
		{
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D0E")]
		[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000CCB RID: 3275
		[Token(Token = "0x4000CCB")]
		[FieldOffset(Offset = "0x8")]
		private string sampleName;

		// Token: 0x04000CCC RID: 3276
		[Token(Token = "0x4000CCC")]
		[FieldOffset(Offset = "0xC")]
		private uint start;

		// Token: 0x04000CCD RID: 3277
		[Token(Token = "0x4000CCD")]
		[FieldOffset(Offset = "0x10")]
		private uint end;

		// Token: 0x04000CCE RID: 3278
		[Token(Token = "0x4000CCE")]
		[FieldOffset(Offset = "0x14")]
		private uint startLoop;

		// Token: 0x04000CCF RID: 3279
		[Token(Token = "0x4000CCF")]
		[FieldOffset(Offset = "0x18")]
		private uint endLoop;

		// Token: 0x04000CD0 RID: 3280
		[Token(Token = "0x4000CD0")]
		[FieldOffset(Offset = "0x1C")]
		private uint sampleRate;

		// Token: 0x04000CD1 RID: 3281
		[Token(Token = "0x4000CD1")]
		[FieldOffset(Offset = "0x20")]
		private byte originalPitch;

		// Token: 0x04000CD2 RID: 3282
		[Token(Token = "0x4000CD2")]
		[FieldOffset(Offset = "0x21")]
		private sbyte pitchCorrection;

		// Token: 0x04000CD3 RID: 3283
		[Token(Token = "0x4000CD3")]
		[FieldOffset(Offset = "0x22")]
		private ushort sampleLink;

		// Token: 0x04000CD4 RID: 3284
		[Token(Token = "0x4000CD4")]
		[FieldOffset(Offset = "0x24")]
		private SFSampleLink soundFontSampleLink;
	}
}
