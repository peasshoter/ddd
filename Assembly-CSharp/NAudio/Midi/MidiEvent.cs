using System;
using System.IO;
using Il2CppDummyDll;

namespace NAudio.Midi
{
	// Token: 0x02000187 RID: 391
	[Token(Token = "0x2000187")]
	public class MidiEvent : System.ICloneable
	{
		// Token: 0x060009E1 RID: 2529 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60009E1")]
		[Address(RVA = "0x2C1D30", Offset = "0x2C0D30", VA = "0x102C1D30")]
		public static MidiEvent FromRawMessage(int rawMessage)
		{
			return null;
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60009E2")]
		[Address(RVA = "0x2C1F90", Offset = "0x2C0F90", VA = "0x102C1F90")]
		public static MidiEvent ReadNextEvent(System.IO.BinaryReader br, MidiEvent previous)
		{
			return null;
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00003678 File Offset: 0x00001878
		[Token(Token = "0x60009E3")]
		[Address(RVA = "0x2C1E80", Offset = "0x2C0E80", VA = "0x102C1E80", Slot = "5")]
		public virtual int GetAsShortMessage()
		{
			return 0;
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009E4")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		protected MidiEvent()
		{
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009E5")]
		[Address(RVA = "0x2C25D0", Offset = "0x2C15D0", VA = "0x102C25D0")]
		public MidiEvent(long absoluteTime, int channel, MidiCommandCode commandCode)
		{
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60009E6")]
		[Address(RVA = "0x2C1C00", Offset = "0x2C0C00", VA = "0x102C1C00", Slot = "6")]
		public virtual MidiEvent Clone()
		{
			return null;
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60009E7")]
		[Address(RVA = "0x2C22E0", Offset = "0x2C12E0", VA = "0x102C22E0", Slot = "4")]
		private object Clone()
		{
			return null;
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x00003690 File Offset: 0x00001890
		// (set) Token: 0x060009E9 RID: 2537 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D1")]
		public virtual int Channel
		{
			[Token(Token = "0x60009E8")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0", Slot = "7")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60009E9")]
			[Address(RVA = "0x2C2640", Offset = "0x2C1640", VA = "0x102C2640", Slot = "8")]
			set
			{
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x000036A8 File Offset: 0x000018A8
		[Token(Token = "0x170000D2")]
		public int DeltaTime
		{
			[Token(Token = "0x60009EA")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x000036C0 File Offset: 0x000018C0
		// (set) Token: 0x060009EC RID: 2540 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D3")]
		public long AbsoluteTime
		{
			[Token(Token = "0x60009EB")]
			[Address(RVA = "0x2C2610", Offset = "0x2C1610", VA = "0x102C2610")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x60009EC")]
			[Address(RVA = "0x2C2620", Offset = "0x2C1620", VA = "0x102C2620")]
			set
			{
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x000036D8 File Offset: 0x000018D8
		[Token(Token = "0x170000D4")]
		public MidiCommandCode CommandCode
		{
			[Token(Token = "0x60009ED")]
			[Address(RVA = "0x1C1390", Offset = "0x1C0390", VA = "0x101C1390")]
			get
			{
				return (MidiCommandCode)0;
			}
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x000036F0 File Offset: 0x000018F0
		[Token(Token = "0x60009EE")]
		[Address(RVA = "0x2C1EA0", Offset = "0x2C0EA0", VA = "0x102C1EA0")]
		public static bool IsNoteOff(MidiEvent midiEvent)
		{
			return default(bool);
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00003708 File Offset: 0x00001908
		[Token(Token = "0x60009EF")]
		[Address(RVA = "0x2C1F20", Offset = "0x2C0F20", VA = "0x102C1F20")]
		public static bool IsNoteOn(MidiEvent midiEvent)
		{
			return default(bool);
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00003720 File Offset: 0x00001920
		[Token(Token = "0x60009F0")]
		[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0")]
		public static bool IsEndTrack(MidiEvent midiEvent)
		{
			return default(bool);
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60009F1")]
		[Address(RVA = "0x2C2300", Offset = "0x2C1300", VA = "0x102C2300", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00003738 File Offset: 0x00001938
		[Token(Token = "0x60009F2")]
		[Address(RVA = "0x2C2250", Offset = "0x2C1250", VA = "0x102C2250")]
		public static int ReadVarInt(System.IO.BinaryReader br)
		{
			return 0;
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009F3")]
		[Address(RVA = "0x2C2400", Offset = "0x2C1400", VA = "0x102C2400")]
		public static void WriteVarInt(System.IO.BinaryWriter writer, int value)
		{
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009F4")]
		[Address(RVA = "0x2C1C70", Offset = "0x2C0C70", VA = "0x102C1C70", Slot = "9")]
		public virtual void Export(ref long absoluteTime, System.IO.BinaryWriter writer)
		{
		}

		// Token: 0x04000A81 RID: 2689
		[Token(Token = "0x4000A81")]
		[FieldOffset(Offset = "0x8")]
		private MidiCommandCode commandCode;

		// Token: 0x04000A82 RID: 2690
		[Token(Token = "0x4000A82")]
		[FieldOffset(Offset = "0xC")]
		private int channel;

		// Token: 0x04000A83 RID: 2691
		[Token(Token = "0x4000A83")]
		[FieldOffset(Offset = "0x10")]
		private int deltaTime;

		// Token: 0x04000A84 RID: 2692
		[Token(Token = "0x4000A84")]
		[FieldOffset(Offset = "0x18")]
		private long absoluteTime;
	}
}
