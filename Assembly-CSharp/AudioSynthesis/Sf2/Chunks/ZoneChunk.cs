using System;
using System.IO;
using AudioSynthesis.Util.Riff;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2.Chunks
{
	// Token: 0x0200023A RID: 570
	[Token(Token = "0x200023A")]
	public class ZoneChunk : Chunk
	{
		// Token: 0x06000D42 RID: 3394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D42")]
		[Address(RVA = "0x1FD140", Offset = "0x1FC140", VA = "0x101FD140")]
		public ZoneChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D43")]
		[Address(RVA = "0x1FCFB0", Offset = "0x1FBFB0", VA = "0x101FCFB0")]
		public Zone[] ToZones(Modulator[] modulators, Generator[] generators)
		{
			return null;
		}

		// Token: 0x04000CFD RID: 3325
		[Token(Token = "0x4000CFD")]
		[FieldOffset(Offset = "0x10")]
		private ZoneChunk.RawZoneData[] zoneData;

		// Token: 0x0200023B RID: 571
		[Token(Token = "0x200023B")]
		private class RawZoneData
		{
			// Token: 0x06000D44 RID: 3396 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000D44")]
			[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
			public RawZoneData()
			{
			}

			// Token: 0x04000CFE RID: 3326
			[Token(Token = "0x4000CFE")]
			[FieldOffset(Offset = "0x8")]
			public ushort generatorIndex;

			// Token: 0x04000CFF RID: 3327
			[Token(Token = "0x4000CFF")]
			[FieldOffset(Offset = "0xA")]
			public ushort modulatorIndex;

			// Token: 0x04000D00 RID: 3328
			[Token(Token = "0x4000D00")]
			[FieldOffset(Offset = "0xC")]
			public ushort generatorCount;

			// Token: 0x04000D01 RID: 3329
			[Token(Token = "0x4000D01")]
			[FieldOffset(Offset = "0xE")]
			public ushort modulatorCount;
		}
	}
}
