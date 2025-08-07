using System;
using Il2CppDummyDll;

namespace MidiParser
{
	// Token: 0x020002AD RID: 685
	[Token(Token = "0x20002AD")]
	public enum MidiEventType : byte
	{
		// Token: 0x04000FD7 RID: 4055
		[Token(Token = "0x4000FD7")]
		NoteOff = 128,
		// Token: 0x04000FD8 RID: 4056
		[Token(Token = "0x4000FD8")]
		NoteOn = 144,
		// Token: 0x04000FD9 RID: 4057
		[Token(Token = "0x4000FD9")]
		KeyAfterTouch = 160,
		// Token: 0x04000FDA RID: 4058
		[Token(Token = "0x4000FDA")]
		ControlChange = 176,
		// Token: 0x04000FDB RID: 4059
		[Token(Token = "0x4000FDB")]
		ProgramChange = 192,
		// Token: 0x04000FDC RID: 4060
		[Token(Token = "0x4000FDC")]
		ChannelAfterTouch = 208,
		// Token: 0x04000FDD RID: 4061
		[Token(Token = "0x4000FDD")]
		PitchBendChange = 224,
		// Token: 0x04000FDE RID: 4062
		[Token(Token = "0x4000FDE")]
		MetaEvent = 255
	}
}
