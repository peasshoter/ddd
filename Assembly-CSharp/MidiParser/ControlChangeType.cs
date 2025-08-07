using System;
using Il2CppDummyDll;

namespace MidiParser
{
	// Token: 0x020002AE RID: 686
	[Token(Token = "0x20002AE")]
	public enum ControlChangeType : byte
	{
		// Token: 0x04000FE0 RID: 4064
		[Token(Token = "0x4000FE0")]
		BankSelect,
		// Token: 0x04000FE1 RID: 4065
		[Token(Token = "0x4000FE1")]
		Modulation,
		// Token: 0x04000FE2 RID: 4066
		[Token(Token = "0x4000FE2")]
		Volume = 7,
		// Token: 0x04000FE3 RID: 4067
		[Token(Token = "0x4000FE3")]
		Balance,
		// Token: 0x04000FE4 RID: 4068
		[Token(Token = "0x4000FE4")]
		Pan = 10,
		// Token: 0x04000FE5 RID: 4069
		[Token(Token = "0x4000FE5")]
		Sustain = 64
	}
}
