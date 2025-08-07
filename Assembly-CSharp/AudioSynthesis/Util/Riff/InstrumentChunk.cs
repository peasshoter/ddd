using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x02000203 RID: 515
	[Token(Token = "0x2000203")]
	public class InstrumentChunk : Chunk
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x00004530 File Offset: 0x00002730
		[Token(Token = "0x1700010D")]
		public byte Note
		{
			[Token(Token = "0x6000C29")]
			[Address(RVA = "0x1F42F0", Offset = "0x1F32F0", VA = "0x101F42F0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000C2A RID: 3114 RVA: 0x00004548 File Offset: 0x00002748
		[Token(Token = "0x1700010E")]
		public int FineTuneCents
		{
			[Token(Token = "0x6000C2A")]
			[Address(RVA = "0x2CE400", Offset = "0x2CD400", VA = "0x102CE400")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x00004560 File Offset: 0x00002760
		[Token(Token = "0x1700010F")]
		public double Gain
		{
			[Token(Token = "0x6000C2B")]
			[Address(RVA = "0x2CE410", Offset = "0x2CD410", VA = "0x102CE410")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x00004578 File Offset: 0x00002778
		[Token(Token = "0x17000110")]
		public byte LowNote
		{
			[Token(Token = "0x6000C2C")]
			[Address(RVA = "0x2CE450", Offset = "0x2CD450", VA = "0x102CE450")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x00004590 File Offset: 0x00002790
		[Token(Token = "0x17000111")]
		public byte HighNote
		{
			[Token(Token = "0x6000C2D")]
			[Address(RVA = "0x1F13C0", Offset = "0x1F03C0", VA = "0x101F13C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x000045A8 File Offset: 0x000027A8
		[Token(Token = "0x17000112")]
		public byte LowVelocity
		{
			[Token(Token = "0x6000C2E")]
			[Address(RVA = "0x227950", Offset = "0x226950", VA = "0x10227950")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000C2F RID: 3119 RVA: 0x000045C0 File Offset: 0x000027C0
		[Token(Token = "0x17000113")]
		public byte HighVelocity
		{
			[Token(Token = "0x6000C2F")]
			[Address(RVA = "0x2CE440", Offset = "0x2CD440", VA = "0x102CE440")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C30")]
		[Address(RVA = "0x2CE320", Offset = "0x2CD320", VA = "0x102CE320")]
		public InstrumentChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000B60 RID: 2912
		[Token(Token = "0x4000B60")]
		[FieldOffset(Offset = "0x10")]
		private byte instNote;

		// Token: 0x04000B61 RID: 2913
		[Token(Token = "0x4000B61")]
		[FieldOffset(Offset = "0x11")]
		private sbyte instFineTune;

		// Token: 0x04000B62 RID: 2914
		[Token(Token = "0x4000B62")]
		[FieldOffset(Offset = "0x12")]
		private sbyte instGain;

		// Token: 0x04000B63 RID: 2915
		[Token(Token = "0x4000B63")]
		[FieldOffset(Offset = "0x13")]
		private byte instLowNote;

		// Token: 0x04000B64 RID: 2916
		[Token(Token = "0x4000B64")]
		[FieldOffset(Offset = "0x14")]
		private byte instHighNote;

		// Token: 0x04000B65 RID: 2917
		[Token(Token = "0x4000B65")]
		[FieldOffset(Offset = "0x15")]
		private byte instLowVelocity;

		// Token: 0x04000B66 RID: 2918
		[Token(Token = "0x4000B66")]
		[FieldOffset(Offset = "0x16")]
		private byte instHighVelocity;
	}
}
