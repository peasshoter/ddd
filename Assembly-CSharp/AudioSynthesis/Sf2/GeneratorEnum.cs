using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000221 RID: 545
	[Token(Token = "0x2000221")]
	public enum GeneratorEnum
	{
		// Token: 0x04000C62 RID: 3170
		[Token(Token = "0x4000C62")]
		StartAddressOffset,
		// Token: 0x04000C63 RID: 3171
		[Token(Token = "0x4000C63")]
		EndAddressOffset,
		// Token: 0x04000C64 RID: 3172
		[Token(Token = "0x4000C64")]
		StartLoopAddressOffset,
		// Token: 0x04000C65 RID: 3173
		[Token(Token = "0x4000C65")]
		EndLoopAddressOffset,
		// Token: 0x04000C66 RID: 3174
		[Token(Token = "0x4000C66")]
		StartAddressCoarseOffset,
		// Token: 0x04000C67 RID: 3175
		[Token(Token = "0x4000C67")]
		ModulationLFOToPitch,
		// Token: 0x04000C68 RID: 3176
		[Token(Token = "0x4000C68")]
		VibratoLFOToPitch,
		// Token: 0x04000C69 RID: 3177
		[Token(Token = "0x4000C69")]
		ModulationEnvelopeToPitch,
		// Token: 0x04000C6A RID: 3178
		[Token(Token = "0x4000C6A")]
		InitialFilterCutoffFrequency,
		// Token: 0x04000C6B RID: 3179
		[Token(Token = "0x4000C6B")]
		InitialFilterQ,
		// Token: 0x04000C6C RID: 3180
		[Token(Token = "0x4000C6C")]
		ModulationLFOToFilterCutoffFrequency,
		// Token: 0x04000C6D RID: 3181
		[Token(Token = "0x4000C6D")]
		ModulationEnvelopeToFilterCutoffFrequency,
		// Token: 0x04000C6E RID: 3182
		[Token(Token = "0x4000C6E")]
		EndAddressCoarseOffset,
		// Token: 0x04000C6F RID: 3183
		[Token(Token = "0x4000C6F")]
		ModulationLFOToVolume,
		// Token: 0x04000C70 RID: 3184
		[Token(Token = "0x4000C70")]
		Unused1,
		// Token: 0x04000C71 RID: 3185
		[Token(Token = "0x4000C71")]
		ChorusEffectsSend,
		// Token: 0x04000C72 RID: 3186
		[Token(Token = "0x4000C72")]
		ReverbEffectsSend,
		// Token: 0x04000C73 RID: 3187
		[Token(Token = "0x4000C73")]
		Pan,
		// Token: 0x04000C74 RID: 3188
		[Token(Token = "0x4000C74")]
		Unused2,
		// Token: 0x04000C75 RID: 3189
		[Token(Token = "0x4000C75")]
		Unused3,
		// Token: 0x04000C76 RID: 3190
		[Token(Token = "0x4000C76")]
		Unused4,
		// Token: 0x04000C77 RID: 3191
		[Token(Token = "0x4000C77")]
		DelayModulationLFO,
		// Token: 0x04000C78 RID: 3192
		[Token(Token = "0x4000C78")]
		FrequencyModulationLFO,
		// Token: 0x04000C79 RID: 3193
		[Token(Token = "0x4000C79")]
		DelayVibratoLFO,
		// Token: 0x04000C7A RID: 3194
		[Token(Token = "0x4000C7A")]
		FrequencyVibratoLFO,
		// Token: 0x04000C7B RID: 3195
		[Token(Token = "0x4000C7B")]
		DelayModulationEnvelope,
		// Token: 0x04000C7C RID: 3196
		[Token(Token = "0x4000C7C")]
		AttackModulationEnvelope,
		// Token: 0x04000C7D RID: 3197
		[Token(Token = "0x4000C7D")]
		HoldModulationEnvelope,
		// Token: 0x04000C7E RID: 3198
		[Token(Token = "0x4000C7E")]
		DecayModulationEnvelope,
		// Token: 0x04000C7F RID: 3199
		[Token(Token = "0x4000C7F")]
		SustainModulationEnvelope,
		// Token: 0x04000C80 RID: 3200
		[Token(Token = "0x4000C80")]
		ReleaseModulationEnvelope,
		// Token: 0x04000C81 RID: 3201
		[Token(Token = "0x4000C81")]
		KeyNumberToModulationEnvelopeHold,
		// Token: 0x04000C82 RID: 3202
		[Token(Token = "0x4000C82")]
		KeyNumberToModulationEnvelopeDecay,
		// Token: 0x04000C83 RID: 3203
		[Token(Token = "0x4000C83")]
		DelayVolumeEnvelope,
		// Token: 0x04000C84 RID: 3204
		[Token(Token = "0x4000C84")]
		AttackVolumeEnvelope,
		// Token: 0x04000C85 RID: 3205
		[Token(Token = "0x4000C85")]
		HoldVolumeEnvelope,
		// Token: 0x04000C86 RID: 3206
		[Token(Token = "0x4000C86")]
		DecayVolumeEnvelope,
		// Token: 0x04000C87 RID: 3207
		[Token(Token = "0x4000C87")]
		SustainVolumeEnvelope,
		// Token: 0x04000C88 RID: 3208
		[Token(Token = "0x4000C88")]
		ReleaseVolumeEnvelope,
		// Token: 0x04000C89 RID: 3209
		[Token(Token = "0x4000C89")]
		KeyNumberToVolumeEnvelopeHold,
		// Token: 0x04000C8A RID: 3210
		[Token(Token = "0x4000C8A")]
		KeyNumberToVolumeEnvelopeDecay,
		// Token: 0x04000C8B RID: 3211
		[Token(Token = "0x4000C8B")]
		Instrument,
		// Token: 0x04000C8C RID: 3212
		[Token(Token = "0x4000C8C")]
		Reserved1,
		// Token: 0x04000C8D RID: 3213
		[Token(Token = "0x4000C8D")]
		KeyRange,
		// Token: 0x04000C8E RID: 3214
		[Token(Token = "0x4000C8E")]
		VelocityRange,
		// Token: 0x04000C8F RID: 3215
		[Token(Token = "0x4000C8F")]
		StartLoopAddressCoarseOffset,
		// Token: 0x04000C90 RID: 3216
		[Token(Token = "0x4000C90")]
		KeyNumber,
		// Token: 0x04000C91 RID: 3217
		[Token(Token = "0x4000C91")]
		Velocity,
		// Token: 0x04000C92 RID: 3218
		[Token(Token = "0x4000C92")]
		InitialAttenuation,
		// Token: 0x04000C93 RID: 3219
		[Token(Token = "0x4000C93")]
		Reserved2,
		// Token: 0x04000C94 RID: 3220
		[Token(Token = "0x4000C94")]
		EndLoopAddressCoarseOffset,
		// Token: 0x04000C95 RID: 3221
		[Token(Token = "0x4000C95")]
		CoarseTune,
		// Token: 0x04000C96 RID: 3222
		[Token(Token = "0x4000C96")]
		FineTune,
		// Token: 0x04000C97 RID: 3223
		[Token(Token = "0x4000C97")]
		SampleID,
		// Token: 0x04000C98 RID: 3224
		[Token(Token = "0x4000C98")]
		SampleModes,
		// Token: 0x04000C99 RID: 3225
		[Token(Token = "0x4000C99")]
		Reserved3,
		// Token: 0x04000C9A RID: 3226
		[Token(Token = "0x4000C9A")]
		ScaleTuning,
		// Token: 0x04000C9B RID: 3227
		[Token(Token = "0x4000C9B")]
		ExclusiveClass,
		// Token: 0x04000C9C RID: 3228
		[Token(Token = "0x4000C9C")]
		OverridingRootKey,
		// Token: 0x04000C9D RID: 3229
		[Token(Token = "0x4000C9D")]
		Unused5,
		// Token: 0x04000C9E RID: 3230
		[Token(Token = "0x4000C9E")]
		UnusedEnd
	}
}
