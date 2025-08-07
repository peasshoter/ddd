using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Descriptors
{
	// Token: 0x02000261 RID: 609
	[Token(Token = "0x2000261")]
	public interface IDescriptor
	{
		// Token: 0x06000E29 RID: 3625
		[Token(Token = "0x6000E29")]
		void Read(string[] description);

		// Token: 0x06000E2A RID: 3626
		[Token(Token = "0x6000E2A")]
		int Read(System.IO.BinaryReader reader);

		// Token: 0x06000E2B RID: 3627
		[Token(Token = "0x6000E2B")]
		int Write(System.IO.BinaryWriter writer);
	}
}
