using System;
using System.IO;
using AudioSynthesis;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityMidi
{
	// Token: 0x020001ED RID: 493
	[Token(Token = "0x20001ED")]
	[System.Serializable]
	public class StreamingAssetResouce : IResource
	{
		// Token: 0x06000BA6 RID: 2982 RVA: 0x00004188 File Offset: 0x00002388
		[Token(Token = "0x6000BA6")]
		[Address(RVA = "0x226310", Offset = "0x225310", VA = "0x10226310", Slot = "4")]
		public bool ReadAllowed()
		{
			return default(bool);
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x000041A0 File Offset: 0x000023A0
		[Token(Token = "0x6000BA7")]
		[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0", Slot = "5")]
		public bool WriteAllowed()
		{
			return default(bool);
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x000041B8 File Offset: 0x000023B8
		[Token(Token = "0x6000BA8")]
		[Address(RVA = "0x2262B0", Offset = "0x2252B0", VA = "0x102262B0", Slot = "6")]
		public bool DeleteAllowed()
		{
			return default(bool);
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BA9")]
		[Address(RVA = "0x2D3910", Offset = "0x2D2910", VA = "0x102D3910", Slot = "7")]
		public string GetName()
		{
			return null;
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BAA")]
		[Address(RVA = "0x2D3960", Offset = "0x2D2960", VA = "0x102D3960", Slot = "8")]
		public System.IO.Stream OpenResourceForRead()
		{
			return null;
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000BAB")]
		[Address(RVA = "0x2D39D0", Offset = "0x2D29D0", VA = "0x102D39D0", Slot = "9")]
		public System.IO.Stream OpenResourceForWrite()
		{
			return null;
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BAC")]
		[Address(RVA = "0x2D38D0", Offset = "0x2D28D0", VA = "0x102D38D0", Slot = "10")]
		public void DeleteResource()
		{
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BAD")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public StreamingAssetResouce()
		{
		}

		// Token: 0x04000B33 RID: 2867
		[Token(Token = "0x4000B33")]
		[FieldOffset(Offset = "0x8")]
		[SerializeField]
		private string streamingAssetPath;
	}
}
