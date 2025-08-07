using System;
using Il2CppDummyDll;

namespace MidiParser
{
	// Token: 0x020002AB RID: 683
	[Token(Token = "0x20002AB")]
	public struct MidiEvent
	{
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x00006738 File Offset: 0x00004938
		[Token(Token = "0x1700023F")]
		public MidiEventType MidiEventType
		{
			[Token(Token = "0x60010E5")]
			[Address(RVA = "0x20B920", Offset = "0x20A920", VA = "0x1020B920")]
			get
			{
				return (MidiEventType)0;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060010E6 RID: 4326 RVA: 0x00006750 File Offset: 0x00004950
		[Token(Token = "0x17000240")]
		public MetaEventType MetaEventType
		{
			[Token(Token = "0x60010E6")]
			[Address(RVA = "0x20B930", Offset = "0x20A930", VA = "0x1020B930")]
			get
			{
				return (MetaEventType)0;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x00006768 File Offset: 0x00004968
		[Token(Token = "0x17000241")]
		public int Channel
		{
			[Token(Token = "0x60010E7")]
			[Address(RVA = "0x22BB80", Offset = "0x22AB80", VA = "0x1022BB80")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060010E8 RID: 4328 RVA: 0x00006780 File Offset: 0x00004980
		[Token(Token = "0x17000242")]
		public int Note
		{
			[Token(Token = "0x60010E8")]
			[Address(RVA = "0x22BBA0", Offset = "0x22ABA0", VA = "0x1022BBA0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x00006798 File Offset: 0x00004998
		[Token(Token = "0x17000243")]
		public int Velocity
		{
			[Token(Token = "0x60010E9")]
			[Address(RVA = "0x22BBB0", Offset = "0x22ABB0", VA = "0x1022BBB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x000067B0 File Offset: 0x000049B0
		[Token(Token = "0x17000244")]
		public ControlChangeType ControlChangeType
		{
			[Token(Token = "0x60010EA")]
			[Address(RVA = "0x22BB90", Offset = "0x22AB90", VA = "0x1022BB90")]
			get
			{
				return ControlChangeType.BankSelect;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x000067C8 File Offset: 0x000049C8
		[Token(Token = "0x17000245")]
		public int Value
		{
			[Token(Token = "0x60010EB")]
			[Address(RVA = "0x22BBB0", Offset = "0x22ABB0", VA = "0x1022BBB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04000FCE RID: 4046
		[Token(Token = "0x4000FCE")]
		[FieldOffset(Offset = "0x0")]
		public int Time;

		// Token: 0x04000FCF RID: 4047
		[Token(Token = "0x4000FCF")]
		[FieldOffset(Offset = "0x4")]
		public byte Type;

		// Token: 0x04000FD0 RID: 4048
		[Token(Token = "0x4000FD0")]
		[FieldOffset(Offset = "0x5")]
		public byte Arg1;

		// Token: 0x04000FD1 RID: 4049
		[Token(Token = "0x4000FD1")]
		[FieldOffset(Offset = "0x6")]
		public byte Arg2;

		// Token: 0x04000FD2 RID: 4050
		[Token(Token = "0x4000FD2")]
		[FieldOffset(Offset = "0x7")]
		public byte Arg3;
	}
}
