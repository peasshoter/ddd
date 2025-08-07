using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Wave
{
	// Token: 0x020001F3 RID: 499
	[Token(Token = "0x20001F3")]
	public class PcmData32Bit : PcmData
	{
		// Token: 0x06000BC1 RID: 3009 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC1")]
		[Address(RVA = "0x2CF100", Offset = "0x2CE100", VA = "0x102CF100")]
		public PcmData32Bit(int bits, byte[] pcmData, bool isDataInLittleEndianFormat)
		{
		}

		// Token: 0x170000F7 RID: 247
		[Token(Token = "0x170000F7")]
		public override float this[int index]
		{
			[Token(Token = "0x6000BC2")]
			[Address(RVA = "0x2CF1F0", Offset = "0x2CE1F0", VA = "0x102CF1F0", Slot = "4")]
			get
			{
				return 0f;
			}
		}
	}
}
