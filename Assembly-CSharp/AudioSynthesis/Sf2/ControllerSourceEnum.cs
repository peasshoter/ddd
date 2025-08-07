using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000223 RID: 547
	[Token(Token = "0x2000223")]
	public enum ControllerSourceEnum
	{
		// Token: 0x04000CA3 RID: 3235
		[Token(Token = "0x4000CA3")]
		NoController,
		// Token: 0x04000CA4 RID: 3236
		[Token(Token = "0x4000CA4")]
		NoteOnVelocity = 2,
		// Token: 0x04000CA5 RID: 3237
		[Token(Token = "0x4000CA5")]
		NoteOnKeyNumber,
		// Token: 0x04000CA6 RID: 3238
		[Token(Token = "0x4000CA6")]
		PolyPressure = 10,
		// Token: 0x04000CA7 RID: 3239
		[Token(Token = "0x4000CA7")]
		ChannelPressure = 13,
		// Token: 0x04000CA8 RID: 3240
		[Token(Token = "0x4000CA8")]
		PitchWheel,
		// Token: 0x04000CA9 RID: 3241
		[Token(Token = "0x4000CA9")]
		PitchWheelSensitivity = 16,
		// Token: 0x04000CAA RID: 3242
		[Token(Token = "0x4000CAA")]
		Link = 127
	}
}
