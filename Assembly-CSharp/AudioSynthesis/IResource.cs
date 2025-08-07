using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis
{
	// Token: 0x020001EE RID: 494
	[Token(Token = "0x20001EE")]
	public interface IResource
	{
		// Token: 0x06000BAE RID: 2990
		[Token(Token = "0x6000BAE")]
		bool ReadAllowed();

		// Token: 0x06000BAF RID: 2991
		[Token(Token = "0x6000BAF")]
		bool WriteAllowed();

		// Token: 0x06000BB0 RID: 2992
		[Token(Token = "0x6000BB0")]
		bool DeleteAllowed();

		// Token: 0x06000BB1 RID: 2993
		[Token(Token = "0x6000BB1")]
		string GetName();

		// Token: 0x06000BB2 RID: 2994
		[Token(Token = "0x6000BB2")]
		System.IO.Stream OpenResourceForRead();

		// Token: 0x06000BB3 RID: 2995
		[Token(Token = "0x6000BB3")]
		System.IO.Stream OpenResourceForWrite();

		// Token: 0x06000BB4 RID: 2996
		[Token(Token = "0x6000BB4")]
		void DeleteResource();
	}
}
