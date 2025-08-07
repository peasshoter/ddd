using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components.Effects
{
	// Token: 0x02000279 RID: 633
	[Token(Token = "0x2000279")]
	public interface IAudioEffect
	{
		// Token: 0x06000EA9 RID: 3753
		[Token(Token = "0x6000EA9")]
		void ApplyEffect(float[] source);

		// Token: 0x06000EAA RID: 3754
		[Token(Token = "0x6000EAA")]
		void ApplyEffect(float[] source1, float[] source2);

		// Token: 0x06000EAB RID: 3755
		[Token(Token = "0x6000EAB")]
		void Reset();
	}
}
