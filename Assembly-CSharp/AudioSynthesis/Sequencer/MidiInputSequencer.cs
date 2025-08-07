using System;
using AudioSynthesis.Synthesis;
using Il2CppDummyDll;

namespace AudioSynthesis.Sequencer
{
	// Token: 0x0200023D RID: 573
	[Token(Token = "0x200023D")]
	public class MidiInputSequencer
	{
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000D5C RID: 3420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000187")]
		public Synthesizer Synth
		{
			[Token(Token = "0x6000D5B")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D5C")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			set
			{
			}
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D5D")]
		[Address(RVA = "0x1D0B00", Offset = "0x1CFB00", VA = "0x101D0B00")]
		public MidiInputSequencer(Synthesizer synth)
		{
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D5E")]
		[Address(RVA = "0x1F3C30", Offset = "0x1F2C30", VA = "0x101F3C30")]
		public void AddMidiEvent(MidiMessage midiMsg)
		{
		}

		// Token: 0x04000D0A RID: 3338
		[Token(Token = "0x4000D0A")]
		[FieldOffset(Offset = "0x8")]
		private Synthesizer synth;
	}
}
