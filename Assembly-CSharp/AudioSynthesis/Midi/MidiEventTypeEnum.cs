using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Midi
{
	// Token: 0x02000241 RID: 577
	[Token(Token = "0x2000241")]
	public enum MidiEventTypeEnum
	{
		// Token: 0x04000D17 RID: 3351
		[Token(Token = "0x4000D17")]
		NoteOff = 128,
		// Token: 0x04000D18 RID: 3352
		[Token(Token = "0x4000D18")]
		NoteOn = 144,
		// Token: 0x04000D19 RID: 3353
		[Token(Token = "0x4000D19")]
		NoteAftertouch = 160,
		// Token: 0x04000D1A RID: 3354
		[Token(Token = "0x4000D1A")]
		Controller = 176,
		// Token: 0x04000D1B RID: 3355
		[Token(Token = "0x4000D1B")]
		ProgramChange = 192,
		// Token: 0x04000D1C RID: 3356
		[Token(Token = "0x4000D1C")]
		ChannelAftertouch = 208,
		// Token: 0x04000D1D RID: 3357
		[Token(Token = "0x4000D1D")]
		PitchBend = 224
	}
}
