using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x0200020B RID: 523
	[Token(Token = "0x200020B")]
	public class SamplerChunk : Chunk
	{
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x000046F8 File Offset: 0x000028F8
		[Token(Token = "0x17000127")]
		public int Manufacturer
		{
			[Token(Token = "0x6000C4B")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x00004710 File Offset: 0x00002910
		[Token(Token = "0x17000128")]
		public int Product
		{
			[Token(Token = "0x6000C4C")]
			[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x00004728 File Offset: 0x00002928
		[Token(Token = "0x17000129")]
		public int SamplePeriod
		{
			[Token(Token = "0x6000C4D")]
			[Address(RVA = "0x1F3D60", Offset = "0x1F2D60", VA = "0x101F3D60")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x00004740 File Offset: 0x00002940
		[Token(Token = "0x1700012A")]
		public int UnityNote
		{
			[Token(Token = "0x6000C4E")]
			[Address(RVA = "0x1F3D70", Offset = "0x1F2D70", VA = "0x101F3D70")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x00004758 File Offset: 0x00002958
		[Token(Token = "0x1700012B")]
		public double PitchFraction
		{
			[Token(Token = "0x6000C4F")]
			[Address(RVA = "0x2CFE10", Offset = "0x2CEE10", VA = "0x102CFE10")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x00004770 File Offset: 0x00002970
		[Token(Token = "0x1700012C")]
		public int SmpteFormat
		{
			[Token(Token = "0x6000C50")]
			[Address(RVA = "0x1F13A0", Offset = "0x1F03A0", VA = "0x101F13A0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x00004788 File Offset: 0x00002988
		[Token(Token = "0x1700012D")]
		public int SmpteOffset
		{
			[Token(Token = "0x6000C51")]
			[Address(RVA = "0x1FBBD0", Offset = "0x1FABD0", VA = "0x101FBBD0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700012E")]
		public SamplerChunk.SampleLoop[] Loops
		{
			[Token(Token = "0x6000C52")]
			[Address(RVA = "0x1FBBC0", Offset = "0x1FABC0", VA = "0x101FBBC0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700012F")]
		public byte[] Data
		{
			[Token(Token = "0x6000C53")]
			[Address(RVA = "0x1FBC10", Offset = "0x1FAC10", VA = "0x101FBC10")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C54")]
		[Address(RVA = "0x2CFBB0", Offset = "0x2CEBB0", VA = "0x102CFBB0")]
		public SamplerChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000B7A RID: 2938
		[Token(Token = "0x4000B7A")]
		[FieldOffset(Offset = "0x10")]
		private int smplManufacturer;

		// Token: 0x04000B7B RID: 2939
		[Token(Token = "0x4000B7B")]
		[FieldOffset(Offset = "0x14")]
		private int smplProduct;

		// Token: 0x04000B7C RID: 2940
		[Token(Token = "0x4000B7C")]
		[FieldOffset(Offset = "0x18")]
		private int smplSamplePeriod;

		// Token: 0x04000B7D RID: 2941
		[Token(Token = "0x4000B7D")]
		[FieldOffset(Offset = "0x1C")]
		private int smplMidiUnityNote;

		// Token: 0x04000B7E RID: 2942
		[Token(Token = "0x4000B7E")]
		[FieldOffset(Offset = "0x20")]
		private uint smplMidiPitchFraction;

		// Token: 0x04000B7F RID: 2943
		[Token(Token = "0x4000B7F")]
		[FieldOffset(Offset = "0x24")]
		private int smplSmpteFormat;

		// Token: 0x04000B80 RID: 2944
		[Token(Token = "0x4000B80")]
		[FieldOffset(Offset = "0x28")]
		private int smplSmpteOffset;

		// Token: 0x04000B81 RID: 2945
		[Token(Token = "0x4000B81")]
		[FieldOffset(Offset = "0x2C")]
		private SamplerChunk.SampleLoop[] smplLoops;

		// Token: 0x04000B82 RID: 2946
		[Token(Token = "0x4000B82")]
		[FieldOffset(Offset = "0x30")]
		private byte[] smplData;

		// Token: 0x0200020C RID: 524
		[Token(Token = "0x200020C")]
		public struct SampleLoop
		{
			// Token: 0x17000130 RID: 304
			// (get) Token: 0x06000C55 RID: 3157 RVA: 0x000047A0 File Offset: 0x000029A0
			[Token(Token = "0x17000130")]
			public int CuePointId
			{
				[Token(Token = "0x6000C55")]
				[Address(RVA = "0x290E00", Offset = "0x28FE00", VA = "0x10290E00")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000131 RID: 305
			// (get) Token: 0x06000C56 RID: 3158 RVA: 0x000047B8 File Offset: 0x000029B8
			[Token(Token = "0x17000131")]
			public SamplerChunk.SampleLoop.LoopType Type
			{
				[Token(Token = "0x6000C56")]
				[Address(RVA = "0x2CFAF0", Offset = "0x2CEAF0", VA = "0x102CFAF0")]
				get
				{
					return SamplerChunk.SampleLoop.LoopType.Forward;
				}
			}

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x06000C57 RID: 3159 RVA: 0x000047D0 File Offset: 0x000029D0
			[Token(Token = "0x17000132")]
			public int Start
			{
				[Token(Token = "0x6000C57")]
				[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000133 RID: 307
			// (get) Token: 0x06000C58 RID: 3160 RVA: 0x000047E8 File Offset: 0x000029E8
			[Token(Token = "0x17000133")]
			public int End
			{
				[Token(Token = "0x6000C58")]
				[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000134 RID: 308
			// (get) Token: 0x06000C59 RID: 3161 RVA: 0x00004800 File Offset: 0x00002A00
			[Token(Token = "0x17000134")]
			public double Fraction
			{
				[Token(Token = "0x6000C59")]
				[Address(RVA = "0x2CFAB0", Offset = "0x2CEAB0", VA = "0x102CFAB0")]
				get
				{
					return 0.0;
				}
			}

			// Token: 0x17000135 RID: 309
			// (get) Token: 0x06000C5A RID: 3162 RVA: 0x00004818 File Offset: 0x00002A18
			[Token(Token = "0x17000135")]
			public int Count
			{
				[Token(Token = "0x6000C5A")]
				[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
				get
				{
					return 0;
				}
			}

			// Token: 0x06000C5B RID: 3163 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000C5B")]
			[Address(RVA = "0x2CFA10", Offset = "0x2CEA10", VA = "0x102CFA10")]
			public SampleLoop(System.IO.BinaryReader reader)
			{
			}

			// Token: 0x04000B83 RID: 2947
			[Token(Token = "0x4000B83")]
			[FieldOffset(Offset = "0x0")]
			private int sloopCuePointId;

			// Token: 0x04000B84 RID: 2948
			[Token(Token = "0x4000B84")]
			[FieldOffset(Offset = "0x4")]
			private int sloopType;

			// Token: 0x04000B85 RID: 2949
			[Token(Token = "0x4000B85")]
			[FieldOffset(Offset = "0x8")]
			private int sloopStart;

			// Token: 0x04000B86 RID: 2950
			[Token(Token = "0x4000B86")]
			[FieldOffset(Offset = "0xC")]
			private int sloopEnd;

			// Token: 0x04000B87 RID: 2951
			[Token(Token = "0x4000B87")]
			[FieldOffset(Offset = "0x10")]
			private uint sloopFraction;

			// Token: 0x04000B88 RID: 2952
			[Token(Token = "0x4000B88")]
			[FieldOffset(Offset = "0x14")]
			private int sloopPlayCount;

			// Token: 0x0200020D RID: 525
			[Token(Token = "0x200020D")]
			public enum LoopType
			{
				// Token: 0x04000B8A RID: 2954
				[Token(Token = "0x4000B8A")]
				Forward,
				// Token: 0x04000B8B RID: 2955
				[Token(Token = "0x4000B8B")]
				Alternating,
				// Token: 0x04000B8C RID: 2956
				[Token(Token = "0x4000B8C")]
				Reverse,
				// Token: 0x04000B8D RID: 2957
				[Token(Token = "0x4000B8D")]
				Unknown = 32
			}
		}
	}
}
