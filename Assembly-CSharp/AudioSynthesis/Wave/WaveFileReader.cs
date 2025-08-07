using System;
using System.IO;
using AudioSynthesis.Util.Riff;
using Il2CppDummyDll;

namespace AudioSynthesis.Wave
{
	// Token: 0x020001F5 RID: 501
	[Token(Token = "0x20001F5")]
	public sealed class WaveFileReader : System.IDisposable
	{
		// Token: 0x06000BC8 RID: 3016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC8")]
		[Address(RVA = "0x2DA430", Offset = "0x2D9430", VA = "0x102DA430")]
		public WaveFileReader(IResource waveFile)
		{
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC9")]
		[Address(RVA = "0x2DA510", Offset = "0x2D9510", VA = "0x102DA510")]
		public WaveFileReader(System.IO.Stream stream)
		{
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BCA")]
		[Address(RVA = "0x2DA3D0", Offset = "0x2D93D0", VA = "0x102DA3D0")]
		public WaveFile ReadWaveFile()
		{
			return null;
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BCB")]
		[Address(RVA = "0x2D96A0", Offset = "0x2D86A0", VA = "0x102D96A0")]
		public Chunk[] ReadAllChunks()
		{
			return null;
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BCC")]
		[Address(RVA = "0x2D9940", Offset = "0x2D8940", VA = "0x102D9940")]
		public Chunk ReadNextChunk()
		{
			return null;
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BCD")]
		[Address(RVA = "0x2D9670", Offset = "0x2D8670", VA = "0x102D9670")]
		public void Close()
		{
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BCE")]
		[Address(RVA = "0x2D9670", Offset = "0x2D8670", VA = "0x102D9670", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BCF")]
		[Address(RVA = "0x2D96C0", Offset = "0x2D86C0", VA = "0x102D96C0")]
		internal static Chunk[] ReadAllChunks(System.IO.BinaryReader reader)
		{
			return null;
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BD0")]
		[Address(RVA = "0x2D9960", Offset = "0x2D8960", VA = "0x102D9960")]
		internal static Chunk ReadNextChunk(System.IO.BinaryReader reader)
		{
			return null;
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BD1")]
		[Address(RVA = "0x2DA370", Offset = "0x2D9370", VA = "0x102DA370")]
		internal static WaveFile ReadWaveFile(System.IO.BinaryReader reader)
		{
			return null;
		}

		// Token: 0x04000B3A RID: 2874
		[Token(Token = "0x4000B3A")]
		[FieldOffset(Offset = "0x8")]
		private System.IO.BinaryReader reader;
	}
}
