using System;
using System.Collections.Generic;
using AudioSynthesis.Bank;
using AudioSynthesis.Bank.Components;
using AudioSynthesis.Bank.Patches;
using Il2CppDummyDll;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x0200020F RID: 527
	[Token(Token = "0x200020F")]
	public class Synthesizer
	{
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x00004830 File Offset: 0x00002A30
		// (set) Token: 0x06000C5F RID: 3167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000137")]
		public VoiceStealEnum VoiceStealMethod
		{
			[Token(Token = "0x6000C5E")]
			[Address(RVA = "0x2D67E0", Offset = "0x2D57E0", VA = "0x102D67E0")]
			get
			{
				return VoiceStealEnum.Oldest;
			}
			[Token(Token = "0x6000C5F")]
			[Address(RVA = "0x2D6890", Offset = "0x2D5890", VA = "0x102D6890")]
			set
			{
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x00004848 File Offset: 0x00002A48
		[Token(Token = "0x17000138")]
		public int ActiveVoices
		{
			[Token(Token = "0x6000C60")]
			[Address(RVA = "0x2D6690", Offset = "0x2D5690", VA = "0x102D6690")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x00004860 File Offset: 0x00002A60
		[Token(Token = "0x17000139")]
		public int FreeVoices
		{
			[Token(Token = "0x6000C61")]
			[Address(RVA = "0x2D66D0", Offset = "0x2D56D0", VA = "0x102D66D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x00004878 File Offset: 0x00002A78
		[Token(Token = "0x1700013A")]
		public int MicroBufferSize
		{
			[Token(Token = "0x6000C62")]
			[Address(RVA = "0x1FBBD0", Offset = "0x1FABD0", VA = "0x101FBBD0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000C63 RID: 3171 RVA: 0x00004890 File Offset: 0x00002A90
		[Token(Token = "0x1700013B")]
		public int MicroBufferCount
		{
			[Token(Token = "0x6000C63")]
			[Address(RVA = "0x1FBBC0", Offset = "0x1FABC0", VA = "0x101FBBC0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x000048A8 File Offset: 0x00002AA8
		[Token(Token = "0x1700013C")]
		public int RawBufferSize
		{
			[Token(Token = "0x6000C64")]
			[Address(RVA = "0x2D67C0", Offset = "0x2D57C0", VA = "0x102D67C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x000048C0 File Offset: 0x00002AC0
		[Token(Token = "0x1700013D")]
		public int WorkingBufferSize
		{
			[Token(Token = "0x6000C65")]
			[Address(RVA = "0x2D6800", Offset = "0x2D5800", VA = "0x102D6800")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700013E")]
		public float[] WorkingBuffer
		{
			[Token(Token = "0x6000C66")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x000048D8 File Offset: 0x00002AD8
		[Token(Token = "0x1700013F")]
		public int Polyphony
		{
			[Token(Token = "0x6000C67")]
			[Address(RVA = "0x2D67A0", Offset = "0x2D57A0", VA = "0x102D67A0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x000048F0 File Offset: 0x00002AF0
		// (set) Token: 0x06000C69 RID: 3177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000140")]
		public float MasterVolume
		{
			[Token(Token = "0x6000C68")]
			[Address(RVA = "0x2D6710", Offset = "0x2D5710", VA = "0x102D6710")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000C69")]
			[Address(RVA = "0x2D6820", Offset = "0x2D5820", VA = "0x102D6820")]
			set
			{
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x00004908 File Offset: 0x00002B08
		// (set) Token: 0x06000C6B RID: 3179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000141")]
		public float MixGain
		{
			[Token(Token = "0x6000C6A")]
			[Address(RVA = "0x2D6790", Offset = "0x2D5790", VA = "0x102D6790")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000C6B")]
			[Address(RVA = "0x2D6850", Offset = "0x2D5850", VA = "0x102D6850")]
			set
			{
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x00004920 File Offset: 0x00002B20
		[Token(Token = "0x17000142")]
		public int SampleRate
		{
			[Token(Token = "0x6000C6C")]
			[Address(RVA = "0x1F3D70", Offset = "0x1F2D70", VA = "0x101F3D70")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x00004938 File Offset: 0x00002B38
		[Token(Token = "0x17000143")]
		public int AudioChannels
		{
			[Token(Token = "0x6000C6D")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000144")]
		public PatchBank SoundBank
		{
			[Token(Token = "0x6000C6E")]
			[Address(RVA = "0x1F3D60", Offset = "0x1F2D60", VA = "0x101F3D60")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C6F")]
		[Address(RVA = "0x2D6290", Offset = "0x2D5290", VA = "0x102D6290")]
		public Synthesizer(int sampleRate, int audioChannels)
		{
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C70")]
		[Address(RVA = "0x2D6270", Offset = "0x2D5270", VA = "0x102D6270")]
		public Synthesizer(int sampleRate, int audioChannels, int bufferSize, int bufferCount)
		{
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C71")]
		[Address(RVA = "0x2D62D0", Offset = "0x2D52D0", VA = "0x102D62D0")]
		public Synthesizer(int sampleRate, int audioChannels, int bufferSize, int bufferCount, int polyphony)
		{
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00004950 File Offset: 0x00002B50
		[Token(Token = "0x6000C72")]
		[Address(RVA = "0x1F13C0", Offset = "0x1F03C0", VA = "0x101F13C0")]
		public bool IsLittleEndian()
		{
			return default(bool);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C73")]
		[Address(RVA = "0x2D61F0", Offset = "0x2D51F0", VA = "0x102D61F0")]
		public void SetEndianMode(bool isLittleEndian)
		{
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C74")]
		[Address(RVA = "0x2D4A80", Offset = "0x2D3A80", VA = "0x102D4A80")]
		public void LoadBank(IResource bankFile)
		{
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C75")]
		[Address(RVA = "0x2D49F0", Offset = "0x2D39F0", VA = "0x102D49F0")]
		public void LoadBank(PatchBank bank)
		{
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C76")]
		[Address(RVA = "0x2D6200", Offset = "0x2D5200", VA = "0x102D6200")]
		public void UnloadBank()
		{
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C77")]
		[Address(RVA = "0x2D6060", Offset = "0x2D5060", VA = "0x102D6060")]
		public void ResetSynthControls()
		{
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C78")]
		[Address(RVA = "0x2D6000", Offset = "0x2D5000", VA = "0x102D6000")]
		public void ResetPrograms()
		{
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000C79")]
		[Address(RVA = "0x2D4920", Offset = "0x2D3920", VA = "0x102D4920")]
		public string GetProgramName(int channel)
		{
			return null;
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000C7A")]
		[Address(RVA = "0x2D49A0", Offset = "0x2D39A0", VA = "0x102D49A0")]
		public Patch GetProgram(int channel)
		{
			return null;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C7B")]
		[Address(RVA = "0x2D6190", Offset = "0x2D5190", VA = "0x102D6190")]
		public void SetAudioChannelCount(int channels)
		{
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C7C")]
		[Address(RVA = "0x2D48E0", Offset = "0x2D38E0", VA = "0x102D48E0")]
		public void GetNext(byte[] buffer)
		{
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C7D")]
		[Address(RVA = "0x2D48B0", Offset = "0x2D38B0", VA = "0x102D48B0")]
		public void GetNext()
		{
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00004968 File Offset: 0x00002B68
		[Token(Token = "0x6000C7E")]
		[Address(RVA = "0x2D4860", Offset = "0x2D3860", VA = "0x102D4860")]
		public float GetChannelVolume(int channel)
		{
			return 0f;
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x00004980 File Offset: 0x00002B80
		[Token(Token = "0x6000C7F")]
		[Address(RVA = "0x2D4740", Offset = "0x2D3740", VA = "0x102D4740")]
		public float GetChannelExpression(int channel)
		{
			return 0f;
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x00004998 File Offset: 0x00002B98
		[Token(Token = "0x6000C80")]
		[Address(RVA = "0x2D47C0", Offset = "0x2D37C0", VA = "0x102D47C0")]
		public float GetChannelPan(int channel)
		{
			return 0f;
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x000049B0 File Offset: 0x00002BB0
		[Token(Token = "0x6000C81")]
		[Address(RVA = "0x2D4810", Offset = "0x2D3810", VA = "0x102D4810")]
		public float GetChannelPitchBend(int channel)
		{
			return 0f;
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x000049C8 File Offset: 0x00002BC8
		[Token(Token = "0x6000C82")]
		[Address(RVA = "0x2D4790", Offset = "0x2D3790", VA = "0x102D4790")]
		public bool GetChannelHoldPedalStatus(int channel)
		{
			return default(bool);
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C83")]
		[Address(RVA = "0x2D4510", Offset = "0x2D3510", VA = "0x102D4510")]
		private void FillWorkingBuffer()
		{
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C84")]
		[Address(RVA = "0x2D4370", Offset = "0x2D3370", VA = "0x102D4370")]
		private void ConvertWorkingBuffer(byte[] to, float[] from)
		{
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000145")]
		public System.Collections.Generic.IEnumerator<MidiMessage> MidiMessageEnumerator
		{
			[Token(Token = "0x6000C85")]
			[Address(RVA = "0x2D6720", Offset = "0x2D5720", VA = "0x102D6720")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C86")]
		[Address(RVA = "0x2D5070", Offset = "0x2D4070", VA = "0x102D5070")]
		public void NoteOn(int channel, int note, int velocity)
		{
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C87")]
		[Address(RVA = "0x2D4F40", Offset = "0x2D3F40", VA = "0x102D4F40")]
		public void NoteOff(int channel, int note)
		{
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C88")]
		[Address(RVA = "0x2D4C80", Offset = "0x2D3C80", VA = "0x102D4C80")]
		public void NoteOffAll(bool immediate)
		{
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C89")]
		[Address(RVA = "0x2D4B00", Offset = "0x2D3B00", VA = "0x102D4B00")]
		public void NoteOffAll(int channel, bool immediate)
		{
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C8A")]
		[Address(RVA = "0x2D5510", Offset = "0x2D4510", VA = "0x102D5510")]
		public void ProcessMidiMessage(int channel, int command, int data1, int data2)
		{
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C8B")]
		[Address(RVA = "0x2D5E90", Offset = "0x2D4E90", VA = "0x102D5E90")]
		private void ReleaseAllHoldPedals()
		{
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C8C")]
		[Address(RVA = "0x2D5F40", Offset = "0x2D4F40", VA = "0x102D5F40")]
		private void ReleaseHoldPedal(int channel)
		{
		}

		// Token: 0x04000B8F RID: 2959
		[Token(Token = "0x4000B8F")]
		[FieldOffset(Offset = "0x0")]
		public static InterpolationEnum InterpolationMode;

		// Token: 0x04000B90 RID: 2960
		[Token(Token = "0x4000B90")]
		public const double TwoPi = 6.2831853071795862;

		// Token: 0x04000B91 RID: 2961
		[Token(Token = "0x4000B91")]
		public const double HalfPi = 1.5707963267948966;

		// Token: 0x04000B92 RID: 2962
		[Token(Token = "0x4000B92")]
		public const double InverseSqrtOfTwo = 0.707106781186;

		// Token: 0x04000B93 RID: 2963
		[Token(Token = "0x4000B93")]
		public const double DefaultLfoFrequency = 8.0;

		// Token: 0x04000B94 RID: 2964
		[Token(Token = "0x4000B94")]
		public const int DefaultModDepth = 100;

		// Token: 0x04000B95 RID: 2965
		[Token(Token = "0x4000B95")]
		public const int DefaultPolyphony = 40;

		// Token: 0x04000B96 RID: 2966
		[Token(Token = "0x4000B96")]
		public const int MinPolyphony = 5;

		// Token: 0x04000B97 RID: 2967
		[Token(Token = "0x4000B97")]
		public const int MaxPolyphony = 250;

		// Token: 0x04000B98 RID: 2968
		[Token(Token = "0x4000B98")]
		public const int DefaultBlockSize = 64;

		// Token: 0x04000B99 RID: 2969
		[Token(Token = "0x4000B99")]
		public const double MaxBufferSize = 0.05;

		// Token: 0x04000B9A RID: 2970
		[Token(Token = "0x4000B9A")]
		public const double MinBufferSize = 0.001;

		// Token: 0x04000B9B RID: 2971
		[Token(Token = "0x4000B9B")]
		public const float DenormLimit = 9.999999E-39f;

		// Token: 0x04000B9C RID: 2972
		[Token(Token = "0x4000B9C")]
		public const float NonAudible = 1E-05f;

		// Token: 0x04000B9D RID: 2973
		[Token(Token = "0x4000B9D")]
		public const int MaxVoiceComponents = 4;

		// Token: 0x04000B9E RID: 2974
		[Token(Token = "0x4000B9E")]
		public const int DefaultChannelCount = 16;

		// Token: 0x04000B9F RID: 2975
		[Token(Token = "0x4000B9F")]
		public const int DefaultKeyCount = 128;

		// Token: 0x04000BA0 RID: 2976
		[Token(Token = "0x4000BA0")]
		[FieldOffset(Offset = "0x8")]
		internal float[] sampleBuffer;

		// Token: 0x04000BA1 RID: 2977
		[Token(Token = "0x4000BA1")]
		[FieldOffset(Offset = "0xC")]
		private VoiceManager voiceManager;

		// Token: 0x04000BA2 RID: 2978
		[Token(Token = "0x4000BA2")]
		[FieldOffset(Offset = "0x10")]
		private int audioChannels;

		// Token: 0x04000BA3 RID: 2979
		[Token(Token = "0x4000BA3")]
		[FieldOffset(Offset = "0x14")]
		private bool littleEndian;

		// Token: 0x04000BA4 RID: 2980
		[Token(Token = "0x4000BA4")]
		[FieldOffset(Offset = "0x18")]
		private PatchBank bank;

		// Token: 0x04000BA5 RID: 2981
		[Token(Token = "0x4000BA5")]
		[FieldOffset(Offset = "0x1C")]
		private int sampleRate;

		// Token: 0x04000BA6 RID: 2982
		[Token(Token = "0x4000BA6")]
		[FieldOffset(Offset = "0x20")]
		private float mainVolume;

		// Token: 0x04000BA7 RID: 2983
		[Token(Token = "0x4000BA7")]
		[FieldOffset(Offset = "0x24")]
		private float synthGain;

		// Token: 0x04000BA8 RID: 2984
		[Token(Token = "0x4000BA8")]
		[FieldOffset(Offset = "0x28")]
		private int microBufferSize;

		// Token: 0x04000BA9 RID: 2985
		[Token(Token = "0x4000BA9")]
		[FieldOffset(Offset = "0x2C")]
		private int microBufferCount;

		// Token: 0x04000BAA RID: 2986
		[Token(Token = "0x4000BAA")]
		[FieldOffset(Offset = "0x30")]
		private SynthParameters[] synthChannels;

		// Token: 0x04000BAB RID: 2987
		[Token(Token = "0x4000BAB")]
		[FieldOffset(Offset = "0x34")]
		internal Queue<MidiMessage> midiEventQueue;

		// Token: 0x04000BAC RID: 2988
		[Token(Token = "0x4000BAC")]
		[FieldOffset(Offset = "0x38")]
		internal int[] midiEventCounts;

		// Token: 0x04000BAD RID: 2989
		[Token(Token = "0x4000BAD")]
		[FieldOffset(Offset = "0x3C")]
		private Patch[] layerList;
	}
}
