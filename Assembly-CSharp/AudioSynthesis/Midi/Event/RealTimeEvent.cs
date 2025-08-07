using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Midi.Event
{
	// Token: 0x0200024C RID: 588
	[Token(Token = "0x200024C")]
	public class RealTimeEvent : MidiEvent
	{
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x000050B8 File Offset: 0x000032B8
		[Token(Token = "0x1700019D")]
		public override int Channel
		{
			[Token(Token = "0x6000D90")]
			[Address(RVA = "0x1F08C0", Offset = "0x1EF8C0", VA = "0x101F08C0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x000050D0 File Offset: 0x000032D0
		[Token(Token = "0x1700019E")]
		public override int Command
		{
			[Token(Token = "0x6000D91")]
			[Address(RVA = "0x1F08D0", Offset = "0x1EF8D0", VA = "0x101F08D0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D92")]
		[Address(RVA = "0x1F0880", Offset = "0x1EF880", VA = "0x101F0880")]
		public RealTimeEvent(int delta, byte status, byte data1, byte data2)
		{
		}
	}
}
