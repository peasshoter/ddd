using System;
using AudioSynthesis.Synthesis;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Patches
{
	// Token: 0x0200025A RID: 602
	[Token(Token = "0x200025A")]
	public abstract class Patch
	{
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x00005340 File Offset: 0x00003540
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B7")]
		public int ExclusiveGroupTarget
		{
			[Token(Token = "0x6000DF2")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000DF3")]
			[Address(RVA = "0x1F0760", Offset = "0x1EF760", VA = "0x101F0760")]
			set
			{
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x00005358 File Offset: 0x00003558
		// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B8")]
		public int ExclusiveGroup
		{
			[Token(Token = "0x6000DF4")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000DF5")]
			[Address(RVA = "0x1C7F50", Offset = "0x1C6F50", VA = "0x101C7F50")]
			set
			{
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001B9")]
		public string Name
		{
			[Token(Token = "0x6000DF6")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DF7")]
		[Address(RVA = "0x1ECAD0", Offset = "0x1EBAD0", VA = "0x101ECAD0")]
		protected Patch(string name)
		{
		}

		// Token: 0x06000DF8 RID: 3576
		[Token(Token = "0x6000DF8")]
		public abstract void Process(VoiceParameters voiceparams, int startIndex, int endIndex);

		// Token: 0x06000DF9 RID: 3577
		[Token(Token = "0x6000DF9")]
		public abstract bool Start(VoiceParameters voiceparams);

		// Token: 0x06000DFA RID: 3578
		[Token(Token = "0x6000DFA")]
		public abstract void Stop(VoiceParameters voiceparams);

		// Token: 0x06000DFB RID: 3579
		[Token(Token = "0x6000DFB")]
		public abstract void Load(DescriptorList description, AssetManager assets);

		// Token: 0x06000DFC RID: 3580 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000DFC")]
		[Address(RVA = "0x1F8360", Offset = "0x1F7360", VA = "0x101F8360", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000DC1 RID: 3521
		[Token(Token = "0x4000DC1")]
		[FieldOffset(Offset = "0x8")]
		protected string patchName;

		// Token: 0x04000DC2 RID: 3522
		[Token(Token = "0x4000DC2")]
		[FieldOffset(Offset = "0xC")]
		protected int exTarget;

		// Token: 0x04000DC3 RID: 3523
		[Token(Token = "0x4000DC3")]
		[FieldOffset(Offset = "0x10")]
		protected int exGroup;
	}
}
