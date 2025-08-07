using System;
using Il2CppDummyDll;

namespace MidiJack
{
	// Token: 0x02000197 RID: 407
	[Token(Token = "0x2000197")]
	public struct MidiMessage
	{
		// Token: 0x06000A55 RID: 2645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A55")]
		[Address(RVA = "0x2C4B80", Offset = "0x2C3B80", VA = "0x102C4B80")]
		public MidiMessage(ulong data)
		{
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000A56")]
		[Address(RVA = "0x2C49D0", Offset = "0x2C39D0", VA = "0x102C49D0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000AC8 RID: 2760
		[Token(Token = "0x4000AC8")]
		[FieldOffset(Offset = "0x0")]
		public uint source;

		// Token: 0x04000AC9 RID: 2761
		[Token(Token = "0x4000AC9")]
		[FieldOffset(Offset = "0x4")]
		public byte status;

		// Token: 0x04000ACA RID: 2762
		[Token(Token = "0x4000ACA")]
		[FieldOffset(Offset = "0x5")]
		public byte data1;

		// Token: 0x04000ACB RID: 2763
		[Token(Token = "0x4000ACB")]
		[FieldOffset(Offset = "0x6")]
		public byte data2;
	}
}
