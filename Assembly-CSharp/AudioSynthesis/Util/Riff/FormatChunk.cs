using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x02000201 RID: 513
	[Token(Token = "0x2000201")]
	public class FormatChunk : Chunk
	{
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x000044A0 File Offset: 0x000026A0
		[Token(Token = "0x17000106")]
		public FormatChunk.CompressionCode FormatCode
		{
			[Token(Token = "0x6000C21")]
			[Address(RVA = "0x2CDDD0", Offset = "0x2CCDD0", VA = "0x102CDDD0")]
			get
			{
				return FormatChunk.CompressionCode.Unknown;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x000044B8 File Offset: 0x000026B8
		[Token(Token = "0x17000107")]
		public short ChannelCount
		{
			[Token(Token = "0x6000C22")]
			[Address(RVA = "0x1F8D00", Offset = "0x1F7D00", VA = "0x101F8D00")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x000044D0 File Offset: 0x000026D0
		[Token(Token = "0x17000108")]
		public int SampleRate
		{
			[Token(Token = "0x6000C23")]
			[Address(RVA = "0x1F3D60", Offset = "0x1F2D60", VA = "0x101F3D60")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x000044E8 File Offset: 0x000026E8
		[Token(Token = "0x17000109")]
		public int AverageBytesPerSecond
		{
			[Token(Token = "0x6000C24")]
			[Address(RVA = "0x1F3D70", Offset = "0x1F2D70", VA = "0x101F3D70")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x00004500 File Offset: 0x00002700
		[Token(Token = "0x1700010A")]
		public short BlockAlign
		{
			[Token(Token = "0x6000C25")]
			[Address(RVA = "0x2CDDC0", Offset = "0x2CCDC0", VA = "0x102CDDC0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x00004518 File Offset: 0x00002718
		[Token(Token = "0x1700010B")]
		public short BitsPerSample
		{
			[Token(Token = "0x6000C26")]
			[Address(RVA = "0x2CDDB0", Offset = "0x2CCDB0", VA = "0x102CDDB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700010C")]
		public byte[] ExtendedData
		{
			[Token(Token = "0x6000C27")]
			[Address(RVA = "0x1F13A0", Offset = "0x1F03A0", VA = "0x101F13A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C28")]
		[Address(RVA = "0x2CDC30", Offset = "0x2CCC30", VA = "0x102CDC30")]
		public FormatChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000B50 RID: 2896
		[Token(Token = "0x4000B50")]
		[FieldOffset(Offset = "0x10")]
		private int formatCompressionCode;

		// Token: 0x04000B51 RID: 2897
		[Token(Token = "0x4000B51")]
		[FieldOffset(Offset = "0x14")]
		private short formatChannels;

		// Token: 0x04000B52 RID: 2898
		[Token(Token = "0x4000B52")]
		[FieldOffset(Offset = "0x18")]
		private int formatSampleRate;

		// Token: 0x04000B53 RID: 2899
		[Token(Token = "0x4000B53")]
		[FieldOffset(Offset = "0x1C")]
		private int formatByteRate;

		// Token: 0x04000B54 RID: 2900
		[Token(Token = "0x4000B54")]
		[FieldOffset(Offset = "0x20")]
		private short formatBlockAlign;

		// Token: 0x04000B55 RID: 2901
		[Token(Token = "0x4000B55")]
		[FieldOffset(Offset = "0x22")]
		private short formatBitsPerSample;

		// Token: 0x04000B56 RID: 2902
		[Token(Token = "0x4000B56")]
		[FieldOffset(Offset = "0x24")]
		private byte[] formatExtendedData;

		// Token: 0x02000202 RID: 514
		[Token(Token = "0x2000202")]
		public enum CompressionCode
		{
			// Token: 0x04000B58 RID: 2904
			[Token(Token = "0x4000B58")]
			Unknown,
			// Token: 0x04000B59 RID: 2905
			[Token(Token = "0x4000B59")]
			Pcm,
			// Token: 0x04000B5A RID: 2906
			[Token(Token = "0x4000B5A")]
			MicrosoftAdpcm,
			// Token: 0x04000B5B RID: 2907
			[Token(Token = "0x4000B5B")]
			IeeeFloat,
			// Token: 0x04000B5C RID: 2908
			[Token(Token = "0x4000B5C")]
			Alaw = 6,
			// Token: 0x04000B5D RID: 2909
			[Token(Token = "0x4000B5D")]
			Mulaw,
			// Token: 0x04000B5E RID: 2910
			[Token(Token = "0x4000B5E")]
			Extensible = 65534,
			// Token: 0x04000B5F RID: 2911
			[Token(Token = "0x4000B5F")]
			Experimental
		}
	}
}
