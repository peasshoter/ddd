using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x0200022A RID: 554
	[Token(Token = "0x200022A")]
	public class ModulatorType
	{
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x00004C38 File Offset: 0x00002E38
		// (set) Token: 0x06000CED RID: 3309 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000154")]
		public PolarityEnum Polarity
		{
			[Token(Token = "0x6000CEC")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return PolarityEnum.Unipolar;
			}
			[Token(Token = "0x6000CED")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			set
			{
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x00004C50 File Offset: 0x00002E50
		// (set) Token: 0x06000CEF RID: 3311 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000155")]
		public DirectionEnum Direction
		{
			[Token(Token = "0x6000CEE")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return DirectionEnum.MinToMax;
			}
			[Token(Token = "0x6000CEF")]
			[Address(RVA = "0x1F0760", Offset = "0x1EF760", VA = "0x101F0760")]
			set
			{
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x00004C68 File Offset: 0x00002E68
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000156")]
		public SourceTypeEnum SourceType
		{
			[Token(Token = "0x6000CF0")]
			[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
			get
			{
				return SourceTypeEnum.Linear;
			}
			[Token(Token = "0x6000CF1")]
			[Address(RVA = "0x1F4300", Offset = "0x1F3300", VA = "0x101F4300")]
			set
			{
			}
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CF2")]
		[Address(RVA = "0x1F4280", Offset = "0x1F3280", VA = "0x101F4280")]
		public ModulatorType(System.IO.BinaryReader reader)
		{
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x00004C80 File Offset: 0x00002E80
		[Token(Token = "0x6000CF3")]
		[Address(RVA = "0x1F42F0", Offset = "0x1F32F0", VA = "0x101F42F0")]
		public bool isMidiContinousController()
		{
			return default(bool);
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000CF4")]
		[Address(RVA = "0x1F3F30", Offset = "0x1F2F30", VA = "0x101F3F30", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000CBF RID: 3263
		[Token(Token = "0x4000CBF")]
		[FieldOffset(Offset = "0x8")]
		private PolarityEnum polarity;

		// Token: 0x04000CC0 RID: 3264
		[Token(Token = "0x4000CC0")]
		[FieldOffset(Offset = "0xC")]
		private DirectionEnum direction;

		// Token: 0x04000CC1 RID: 3265
		[Token(Token = "0x4000CC1")]
		[FieldOffset(Offset = "0x10")]
		private bool midiContinuousController;

		// Token: 0x04000CC2 RID: 3266
		[Token(Token = "0x4000CC2")]
		[FieldOffset(Offset = "0x14")]
		private SourceTypeEnum sourceType;

		// Token: 0x04000CC3 RID: 3267
		[Token(Token = "0x4000CC3")]
		[FieldOffset(Offset = "0x18")]
		private ushort controllerSource;
	}
}
