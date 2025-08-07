using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000230 RID: 560
	[Token(Token = "0x2000230")]
	public class SoundFontPresets
	{
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000177")]
		public SampleHeader[] SampleHeaders
		{
			[Token(Token = "0x6000D27")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000178")]
		public PresetHeader[] PresetHeaders
		{
			[Token(Token = "0x6000D28")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000179")]
		public Instrument[] Instruments
		{
			[Token(Token = "0x6000D29")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D2A")]
		[Address(RVA = "0x1FBC20", Offset = "0x1FAC20", VA = "0x101FBC20")]
		public SoundFontPresets(System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000CE6 RID: 3302
		[Token(Token = "0x4000CE6")]
		[FieldOffset(Offset = "0x8")]
		private SampleHeader[] sHeaders;

		// Token: 0x04000CE7 RID: 3303
		[Token(Token = "0x4000CE7")]
		[FieldOffset(Offset = "0xC")]
		private PresetHeader[] pHeaders;

		// Token: 0x04000CE8 RID: 3304
		[Token(Token = "0x4000CE8")]
		[FieldOffset(Offset = "0x10")]
		private Instrument[] insts;
	}
}
