using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Wave
{
	// Token: 0x020001F0 RID: 496
	[Token(Token = "0x20001F0")]
	public class PcmData8Bit : PcmData
	{
		// Token: 0x06000BBB RID: 3003 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BBB")]
		[Address(RVA = "0x2CF100", Offset = "0x2CE100", VA = "0x102CF100")]
		public PcmData8Bit(int bits, byte[] pcmData, bool isDataInLittleEndianFormat)
		{
		}

		// Token: 0x170000F4 RID: 244
		[Token(Token = "0x170000F4")]
		public override float this[int index]
		{
			[Token(Token = "0x6000BBC")]
			[Address(RVA = "0x2CF280", Offset = "0x2CE280", VA = "0x102CF280", Slot = "4")]
			get
			{
				return 0f;
			}
		}
	}
}
