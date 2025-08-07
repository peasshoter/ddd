using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Wave
{
	// Token: 0x020001EF RID: 495
	[Token(Token = "0x20001EF")]
	public abstract class PcmData
	{
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x000041D0 File Offset: 0x000023D0
		[Token(Token = "0x170000F0")]
		public int Length
		{
			[Token(Token = "0x6000BB5")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x000041E8 File Offset: 0x000023E8
		[Token(Token = "0x170000F1")]
		public int BytesPerSample
		{
			[Token(Token = "0x6000BB6")]
			[Address(RVA = "0x1F08D0", Offset = "0x1EF8D0", VA = "0x101F08D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x00004200 File Offset: 0x00002400
		[Token(Token = "0x170000F2")]
		public int BitsPerSample
		{
			[Token(Token = "0x6000BB7")]
			[Address(RVA = "0x2CF5E0", Offset = "0x2CE5E0", VA = "0x102CF5E0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BB8")]
		[Address(RVA = "0x2CF460", Offset = "0x2CE460", VA = "0x102CF460")]
		protected PcmData(int bits, byte[] pcmData, bool isDataInLittleEndianFormat)
		{
		}

		// Token: 0x170000F3 RID: 243
		[Token(Token = "0x170000F3")]
		public abstract float this[int index]
		{
			[Token(Token = "0x6000BB9")]
			get;
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BBA")]
		[Address(RVA = "0x2CF2D0", Offset = "0x2CE2D0", VA = "0x102CF2D0")]
		public static PcmData Create(int bits, byte[] pcmData, bool isDataInLittleEndianFormat)
		{
			return null;
		}

		// Token: 0x04000B34 RID: 2868
		[Token(Token = "0x4000B34")]
		[FieldOffset(Offset = "0x8")]
		protected byte[] data;

		// Token: 0x04000B35 RID: 2869
		[Token(Token = "0x4000B35")]
		[FieldOffset(Offset = "0xC")]
		protected byte bytes;

		// Token: 0x04000B36 RID: 2870
		[Token(Token = "0x4000B36")]
		[FieldOffset(Offset = "0x10")]
		protected int length;
	}
}
