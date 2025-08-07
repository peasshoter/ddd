using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Util.Riff
{
	// Token: 0x0200020A RID: 522
	[Token(Token = "0x200020A")]
	public class RiffTypeChunk : Chunk
	{
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000126")]
		public string TypeId
		{
			[Token(Token = "0x6000C49")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C4A")]
		[Address(RVA = "0x2CF9D0", Offset = "0x2CE9D0", VA = "0x102CF9D0")]
		public RiffTypeChunk(string id, int size, System.IO.BinaryReader reader)
		{
		}

		// Token: 0x04000B79 RID: 2937
		[Token(Token = "0x4000B79")]
		[FieldOffset(Offset = "0x10")]
		private string typeId;
	}
}
