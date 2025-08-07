using System;
using System.IO;
using AudioSynthesis.Util.Riff;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2.Chunks
{
	// Token: 0x02000237 RID: 567
	[Token(Token = "0x2000237")]
	public class PresetHeaderChunk : Chunk
	{
		// Token: 0x06000D3C RID: 3388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D3C")]
		[Address(RVA = "0x1F8510", Offset = "0x1F7510", VA = "0x101F8510")]
		public PresetHeaderChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000D3D")]
		[Address(RVA = "0x1F83A0", Offset = "0x1F73A0", VA = "0x101F83A0")]
		public PresetHeader[] ToPresets(Zone[] presetZones)
		{
			return null;
		}

		// Token: 0x04000CF3 RID: 3315
		[Token(Token = "0x4000CF3")]
		[FieldOffset(Offset = "0x10")]
		private PresetHeaderChunk.RawPreset[] rawPresets;

		// Token: 0x02000238 RID: 568
		[Token(Token = "0x2000238")]
		private class RawPreset
		{
			// Token: 0x06000D3E RID: 3390 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000D3E")]
			[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
			public RawPreset()
			{
			}

			// Token: 0x04000CF4 RID: 3316
			[Token(Token = "0x4000CF4")]
			[FieldOffset(Offset = "0x8")]
			public string name;

			// Token: 0x04000CF5 RID: 3317
			[Token(Token = "0x4000CF5")]
			[FieldOffset(Offset = "0xC")]
			public ushort patchNumber;

			// Token: 0x04000CF6 RID: 3318
			[Token(Token = "0x4000CF6")]
			[FieldOffset(Offset = "0xE")]
			public ushort bankNumber;

			// Token: 0x04000CF7 RID: 3319
			[Token(Token = "0x4000CF7")]
			[FieldOffset(Offset = "0x10")]
			public ushort startPresetZoneIndex;

			// Token: 0x04000CF8 RID: 3320
			[Token(Token = "0x4000CF8")]
			[FieldOffset(Offset = "0x12")]
			public ushort endPresetZoneIndex;

			// Token: 0x04000CF9 RID: 3321
			[Token(Token = "0x4000CF9")]
			[FieldOffset(Offset = "0x14")]
			public uint library;

			// Token: 0x04000CFA RID: 3322
			[Token(Token = "0x4000CFA")]
			[FieldOffset(Offset = "0x18")]
			public uint genre;

			// Token: 0x04000CFB RID: 3323
			[Token(Token = "0x4000CFB")]
			[FieldOffset(Offset = "0x1C")]
			public uint morphology;
		}
	}
}
