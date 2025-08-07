using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x02000206 RID: 518
	[Token(Token = "0x2000206")]
	public class ListChunk : Chunk
	{
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011E")]
		public string TypeId
		{
			[Token(Token = "0x6000C3D")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011F")]
		public Chunk[] SubChunks
		{
			[Token(Token = "0x6000C3E")]
			[Address(RVA = "0x1F0110", Offset = "0x1EF110", VA = "0x101F0110")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C3F")]
		[Address(RVA = "0x2CE640", Offset = "0x2CD640", VA = "0x102CE640")]
		public ListChunk(string id, int size, System.IO.BinaryReader reader, System.Func<System.IO.BinaryReader, Chunk> listCallback)
		{
		}

		// Token: 0x04000B71 RID: 2929
		[Token(Token = "0x4000B71")]
		[FieldOffset(Offset = "0x10")]
		private string listTypeId;

		// Token: 0x04000B72 RID: 2930
		[Token(Token = "0x4000B72")]
		[FieldOffset(Offset = "0x14")]
		private Chunk[] listSubChunks;
	}
}
