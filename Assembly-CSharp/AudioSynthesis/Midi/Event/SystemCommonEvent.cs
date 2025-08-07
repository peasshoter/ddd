using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Midi.Event
{
	// Token: 0x0200024D RID: 589
	[Token(Token = "0x200024D")]
	public class SystemCommonEvent : MidiEvent
	{
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x000050E8 File Offset: 0x000032E8
		[Token(Token = "0x1700019F")]
		public override int Channel
		{
			[Token(Token = "0x6000D93")]
			[Address(RVA = "0x1F08C0", Offset = "0x1EF8C0", VA = "0x101F08C0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x00005100 File Offset: 0x00003300
		[Token(Token = "0x170001A0")]
		public override int Command
		{
			[Token(Token = "0x6000D94")]
			[Address(RVA = "0x1F08D0", Offset = "0x1EF8D0", VA = "0x101F08D0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D95")]
		[Address(RVA = "0x1F0880", Offset = "0x1EF880", VA = "0x101F0880")]
		public SystemCommonEvent(int delta, byte status, byte data1, byte data2)
		{
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D96")]
		[Address(RVA = "0x1FCE90", Offset = "0x1FBE90", VA = "0x101FCE90", Slot = "3")]
		public override string ToString()
		{
			return null;
		}
	}
}
