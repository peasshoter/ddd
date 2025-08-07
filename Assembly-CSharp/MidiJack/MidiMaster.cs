using System;
using Il2CppDummyDll;

namespace MidiJack
{
	// Token: 0x0200019D RID: 413
	[Token(Token = "0x200019D")]
	public static class MidiMaster
	{
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E7")]
		public static MidiDriver.NoteOnDelegate noteOnDelegate
		{
			[Token(Token = "0x6000A74")]
			[Address(RVA = "0x2C4950", Offset = "0x2C3950", VA = "0x102C4950")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A75")]
			[Address(RVA = "0x2C49B0", Offset = "0x2C39B0", VA = "0x102C49B0")]
			set
			{
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000A77 RID: 2679 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E8")]
		public static MidiDriver.NoteOffDelegate noteOffDelegate
		{
			[Token(Token = "0x6000A76")]
			[Address(RVA = "0x2C4930", Offset = "0x2C3930", VA = "0x102C4930")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A77")]
			[Address(RVA = "0x2C4990", Offset = "0x2C3990", VA = "0x102C4990")]
			set
			{
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000A79 RID: 2681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E9")]
		public static MidiDriver.KnobDelegate knobDelegate
		{
			[Token(Token = "0x6000A78")]
			[Address(RVA = "0x2C4910", Offset = "0x2C3910", VA = "0x102C4910")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A79")]
			[Address(RVA = "0x2C4970", Offset = "0x2C3970", VA = "0x102C4970")]
			set
			{
			}
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x000038D0 File Offset: 0x00001AD0
		[Token(Token = "0x6000A7A")]
		[Address(RVA = "0x2C47D0", Offset = "0x2C37D0", VA = "0x102C47D0")]
		public static float GetKey(MidiChannel channel, int noteNumber)
		{
			return 0f;
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x000038E8 File Offset: 0x00001AE8
		[Token(Token = "0x6000A7B")]
		[Address(RVA = "0x2C4800", Offset = "0x2C3800", VA = "0x102C4800")]
		public static float GetKey(int noteNumber)
		{
			return 0f;
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00003900 File Offset: 0x00001B00
		[Token(Token = "0x6000A7C")]
		[Address(RVA = "0x2C4740", Offset = "0x2C3740", VA = "0x102C4740")]
		public static bool GetKeyDown(MidiChannel channel, int noteNumber)
		{
			return default(bool);
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x00003918 File Offset: 0x00001B18
		[Token(Token = "0x6000A7D")]
		[Address(RVA = "0x2C4710", Offset = "0x2C3710", VA = "0x102C4710")]
		public static bool GetKeyDown(int noteNumber)
		{
			return default(bool);
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x00003930 File Offset: 0x00001B30
		[Token(Token = "0x6000A7E")]
		[Address(RVA = "0x2C4770", Offset = "0x2C3770", VA = "0x102C4770")]
		public static bool GetKeyUp(MidiChannel channel, int noteNumber)
		{
			return default(bool);
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00003948 File Offset: 0x00001B48
		[Token(Token = "0x6000A7F")]
		[Address(RVA = "0x2C47A0", Offset = "0x2C37A0", VA = "0x102C47A0")]
		public static bool GetKeyUp(int noteNumber)
		{
			return default(bool);
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000A80")]
		[Address(RVA = "0x2C4830", Offset = "0x2C3830", VA = "0x102C4830")]
		public static int[] GetKnobNumbers(MidiChannel channel)
		{
			return null;
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000A81")]
		[Address(RVA = "0x2C4860", Offset = "0x2C3860", VA = "0x102C4860")]
		public static int[] GetKnobNumbers()
		{
			return null;
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00003960 File Offset: 0x00001B60
		[Token(Token = "0x6000A82")]
		[Address(RVA = "0x2C4890", Offset = "0x2C3890", VA = "0x102C4890")]
		public static float GetKnob(MidiChannel channel, int knobNumber, float defaultValue = 0f)
		{
			return 0f;
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00003978 File Offset: 0x00001B78
		[Token(Token = "0x6000A83")]
		[Address(RVA = "0x2C48D0", Offset = "0x2C38D0", VA = "0x102C48D0")]
		public static float GetKnob(int knobNumber, float defaultValue = 0f)
		{
			return 0f;
		}
	}
}
