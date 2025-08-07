using System;
using AudioSynthesis.Midi.Event;
using Il2CppDummyDll;

namespace AudioSynthesis.Midi
{
	// Token: 0x02000246 RID: 582
	[Token(Token = "0x2000246")]
	public class MidiTrack
	{
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x00004F80 File Offset: 0x00003180
		// (set) Token: 0x06000D72 RID: 3442 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700018C")]
		public int NoteOnCount
		{
			[Token(Token = "0x6000D71")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000D72")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			set
			{
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00004F98 File Offset: 0x00003198
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700018D")]
		public int EndTime
		{
			[Token(Token = "0x6000D73")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000D74")]
			[Address(RVA = "0x1F0760", Offset = "0x1EF760", VA = "0x101F0760")]
			set
			{
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x00004FB0 File Offset: 0x000031B0
		// (set) Token: 0x06000D76 RID: 3446 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700018E")]
		public int ActiveChannels
		{
			[Token(Token = "0x6000D75")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000D76")]
			[Address(RVA = "0x1C7F50", Offset = "0x1C6F50", VA = "0x101C7F50")]
			set
			{
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700018F")]
		public MidiEvent[] MidiEvents
		{
			[Token(Token = "0x6000D77")]
			[Address(RVA = "0x1F3D70", Offset = "0x1F2D70", VA = "0x101F3D70")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000190")]
		public byte[] Instruments
		{
			[Token(Token = "0x6000D78")]
			[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000191")]
		public byte[] DrumInstruments
		{
			[Token(Token = "0x6000D79")]
			[Address(RVA = "0x1F3D60", Offset = "0x1F2D60", VA = "0x101F3D60")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D7A")]
		[Address(RVA = "0x1F3D20", Offset = "0x1F2D20", VA = "0x101F3D20")]
		public MidiTrack(byte[] instPrograms, byte[] drumPrograms, MidiEvent[] midiEvents)
		{
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00004FC8 File Offset: 0x000031C8
		[Token(Token = "0x6000D7B")]
		[Address(RVA = "0x1F3D80", Offset = "0x1F2D80", VA = "0x101F3D80")]
		public bool isChannelActive(int channel)
		{
			return default(bool);
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D7C")]
		[Address(RVA = "0x1F3CA0", Offset = "0x1F2CA0", VA = "0x101F3CA0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000D7D RID: 3453
		[Token(Token = "0x4000D7D")]
		[FieldOffset(Offset = "0x8")]
		private int notesPlayed;

		// Token: 0x04000D7E RID: 3454
		[Token(Token = "0x4000D7E")]
		[FieldOffset(Offset = "0xC")]
		private int totalTime;

		// Token: 0x04000D7F RID: 3455
		[Token(Token = "0x4000D7F")]
		[FieldOffset(Offset = "0x10")]
		private int activeChannels;

		// Token: 0x04000D80 RID: 3456
		[Token(Token = "0x4000D80")]
		[FieldOffset(Offset = "0x14")]
		private byte[] instPrograms;

		// Token: 0x04000D81 RID: 3457
		[Token(Token = "0x4000D81")]
		[FieldOffset(Offset = "0x18")]
		private byte[] drumPrograms;

		// Token: 0x04000D82 RID: 3458
		[Token(Token = "0x4000D82")]
		[FieldOffset(Offset = "0x1C")]
		private MidiEvent[] midiEvents;
	}
}
