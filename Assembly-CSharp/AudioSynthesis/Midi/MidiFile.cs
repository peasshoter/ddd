using System;
using System.Collections.Generic;
using System.IO;
using AudioSynthesis.Midi.Event;
using Il2CppDummyDll;

namespace AudioSynthesis.Midi
{
	// Token: 0x0200023E RID: 574
	[Token(Token = "0x200023E")]
	public class MidiFile
	{
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000D5F RID: 3423 RVA: 0x00004F08 File Offset: 0x00003108
		[Token(Token = "0x17000188")]
		public int Division
		{
			[Token(Token = "0x6000D5F")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x00004F20 File Offset: 0x00003120
		[Token(Token = "0x17000189")]
		public MidiFile.TrackFormat MidiFormat
		{
			[Token(Token = "0x6000D60")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return MidiFile.TrackFormat.SingleTrack;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000D61 RID: 3425 RVA: 0x00004F38 File Offset: 0x00003138
		[Token(Token = "0x1700018A")]
		public MidiFile.TimeFormat TimingStandard
		{
			[Token(Token = "0x6000D61")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return MidiFile.TimeFormat.TicksPerBeat;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700018B")]
		public MidiTrack[] Tracks
		{
			[Token(Token = "0x6000D62")]
			[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D63")]
		[Address(RVA = "0x1F3AA0", Offset = "0x1F2AA0", VA = "0x101F3AA0")]
		public MidiFile(IResource midiFile)
		{
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D64")]
		[Address(RVA = "0x1F1400", Offset = "0x1F0400", VA = "0x101F1400")]
		public void CombineTracks()
		{
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D65")]
		[Address(RVA = "0x1F1C70", Offset = "0x1F0C70", VA = "0x101F1C70")]
		private MidiTrack MergeTracks()
		{
			return null;
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D66")]
		[Address(RVA = "0x1F1900", Offset = "0x1F0900", VA = "0x101F1900")]
		private void LoadStream(System.IO.BinaryReader reader)
		{
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D67")]
		[Address(RVA = "0x1F1F50", Offset = "0x1F0F50", VA = "0x101F1F50")]
		private void ReadHeader(System.IO.BinaryReader reader)
		{
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D68")]
		[Address(RVA = "0x1F31E0", Offset = "0x1F21E0", VA = "0x101F31E0")]
		private static MidiTrack ReadTrack(System.IO.BinaryReader reader)
		{
			return null;
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D69")]
		[Address(RVA = "0x1F2030", Offset = "0x1F1030", VA = "0x101F2030")]
		private static MidiEvent ReadMetaMessage(System.IO.BinaryReader reader, int delta, byte status)
		{
			return null;
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D6A")]
		[Address(RVA = "0x1F2CA0", Offset = "0x1F1CA0", VA = "0x101F2CA0")]
		private static MidiEvent ReadRealTimeMessage(System.IO.BinaryReader reader, int delta, byte status)
		{
			return null;
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D6B")]
		[Address(RVA = "0x1F2E30", Offset = "0x1F1E30", VA = "0x101F2E30")]
		private static MidiEvent ReadSystemCommonMessage(System.IO.BinaryReader reader, int delta, byte status)
		{
			return null;
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D6C")]
		[Address(RVA = "0x1F3760", Offset = "0x1F2760", VA = "0x101F3760")]
		private static MidiEvent ReadVoiceMessage(System.IO.BinaryReader reader, int delta, byte status, byte data1)
		{
			return null;
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D6D")]
		[Address(RVA = "0x1F3980", Offset = "0x1F2980", VA = "0x101F3980")]
		private static void TrackVoiceStats(MidiEvent midiEvent, System.Collections.Generic.List<byte> instList, System.Collections.Generic.List<byte> drumList, ref int channelList, ref int noteOnCount)
		{
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x00004F50 File Offset: 0x00003150
		[Token(Token = "0x6000D6E")]
		[Address(RVA = "0x1F3710", Offset = "0x1F2710", VA = "0x101F3710")]
		private static int ReadVariableLength(System.IO.BinaryReader reader)
		{
			return 0;
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D6F")]
		[Address(RVA = "0x1F2DB0", Offset = "0x1F1DB0", VA = "0x101F2DB0")]
		private static string ReadString(System.IO.BinaryReader reader)
		{
			return null;
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x00004F68 File Offset: 0x00003168
		[Token(Token = "0x6000D70")]
		[Address(RVA = "0x1F1870", Offset = "0x1F0870", VA = "0x101F1870")]
		private static bool FindHead(System.IO.BinaryReader reader, int attempts)
		{
			return default(bool);
		}

		// Token: 0x04000D0B RID: 3339
		[Token(Token = "0x4000D0B")]
		[FieldOffset(Offset = "0x8")]
		private int mDivision;

		// Token: 0x04000D0C RID: 3340
		[Token(Token = "0x4000D0C")]
		[FieldOffset(Offset = "0xC")]
		private MidiFile.TrackFormat mTrackFormat;

		// Token: 0x04000D0D RID: 3341
		[Token(Token = "0x4000D0D")]
		[FieldOffset(Offset = "0x10")]
		private MidiFile.TimeFormat mTimeFormat;

		// Token: 0x04000D0E RID: 3342
		[Token(Token = "0x4000D0E")]
		[FieldOffset(Offset = "0x14")]
		private MidiTrack[] mTracks;

		// Token: 0x0200023F RID: 575
		[Token(Token = "0x200023F")]
		public enum TrackFormat
		{
			// Token: 0x04000D10 RID: 3344
			[Token(Token = "0x4000D10")]
			SingleTrack,
			// Token: 0x04000D11 RID: 3345
			[Token(Token = "0x4000D11")]
			MultiTrack,
			// Token: 0x04000D12 RID: 3346
			[Token(Token = "0x4000D12")]
			MultiSong
		}

		// Token: 0x02000240 RID: 576
		[Token(Token = "0x2000240")]
		public enum TimeFormat
		{
			// Token: 0x04000D14 RID: 3348
			[Token(Token = "0x4000D14")]
			TicksPerBeat,
			// Token: 0x04000D15 RID: 3349
			[Token(Token = "0x4000D15")]
			FamesPerSecond
		}
	}
}
