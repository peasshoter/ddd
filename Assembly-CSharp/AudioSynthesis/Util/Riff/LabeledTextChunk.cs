using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x02000205 RID: 517
	[Token(Token = "0x2000205")]
	public class LabeledTextChunk : Chunk
	{
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x000045F0 File Offset: 0x000027F0
		[Token(Token = "0x17000116")]
		public int CuePointId
		{
			[Token(Token = "0x6000C34")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000C35 RID: 3125 RVA: 0x00004608 File Offset: 0x00002808
		[Token(Token = "0x17000117")]
		public int SampleLength
		{
			[Token(Token = "0x6000C35")]
			[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000C36 RID: 3126 RVA: 0x00004620 File Offset: 0x00002820
		[Token(Token = "0x17000118")]
		public int PurposeId
		{
			[Token(Token = "0x6000C36")]
			[Address(RVA = "0x1F3D60", Offset = "0x1F2D60", VA = "0x101F3D60")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000C37 RID: 3127 RVA: 0x00004638 File Offset: 0x00002838
		[Token(Token = "0x17000119")]
		public short Country
		{
			[Token(Token = "0x6000C37")]
			[Address(RVA = "0x2CE620", Offset = "0x2CD620", VA = "0x102CE620")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000C38 RID: 3128 RVA: 0x00004650 File Offset: 0x00002850
		[Token(Token = "0x1700011A")]
		public short Language
		{
			[Token(Token = "0x6000C38")]
			[Address(RVA = "0x2CE630", Offset = "0x2CD630", VA = "0x102CE630")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x00004668 File Offset: 0x00002868
		[Token(Token = "0x1700011B")]
		public short Dialect
		{
			[Token(Token = "0x6000C39")]
			[Address(RVA = "0x2CDDC0", Offset = "0x2CCDC0", VA = "0x102CDDC0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000C3A RID: 3130 RVA: 0x00004680 File Offset: 0x00002880
		[Token(Token = "0x1700011C")]
		public short CodePage
		{
			[Token(Token = "0x6000C3A")]
			[Address(RVA = "0x2CDDB0", Offset = "0x2CCDB0", VA = "0x102CDDB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011D")]
		public string Text
		{
			[Token(Token = "0x6000C3B")]
			[Address(RVA = "0x1F13A0", Offset = "0x1F03A0", VA = "0x101F13A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C3C")]
		[Address(RVA = "0x2CE500", Offset = "0x2CD500", VA = "0x102CE500")]
		public LabeledTextChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000B69 RID: 2921
		[Token(Token = "0x4000B69")]
		[FieldOffset(Offset = "0x10")]
		private int lbltxtCuePointId;

		// Token: 0x04000B6A RID: 2922
		[Token(Token = "0x4000B6A")]
		[FieldOffset(Offset = "0x14")]
		private int lbltxtSampleLength;

		// Token: 0x04000B6B RID: 2923
		[Token(Token = "0x4000B6B")]
		[FieldOffset(Offset = "0x18")]
		private int lbltxtPurposeId;

		// Token: 0x04000B6C RID: 2924
		[Token(Token = "0x4000B6C")]
		[FieldOffset(Offset = "0x1C")]
		private short lbltxtCountry;

		// Token: 0x04000B6D RID: 2925
		[Token(Token = "0x4000B6D")]
		[FieldOffset(Offset = "0x1E")]
		private short lbltxtLanguage;

		// Token: 0x04000B6E RID: 2926
		[Token(Token = "0x4000B6E")]
		[FieldOffset(Offset = "0x20")]
		private short lbltxtDialect;

		// Token: 0x04000B6F RID: 2927
		[Token(Token = "0x4000B6F")]
		[FieldOffset(Offset = "0x22")]
		private short lbltxtCodePage;

		// Token: 0x04000B70 RID: 2928
		[Token(Token = "0x4000B70")]
		[FieldOffset(Offset = "0x24")]
		private string lbltxtText;
	}
}
