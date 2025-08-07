using System;
using Il2CppDummyDll;

namespace MidiParser
{
	// Token: 0x020002B0 RID: 688
	[Token(Token = "0x20002B0")]
	public enum MetaEventType : byte
	{
		// Token: 0x04000FEB RID: 4075
		[Token(Token = "0x4000FEB")]
		Tempo = 81,
		// Token: 0x04000FEC RID: 4076
		[Token(Token = "0x4000FEC")]
		TimeSignature = 88,
		// Token: 0x04000FED RID: 4077
		[Token(Token = "0x4000FED")]
		KeySignature
	}
}
