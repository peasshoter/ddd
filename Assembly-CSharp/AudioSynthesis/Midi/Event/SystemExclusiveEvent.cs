using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Midi.Event
{
	// Token: 0x0200024E RID: 590
	[Token(Token = "0x200024E")]
	public class SystemExclusiveEvent : SystemCommonEvent
	{
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001A1")]
		public byte[] Data
		{
			[Token(Token = "0x6000D97")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x00005118 File Offset: 0x00003318
		[Token(Token = "0x170001A2")]
		public int ManufacturerId
		{
			[Token(Token = "0x6000D98")]
			[Address(RVA = "0x1FCFA0", Offset = "0x1FBFA0", VA = "0x101FCFA0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D99")]
		[Address(RVA = "0x1FCF60", Offset = "0x1FBF60", VA = "0x101FCF60")]
		public SystemExclusiveEvent(int delta, byte status, short id, byte[] data)
		{
		}

		// Token: 0x04000D88 RID: 3464
		[Token(Token = "0x4000D88")]
		[FieldOffset(Offset = "0x10")]
		private byte[] mdata;
	}
}
