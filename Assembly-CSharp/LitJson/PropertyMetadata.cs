using System;
using System.Reflection;
using Il2CppDummyDll;

namespace LitJson
{
	// Token: 0x02000292 RID: 658
	[Token(Token = "0x2000292")]
	internal struct PropertyMetadata
	{
		// Token: 0x04000F35 RID: 3893
		[Token(Token = "0x4000F35")]
		[FieldOffset(Offset = "0x0")]
		public System.Reflection.MemberInfo Info;

		// Token: 0x04000F36 RID: 3894
		[Token(Token = "0x4000F36")]
		[FieldOffset(Offset = "0x4")]
		public bool IsField;

		// Token: 0x04000F37 RID: 3895
		[Token(Token = "0x4000F37")]
		[FieldOffset(Offset = "0x8")]
		public System.Type Type;
	}
}
