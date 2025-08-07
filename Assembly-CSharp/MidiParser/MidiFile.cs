using System;
using System.IO;
using Il2CppDummyDll;

namespace MidiParser
{
	// Token: 0x020002A8 RID: 680
	[Token(Token = "0x20002A8")]
	public class MidiFile
	{
		// Token: 0x060010D9 RID: 4313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010D9")]
		[Address(RVA = "0x22C1B0", Offset = "0x22B1B0", VA = "0x1022C1B0")]
		public MidiFile(System.IO.Stream stream)
		{
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010DA")]
		[Address(RVA = "0x22C1D0", Offset = "0x22B1D0", VA = "0x1022C1D0")]
		public MidiFile(string path)
		{
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010DB")]
		[Address(RVA = "0x22C1F0", Offset = "0x22B1F0", VA = "0x1022C1F0")]
		public MidiFile(byte[] data)
		{
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x000066C0 File Offset: 0x000048C0
		[Token(Token = "0x60010DC")]
		[Address(RVA = "0x22BBC0", Offset = "0x22ABC0", VA = "0x1022BBC0")]
		private static bool ParseMetaEvent(byte[] data, ref int position, byte metaEventType, ref byte data1, ref byte data2)
		{
			return default(bool);
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60010DD")]
		[Address(RVA = "0x22BD70", Offset = "0x22AD70", VA = "0x1022BD70")]
		private static MidiTrack ParseTrack(int index, byte[] data, ref int position)
		{
			return null;
		}

		// Token: 0x04000FC7 RID: 4039
		[Token(Token = "0x4000FC7")]
		[FieldOffset(Offset = "0x8")]
		public readonly int Format;

		// Token: 0x04000FC8 RID: 4040
		[Token(Token = "0x4000FC8")]
		[FieldOffset(Offset = "0xC")]
		public readonly int TicksPerQuarterNote;

		// Token: 0x04000FC9 RID: 4041
		[Token(Token = "0x4000FC9")]
		[FieldOffset(Offset = "0x10")]
		public readonly MidiTrack[] Tracks;

		// Token: 0x04000FCA RID: 4042
		[Token(Token = "0x4000FCA")]
		[FieldOffset(Offset = "0x14")]
		public readonly int TracksCount;

		// Token: 0x020002A9 RID: 681
		[Token(Token = "0x20002A9")]
		private static class Reader
		{
			// Token: 0x060010DE RID: 4318 RVA: 0x000066D8 File Offset: 0x000048D8
			[Token(Token = "0x60010DE")]
			[Address(RVA = "0x22C560", Offset = "0x22B560", VA = "0x1022C560")]
			public static int Read16(byte[] data, ref int i)
			{
				return 0;
			}

			// Token: 0x060010DF RID: 4319 RVA: 0x000066F0 File Offset: 0x000048F0
			[Token(Token = "0x60010DF")]
			[Address(RVA = "0x22C5B0", Offset = "0x22B5B0", VA = "0x1022C5B0")]
			public static int Read32(byte[] data, ref int i)
			{
				return 0;
			}

			// Token: 0x060010E0 RID: 4320 RVA: 0x00006708 File Offset: 0x00004908
			[Token(Token = "0x60010E0")]
			[Address(RVA = "0x22C630", Offset = "0x22B630", VA = "0x1022C630")]
			public static byte Read8(byte[] data, ref int i)
			{
				return 0;
			}

			// Token: 0x060010E1 RID: 4321 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60010E1")]
			[Address(RVA = "0x22C660", Offset = "0x22B660", VA = "0x1022C660")]
			public static byte[] ReadAllBytesFromStream(System.IO.Stream input)
			{
				return null;
			}

			// Token: 0x060010E2 RID: 4322 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60010E2")]
			[Address(RVA = "0x22C810", Offset = "0x22B810", VA = "0x1022C810")]
			public static string ReadString(byte[] data, ref int i, int length)
			{
				return null;
			}

			// Token: 0x060010E3 RID: 4323 RVA: 0x00006720 File Offset: 0x00004920
			[Token(Token = "0x60010E3")]
			[Address(RVA = "0x22C850", Offset = "0x22B850", VA = "0x1022C850")]
			public static int ReadVarInt(byte[] data, ref int i)
			{
				return 0;
			}
		}
	}
}
