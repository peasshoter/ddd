using System;
using AudioSynthesis.Midi;
using AudioSynthesis.Synthesis;
using Il2CppDummyDll;

namespace AudioSynthesis.Sequencer
{
	// Token: 0x0200023C RID: 572
	[Token(Token = "0x200023C")]
	public class MidiFileSequencer
	{
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000181")]
		public Synthesizer Synth
		{
			[Token(Token = "0x6000D45")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D46")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			set
			{
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x00004E30 File Offset: 0x00003030
		[Token(Token = "0x17000182")]
		public bool IsPlaying
		{
			[Token(Token = "0x6000D47")]
			[Address(RVA = "0x1F13C0", Offset = "0x1F03C0", VA = "0x101F13C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x00004E48 File Offset: 0x00003048
		[Token(Token = "0x17000183")]
		public bool IsMidiLoaded
		{
			[Token(Token = "0x6000D48")]
			[Address(RVA = "0x1F13B0", Offset = "0x1F03B0", VA = "0x101F13B0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x00004E60 File Offset: 0x00003060
		[Token(Token = "0x17000184")]
		public int CurrentTime
		{
			[Token(Token = "0x6000D49")]
			[Address(RVA = "0x1F13A0", Offset = "0x1F03A0", VA = "0x101F13A0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x00004E78 File Offset: 0x00003078
		[Token(Token = "0x17000185")]
		public int EndTime
		{
			[Token(Token = "0x6000D4A")]
			[Address(RVA = "0x1C7EA0", Offset = "0x1C6EA0", VA = "0x101C7EA0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x00004E90 File Offset: 0x00003090
		// (set) Token: 0x06000D4C RID: 3404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000186")]
		public double PlaySpeed
		{
			[Token(Token = "0x6000D4B")]
			[Address(RVA = "0x1F0100", Offset = "0x1EF100", VA = "0x101F0100")]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x6000D4C")]
			[Address(RVA = "0x1F13D0", Offset = "0x1F03D0", VA = "0x101F13D0")]
			set
			{
			}
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D4D")]
		[Address(RVA = "0x1F1340", Offset = "0x1F0340", VA = "0x101F1340")]
		public MidiFileSequencer(Synthesizer synth)
		{
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x00004EA8 File Offset: 0x000030A8
		[Token(Token = "0x6000D4E")]
		[Address(RVA = "0x1F1060", Offset = "0x1F0060", VA = "0x101F1060")]
		public bool LoadMidi(IResource midiFile)
		{
			return default(bool);
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x00004EC0 File Offset: 0x000030C0
		[Token(Token = "0x6000D4F")]
		[Address(RVA = "0x1F1030", Offset = "0x1F0030", VA = "0x101F1030")]
		public bool LoadMidi(MidiFile midiFile)
		{
			return default(bool);
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x00004ED8 File Offset: 0x000030D8
		[Token(Token = "0x6000D50")]
		[Address(RVA = "0x1F1320", Offset = "0x1F0320", VA = "0x101F1320")]
		public bool UnloadMidi()
		{
			return default(bool);
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D51")]
		[Address(RVA = "0x1F1120", Offset = "0x1F0120", VA = "0x101F1120")]
		public void Play()
		{
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D52")]
		[Address(RVA = "0x1F12D0", Offset = "0x1F02D0", VA = "0x101F12D0")]
		public void Stop()
		{
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x00004EF0 File Offset: 0x000030F0
		[Token(Token = "0x6000D53")]
		[Address(RVA = "0x1F0CC0", Offset = "0x1EFCC0", VA = "0x101F0CC0")]
		public bool IsChannelMuted(int channel)
		{
			return default(bool);
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D54")]
		[Address(RVA = "0x1F10D0", Offset = "0x1F00D0", VA = "0x101F10D0")]
		public void MuteAllChannels()
		{
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D55")]
		[Address(RVA = "0x1F12F0", Offset = "0x1F02F0", VA = "0x101F12F0")]
		public void UnMuteAllChannels()
		{
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D56")]
		[Address(RVA = "0x1F1200", Offset = "0x1F0200", VA = "0x101F1200")]
		public void SetMute(int channel, bool muteValue)
		{
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D57")]
		[Address(RVA = "0x1F1140", Offset = "0x1F0140", VA = "0x101F1140")]
		public void Seek(System.TimeSpan time)
		{
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D58")]
		[Address(RVA = "0x1F0AC0", Offset = "0x1EFAC0", VA = "0x101F0AC0")]
		public void FillMidiEventQueue()
		{
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D59")]
		[Address(RVA = "0x1F0D00", Offset = "0x1EFD00", VA = "0x101F0D00")]
		private void LoadMidiFile(MidiFile midiFile)
		{
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D5A")]
		[Address(RVA = "0x1F1230", Offset = "0x1F0230", VA = "0x101F1230")]
		private void SilentProcess(int amount)
		{
		}

		// Token: 0x04000D02 RID: 3330
		[Token(Token = "0x4000D02")]
		[FieldOffset(Offset = "0x8")]
		private Synthesizer synth;

		// Token: 0x04000D03 RID: 3331
		[Token(Token = "0x4000D03")]
		[FieldOffset(Offset = "0xC")]
		private MidiMessage[] mdata;

		// Token: 0x04000D04 RID: 3332
		[Token(Token = "0x4000D04")]
		[FieldOffset(Offset = "0x10")]
		private bool[] blockList;

		// Token: 0x04000D05 RID: 3333
		[Token(Token = "0x4000D05")]
		[FieldOffset(Offset = "0x14")]
		private bool playing;

		// Token: 0x04000D06 RID: 3334
		[Token(Token = "0x4000D06")]
		[FieldOffset(Offset = "0x18")]
		private double playbackrate;

		// Token: 0x04000D07 RID: 3335
		[Token(Token = "0x4000D07")]
		[FieldOffset(Offset = "0x20")]
		private int totalTime;

		// Token: 0x04000D08 RID: 3336
		[Token(Token = "0x4000D08")]
		[FieldOffset(Offset = "0x24")]
		private int sampleTime;

		// Token: 0x04000D09 RID: 3337
		[Token(Token = "0x4000D09")]
		[FieldOffset(Offset = "0x28")]
		private int eventIndex;
	}
}
