using System;
using AudioSynthesis.Bank.Components;
using Il2CppDummyDll;

namespace AudioSynthesis.Sfz
{
	// Token: 0x0200021E RID: 542
	[Token(Token = "0x200021E")]
	public class SfzRegion
	{
		// Token: 0x06000CD7 RID: 3287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CD7")]
		[Address(RVA = "0x2D3550", Offset = "0x2D2550", VA = "0x102D3550")]
		public SfzRegion(bool isGlobal)
		{
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CD8")]
		[Address(RVA = "0x2D2B50", Offset = "0x2D1B50", VA = "0x102D2B50")]
		public void ApplyGlobal(SfzRegion globalRegion)
		{
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000CD9")]
		[Address(RVA = "0x2D3370", Offset = "0x2D2370", VA = "0x102D3370", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000BFA RID: 3066
		[Token(Token = "0x4000BFA")]
		[FieldOffset(Offset = "0x8")]
		public string sample;

		// Token: 0x04000BFB RID: 3067
		[Token(Token = "0x4000BFB")]
		[FieldOffset(Offset = "0xC")]
		public byte loChan;

		// Token: 0x04000BFC RID: 3068
		[Token(Token = "0x4000BFC")]
		[FieldOffset(Offset = "0xD")]
		public byte hiChan;

		// Token: 0x04000BFD RID: 3069
		[Token(Token = "0x4000BFD")]
		[FieldOffset(Offset = "0xE")]
		public byte loKey;

		// Token: 0x04000BFE RID: 3070
		[Token(Token = "0x4000BFE")]
		[FieldOffset(Offset = "0xF")]
		public byte hiKey;

		// Token: 0x04000BFF RID: 3071
		[Token(Token = "0x4000BFF")]
		[FieldOffset(Offset = "0x10")]
		public byte loVel;

		// Token: 0x04000C00 RID: 3072
		[Token(Token = "0x4000C00")]
		[FieldOffset(Offset = "0x11")]
		public byte hiVel;

		// Token: 0x04000C01 RID: 3073
		[Token(Token = "0x4000C01")]
		[FieldOffset(Offset = "0x12")]
		public short loBend;

		// Token: 0x04000C02 RID: 3074
		[Token(Token = "0x4000C02")]
		[FieldOffset(Offset = "0x14")]
		public short hiBend;

		// Token: 0x04000C03 RID: 3075
		[Token(Token = "0x4000C03")]
		[FieldOffset(Offset = "0x16")]
		public byte loChanAft;

		// Token: 0x04000C04 RID: 3076
		[Token(Token = "0x4000C04")]
		[FieldOffset(Offset = "0x17")]
		public byte hiChanAft;

		// Token: 0x04000C05 RID: 3077
		[Token(Token = "0x4000C05")]
		[FieldOffset(Offset = "0x18")]
		public byte loPolyAft;

		// Token: 0x04000C06 RID: 3078
		[Token(Token = "0x4000C06")]
		[FieldOffset(Offset = "0x19")]
		public byte hiPolyAft;

		// Token: 0x04000C07 RID: 3079
		[Token(Token = "0x4000C07")]
		[FieldOffset(Offset = "0x1C")]
		public int group;

		// Token: 0x04000C08 RID: 3080
		[Token(Token = "0x4000C08")]
		[FieldOffset(Offset = "0x20")]
		public int offBy;

		// Token: 0x04000C09 RID: 3081
		[Token(Token = "0x4000C09")]
		[FieldOffset(Offset = "0x24")]
		public SfzRegion.OffModeEnum offMode;

		// Token: 0x04000C0A RID: 3082
		[Token(Token = "0x4000C0A")]
		[FieldOffset(Offset = "0x28")]
		public float delay;

		// Token: 0x04000C0B RID: 3083
		[Token(Token = "0x4000C0B")]
		[FieldOffset(Offset = "0x2C")]
		public int offset;

		// Token: 0x04000C0C RID: 3084
		[Token(Token = "0x4000C0C")]
		[FieldOffset(Offset = "0x30")]
		public int end;

		// Token: 0x04000C0D RID: 3085
		[Token(Token = "0x4000C0D")]
		[FieldOffset(Offset = "0x34")]
		public int count;

		// Token: 0x04000C0E RID: 3086
		[Token(Token = "0x4000C0E")]
		[FieldOffset(Offset = "0x38")]
		public LoopModeEnum loopMode;

		// Token: 0x04000C0F RID: 3087
		[Token(Token = "0x4000C0F")]
		[FieldOffset(Offset = "0x3C")]
		public int loopStart;

		// Token: 0x04000C10 RID: 3088
		[Token(Token = "0x4000C10")]
		[FieldOffset(Offset = "0x40")]
		public int loopEnd;

		// Token: 0x04000C11 RID: 3089
		[Token(Token = "0x4000C11")]
		[FieldOffset(Offset = "0x44")]
		public short transpose;

		// Token: 0x04000C12 RID: 3090
		[Token(Token = "0x4000C12")]
		[FieldOffset(Offset = "0x46")]
		public short tune;

		// Token: 0x04000C13 RID: 3091
		[Token(Token = "0x4000C13")]
		[FieldOffset(Offset = "0x48")]
		public short pitchKeyCenter;

		// Token: 0x04000C14 RID: 3092
		[Token(Token = "0x4000C14")]
		[FieldOffset(Offset = "0x4A")]
		public short pitchKeyTrack;

		// Token: 0x04000C15 RID: 3093
		[Token(Token = "0x4000C15")]
		[FieldOffset(Offset = "0x4C")]
		public short pitchVelTrack;

		// Token: 0x04000C16 RID: 3094
		[Token(Token = "0x4000C16")]
		[FieldOffset(Offset = "0x50")]
		public float pitchEGDelay;

		// Token: 0x04000C17 RID: 3095
		[Token(Token = "0x4000C17")]
		[FieldOffset(Offset = "0x54")]
		public float pitchEGStart;

		// Token: 0x04000C18 RID: 3096
		[Token(Token = "0x4000C18")]
		[FieldOffset(Offset = "0x58")]
		public float pitchEGAttack;

		// Token: 0x04000C19 RID: 3097
		[Token(Token = "0x4000C19")]
		[FieldOffset(Offset = "0x5C")]
		public float pitchEGHold;

		// Token: 0x04000C1A RID: 3098
		[Token(Token = "0x4000C1A")]
		[FieldOffset(Offset = "0x60")]
		public float pitchEGDecay;

		// Token: 0x04000C1B RID: 3099
		[Token(Token = "0x4000C1B")]
		[FieldOffset(Offset = "0x64")]
		public float pitchEGSustain;

		// Token: 0x04000C1C RID: 3100
		[Token(Token = "0x4000C1C")]
		[FieldOffset(Offset = "0x68")]
		public float pitchEGRelease;

		// Token: 0x04000C1D RID: 3101
		[Token(Token = "0x4000C1D")]
		[FieldOffset(Offset = "0x6C")]
		public short pitchEGDepth;

		// Token: 0x04000C1E RID: 3102
		[Token(Token = "0x4000C1E")]
		[FieldOffset(Offset = "0x70")]
		public float pitchEGVel2Delay;

		// Token: 0x04000C1F RID: 3103
		[Token(Token = "0x4000C1F")]
		[FieldOffset(Offset = "0x74")]
		public float pitchEGVel2Attack;

		// Token: 0x04000C20 RID: 3104
		[Token(Token = "0x4000C20")]
		[FieldOffset(Offset = "0x78")]
		public float pitchEGVel2Hold;

		// Token: 0x04000C21 RID: 3105
		[Token(Token = "0x4000C21")]
		[FieldOffset(Offset = "0x7C")]
		public float pitchEGVel2Decay;

		// Token: 0x04000C22 RID: 3106
		[Token(Token = "0x4000C22")]
		[FieldOffset(Offset = "0x80")]
		public float pitchEGVel2Sustain;

		// Token: 0x04000C23 RID: 3107
		[Token(Token = "0x4000C23")]
		[FieldOffset(Offset = "0x84")]
		public float pitchEGVel2Release;

		// Token: 0x04000C24 RID: 3108
		[Token(Token = "0x4000C24")]
		[FieldOffset(Offset = "0x88")]
		public short pitchEGVel2Depth;

		// Token: 0x04000C25 RID: 3109
		[Token(Token = "0x4000C25")]
		[FieldOffset(Offset = "0x8C")]
		public float pitchLfoDelay;

		// Token: 0x04000C26 RID: 3110
		[Token(Token = "0x4000C26")]
		[FieldOffset(Offset = "0x90")]
		public float pitchLfoFrequency;

		// Token: 0x04000C27 RID: 3111
		[Token(Token = "0x4000C27")]
		[FieldOffset(Offset = "0x94")]
		public short pitchLfoDepth;

		// Token: 0x04000C28 RID: 3112
		[Token(Token = "0x4000C28")]
		[FieldOffset(Offset = "0x98")]
		public FilterTypeEnum filterType;

		// Token: 0x04000C29 RID: 3113
		[Token(Token = "0x4000C29")]
		[FieldOffset(Offset = "0x9C")]
		public float cutOff;

		// Token: 0x04000C2A RID: 3114
		[Token(Token = "0x4000C2A")]
		[FieldOffset(Offset = "0xA0")]
		public float resonance;

		// Token: 0x04000C2B RID: 3115
		[Token(Token = "0x4000C2B")]
		[FieldOffset(Offset = "0xA4")]
		public short filterKeyTrack;

		// Token: 0x04000C2C RID: 3116
		[Token(Token = "0x4000C2C")]
		[FieldOffset(Offset = "0xA6")]
		public byte filterKeyCenter;

		// Token: 0x04000C2D RID: 3117
		[Token(Token = "0x4000C2D")]
		[FieldOffset(Offset = "0xA8")]
		public short filterVelTrack;

		// Token: 0x04000C2E RID: 3118
		[Token(Token = "0x4000C2E")]
		[FieldOffset(Offset = "0xAC")]
		public float filterEGDelay;

		// Token: 0x04000C2F RID: 3119
		[Token(Token = "0x4000C2F")]
		[FieldOffset(Offset = "0xB0")]
		public float filterEGStart;

		// Token: 0x04000C30 RID: 3120
		[Token(Token = "0x4000C30")]
		[FieldOffset(Offset = "0xB4")]
		public float filterEGAttack;

		// Token: 0x04000C31 RID: 3121
		[Token(Token = "0x4000C31")]
		[FieldOffset(Offset = "0xB8")]
		public float filterEGHold;

		// Token: 0x04000C32 RID: 3122
		[Token(Token = "0x4000C32")]
		[FieldOffset(Offset = "0xBC")]
		public float filterEGDecay;

		// Token: 0x04000C33 RID: 3123
		[Token(Token = "0x4000C33")]
		[FieldOffset(Offset = "0xC0")]
		public float filterEGSustain;

		// Token: 0x04000C34 RID: 3124
		[Token(Token = "0x4000C34")]
		[FieldOffset(Offset = "0xC4")]
		public float filterEGRelease;

		// Token: 0x04000C35 RID: 3125
		[Token(Token = "0x4000C35")]
		[FieldOffset(Offset = "0xC8")]
		public short filterEGDepth;

		// Token: 0x04000C36 RID: 3126
		[Token(Token = "0x4000C36")]
		[FieldOffset(Offset = "0xCC")]
		public float filterEGVel2Delay;

		// Token: 0x04000C37 RID: 3127
		[Token(Token = "0x4000C37")]
		[FieldOffset(Offset = "0xD0")]
		public float filterEGVel2Attack;

		// Token: 0x04000C38 RID: 3128
		[Token(Token = "0x4000C38")]
		[FieldOffset(Offset = "0xD4")]
		public float filterEGVel2Hold;

		// Token: 0x04000C39 RID: 3129
		[Token(Token = "0x4000C39")]
		[FieldOffset(Offset = "0xD8")]
		public float filterEGVel2Decay;

		// Token: 0x04000C3A RID: 3130
		[Token(Token = "0x4000C3A")]
		[FieldOffset(Offset = "0xDC")]
		public float filterEGVel2Sustain;

		// Token: 0x04000C3B RID: 3131
		[Token(Token = "0x4000C3B")]
		[FieldOffset(Offset = "0xE0")]
		public float filterEGVel2Release;

		// Token: 0x04000C3C RID: 3132
		[Token(Token = "0x4000C3C")]
		[FieldOffset(Offset = "0xE4")]
		public short filterEGVel2Depth;

		// Token: 0x04000C3D RID: 3133
		[Token(Token = "0x4000C3D")]
		[FieldOffset(Offset = "0xE8")]
		public float filterLfoDelay;

		// Token: 0x04000C3E RID: 3134
		[Token(Token = "0x4000C3E")]
		[FieldOffset(Offset = "0xEC")]
		public float filterLfoFrequency;

		// Token: 0x04000C3F RID: 3135
		[Token(Token = "0x4000C3F")]
		[FieldOffset(Offset = "0xF0")]
		public float filterLfoDepth;

		// Token: 0x04000C40 RID: 3136
		[Token(Token = "0x4000C40")]
		[FieldOffset(Offset = "0xF4")]
		public float volume;

		// Token: 0x04000C41 RID: 3137
		[Token(Token = "0x4000C41")]
		[FieldOffset(Offset = "0xF8")]
		public float pan;

		// Token: 0x04000C42 RID: 3138
		[Token(Token = "0x4000C42")]
		[FieldOffset(Offset = "0xFC")]
		public float ampKeyTrack;

		// Token: 0x04000C43 RID: 3139
		[Token(Token = "0x4000C43")]
		[FieldOffset(Offset = "0x100")]
		public byte ampKeyCenter;

		// Token: 0x04000C44 RID: 3140
		[Token(Token = "0x4000C44")]
		[FieldOffset(Offset = "0x104")]
		public float ampVelTrack;

		// Token: 0x04000C45 RID: 3141
		[Token(Token = "0x4000C45")]
		[FieldOffset(Offset = "0x108")]
		public float ampEGDelay;

		// Token: 0x04000C46 RID: 3142
		[Token(Token = "0x4000C46")]
		[FieldOffset(Offset = "0x10C")]
		public float ampEGStart;

		// Token: 0x04000C47 RID: 3143
		[Token(Token = "0x4000C47")]
		[FieldOffset(Offset = "0x110")]
		public float ampEGAttack;

		// Token: 0x04000C48 RID: 3144
		[Token(Token = "0x4000C48")]
		[FieldOffset(Offset = "0x114")]
		public float ampEGHold;

		// Token: 0x04000C49 RID: 3145
		[Token(Token = "0x4000C49")]
		[FieldOffset(Offset = "0x118")]
		public float ampEGDecay;

		// Token: 0x04000C4A RID: 3146
		[Token(Token = "0x4000C4A")]
		[FieldOffset(Offset = "0x11C")]
		public float ampEGSustain;

		// Token: 0x04000C4B RID: 3147
		[Token(Token = "0x4000C4B")]
		[FieldOffset(Offset = "0x120")]
		public float ampEGRelease;

		// Token: 0x04000C4C RID: 3148
		[Token(Token = "0x4000C4C")]
		[FieldOffset(Offset = "0x124")]
		public float ampEGVel2Delay;

		// Token: 0x04000C4D RID: 3149
		[Token(Token = "0x4000C4D")]
		[FieldOffset(Offset = "0x128")]
		public float ampEGVel2Attack;

		// Token: 0x04000C4E RID: 3150
		[Token(Token = "0x4000C4E")]
		[FieldOffset(Offset = "0x12C")]
		public float ampEGVel2Hold;

		// Token: 0x04000C4F RID: 3151
		[Token(Token = "0x4000C4F")]
		[FieldOffset(Offset = "0x130")]
		public float ampEGVel2Decay;

		// Token: 0x04000C50 RID: 3152
		[Token(Token = "0x4000C50")]
		[FieldOffset(Offset = "0x134")]
		public float ampEGVel2Sustain;

		// Token: 0x04000C51 RID: 3153
		[Token(Token = "0x4000C51")]
		[FieldOffset(Offset = "0x138")]
		public float ampEGVel2Release;

		// Token: 0x04000C52 RID: 3154
		[Token(Token = "0x4000C52")]
		[FieldOffset(Offset = "0x13C")]
		public float ampLfoDelay;

		// Token: 0x04000C53 RID: 3155
		[Token(Token = "0x4000C53")]
		[FieldOffset(Offset = "0x140")]
		public float ampLfoFrequency;

		// Token: 0x04000C54 RID: 3156
		[Token(Token = "0x4000C54")]
		[FieldOffset(Offset = "0x144")]
		public float ampLfoDepth;

		// Token: 0x0200021F RID: 543
		[Token(Token = "0x200021F")]
		public enum OffModeEnum
		{
			// Token: 0x04000C56 RID: 3158
			[Token(Token = "0x4000C56")]
			Fast,
			// Token: 0x04000C57 RID: 3159
			[Token(Token = "0x4000C57")]
			Normal
		}
	}
}
