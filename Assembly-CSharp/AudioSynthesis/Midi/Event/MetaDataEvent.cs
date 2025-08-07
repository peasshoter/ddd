using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Midi.Event
{
	// Token: 0x02000247 RID: 583
	[Token(Token = "0x2000247")]
	public class MetaDataEvent : MetaEvent
	{
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000192")]
		public byte[] Data
		{
			[Token(Token = "0x6000D7D")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D7E")]
		[Address(RVA = "0x1F0770", Offset = "0x1EF770", VA = "0x101F0770")]
		public MetaDataEvent(int delta, byte status, byte metaId, byte[] data)
		{
		}

		// Token: 0x04000D83 RID: 3459
		[Token(Token = "0x4000D83")]
		[FieldOffset(Offset = "0x10")]
		private byte[] mdata;
	}
}
