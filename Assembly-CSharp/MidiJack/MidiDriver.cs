using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace MidiJack
{
	// Token: 0x02000198 RID: 408
	[Token(Token = "0x2000198")]
	public class MidiDriver
	{
		// Token: 0x06000A57 RID: 2647 RVA: 0x00003870 File Offset: 0x00001A70
		[Token(Token = "0x6000A57")]
		[Address(RVA = "0x2C1150", Offset = "0x2C0150", VA = "0x102C1150")]
		public float GetKey(MidiChannel channel, int noteNumber)
		{
			return 0f;
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x00003888 File Offset: 0x00001A88
		[Token(Token = "0x6000A58")]
		[Address(RVA = "0x2C1050", Offset = "0x2C0050", VA = "0x102C1050")]
		public bool GetKeyDown(MidiChannel channel, int noteNumber)
		{
			return default(bool);
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x000038A0 File Offset: 0x00001AA0
		[Token(Token = "0x6000A59")]
		[Address(RVA = "0x2C10D0", Offset = "0x2C00D0", VA = "0x102C10D0")]
		public bool GetKeyUp(MidiChannel channel, int noteNumber)
		{
			return default(bool);
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000A5A")]
		[Address(RVA = "0x2C11F0", Offset = "0x2C01F0", VA = "0x102C11F0")]
		public int[] GetKnobNumbers(MidiChannel channel)
		{
			return null;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x000038B8 File Offset: 0x00001AB8
		[Token(Token = "0x6000A5B")]
		[Address(RVA = "0x2C12E0", Offset = "0x2C02E0", VA = "0x102C12E0")]
		public float GetKnob(MidiChannel channel, int knobNumber, float defaultValue)
		{
			return 0f;
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E3")]
		public MidiDriver.NoteOnDelegate noteOnDelegate
		{
			[Token(Token = "0x6000A5C")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A5D")]
			[Address(RVA = "0x1C7F50", Offset = "0x1C6F50", VA = "0x101C7F50")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E4")]
		public MidiDriver.NoteOffDelegate noteOffDelegate
		{
			[Token(Token = "0x6000A5E")]
			[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A5F")]
			[Address(RVA = "0x1F4300", Offset = "0x1F3300", VA = "0x101F4300")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E5")]
		public MidiDriver.KnobDelegate knobDelegate
		{
			[Token(Token = "0x6000A60")]
			[Address(RVA = "0x1F3D60", Offset = "0x1F2D60", VA = "0x101F3D60")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A61")]
			[Address(RVA = "0x1F87E0", Offset = "0x1F77E0", VA = "0x101F87E0")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A62")]
		[Address(RVA = "0x2C1780", Offset = "0x2C0780", VA = "0x102C1780")]
		private MidiDriver()
		{
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A63")]
		[Address(RVA = "0x2C13A0", Offset = "0x2C03A0", VA = "0x102C13A0")]
		private void UpdateIfNeeded()
		{
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A64")]
		[Address(RVA = "0x2C13E0", Offset = "0x2C03E0", VA = "0x102C13E0")]
		private void Update()
		{
		}

		// Token: 0x06000A65 RID: 2661
		[Token(Token = "0x6000A65")]
		[Address(RVA = "0x2C0FF0", Offset = "0x2BFFF0", VA = "0x102C0FF0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern ulong DequeueIncomingData();

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000E6")]
		public static MidiDriver Instance
		{
			[Token(Token = "0x6000A66")]
			[Address(RVA = "0x2C18D0", Offset = "0x2C08D0", VA = "0x102C18D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000ACC RID: 2764
		[Token(Token = "0x4000ACC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		private MidiDriver.ChannelState[] _channelArray;

		// Token: 0x04000ACD RID: 2765
		[Token(Token = "0x4000ACD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
		private int _lastFrame;

		// Token: 0x04000AD1 RID: 2769
		[Token(Token = "0x4000AD1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		private static MidiDriver _instance;

		// Token: 0x02000199 RID: 409
		[Token(Token = "0x2000199")]
		private class ChannelState
		{
			// Token: 0x06000A67 RID: 2663 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000A67")]
			[Address(RVA = "0x2B3640", Offset = "0x2B2640", VA = "0x102B3640")]
			public ChannelState()
			{
			}

			// Token: 0x04000AD2 RID: 2770
			[Token(Token = "0x4000AD2")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
			public float[] _noteArray;

			// Token: 0x04000AD3 RID: 2771
			[Token(Token = "0x4000AD3")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
			public System.Collections.Generic.Dictionary<int, float> _knobMap;
		}

		// Token: 0x0200019A RID: 410
		// (Invoke) Token: 0x06000A69 RID: 2665
		[Token(Token = "0x200019A")]
		public delegate void NoteOnDelegate(MidiChannel channel, int note, float velocity, uint source);

		// Token: 0x0200019B RID: 411
		// (Invoke) Token: 0x06000A6D RID: 2669
		[Token(Token = "0x200019B")]
		public delegate void NoteOffDelegate(MidiChannel channel, int note);

		// Token: 0x0200019C RID: 412
		// (Invoke) Token: 0x06000A71 RID: 2673
		[Token(Token = "0x200019C")]
		public delegate void KnobDelegate(MidiChannel channel, int knobNumber, float knobValue);
	}
}
