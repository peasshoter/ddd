using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace MidiParser
{
	// Token: 0x020002AA RID: 682
	[Token(Token = "0x20002AA")]
	public class MidiTrack
	{
		// Token: 0x060010E4 RID: 4324 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010E4")]
		[Address(RVA = "0x22C4C0", Offset = "0x22B4C0", VA = "0x1022C4C0")]
		public MidiTrack()
		{
		}

		// Token: 0x04000FCB RID: 4043
		[Token(Token = "0x4000FCB")]
		[FieldOffset(Offset = "0x8")]
		public int Index;

		// Token: 0x04000FCC RID: 4044
		[Token(Token = "0x4000FCC")]
		[FieldOffset(Offset = "0xC")]
		public System.Collections.Generic.List<MidiEvent> MidiEvents;

		// Token: 0x04000FCD RID: 4045
		[Token(Token = "0x4000FCD")]
		[FieldOffset(Offset = "0x10")]
		public System.Collections.Generic.List<TextEvent> TextEvents;
	}
}
