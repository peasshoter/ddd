using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x02000214 RID: 532
	[Token(Token = "0x2000214")]
	public struct PanComponent
	{
		// Token: 0x06000C91 RID: 3217 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C91")]
		[Address(RVA = "0x2CEF30", Offset = "0x2CDF30", VA = "0x102CEF30")]
		public PanComponent(float value, PanFormulaEnum formula)
		{
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C92")]
		[Address(RVA = "0x2CF0E0", Offset = "0x2CE0E0", VA = "0x102CF0E0")]
		public PanComponent(float right, float left)
		{
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000C93")]
		[Address(RVA = "0x2CEEA0", Offset = "0x2CDEA0", VA = "0x102CEEA0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000BBF RID: 3007
		[Token(Token = "0x4000BBF")]
		[FieldOffset(Offset = "0x0")]
		public float Left;

		// Token: 0x04000BC0 RID: 3008
		[Token(Token = "0x4000BC0")]
		[FieldOffset(Offset = "0x4")]
		public float Right;
	}
}
