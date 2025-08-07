using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000220 RID: 544
	[Token(Token = "0x2000220")]
	public enum SFSampleLink
	{
		// Token: 0x04000C59 RID: 3161
		[Token(Token = "0x4000C59")]
		MonoSample = 1,
		// Token: 0x04000C5A RID: 3162
		[Token(Token = "0x4000C5A")]
		RightSample,
		// Token: 0x04000C5B RID: 3163
		[Token(Token = "0x4000C5B")]
		LeftSample = 4,
		// Token: 0x04000C5C RID: 3164
		[Token(Token = "0x4000C5C")]
		LinkedSample = 8,
		// Token: 0x04000C5D RID: 3165
		[Token(Token = "0x4000C5D")]
		RomMonoSample = 32769,
		// Token: 0x04000C5E RID: 3166
		[Token(Token = "0x4000C5E")]
		RomRightSample,
		// Token: 0x04000C5F RID: 3167
		[Token(Token = "0x4000C5F")]
		RomLeftSample = 32772,
		// Token: 0x04000C60 RID: 3168
		[Token(Token = "0x4000C60")]
		RomLinkedSample = 32776
	}
}
