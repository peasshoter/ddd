using System;
using System.IO;
using Il2CppDummyDll;

namespace NAudio.Midi
{
	// Token: 0x02000194 RID: 404
	[Token(Token = "0x2000194")]
	public class NoteEvent : MidiEvent
	{
		// Token: 0x06000A3E RID: 2622 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A3E")]
		[Address(RVA = "0x2C55B0", Offset = "0x2C45B0", VA = "0x102C55B0")]
		public NoteEvent(System.IO.BinaryReader br)
		{
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A3F")]
		[Address(RVA = "0x2C5500", Offset = "0x2C4500", VA = "0x102C5500")]
		public NoteEvent(long absoluteTime, int channel, MidiCommandCode commandCode, int noteNumber, int velocity)
		{
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x000037E0 File Offset: 0x000019E0
		[Token(Token = "0x6000A40")]
		[Address(RVA = "0x2C4FA0", Offset = "0x2C3FA0", VA = "0x102C4FA0", Slot = "5")]
		public override int GetAsShortMessage()
		{
			return 0;
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x000037F8 File Offset: 0x000019F8
		// (set) Token: 0x06000A42 RID: 2626 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DC")]
		public virtual int NoteNumber
		{
			[Token(Token = "0x6000A41")]
			[Address(RVA = "0x1C7EA0", Offset = "0x1C6EA0", VA = "0x101C7EA0", Slot = "10")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000A42")]
			[Address(RVA = "0x2C5BC0", Offset = "0x2C4BC0", VA = "0x102C5BC0", Slot = "11")]
			set
			{
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00003810 File Offset: 0x00001A10
		// (set) Token: 0x06000A44 RID: 2628 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DD")]
		public int Velocity
		{
			[Token(Token = "0x6000A43")]
			[Address(RVA = "0x1F13A0", Offset = "0x1F03A0", VA = "0x101F13A0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000A44")]
			[Address(RVA = "0x2C5C30", Offset = "0x2C4C30", VA = "0x102C5C30")]
			set
			{
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000DE")]
		public string NoteName
		{
			[Token(Token = "0x6000A45")]
			[Address(RVA = "0x2C5620", Offset = "0x2C4620", VA = "0x102C5620")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000A46")]
		[Address(RVA = "0x2C4FC0", Offset = "0x2C3FC0", VA = "0x102C4FC0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A47")]
		[Address(RVA = "0x2C4EB0", Offset = "0x2C3EB0", VA = "0x102C4EB0", Slot = "9")]
		public override void Export(ref long absoluteTime, System.IO.BinaryWriter writer)
		{
		}

		// Token: 0x04000AB2 RID: 2738
		[Token(Token = "0x4000AB2")]
		[FieldOffset(Offset = "0x20")]
		private int noteNumber;

		// Token: 0x04000AB3 RID: 2739
		[Token(Token = "0x4000AB3")]
		[FieldOffset(Offset = "0x24")]
		private int velocity;

		// Token: 0x04000AB4 RID: 2740
		[Token(Token = "0x4000AB4")]
		[FieldOffset(Offset = "0x0")]
		private static readonly string[] NoteNames;
	}
}
