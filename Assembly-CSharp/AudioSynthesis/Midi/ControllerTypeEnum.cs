using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Midi
{
	// Token: 0x02000244 RID: 580
	[Token(Token = "0x2000244")]
	public enum ControllerTypeEnum
	{
		// Token: 0x04000D36 RID: 3382
		[Token(Token = "0x4000D36")]
		BankSelectCoarse,
		// Token: 0x04000D37 RID: 3383
		[Token(Token = "0x4000D37")]
		ModulationCoarse,
		// Token: 0x04000D38 RID: 3384
		[Token(Token = "0x4000D38")]
		BreathControllerCoarse,
		// Token: 0x04000D39 RID: 3385
		[Token(Token = "0x4000D39")]
		FootControllerCoarse = 4,
		// Token: 0x04000D3A RID: 3386
		[Token(Token = "0x4000D3A")]
		PortamentoTimeCoarse,
		// Token: 0x04000D3B RID: 3387
		[Token(Token = "0x4000D3B")]
		DataEntryCoarse,
		// Token: 0x04000D3C RID: 3388
		[Token(Token = "0x4000D3C")]
		VolumeCoarse,
		// Token: 0x04000D3D RID: 3389
		[Token(Token = "0x4000D3D")]
		BalanceCoarse,
		// Token: 0x04000D3E RID: 3390
		[Token(Token = "0x4000D3E")]
		PanCoarse = 10,
		// Token: 0x04000D3F RID: 3391
		[Token(Token = "0x4000D3F")]
		ExpressionControllerCoarse,
		// Token: 0x04000D40 RID: 3392
		[Token(Token = "0x4000D40")]
		EffectControl1Coarse,
		// Token: 0x04000D41 RID: 3393
		[Token(Token = "0x4000D41")]
		EffectControl2Coarse,
		// Token: 0x04000D42 RID: 3394
		[Token(Token = "0x4000D42")]
		GeneralPurposeSlider1 = 16,
		// Token: 0x04000D43 RID: 3395
		[Token(Token = "0x4000D43")]
		GeneralPurposeSlider2,
		// Token: 0x04000D44 RID: 3396
		[Token(Token = "0x4000D44")]
		GeneralPurposeSlider3,
		// Token: 0x04000D45 RID: 3397
		[Token(Token = "0x4000D45")]
		GeneralPurposeSlider4,
		// Token: 0x04000D46 RID: 3398
		[Token(Token = "0x4000D46")]
		BankSelectFine = 32,
		// Token: 0x04000D47 RID: 3399
		[Token(Token = "0x4000D47")]
		ModulationFine,
		// Token: 0x04000D48 RID: 3400
		[Token(Token = "0x4000D48")]
		BreathControllerFine,
		// Token: 0x04000D49 RID: 3401
		[Token(Token = "0x4000D49")]
		FootControllerFine = 36,
		// Token: 0x04000D4A RID: 3402
		[Token(Token = "0x4000D4A")]
		PortamentoTimeFine,
		// Token: 0x04000D4B RID: 3403
		[Token(Token = "0x4000D4B")]
		DataEntryFine,
		// Token: 0x04000D4C RID: 3404
		[Token(Token = "0x4000D4C")]
		VolumeFine,
		// Token: 0x04000D4D RID: 3405
		[Token(Token = "0x4000D4D")]
		BalanceFine,
		// Token: 0x04000D4E RID: 3406
		[Token(Token = "0x4000D4E")]
		PanFine = 42,
		// Token: 0x04000D4F RID: 3407
		[Token(Token = "0x4000D4F")]
		ExpressionControllerFine,
		// Token: 0x04000D50 RID: 3408
		[Token(Token = "0x4000D50")]
		EffectControl1Fine,
		// Token: 0x04000D51 RID: 3409
		[Token(Token = "0x4000D51")]
		EffectControl2Fine,
		// Token: 0x04000D52 RID: 3410
		[Token(Token = "0x4000D52")]
		HoldPedal = 64,
		// Token: 0x04000D53 RID: 3411
		[Token(Token = "0x4000D53")]
		Portamento,
		// Token: 0x04000D54 RID: 3412
		[Token(Token = "0x4000D54")]
		SostenutoPedal,
		// Token: 0x04000D55 RID: 3413
		[Token(Token = "0x4000D55")]
		SoftPedal,
		// Token: 0x04000D56 RID: 3414
		[Token(Token = "0x4000D56")]
		LegatoPedal,
		// Token: 0x04000D57 RID: 3415
		[Token(Token = "0x4000D57")]
		Hold2Pedal,
		// Token: 0x04000D58 RID: 3416
		[Token(Token = "0x4000D58")]
		SoundVariation,
		// Token: 0x04000D59 RID: 3417
		[Token(Token = "0x4000D59")]
		SoundTimbre,
		// Token: 0x04000D5A RID: 3418
		[Token(Token = "0x4000D5A")]
		SoundReleaseTime,
		// Token: 0x04000D5B RID: 3419
		[Token(Token = "0x4000D5B")]
		SoundAttackTime,
		// Token: 0x04000D5C RID: 3420
		[Token(Token = "0x4000D5C")]
		SoundBrightness,
		// Token: 0x04000D5D RID: 3421
		[Token(Token = "0x4000D5D")]
		SoundControl6,
		// Token: 0x04000D5E RID: 3422
		[Token(Token = "0x4000D5E")]
		SoundControl7,
		// Token: 0x04000D5F RID: 3423
		[Token(Token = "0x4000D5F")]
		SoundControl8,
		// Token: 0x04000D60 RID: 3424
		[Token(Token = "0x4000D60")]
		SoundControl9,
		// Token: 0x04000D61 RID: 3425
		[Token(Token = "0x4000D61")]
		SoundControl10,
		// Token: 0x04000D62 RID: 3426
		[Token(Token = "0x4000D62")]
		GeneralPurposeButton1,
		// Token: 0x04000D63 RID: 3427
		[Token(Token = "0x4000D63")]
		GeneralPurposeButton2,
		// Token: 0x04000D64 RID: 3428
		[Token(Token = "0x4000D64")]
		GeneralPurposeButton3,
		// Token: 0x04000D65 RID: 3429
		[Token(Token = "0x4000D65")]
		GeneralPurposeButton4,
		// Token: 0x04000D66 RID: 3430
		[Token(Token = "0x4000D66")]
		EffectsLevel = 91,
		// Token: 0x04000D67 RID: 3431
		[Token(Token = "0x4000D67")]
		TremuloLevel,
		// Token: 0x04000D68 RID: 3432
		[Token(Token = "0x4000D68")]
		ChorusLevel,
		// Token: 0x04000D69 RID: 3433
		[Token(Token = "0x4000D69")]
		CelesteLevel,
		// Token: 0x04000D6A RID: 3434
		[Token(Token = "0x4000D6A")]
		PhaseLevel,
		// Token: 0x04000D6B RID: 3435
		[Token(Token = "0x4000D6B")]
		DataButtonIncrement,
		// Token: 0x04000D6C RID: 3436
		[Token(Token = "0x4000D6C")]
		DataButtonDecrement,
		// Token: 0x04000D6D RID: 3437
		[Token(Token = "0x4000D6D")]
		NonRegisteredParameterFine,
		// Token: 0x04000D6E RID: 3438
		[Token(Token = "0x4000D6E")]
		NonRegisteredParameterCourse,
		// Token: 0x04000D6F RID: 3439
		[Token(Token = "0x4000D6F")]
		RegisteredParameterFine,
		// Token: 0x04000D70 RID: 3440
		[Token(Token = "0x4000D70")]
		RegisteredParameterCourse,
		// Token: 0x04000D71 RID: 3441
		[Token(Token = "0x4000D71")]
		AllSoundOff = 120,
		// Token: 0x04000D72 RID: 3442
		[Token(Token = "0x4000D72")]
		ResetControllers,
		// Token: 0x04000D73 RID: 3443
		[Token(Token = "0x4000D73")]
		LocalKeyboard,
		// Token: 0x04000D74 RID: 3444
		[Token(Token = "0x4000D74")]
		AllNotesOff,
		// Token: 0x04000D75 RID: 3445
		[Token(Token = "0x4000D75")]
		OmniModeOff,
		// Token: 0x04000D76 RID: 3446
		[Token(Token = "0x4000D76")]
		OmniModeOn,
		// Token: 0x04000D77 RID: 3447
		[Token(Token = "0x4000D77")]
		MonoMode,
		// Token: 0x04000D78 RID: 3448
		[Token(Token = "0x4000D78")]
		PolyMode
	}
}
