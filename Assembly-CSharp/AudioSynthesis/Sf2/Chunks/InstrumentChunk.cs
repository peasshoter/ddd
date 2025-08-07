using System;
using System.IO;
using AudioSynthesis.Util.Riff;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2.Chunks
{
	// Token: 0x02000234 RID: 564
	[Token(Token = "0x2000234")]
	public class InstrumentChunk : Chunk
	{
		// Token: 0x06000D37 RID: 3383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D37")]
		[Address(RVA = "0x1F05B0", Offset = "0x1EF5B0", VA = "0x101F05B0")]
		public InstrumentChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D38")]
		[Address(RVA = "0x1F0460", Offset = "0x1EF460", VA = "0x101F0460")]
		public Instrument[] ToInstruments(Zone[] zones)
		{
			return null;
		}

		// Token: 0x04000CEE RID: 3310
		[Token(Token = "0x4000CEE")]
		[FieldOffset(Offset = "0x10")]
		private InstrumentChunk.RawInstrument[] rawInstruments;

		// Token: 0x02000235 RID: 565
		[Token(Token = "0x2000235")]
		private class RawInstrument
		{
			// Token: 0x06000D39 RID: 3385 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000D39")]
			[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
			public RawInstrument()
			{
			}

			// Token: 0x04000CEF RID: 3311
			[Token(Token = "0x4000CEF")]
			[FieldOffset(Offset = "0x8")]
			public string name;

			// Token: 0x04000CF0 RID: 3312
			[Token(Token = "0x4000CF0")]
			[FieldOffset(Offset = "0xC")]
			public ushort startInstrumentZoneIndex;

			// Token: 0x04000CF1 RID: 3313
			[Token(Token = "0x4000CF1")]
			[FieldOffset(Offset = "0xE")]
			public ushort endInstrumentZoneIndex;
		}
	}
}
