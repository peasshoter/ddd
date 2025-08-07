using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Wave
{
	// Token: 0x020001F1 RID: 497
	[Token(Token = "0x20001F1")]
	public class PcmData16Bit : PcmData
	{
		// Token: 0x06000BBD RID: 3005 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BBD")]
		[Address(RVA = "0x2CF100", Offset = "0x2CE100", VA = "0x102CF100")]
		public PcmData16Bit(int bits, byte[] pcmData, bool isDataInLittleEndianFormat)
		{
		}

		// Token: 0x170000F5 RID: 245
		[Token(Token = "0x170000F5")]
		public override float this[int index]
		{
			[Token(Token = "0x6000BBE")]
			[Address(RVA = "0x2CF110", Offset = "0x2CE110", VA = "0x102CF110", Slot = "4")]
			get
			{
				return 0f;
			}
		}
	}
}
