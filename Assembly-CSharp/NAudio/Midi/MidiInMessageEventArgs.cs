using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace NAudio.Midi
{
	// Token: 0x0200018A RID: 394
	[Token(Token = "0x200018A")]
	public class MidiInMessageEventArgs : System.EventArgs
	{
		// Token: 0x06000A07 RID: 2567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A07")]
		[Address(RVA = "0x2C28E0", Offset = "0x2C18E0", VA = "0x102C28E0")]
		public MidiInMessageEventArgs(int message, int timestamp)
		{
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x000037B0 File Offset: 0x000019B0
		// (set) Token: 0x06000A09 RID: 2569 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D9")]
		public int RawMessage
		{
			[Token(Token = "0x6000A08")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000A09")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000A0B RID: 2571 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DA")]
		public MidiEvent MidiEvent
		{
			[Token(Token = "0x6000A0A")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A0B")]
			[Address(RVA = "0x1F0760", Offset = "0x1EF760", VA = "0x101F0760")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x000037C8 File Offset: 0x000019C8
		// (set) Token: 0x06000A0D RID: 2573 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DB")]
		public int Timestamp
		{
			[Token(Token = "0x6000A0C")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000A0D")]
			[Address(RVA = "0x1C7F50", Offset = "0x1C6F50", VA = "0x101C7F50")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			private set
			{
			}
		}
	}
}
