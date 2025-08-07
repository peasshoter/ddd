using System;
using Il2CppDummyDll;

namespace LitJson
{
	// Token: 0x020002A7 RID: 679
	[Token(Token = "0x20002A7")]
	internal enum ParserToken
	{
		// Token: 0x04000FB4 RID: 4020
		[Token(Token = "0x4000FB4")]
		None = 65536,
		// Token: 0x04000FB5 RID: 4021
		[Token(Token = "0x4000FB5")]
		Number,
		// Token: 0x04000FB6 RID: 4022
		[Token(Token = "0x4000FB6")]
		True,
		// Token: 0x04000FB7 RID: 4023
		[Token(Token = "0x4000FB7")]
		False,
		// Token: 0x04000FB8 RID: 4024
		[Token(Token = "0x4000FB8")]
		Null,
		// Token: 0x04000FB9 RID: 4025
		[Token(Token = "0x4000FB9")]
		CharSeq,
		// Token: 0x04000FBA RID: 4026
		[Token(Token = "0x4000FBA")]
		Char,
		// Token: 0x04000FBB RID: 4027
		[Token(Token = "0x4000FBB")]
		Text,
		// Token: 0x04000FBC RID: 4028
		[Token(Token = "0x4000FBC")]
		Object,
		// Token: 0x04000FBD RID: 4029
		[Token(Token = "0x4000FBD")]
		ObjectPrime,
		// Token: 0x04000FBE RID: 4030
		[Token(Token = "0x4000FBE")]
		Pair,
		// Token: 0x04000FBF RID: 4031
		[Token(Token = "0x4000FBF")]
		PairRest,
		// Token: 0x04000FC0 RID: 4032
		[Token(Token = "0x4000FC0")]
		Array,
		// Token: 0x04000FC1 RID: 4033
		[Token(Token = "0x4000FC1")]
		ArrayPrime,
		// Token: 0x04000FC2 RID: 4034
		[Token(Token = "0x4000FC2")]
		Value,
		// Token: 0x04000FC3 RID: 4035
		[Token(Token = "0x4000FC3")]
		ValueRest,
		// Token: 0x04000FC4 RID: 4036
		[Token(Token = "0x4000FC4")]
		String,
		// Token: 0x04000FC5 RID: 4037
		[Token(Token = "0x4000FC5")]
		End,
		// Token: 0x04000FC6 RID: 4038
		[Token(Token = "0x4000FC6")]
		Epsilon
	}
}
