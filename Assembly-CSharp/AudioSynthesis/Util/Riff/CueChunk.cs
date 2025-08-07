using System;
using System.Collections.Generic;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x020001FD RID: 509
	[Token(Token = "0x20001FD")]
	public class CueChunk : Chunk
	{
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000C14 RID: 3092 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000FD")]
		public System.Collections.Generic.IList<CueChunk.CuePoint> CuePoints
		{
			[Token(Token = "0x6000C14")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C15")]
		[Address(RVA = "0x2CD1D0", Offset = "0x2CC1D0", VA = "0x102CD1D0")]
		public CueChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000B47 RID: 2887
		[Token(Token = "0x4000B47")]
		[FieldOffset(Offset = "0x10")]
		private CueChunk.CuePoint[] cues;

		// Token: 0x020001FE RID: 510
		[Token(Token = "0x20001FE")]
		public class CuePoint
		{
			// Token: 0x170000FE RID: 254
			// (get) Token: 0x06000C16 RID: 3094 RVA: 0x00004410 File Offset: 0x00002610
			[Token(Token = "0x170000FE")]
			public int Id
			{
				[Token(Token = "0x6000C16")]
				[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
				get
				{
					return 0;
				}
			}

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x06000C17 RID: 3095 RVA: 0x00004428 File Offset: 0x00002628
			[Token(Token = "0x170000FF")]
			public int Position
			{
				[Token(Token = "0x6000C17")]
				[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000100 RID: 256
			// (get) Token: 0x06000C18 RID: 3096 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000100")]
			public string DataChunkId
			{
				[Token(Token = "0x6000C18")]
				[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000101 RID: 257
			// (get) Token: 0x06000C19 RID: 3097 RVA: 0x00004440 File Offset: 0x00002640
			[Token(Token = "0x17000101")]
			public int ChunkStart
			{
				[Token(Token = "0x6000C19")]
				[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000102 RID: 258
			// (get) Token: 0x06000C1A RID: 3098 RVA: 0x00004458 File Offset: 0x00002658
			[Token(Token = "0x17000102")]
			public int BlockStart
			{
				[Token(Token = "0x6000C1A")]
				[Address(RVA = "0x1F3D60", Offset = "0x1F2D60", VA = "0x101F3D60")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000103 RID: 259
			// (get) Token: 0x06000C1B RID: 3099 RVA: 0x00004470 File Offset: 0x00002670
			[Token(Token = "0x17000103")]
			public int SampleOffset
			{
				[Token(Token = "0x6000C1B")]
				[Address(RVA = "0x1F3D70", Offset = "0x1F2D70", VA = "0x101F3D70")]
				get
				{
					return 0;
				}
			}

			// Token: 0x06000C1C RID: 3100 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000C1C")]
			[Address(RVA = "0x2CD380", Offset = "0x2CC380", VA = "0x102CD380")]
			public CuePoint(System.IO.BinaryReader reader)
			{
			}

			// Token: 0x04000B48 RID: 2888
			[Token(Token = "0x4000B48")]
			[FieldOffset(Offset = "0x8")]
			private int cueId;

			// Token: 0x04000B49 RID: 2889
			[Token(Token = "0x4000B49")]
			[FieldOffset(Offset = "0xC")]
			private int cuePosition;

			// Token: 0x04000B4A RID: 2890
			[Token(Token = "0x4000B4A")]
			[FieldOffset(Offset = "0x10")]
			private string cueDataChunkId;

			// Token: 0x04000B4B RID: 2891
			[Token(Token = "0x4000B4B")]
			[FieldOffset(Offset = "0x14")]
			private int cueChunkStart;

			// Token: 0x04000B4C RID: 2892
			[Token(Token = "0x4000B4C")]
			[FieldOffset(Offset = "0x18")]
			private int cueBlockStart;

			// Token: 0x04000B4D RID: 2893
			[Token(Token = "0x4000B4D")]
			[FieldOffset(Offset = "0x1C")]
			private int cueSampleOffset;
		}
	}
}
