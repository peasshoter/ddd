using System;
using System.Collections.Generic;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x02000208 RID: 520
	[Token(Token = "0x2000208")]
	public class PlaylistChunk : Chunk
	{
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000122")]
		public System.Collections.Generic.IList<PlaylistChunk.Segment> SegmentList
		{
			[Token(Token = "0x6000C43")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C44")]
		[Address(RVA = "0x2CF870", Offset = "0x2CE870", VA = "0x102CF870")]
		public PlaylistChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000B75 RID: 2933
		[Token(Token = "0x4000B75")]
		[FieldOffset(Offset = "0x10")]
		private PlaylistChunk.Segment[] segments;

		// Token: 0x02000209 RID: 521
		[Token(Token = "0x2000209")]
		public class Segment
		{
			// Token: 0x17000123 RID: 291
			// (get) Token: 0x06000C45 RID: 3141 RVA: 0x000046B0 File Offset: 0x000028B0
			[Token(Token = "0x17000123")]
			public int CuePointId
			{
				[Token(Token = "0x6000C45")]
				[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000124 RID: 292
			// (get) Token: 0x06000C46 RID: 3142 RVA: 0x000046C8 File Offset: 0x000028C8
			[Token(Token = "0x17000124")]
			public int SampleLength
			{
				[Token(Token = "0x6000C46")]
				[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000125 RID: 293
			// (get) Token: 0x06000C47 RID: 3143 RVA: 0x000046E0 File Offset: 0x000028E0
			[Token(Token = "0x17000125")]
			public int RepeatCount
			{
				[Token(Token = "0x6000C47")]
				[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
				get
				{
					return 0;
				}
			}

			// Token: 0x06000C48 RID: 3144 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000C48")]
			[Address(RVA = "0x2CFE50", Offset = "0x2CEE50", VA = "0x102CFE50")]
			public Segment(System.IO.BinaryReader reader)
			{
			}

			// Token: 0x04000B76 RID: 2934
			[Token(Token = "0x4000B76")]
			[FieldOffset(Offset = "0x8")]
			private int segmentCuePointId;

			// Token: 0x04000B77 RID: 2935
			[Token(Token = "0x4000B77")]
			[FieldOffset(Offset = "0xC")]
			private int segmentLength;

			// Token: 0x04000B78 RID: 2936
			[Token(Token = "0x4000B78")]
			[FieldOffset(Offset = "0x10")]
			private int segmentRepeats;
		}
	}
}
