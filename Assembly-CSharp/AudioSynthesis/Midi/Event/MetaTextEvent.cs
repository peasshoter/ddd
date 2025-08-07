using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Midi.Event
{
	// Token: 0x0200024A RID: 586
	[Token(Token = "0x200024A")]
	public class MetaTextEvent : MetaEvent
	{
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000197")]
		public string Text
		{
			[Token(Token = "0x6000D86")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D87")]
		[Address(RVA = "0x1F0770", Offset = "0x1EF770", VA = "0x101F0770")]
		public MetaTextEvent(int delta, byte status, byte metaId, string text)
		{
		}

		// Token: 0x04000D85 RID: 3461
		[Token(Token = "0x4000D85")]
		[FieldOffset(Offset = "0x10")]
		private string mText;
	}
}
