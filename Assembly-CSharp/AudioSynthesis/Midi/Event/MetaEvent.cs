using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Midi.Event
{
	// Token: 0x02000248 RID: 584
	[Token(Token = "0x2000248")]
	public class MetaEvent : MidiEvent
	{
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x00004FE0 File Offset: 0x000031E0
		[Token(Token = "0x17000193")]
		public override int Channel
		{
			[Token(Token = "0x6000D7F")]
			[Address(RVA = "0x1F08C0", Offset = "0x1EF8C0", VA = "0x101F08C0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x00004FF8 File Offset: 0x000031F8
		[Token(Token = "0x17000194")]
		public override int Command
		{
			[Token(Token = "0x6000D80")]
			[Address(RVA = "0x1F08D0", Offset = "0x1EF8D0", VA = "0x101F08D0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x00005010 File Offset: 0x00003210
		[Token(Token = "0x17000195")]
		public int MetaStatus
		{
			[Token(Token = "0x6000D81")]
			[Address(RVA = "0x1F08E0", Offset = "0x1EF8E0", VA = "0x101F08E0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D82")]
		[Address(RVA = "0x1F0880", Offset = "0x1EF880", VA = "0x101F0880")]
		public MetaEvent(int delta, byte status, byte data1, byte data2)
		{
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D83")]
		[Address(RVA = "0x1F07B0", Offset = "0x1EF7B0", VA = "0x101F07B0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}
	}
}
