using System;
using Il2CppDummyDll;

namespace LitJson
{
	// Token: 0x020002A2 RID: 674
	[Token(Token = "0x20002A2")]
	internal class WriterContext
	{
		// Token: 0x06001082 RID: 4226 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001082")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public WriterContext()
		{
		}

		// Token: 0x04000F90 RID: 3984
		[Token(Token = "0x4000F90")]
		[FieldOffset(Offset = "0x8")]
		public int Count;

		// Token: 0x04000F91 RID: 3985
		[Token(Token = "0x4000F91")]
		[FieldOffset(Offset = "0xC")]
		public bool InArray;

		// Token: 0x04000F92 RID: 3986
		[Token(Token = "0x4000F92")]
		[FieldOffset(Offset = "0xD")]
		public bool InObject;

		// Token: 0x04000F93 RID: 3987
		[Token(Token = "0x4000F93")]
		[FieldOffset(Offset = "0xE")]
		public bool ExpectingValue;

		// Token: 0x04000F94 RID: 3988
		[Token(Token = "0x4000F94")]
		[FieldOffset(Offset = "0x10")]
		public int Padding;
	}
}
