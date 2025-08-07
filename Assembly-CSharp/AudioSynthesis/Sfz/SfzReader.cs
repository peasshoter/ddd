using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Sfz
{
	// Token: 0x0200021D RID: 541
	[Token(Token = "0x200021D")]
	public class SfzReader
	{
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000CCE RID: 3278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700014C")]
		public string Name
		{
			[Token(Token = "0x6000CCD")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000CCE")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			set
			{
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700014D")]
		public SfzRegion[] Regions
		{
			[Token(Token = "0x6000CCF")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CD0")]
		[Address(RVA = "0x2D2A90", Offset = "0x2D1A90", VA = "0x102D2A90")]
		public SfzReader(System.IO.Stream stream, string name)
		{
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CD1")]
		[Address(RVA = "0x2CFEC0", Offset = "0x2CEEC0", VA = "0x102CFEC0")]
		private void Load(System.IO.Stream reader)
		{
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000CD2")]
		[Address(RVA = "0x2D08A0", Offset = "0x2CF8A0", VA = "0x102D08A0")]
		private string ReadNextString(System.IO.Stream reader, char marker)
		{
			return null;
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00004B90 File Offset: 0x00002D90
		[Token(Token = "0x6000CD3")]
		[Address(RVA = "0x2D0780", Offset = "0x2CF780", VA = "0x102D0780")]
		private bool ReadNextRegion(System.IO.Stream reader, string[] regionData)
		{
			return default(bool);
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CD4")]
		[Address(RVA = "0x2D09D0", Offset = "0x2CF9D0", VA = "0x102D09D0")]
		private void ToRegion(string regionText, SfzRegion region)
		{
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00004BA8 File Offset: 0x00002DA8
		[Token(Token = "0x6000CD5")]
		[Address(RVA = "0x2D05C0", Offset = "0x2CF5C0", VA = "0x102D05C0")]
		private int ReadNextParam(int index, string regionText, string[] result)
		{
			return 0;
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00004BC0 File Offset: 0x00002DC0
		[Token(Token = "0x6000CD6")]
		[Address(RVA = "0x2D03A0", Offset = "0x2CF3A0", VA = "0x102D03A0")]
		private byte NoteNameToValue(string name)
		{
			return 0;
		}

		// Token: 0x04000BF8 RID: 3064
		[Token(Token = "0x4000BF8")]
		[FieldOffset(Offset = "0x8")]
		private string name;

		// Token: 0x04000BF9 RID: 3065
		[Token(Token = "0x4000BF9")]
		[FieldOffset(Offset = "0xC")]
		private SfzRegion[] regionList;
	}
}
