using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Midi.Event
{
	// Token: 0x0200024B RID: 587
	[Token(Token = "0x200024B")]
	public class MidiEvent
	{
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x00005040 File Offset: 0x00003240
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000198")]
		public int DeltaTime
		{
			[Token(Token = "0x6000D88")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000D89")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			set
			{
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x00005058 File Offset: 0x00003258
		[Token(Token = "0x17000199")]
		public virtual int Channel
		{
			[Token(Token = "0x6000D8A")]
			[Address(RVA = "0x1F0A90", Offset = "0x1EFA90", VA = "0x101F0A90", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000D8B RID: 3467 RVA: 0x00005070 File Offset: 0x00003270
		[Token(Token = "0x1700019A")]
		public virtual int Command
		{
			[Token(Token = "0x6000D8B")]
			[Address(RVA = "0x1F0AA0", Offset = "0x1EFAA0", VA = "0x101F0AA0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x00005088 File Offset: 0x00003288
		[Token(Token = "0x1700019B")]
		public int Data1
		{
			[Token(Token = "0x6000D8C")]
			[Address(RVA = "0x1F08E0", Offset = "0x1EF8E0", VA = "0x101F08E0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000D8D RID: 3469 RVA: 0x000050A0 File Offset: 0x000032A0
		[Token(Token = "0x1700019C")]
		public int Data2
		{
			[Token(Token = "0x6000D8D")]
			[Address(RVA = "0x1F0AB0", Offset = "0x1EFAB0", VA = "0x101F0AB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D8E")]
		[Address(RVA = "0x1F0880", Offset = "0x1EF880", VA = "0x101F0880")]
		public MidiEvent(int delta, byte status, byte data1, byte data2)
		{
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D8F")]
		[Address(RVA = "0x1F0900", Offset = "0x1EF900", VA = "0x101F0900", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000D86 RID: 3462
		[Token(Token = "0x4000D86")]
		[FieldOffset(Offset = "0x8")]
		protected int time;

		// Token: 0x04000D87 RID: 3463
		[Token(Token = "0x4000D87")]
		[FieldOffset(Offset = "0xC")]
		protected int message;
	}
}
