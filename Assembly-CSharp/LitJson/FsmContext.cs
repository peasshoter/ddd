using System;
using Il2CppDummyDll;

namespace LitJson
{
	// Token: 0x020002A4 RID: 676
	[Token(Token = "0x20002A4")]
	internal class FsmContext
	{
		// Token: 0x060010A8 RID: 4264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010A8")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public FsmContext()
		{
		}

		// Token: 0x04000FA1 RID: 4001
		[Token(Token = "0x4000FA1")]
		[FieldOffset(Offset = "0x8")]
		public bool Return;

		// Token: 0x04000FA2 RID: 4002
		[Token(Token = "0x4000FA2")]
		[FieldOffset(Offset = "0xC")]
		public int NextState;

		// Token: 0x04000FA3 RID: 4003
		[Token(Token = "0x4000FA3")]
		[FieldOffset(Offset = "0x10")]
		public Lexer L;

		// Token: 0x04000FA4 RID: 4004
		[Token(Token = "0x4000FA4")]
		[FieldOffset(Offset = "0x14")]
		public int StateStack;
	}
}
