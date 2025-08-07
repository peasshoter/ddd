using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Midi.Event
{
	// Token: 0x02000249 RID: 585
	[Token(Token = "0x2000249")]
	public class MetaNumberEvent : MetaEvent
	{
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x00005028 File Offset: 0x00003228
		[Token(Token = "0x17000196")]
		public int Value
		{
			[Token(Token = "0x6000D84")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D85")]
		[Address(RVA = "0x1F0770", Offset = "0x1EF770", VA = "0x101F0770")]
		public MetaNumberEvent(int delta, byte status, byte metaId, int number)
		{
		}

		// Token: 0x04000D84 RID: 3460
		[Token(Token = "0x4000D84")]
		[FieldOffset(Offset = "0x10")]
		private int mNumber;
	}
}
