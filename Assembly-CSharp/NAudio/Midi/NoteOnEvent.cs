using System;
using System.IO;
using Il2CppDummyDll;

namespace NAudio.Midi
{
	// Token: 0x02000195 RID: 405
	[Token(Token = "0x2000195")]
	public class NoteOnEvent : NoteEvent
	{
		// Token: 0x06000A49 RID: 2633 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A49")]
		[Address(RVA = "0x2C6150", Offset = "0x2C5150", VA = "0x102C6150")]
		public NoteOnEvent(System.IO.BinaryReader br)
		{
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A4A")]
		[Address(RVA = "0x2C6200", Offset = "0x2C5200", VA = "0x102C6200")]
		public NoteOnEvent(long absoluteTime, int channel, int noteNumber, int velocity, int duration)
		{
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000A4B")]
		[Address(RVA = "0x2C5FC0", Offset = "0x2C4FC0", VA = "0x102C5FC0", Slot = "6")]
		public override MidiEvent Clone()
		{
			return null;
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000A4D RID: 2637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DF")]
		public NoteEvent OffEvent
		{
			[Token(Token = "0x6000A4C")]
			[Address(RVA = "0x1FBBD0", Offset = "0x1FABD0", VA = "0x101FBBD0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A4D")]
			[Address(RVA = "0x2C6550", Offset = "0x2C5550", VA = "0x102C6550")]
			set
			{
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x00003828 File Offset: 0x00001A28
		// (set) Token: 0x06000A4F RID: 2639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E0")]
		public override int NoteNumber
		{
			[Token(Token = "0x6000A4E")]
			[Address(RVA = "0x1C7EA0", Offset = "0x1C6EA0", VA = "0x101C7EA0", Slot = "10")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000A4F")]
			[Address(RVA = "0x2C64B0", Offset = "0x2C54B0", VA = "0x102C64B0", Slot = "11")]
			set
			{
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x00003840 File Offset: 0x00001A40
		// (set) Token: 0x06000A51 RID: 2641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E1")]
		public override int Channel
		{
			[Token(Token = "0x6000A50")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0", Slot = "7")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000A51")]
			[Address(RVA = "0x2C6350", Offset = "0x2C5350", VA = "0x102C6350", Slot = "8")]
			set
			{
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x00003858 File Offset: 0x00001A58
		// (set) Token: 0x06000A53 RID: 2643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E2")]
		public int NoteLength
		{
			[Token(Token = "0x6000A52")]
			[Address(RVA = "0x2C6330", Offset = "0x2C5330", VA = "0x102C6330")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000A53")]
			[Address(RVA = "0x2C6440", Offset = "0x2C5440", VA = "0x102C6440")]
			set
			{
			}
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000A54")]
		[Address(RVA = "0x2C6080", Offset = "0x2C5080", VA = "0x102C6080", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000AB5 RID: 2741
		[Token(Token = "0x4000AB5")]
		[FieldOffset(Offset = "0x28")]
		private NoteEvent offEvent;
	}
}
