using System;
using AudioSynthesis.Sf2;
using AudioSynthesis.Synthesis;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Patches
{
	// Token: 0x02000257 RID: 599
	[Token(Token = "0x2000257")]
	public class MultiPatch : Patch
	{
		// Token: 0x06000DE2 RID: 3554 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE2")]
		[Address(RVA = "0x1ECAD0", Offset = "0x1EBAD0", VA = "0x101ECAD0")]
		public MultiPatch(string name)
		{
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x000052B0 File Offset: 0x000034B0
		[Token(Token = "0x6000DE3")]
		[Address(RVA = "0x1F4570", Offset = "0x1F3570", VA = "0x101F4570")]
		public int FindPatches(int channel, int key, int velocity, Patch[] layers)
		{
			return 0;
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x000052C8 File Offset: 0x000034C8
		[Token(Token = "0x6000DE4")]
		[Address(RVA = "0x1F5130", Offset = "0x1F4130", VA = "0x101F5130", Slot = "5")]
		public override bool Start(VoiceParameters voiceparams)
		{
			return default(bool);
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE5")]
		[Address(RVA = "0x1F5170", Offset = "0x1F4170", VA = "0x101F5170", Slot = "6")]
		public override void Stop(VoiceParameters voiceparams)
		{
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE6")]
		[Address(RVA = "0x1F50F0", Offset = "0x1F40F0", VA = "0x101F50F0", Slot = "4")]
		public override void Process(VoiceParameters voiceparams, int startIndex, int endIndex)
		{
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE7")]
		[Address(RVA = "0x1F4BC0", Offset = "0x1F3BC0", VA = "0x101F4BC0", Slot = "7")]
		public override void Load(DescriptorList description, AssetManager assets)
		{
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE8")]
		[Address(RVA = "0x1F4930", Offset = "0x1F3930", VA = "0x101F4930")]
		public void LoadSf2(Sf2Region[] regions, AssetManager assets)
		{
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DE9")]
		[Address(RVA = "0x1F51B0", Offset = "0x1F41B0", VA = "0x101F51B0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DEA")]
		[Address(RVA = "0x1F44D0", Offset = "0x1F34D0", VA = "0x101F44D0")]
		private void DetermineIntervalType()
		{
		}

		// Token: 0x04000DB3 RID: 3507
		[Token(Token = "0x4000DB3")]
		[FieldOffset(Offset = "0x14")]
		private MultiPatch.IntervalType iType;

		// Token: 0x04000DB4 RID: 3508
		[Token(Token = "0x4000DB4")]
		[FieldOffset(Offset = "0x18")]
		private MultiPatch.PatchInterval[] intervalList;

		// Token: 0x02000258 RID: 600
		[Token(Token = "0x2000258")]
		private class PatchInterval
		{
			// Token: 0x06000DEB RID: 3563 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000DEB")]
			[Address(RVA = "0x1F8340", Offset = "0x1F7340", VA = "0x101F8340")]
			public PatchInterval()
			{
			}

			// Token: 0x06000DEC RID: 3564 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000DEC")]
			[Address(RVA = "0x1F82F0", Offset = "0x1F72F0", VA = "0x101F82F0")]
			public PatchInterval(Patch patch, byte startChannel, byte endChannel, byte startKey, byte endKey, byte startVelocity, byte endVelocity)
			{
			}

			// Token: 0x06000DED RID: 3565 RVA: 0x000052E0 File Offset: 0x000034E0
			[Token(Token = "0x6000DED")]
			[Address(RVA = "0x1F7F80", Offset = "0x1F6F80", VA = "0x101F7F80")]
			public bool CheckAllIntervals(int channel, int key, int velocity)
			{
				return default(bool);
			}

			// Token: 0x06000DEE RID: 3566 RVA: 0x000052F8 File Offset: 0x000034F8
			[Token(Token = "0x6000DEE")]
			[Address(RVA = "0x1F7FD0", Offset = "0x1F6FD0", VA = "0x101F7FD0")]
			public bool CheckChannelAndKey(int channel, int key)
			{
				return default(bool);
			}

			// Token: 0x06000DEF RID: 3567 RVA: 0x00005310 File Offset: 0x00003510
			[Token(Token = "0x6000DEF")]
			[Address(RVA = "0x1F8010", Offset = "0x1F7010", VA = "0x101F8010")]
			public bool CheckKeyAndVelocity(int key, int velocity)
			{
				return default(bool);
			}

			// Token: 0x06000DF0 RID: 3568 RVA: 0x00005328 File Offset: 0x00003528
			[Token(Token = "0x6000DF0")]
			[Address(RVA = "0x1F8050", Offset = "0x1F7050", VA = "0x101F8050")]
			public bool CheckKey(int key)
			{
				return default(bool);
			}

			// Token: 0x06000DF1 RID: 3569 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6000DF1")]
			[Address(RVA = "0x1F8070", Offset = "0x1F7070", VA = "0x101F8070", Slot = "3")]
			public override string ToString()
			{
				return null;
			}

			// Token: 0x04000DB5 RID: 3509
			[Token(Token = "0x4000DB5")]
			[FieldOffset(Offset = "0x8")]
			public Patch patch;

			// Token: 0x04000DB6 RID: 3510
			[Token(Token = "0x4000DB6")]
			[FieldOffset(Offset = "0xC")]
			public byte startChannel;

			// Token: 0x04000DB7 RID: 3511
			[Token(Token = "0x4000DB7")]
			[FieldOffset(Offset = "0xD")]
			public byte startKey;

			// Token: 0x04000DB8 RID: 3512
			[Token(Token = "0x4000DB8")]
			[FieldOffset(Offset = "0xE")]
			public byte startVelocity;

			// Token: 0x04000DB9 RID: 3513
			[Token(Token = "0x4000DB9")]
			[FieldOffset(Offset = "0xF")]
			public byte endChannel;

			// Token: 0x04000DBA RID: 3514
			[Token(Token = "0x4000DBA")]
			[FieldOffset(Offset = "0x10")]
			public byte endKey;

			// Token: 0x04000DBB RID: 3515
			[Token(Token = "0x4000DBB")]
			[FieldOffset(Offset = "0x11")]
			public byte endVelocity;
		}

		// Token: 0x02000259 RID: 601
		[Token(Token = "0x2000259")]
		private enum IntervalType
		{
			// Token: 0x04000DBD RID: 3517
			[Token(Token = "0x4000DBD")]
			Channel_Key_Velocity,
			// Token: 0x04000DBE RID: 3518
			[Token(Token = "0x4000DBE")]
			Channel_Key,
			// Token: 0x04000DBF RID: 3519
			[Token(Token = "0x4000DBF")]
			Key_Velocity,
			// Token: 0x04000DC0 RID: 3520
			[Token(Token = "0x4000DC0")]
			Key
		}
	}
}
