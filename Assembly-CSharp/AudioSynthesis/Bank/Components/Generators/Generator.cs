using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x0200026E RID: 622
	[Token(Token = "0x200026E")]
	public abstract class Generator
	{
		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x00005640 File Offset: 0x00003840
		// (set) Token: 0x06000E5D RID: 3677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C9")]
		public LoopModeEnum LoopMode
		{
			[Token(Token = "0x6000E5C")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return LoopModeEnum.NoLoop;
			}
			[Token(Token = "0x6000E5D")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			set
			{
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x00005658 File Offset: 0x00003858
		// (set) Token: 0x06000E5F RID: 3679 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001CA")]
		public double LoopStartPhase
		{
			[Token(Token = "0x6000E5E")]
			[Address(RVA = "0x207470", Offset = "0x206470", VA = "0x10207470")]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x6000E5F")]
			[Address(RVA = "0x207530", Offset = "0x206530", VA = "0x10207530")]
			set
			{
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x00005670 File Offset: 0x00003870
		// (set) Token: 0x06000E61 RID: 3681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001CB")]
		public double LoopEndPhase
		{
			[Token(Token = "0x6000E60")]
			[Address(RVA = "0x1F0100", Offset = "0x1EF100", VA = "0x101F0100")]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x6000E61")]
			[Address(RVA = "0x207510", Offset = "0x206510", VA = "0x10207510")]
			set
			{
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x00005688 File Offset: 0x00003888
		// (set) Token: 0x06000E63 RID: 3683 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001CC")]
		public double StartPhase
		{
			[Token(Token = "0x6000E62")]
			[Address(RVA = "0x1F00F0", Offset = "0x1EF0F0", VA = "0x101F00F0")]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x6000E63")]
			[Address(RVA = "0x2075A0", Offset = "0x2065A0", VA = "0x102075A0")]
			set
			{
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x000056A0 File Offset: 0x000038A0
		// (set) Token: 0x06000E65 RID: 3685 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001CD")]
		public double EndPhase
		{
			[Token(Token = "0x6000E64")]
			[Address(RVA = "0x1F8CF0", Offset = "0x1F7CF0", VA = "0x101F8CF0")]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x6000E65")]
			[Address(RVA = "0x2074C0", Offset = "0x2064C0", VA = "0x102074C0")]
			set
			{
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x000056B8 File Offset: 0x000038B8
		// (set) Token: 0x06000E67 RID: 3687 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001CE")]
		public double Offset
		{
			[Token(Token = "0x6000E66")]
			[Address(RVA = "0x1F8CE0", Offset = "0x1F7CE0", VA = "0x101F8CE0")]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x6000E67")]
			[Address(RVA = "0x207550", Offset = "0x206550", VA = "0x10207550")]
			set
			{
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x000056D0 File Offset: 0x000038D0
		// (set) Token: 0x06000E69 RID: 3689 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001CF")]
		public double Period
		{
			[Token(Token = "0x6000E68")]
			[Address(RVA = "0x207480", Offset = "0x206480", VA = "0x10207480")]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x6000E69")]
			[Address(RVA = "0x207570", Offset = "0x206570", VA = "0x10207570")]
			set
			{
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x000056E8 File Offset: 0x000038E8
		// (set) Token: 0x06000E6B RID: 3691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D0")]
		public double Frequency
		{
			[Token(Token = "0x6000E6A")]
			[Address(RVA = "0x207450", Offset = "0x206450", VA = "0x10207450")]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x6000E6B")]
			[Address(RVA = "0x2074E0", Offset = "0x2064E0", VA = "0x102074E0")]
			set
			{
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x00005700 File Offset: 0x00003900
		// (set) Token: 0x06000E6D RID: 3693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D1")]
		public short RootKey
		{
			[Token(Token = "0x6000E6C")]
			[Address(RVA = "0x207490", Offset = "0x206490", VA = "0x10207490")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000E6D")]
			[Address(RVA = "0x207590", Offset = "0x206590", VA = "0x10207590")]
			set
			{
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x00005718 File Offset: 0x00003918
		// (set) Token: 0x06000E6F RID: 3695 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D2")]
		public short KeyTrack
		{
			[Token(Token = "0x6000E6E")]
			[Address(RVA = "0x207460", Offset = "0x206460", VA = "0x10207460")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000E6F")]
			[Address(RVA = "0x207500", Offset = "0x206500", VA = "0x10207500")]
			set
			{
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x00005730 File Offset: 0x00003930
		// (set) Token: 0x06000E71 RID: 3697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D3")]
		public short VelocityTrack
		{
			[Token(Token = "0x6000E70")]
			[Address(RVA = "0x2074B0", Offset = "0x2064B0", VA = "0x102074B0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000E71")]
			[Address(RVA = "0x2075D0", Offset = "0x2065D0", VA = "0x102075D0")]
			set
			{
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x00005748 File Offset: 0x00003948
		// (set) Token: 0x06000E73 RID: 3699 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D4")]
		public short Tune
		{
			[Token(Token = "0x6000E72")]
			[Address(RVA = "0x2074A0", Offset = "0x2064A0", VA = "0x102074A0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000E73")]
			[Address(RVA = "0x2075C0", Offset = "0x2065C0", VA = "0x102075C0")]
			set
			{
			}
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E74")]
		[Address(RVA = "0x2073C0", Offset = "0x2063C0", VA = "0x102073C0")]
		public Generator(GeneratorDescriptor description)
		{
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E75")]
		[Address(RVA = "0x207150", Offset = "0x206150", VA = "0x10207150")]
		public void Release(GeneratorParameters generatorParams)
		{
		}

		// Token: 0x06000E76 RID: 3702
		[Token(Token = "0x6000E76")]
		public abstract float GetValue(double phase);

		// Token: 0x06000E77 RID: 3703
		[Token(Token = "0x6000E77")]
		public abstract void GetValues(GeneratorParameters generatorParams, float[] blockBuffer, double increment);

		// Token: 0x06000E78 RID: 3704 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000E78")]
		[Address(RVA = "0x207190", Offset = "0x206190", VA = "0x10207190", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00005760 File Offset: 0x00003960
		[Token(Token = "0x6000E79")]
		[Address(RVA = "0x206EF0", Offset = "0x205EF0", VA = "0x10206EF0")]
		public static WaveformEnum GetWaveformFromString(string value)
		{
			return WaveformEnum.Sine;
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x00005778 File Offset: 0x00003978
		[Token(Token = "0x6000E7A")]
		[Address(RVA = "0x206C90", Offset = "0x205C90", VA = "0x10206C90")]
		public static InterpolationEnum GetInterpolationFromString(string value)
		{
			return InterpolationEnum.None;
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00005790 File Offset: 0x00003990
		[Token(Token = "0x6000E7B")]
		[Address(RVA = "0x206DB0", Offset = "0x205DB0", VA = "0x10206DB0")]
		public static LoopModeEnum GetLoopModeFromString(string value)
		{
			return LoopModeEnum.NoLoop;
		}

		// Token: 0x04000E61 RID: 3681
		[Token(Token = "0x4000E61")]
		[FieldOffset(Offset = "0x0")]
		internal static readonly SineGenerator DefaultSine;

		// Token: 0x04000E62 RID: 3682
		[Token(Token = "0x4000E62")]
		[FieldOffset(Offset = "0x4")]
		internal static readonly SawGenerator DefaultSaw;

		// Token: 0x04000E63 RID: 3683
		[Token(Token = "0x4000E63")]
		[FieldOffset(Offset = "0x8")]
		internal static readonly SquareGenerator DefaultSquare;

		// Token: 0x04000E64 RID: 3684
		[Token(Token = "0x4000E64")]
		[FieldOffset(Offset = "0xC")]
		internal static readonly TriangleGenerator DefaultTriangle;

		// Token: 0x04000E65 RID: 3685
		[Token(Token = "0x4000E65")]
		[FieldOffset(Offset = "0x8")]
		protected LoopModeEnum loopMethod;

		// Token: 0x04000E66 RID: 3686
		[Token(Token = "0x4000E66")]
		[FieldOffset(Offset = "0x10")]
		protected double loopStart;

		// Token: 0x04000E67 RID: 3687
		[Token(Token = "0x4000E67")]
		[FieldOffset(Offset = "0x18")]
		protected double loopEnd;

		// Token: 0x04000E68 RID: 3688
		[Token(Token = "0x4000E68")]
		[FieldOffset(Offset = "0x20")]
		protected double start;

		// Token: 0x04000E69 RID: 3689
		[Token(Token = "0x4000E69")]
		[FieldOffset(Offset = "0x28")]
		protected double end;

		// Token: 0x04000E6A RID: 3690
		[Token(Token = "0x4000E6A")]
		[FieldOffset(Offset = "0x30")]
		protected double startOffset;

		// Token: 0x04000E6B RID: 3691
		[Token(Token = "0x4000E6B")]
		[FieldOffset(Offset = "0x38")]
		protected double genPeriod;

		// Token: 0x04000E6C RID: 3692
		[Token(Token = "0x4000E6C")]
		[FieldOffset(Offset = "0x40")]
		protected double freq;

		// Token: 0x04000E6D RID: 3693
		[Token(Token = "0x4000E6D")]
		[FieldOffset(Offset = "0x48")]
		protected short root;

		// Token: 0x04000E6E RID: 3694
		[Token(Token = "0x4000E6E")]
		[FieldOffset(Offset = "0x4A")]
		protected short noteTrack;

		// Token: 0x04000E6F RID: 3695
		[Token(Token = "0x4000E6F")]
		[FieldOffset(Offset = "0x4C")]
		protected short velTrack;

		// Token: 0x04000E70 RID: 3696
		[Token(Token = "0x4000E70")]
		[FieldOffset(Offset = "0x4E")]
		protected short tuneCents;
	}
}
