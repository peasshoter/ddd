using System;
using Il2CppDummyDll;

namespace MidiParser
{
	// Token: 0x020002AC RID: 684
	[Token(Token = "0x20002AC")]
	public struct TextEvent
	{
		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x000067E0 File Offset: 0x000049E0
		[Token(Token = "0x17000246")]
		public TextEventType TextEventType
		{
			[Token(Token = "0x60010EC")]
			[Address(RVA = "0x20B920", Offset = "0x20A920", VA = "0x1020B920")]
			get
			{
				return (TextEventType)0;
			}
		}

		// Token: 0x04000FD3 RID: 4051
		[Token(Token = "0x4000FD3")]
		[FieldOffset(Offset = "0x0")]
		public int Time;

		// Token: 0x04000FD4 RID: 4052
		[Token(Token = "0x4000FD4")]
		[FieldOffset(Offset = "0x4")]
		public byte Type;

		// Token: 0x04000FD5 RID: 4053
		[Token(Token = "0x4000FD5")]
		[FieldOffset(Offset = "0x8")]
		public string Value;
	}
}
