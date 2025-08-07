using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Midi
{
	// Token: 0x02000242 RID: 578
	[Token(Token = "0x2000242")]
	public enum MetaEventTypeEnum
	{
		// Token: 0x04000D1F RID: 3359
		[Token(Token = "0x4000D1F")]
		SequenceNumber,
		// Token: 0x04000D20 RID: 3360
		[Token(Token = "0x4000D20")]
		TextEvent,
		// Token: 0x04000D21 RID: 3361
		[Token(Token = "0x4000D21")]
		CopyrightNotice,
		// Token: 0x04000D22 RID: 3362
		[Token(Token = "0x4000D22")]
		SequenceOrTrackName,
		// Token: 0x04000D23 RID: 3363
		[Token(Token = "0x4000D23")]
		InstrumentName,
		// Token: 0x04000D24 RID: 3364
		[Token(Token = "0x4000D24")]
		LyricText,
		// Token: 0x04000D25 RID: 3365
		[Token(Token = "0x4000D25")]
		MarkerText,
		// Token: 0x04000D26 RID: 3366
		[Token(Token = "0x4000D26")]
		CuePoint,
		// Token: 0x04000D27 RID: 3367
		[Token(Token = "0x4000D27")]
		MidiChannel = 32,
		// Token: 0x04000D28 RID: 3368
		[Token(Token = "0x4000D28")]
		MidiPort,
		// Token: 0x04000D29 RID: 3369
		[Token(Token = "0x4000D29")]
		EndOfTrack = 47,
		// Token: 0x04000D2A RID: 3370
		[Token(Token = "0x4000D2A")]
		Tempo = 81,
		// Token: 0x04000D2B RID: 3371
		[Token(Token = "0x4000D2B")]
		SmpteOffset = 84,
		// Token: 0x04000D2C RID: 3372
		[Token(Token = "0x4000D2C")]
		TimeSignature = 88,
		// Token: 0x04000D2D RID: 3373
		[Token(Token = "0x4000D2D")]
		KeySignature,
		// Token: 0x04000D2E RID: 3374
		[Token(Token = "0x4000D2E")]
		SequencerSpecific = 127
	}
}
