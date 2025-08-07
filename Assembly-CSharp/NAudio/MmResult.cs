using System;
using Il2CppDummyDll;

namespace NAudio
{
	// Token: 0x02000185 RID: 389
	[Token(Token = "0x2000185")]
	public enum MmResult
	{
		// Token: 0x04000A50 RID: 2640
		[Token(Token = "0x4000A50")]
		NoError,
		// Token: 0x04000A51 RID: 2641
		[Token(Token = "0x4000A51")]
		UnspecifiedError,
		// Token: 0x04000A52 RID: 2642
		[Token(Token = "0x4000A52")]
		BadDeviceId,
		// Token: 0x04000A53 RID: 2643
		[Token(Token = "0x4000A53")]
		NotEnabled,
		// Token: 0x04000A54 RID: 2644
		[Token(Token = "0x4000A54")]
		AlreadyAllocated,
		// Token: 0x04000A55 RID: 2645
		[Token(Token = "0x4000A55")]
		InvalidHandle,
		// Token: 0x04000A56 RID: 2646
		[Token(Token = "0x4000A56")]
		NoDriver,
		// Token: 0x04000A57 RID: 2647
		[Token(Token = "0x4000A57")]
		MemoryAllocationError,
		// Token: 0x04000A58 RID: 2648
		[Token(Token = "0x4000A58")]
		NotSupported,
		// Token: 0x04000A59 RID: 2649
		[Token(Token = "0x4000A59")]
		BadErrorNumber,
		// Token: 0x04000A5A RID: 2650
		[Token(Token = "0x4000A5A")]
		InvalidFlag,
		// Token: 0x04000A5B RID: 2651
		[Token(Token = "0x4000A5B")]
		InvalidParameter,
		// Token: 0x04000A5C RID: 2652
		[Token(Token = "0x4000A5C")]
		HandleBusy,
		// Token: 0x04000A5D RID: 2653
		[Token(Token = "0x4000A5D")]
		InvalidAlias,
		// Token: 0x04000A5E RID: 2654
		[Token(Token = "0x4000A5E")]
		BadRegistryDatabase,
		// Token: 0x04000A5F RID: 2655
		[Token(Token = "0x4000A5F")]
		RegistryKeyNotFound,
		// Token: 0x04000A60 RID: 2656
		[Token(Token = "0x4000A60")]
		RegistryReadError,
		// Token: 0x04000A61 RID: 2657
		[Token(Token = "0x4000A61")]
		RegistryWriteError,
		// Token: 0x04000A62 RID: 2658
		[Token(Token = "0x4000A62")]
		RegistryDeleteError,
		// Token: 0x04000A63 RID: 2659
		[Token(Token = "0x4000A63")]
		RegistryValueNotFound,
		// Token: 0x04000A64 RID: 2660
		[Token(Token = "0x4000A64")]
		NoDriverCallback,
		// Token: 0x04000A65 RID: 2661
		[Token(Token = "0x4000A65")]
		MoreData,
		// Token: 0x04000A66 RID: 2662
		[Token(Token = "0x4000A66")]
		WaveBadFormat = 32,
		// Token: 0x04000A67 RID: 2663
		[Token(Token = "0x4000A67")]
		WaveStillPlaying,
		// Token: 0x04000A68 RID: 2664
		[Token(Token = "0x4000A68")]
		WaveHeaderUnprepared,
		// Token: 0x04000A69 RID: 2665
		[Token(Token = "0x4000A69")]
		WaveSync,
		// Token: 0x04000A6A RID: 2666
		[Token(Token = "0x4000A6A")]
		AcmNotPossible = 512,
		// Token: 0x04000A6B RID: 2667
		[Token(Token = "0x4000A6B")]
		AcmBusy,
		// Token: 0x04000A6C RID: 2668
		[Token(Token = "0x4000A6C")]
		AcmHeaderUnprepared,
		// Token: 0x04000A6D RID: 2669
		[Token(Token = "0x4000A6D")]
		AcmCancelled,
		// Token: 0x04000A6E RID: 2670
		[Token(Token = "0x4000A6E")]
		MixerInvalidLine = 1024,
		// Token: 0x04000A6F RID: 2671
		[Token(Token = "0x4000A6F")]
		MixerInvalidControl,
		// Token: 0x04000A70 RID: 2672
		[Token(Token = "0x4000A70")]
		MixerInvalidValue
	}
}
