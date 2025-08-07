using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Wave
{
	// Token: 0x020001F2 RID: 498
	[Token(Token = "0x20001F2")]
	public class PcmData24Bit : PcmData
	{
		// Token: 0x06000BBF RID: 3007 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BBF")]
		[Address(RVA = "0x2CF100", Offset = "0x2CE100", VA = "0x102CF100")]
		public PcmData24Bit(int bits, byte[] pcmData, bool isDataInLittleEndianFormat)
		{
		}

		// Token: 0x170000F6 RID: 246
		[Token(Token = "0x170000F6")]
		public override float this[int index]
		{
			[Token(Token = "0x6000BC0")]
			[Address(RVA = "0x2CF170", Offset = "0x2CE170", VA = "0x102CF170", Slot = "4")]
			get
			{
				return 0f;
			}
		}
	}
}
