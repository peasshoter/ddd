using System;
using Il2CppDummyDll;

namespace DTXLite
{
	// Token: 0x020002B8 RID: 696
	[Token(Token = "0x20002B8")]
	public enum EChannel
	{
		// Token: 0x04001023 RID: 4131
		[Token(Token = "0x4001023")]
		Invalid = -1,
		// Token: 0x04001024 RID: 4132
		[Token(Token = "0x4001024")]
		BGM = 1,
		// Token: 0x04001025 RID: 4133
		[Token(Token = "0x4001025")]
		BarLength,
		// Token: 0x04001026 RID: 4134
		[Token(Token = "0x4001026")]
		BPM,
		// Token: 0x04001027 RID: 4135
		[Token(Token = "0x4001027")]
		BGALayer1,
		// Token: 0x04001028 RID: 4136
		[Token(Token = "0x4001028")]
		ExObj_nouse,
		// Token: 0x04001029 RID: 4137
		[Token(Token = "0x4001029")]
		MissAnimation_nouse,
		// Token: 0x0400102A RID: 4138
		[Token(Token = "0x400102A")]
		BGALayer2,
		// Token: 0x0400102B RID: 4139
		[Token(Token = "0x400102B")]
		BPMEx,
		// Token: 0x0400102C RID: 4140
		[Token(Token = "0x400102C")]
		BaseBeat,
		// Token: 0x0400102D RID: 4141
		[Token(Token = "0x400102D")]
		LeftCymbalStop = 12,
		// Token: 0x0400102E RID: 4142
		[Token(Token = "0x400102E")]
		SnareStick,
		// Token: 0x0400102F RID: 4143
		[Token(Token = "0x400102F")]
		HighTomStick,
		// Token: 0x04001030 RID: 4144
		[Token(Token = "0x4001030")]
		LowTomStick,
		// Token: 0x04001031 RID: 4145
		[Token(Token = "0x4001031")]
		FloorTomStick,
		// Token: 0x04001032 RID: 4146
		[Token(Token = "0x4001032")]
		HiHatClose,
		// Token: 0x04001033 RID: 4147
		[Token(Token = "0x4001033")]
		Snare,
		// Token: 0x04001034 RID: 4148
		[Token(Token = "0x4001034")]
		BassDrum,
		// Token: 0x04001035 RID: 4149
		[Token(Token = "0x4001035")]
		HighTom,
		// Token: 0x04001036 RID: 4150
		[Token(Token = "0x4001036")]
		LowTom,
		// Token: 0x04001037 RID: 4151
		[Token(Token = "0x4001037")]
		Cymbal,
		// Token: 0x04001038 RID: 4152
		[Token(Token = "0x4001038")]
		FloorTom,
		// Token: 0x04001039 RID: 4153
		[Token(Token = "0x4001039")]
		HiHatOpen,
		// Token: 0x0400103A RID: 4154
		[Token(Token = "0x400103A")]
		RideCymbal,
		// Token: 0x0400103B RID: 4155
		[Token(Token = "0x400103B")]
		LeftCymbal,
		// Token: 0x0400103C RID: 4156
		[Token(Token = "0x400103C")]
		LeftPedal,
		// Token: 0x0400103D RID: 4157
		[Token(Token = "0x400103D")]
		LeftBassDrum,
		// Token: 0x0400103E RID: 4158
		[Token(Token = "0x400103E")]
		DrumsFillin = 31,
		// Token: 0x0400103F RID: 4159
		[Token(Token = "0x400103F")]
		Guitar_Open,
		// Token: 0x04001040 RID: 4160
		[Token(Token = "0x4001040")]
		Guitar_xxB,
		// Token: 0x04001041 RID: 4161
		[Token(Token = "0x4001041")]
		Guitar_xGx,
		// Token: 0x04001042 RID: 4162
		[Token(Token = "0x4001042")]
		Guitar_xGB,
		// Token: 0x04001043 RID: 4163
		[Token(Token = "0x4001043")]
		Guitar_Rxx,
		// Token: 0x04001044 RID: 4164
		[Token(Token = "0x4001044")]
		Guitar_RxB,
		// Token: 0x04001045 RID: 4165
		[Token(Token = "0x4001045")]
		Guitar_RGx,
		// Token: 0x04001046 RID: 4166
		[Token(Token = "0x4001046")]
		Guitar_RGB,
		// Token: 0x04001047 RID: 4167
		[Token(Token = "0x4001047")]
		Guitar_Wailing,
		// Token: 0x04001048 RID: 4168
		[Token(Token = "0x4001048")]
		flowspeed_gt_nouse,
		// Token: 0x04001049 RID: 4169
		[Token(Token = "0x4001049")]
		Guitar_WailingSound = 47,
		// Token: 0x0400104A RID: 4170
		[Token(Token = "0x400104A")]
		flowspeed_dr_nouse,
		// Token: 0x0400104B RID: 4171
		[Token(Token = "0x400104B")]
		HiHatClose_Hidden,
		// Token: 0x0400104C RID: 4172
		[Token(Token = "0x400104C")]
		Snare_Hidden,
		// Token: 0x0400104D RID: 4173
		[Token(Token = "0x400104D")]
		BassDrum_Hidden,
		// Token: 0x0400104E RID: 4174
		[Token(Token = "0x400104E")]
		HighTom_Hidden,
		// Token: 0x0400104F RID: 4175
		[Token(Token = "0x400104F")]
		LowTom_Hidden,
		// Token: 0x04001050 RID: 4176
		[Token(Token = "0x4001050")]
		Cymbal_Hidden,
		// Token: 0x04001051 RID: 4177
		[Token(Token = "0x4001051")]
		FloorTom_Hidden,
		// Token: 0x04001052 RID: 4178
		[Token(Token = "0x4001052")]
		HiHatOpen_Hidden,
		// Token: 0x04001053 RID: 4179
		[Token(Token = "0x4001053")]
		RideCymbal_Hidden,
		// Token: 0x04001054 RID: 4180
		[Token(Token = "0x4001054")]
		LeftCymbal_Hidden,
		// Token: 0x04001055 RID: 4181
		[Token(Token = "0x4001055")]
		LeftPedal_Hidden,
		// Token: 0x04001056 RID: 4182
		[Token(Token = "0x4001056")]
		LeftBassDrum_Hidden,
		// Token: 0x04001057 RID: 4183
		[Token(Token = "0x4001057")]
		LinkLineS = 74,
		// Token: 0x04001058 RID: 4184
		[Token(Token = "0x4001058")]
		LinkLineB,
		// Token: 0x04001059 RID: 4185
		[Token(Token = "0x4001059")]
		LeftRightHand,
		// Token: 0x0400105A RID: 4186
		[Token(Token = "0x400105A")]
		SoftHeavySound,
		// Token: 0x0400105B RID: 4187
		[Token(Token = "0x400105B")]
		RestSoprano,
		// Token: 0x0400105C RID: 4188
		[Token(Token = "0x400105C")]
		RestBasso,
		// Token: 0x0400105D RID: 4189
		[Token(Token = "0x400105D")]
		BarLine,
		// Token: 0x0400105E RID: 4190
		[Token(Token = "0x400105E")]
		BeatLine,
		// Token: 0x0400105F RID: 4191
		[Token(Token = "0x400105F")]
		MIDIChorus,
		// Token: 0x04001060 RID: 4192
		[Token(Token = "0x4001060")]
		FillIn,
		// Token: 0x04001061 RID: 4193
		[Token(Token = "0x4001061")]
		Movie,
		// Token: 0x04001062 RID: 4194
		[Token(Token = "0x4001062")]
		BGALayer3,
		// Token: 0x04001063 RID: 4195
		[Token(Token = "0x4001063")]
		BGALayer4,
		// Token: 0x04001064 RID: 4196
		[Token(Token = "0x4001064")]
		BGALayer5,
		// Token: 0x04001065 RID: 4197
		[Token(Token = "0x4001065")]
		BGALayer6,
		// Token: 0x04001066 RID: 4198
		[Token(Token = "0x4001066")]
		BGALayer7,
		// Token: 0x04001067 RID: 4199
		[Token(Token = "0x4001067")]
		MovieFull,
		// Token: 0x04001068 RID: 4200
		[Token(Token = "0x4001068")]
		nouse_5b,
		// Token: 0x04001069 RID: 4201
		[Token(Token = "0x4001069")]
		nouse_5c,
		// Token: 0x0400106A RID: 4202
		[Token(Token = "0x400106A")]
		nouse_5d,
		// Token: 0x0400106B RID: 4203
		[Token(Token = "0x400106B")]
		nouse_5e,
		// Token: 0x0400106C RID: 4204
		[Token(Token = "0x400106C")]
		nouse_5f,
		// Token: 0x0400106D RID: 4205
		[Token(Token = "0x400106D")]
		BGALayer8,
		// Token: 0x0400106E RID: 4206
		[Token(Token = "0x400106E")]
		SE01,
		// Token: 0x0400106F RID: 4207
		[Token(Token = "0x400106F")]
		SE02,
		// Token: 0x04001070 RID: 4208
		[Token(Token = "0x4001070")]
		SE03,
		// Token: 0x04001071 RID: 4209
		[Token(Token = "0x4001071")]
		SE04,
		// Token: 0x04001072 RID: 4210
		[Token(Token = "0x4001072")]
		SE05,
		// Token: 0x04001073 RID: 4211
		[Token(Token = "0x4001073")]
		SE06,
		// Token: 0x04001074 RID: 4212
		[Token(Token = "0x4001074")]
		SE07,
		// Token: 0x04001075 RID: 4213
		[Token(Token = "0x4001075")]
		SE08,
		// Token: 0x04001076 RID: 4214
		[Token(Token = "0x4001076")]
		SE09,
		// Token: 0x04001077 RID: 4215
		[Token(Token = "0x4001077")]
		SE10 = 112,
		// Token: 0x04001078 RID: 4216
		[Token(Token = "0x4001078")]
		SE11,
		// Token: 0x04001079 RID: 4217
		[Token(Token = "0x4001079")]
		SE12,
		// Token: 0x0400107A RID: 4218
		[Token(Token = "0x400107A")]
		SE13,
		// Token: 0x0400107B RID: 4219
		[Token(Token = "0x400107B")]
		SE14,
		// Token: 0x0400107C RID: 4220
		[Token(Token = "0x400107C")]
		SE15,
		// Token: 0x0400107D RID: 4221
		[Token(Token = "0x400107D")]
		SE16,
		// Token: 0x0400107E RID: 4222
		[Token(Token = "0x400107E")]
		SE17,
		// Token: 0x0400107F RID: 4223
		[Token(Token = "0x400107F")]
		SE18,
		// Token: 0x04001080 RID: 4224
		[Token(Token = "0x4001080")]
		SE19,
		// Token: 0x04001081 RID: 4225
		[Token(Token = "0x4001081")]
		SE20 = 128,
		// Token: 0x04001082 RID: 4226
		[Token(Token = "0x4001082")]
		SE21,
		// Token: 0x04001083 RID: 4227
		[Token(Token = "0x4001083")]
		SE22,
		// Token: 0x04001084 RID: 4228
		[Token(Token = "0x4001084")]
		SE23,
		// Token: 0x04001085 RID: 4229
		[Token(Token = "0x4001085")]
		SE24,
		// Token: 0x04001086 RID: 4230
		[Token(Token = "0x4001086")]
		SE25,
		// Token: 0x04001087 RID: 4231
		[Token(Token = "0x4001087")]
		SE26,
		// Token: 0x04001088 RID: 4232
		[Token(Token = "0x4001088")]
		SE27,
		// Token: 0x04001089 RID: 4233
		[Token(Token = "0x4001089")]
		SE28,
		// Token: 0x0400108A RID: 4234
		[Token(Token = "0x400108A")]
		SE29,
		// Token: 0x0400108B RID: 4235
		[Token(Token = "0x400108B")]
		SE30 = 144,
		// Token: 0x0400108C RID: 4236
		[Token(Token = "0x400108C")]
		SE31,
		// Token: 0x0400108D RID: 4237
		[Token(Token = "0x400108D")]
		SE32,
		// Token: 0x0400108E RID: 4238
		[Token(Token = "0x400108E")]
		Bass_Open = 160,
		// Token: 0x0400108F RID: 4239
		[Token(Token = "0x400108F")]
		Bass_xxB,
		// Token: 0x04001090 RID: 4240
		[Token(Token = "0x4001090")]
		Bass_xGx,
		// Token: 0x04001091 RID: 4241
		[Token(Token = "0x4001091")]
		Bass_xGB,
		// Token: 0x04001092 RID: 4242
		[Token(Token = "0x4001092")]
		Bass_Rxx,
		// Token: 0x04001093 RID: 4243
		[Token(Token = "0x4001093")]
		Bass_RxB,
		// Token: 0x04001094 RID: 4244
		[Token(Token = "0x4001094")]
		Bass_RGx,
		// Token: 0x04001095 RID: 4245
		[Token(Token = "0x4001095")]
		Bass_RGB,
		// Token: 0x04001096 RID: 4246
		[Token(Token = "0x4001096")]
		Bass_Wailing,
		// Token: 0x04001097 RID: 4247
		[Token(Token = "0x4001097")]
		Bass_WailingSound = 175,
		// Token: 0x04001098 RID: 4248
		[Token(Token = "0x4001098")]
		HiHatClose_NoChip = 177,
		// Token: 0x04001099 RID: 4249
		[Token(Token = "0x4001099")]
		Snare_NoChip,
		// Token: 0x0400109A RID: 4250
		[Token(Token = "0x400109A")]
		BassDrum_NoChip,
		// Token: 0x0400109B RID: 4251
		[Token(Token = "0x400109B")]
		HighTom_NoChip,
		// Token: 0x0400109C RID: 4252
		[Token(Token = "0x400109C")]
		LowTom_NoChip,
		// Token: 0x0400109D RID: 4253
		[Token(Token = "0x400109D")]
		Cymbal_NoChip,
		// Token: 0x0400109E RID: 4254
		[Token(Token = "0x400109E")]
		FloorTom_NoChip,
		// Token: 0x0400109F RID: 4255
		[Token(Token = "0x400109F")]
		HiHatOpen_NoChip,
		// Token: 0x040010A0 RID: 4256
		[Token(Token = "0x40010A0")]
		RideCymbal_NoChip,
		// Token: 0x040010A1 RID: 4257
		[Token(Token = "0x40010A1")]
		Guitar_NoChip,
		// Token: 0x040010A2 RID: 4258
		[Token(Token = "0x40010A2")]
		Bass_NoChip,
		// Token: 0x040010A3 RID: 4259
		[Token(Token = "0x40010A3")]
		LeftCymbal_NoChip,
		// Token: 0x040010A4 RID: 4260
		[Token(Token = "0x40010A4")]
		LeftPedal_NoChip,
		// Token: 0x040010A5 RID: 4261
		[Token(Token = "0x40010A5")]
		LeftBassDrum_NoChip,
		// Token: 0x040010A6 RID: 4262
		[Token(Token = "0x40010A6")]
		BeatLineShift = 193,
		// Token: 0x040010A7 RID: 4263
		[Token(Token = "0x40010A7")]
		BeatLineDisplay,
		// Token: 0x040010A8 RID: 4264
		[Token(Token = "0x40010A8")]
		BGALayer1_Swap = 196,
		// Token: 0x040010A9 RID: 4265
		[Token(Token = "0x40010A9")]
		BGALayer2_Swap = 199,
		// Token: 0x040010AA RID: 4266
		[Token(Token = "0x40010AA")]
		BGALayer3_Swap = 213,
		// Token: 0x040010AB RID: 4267
		[Token(Token = "0x40010AB")]
		BGALayer4_Swap,
		// Token: 0x040010AC RID: 4268
		[Token(Token = "0x40010AC")]
		BGALayer5_Swap,
		// Token: 0x040010AD RID: 4269
		[Token(Token = "0x40010AD")]
		BGALayer6_Swap,
		// Token: 0x040010AE RID: 4270
		[Token(Token = "0x40010AE")]
		BGALayer7_Swap,
		// Token: 0x040010AF RID: 4271
		[Token(Token = "0x40010AF")]
		MixerAdd,
		// Token: 0x040010B0 RID: 4272
		[Token(Token = "0x40010B0")]
		MixerRemove,
		// Token: 0x040010B1 RID: 4273
		[Token(Token = "0x40010B1")]
		BGALayer8_Swap = 224,
		// Token: 0x040010B2 RID: 4274
		[Token(Token = "0x40010B2")]
		Click = 236,
		// Token: 0x040010B3 RID: 4275
		[Token(Token = "0x40010B3")]
		FirstSoundChip,
		// Token: 0x040010B4 RID: 4276
		[Token(Token = "0x40010B4")]
		StemDir,
		// Token: 0x040010B5 RID: 4277
		[Token(Token = "0x40010B5")]
		Piano = 254
	}
}
