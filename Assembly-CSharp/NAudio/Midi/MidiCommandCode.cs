using System;
using Il2CppDummyDll;

namespace NAudio.Midi
{
	// Token: 0x02000186 RID: 390
	[Token(Token = "0x2000186")]
	public enum MidiCommandCode : byte
	{
		// Token: 0x04000A72 RID: 2674
		[Token(Token = "0x4000A72")]
		NoteOff = 128,
		// Token: 0x04000A73 RID: 2675
		[Token(Token = "0x4000A73")]
		NoteOn = 144,
		// Token: 0x04000A74 RID: 2676
		[Token(Token = "0x4000A74")]
		KeyAfterTouch = 160,
		// Token: 0x04000A75 RID: 2677
		[Token(Token = "0x4000A75")]
		ControlChange = 176,
		// Token: 0x04000A76 RID: 2678
		[Token(Token = "0x4000A76")]
		PatchChange = 192,
		// Token: 0x04000A77 RID: 2679
		[Token(Token = "0x4000A77")]
		ChannelAfterTouch = 208,
		// Token: 0x04000A78 RID: 2680
		[Token(Token = "0x4000A78")]
		PitchWheelChange = 224,
		// Token: 0x04000A79 RID: 2681
		[Token(Token = "0x4000A79")]
		Sysex = 240,
		// Token: 0x04000A7A RID: 2682
		[Token(Token = "0x4000A7A")]
		Eox = 247,
		// Token: 0x04000A7B RID: 2683
		[Token(Token = "0x4000A7B")]
		TimingClock,
		// Token: 0x04000A7C RID: 2684
		[Token(Token = "0x4000A7C")]
		StartSequence = 250,
		// Token: 0x04000A7D RID: 2685
		[Token(Token = "0x4000A7D")]
		ContinueSequence,
		// Token: 0x04000A7E RID: 2686
		[Token(Token = "0x4000A7E")]
		StopSequence,
		// Token: 0x04000A7F RID: 2687
		[Token(Token = "0x4000A7F")]
		AutoSensing = 254,
		// Token: 0x04000A80 RID: 2688
		[Token(Token = "0x4000A80")]
		MetaEvent
	}
}
