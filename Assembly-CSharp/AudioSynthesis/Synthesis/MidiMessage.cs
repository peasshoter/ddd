using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x02000213 RID: 531
	[Token(Token = "0x2000213")]
	public struct MidiMessage
	{
		// Token: 0x06000C8E RID: 3214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C8E")]
		[Address(RVA = "0x2CEE40", Offset = "0x2CDE40", VA = "0x102CEE40")]
		public MidiMessage(byte channel, byte command, byte data1, byte data2)
		{
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C8F")]
		[Address(RVA = "0x2CEE70", Offset = "0x2CDE70", VA = "0x102CEE70")]
		public MidiMessage(int delta, byte channel, byte command, byte data1, byte data2)
		{
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000C90")]
		[Address(RVA = "0x2CEC20", Offset = "0x2CDC20", VA = "0x102CEC20", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000BBA RID: 3002
		[Token(Token = "0x4000BBA")]
		[FieldOffset(Offset = "0x0")]
		public int delta;

		// Token: 0x04000BBB RID: 3003
		[Token(Token = "0x4000BBB")]
		[FieldOffset(Offset = "0x4")]
		public byte channel;

		// Token: 0x04000BBC RID: 3004
		[Token(Token = "0x4000BBC")]
		[FieldOffset(Offset = "0x5")]
		public byte command;

		// Token: 0x04000BBD RID: 3005
		[Token(Token = "0x4000BBD")]
		[FieldOffset(Offset = "0x6")]
		public byte data1;

		// Token: 0x04000BBE RID: 3006
		[Token(Token = "0x4000BBE")]
		[FieldOffset(Offset = "0x7")]
		public byte data2;
	}
}
