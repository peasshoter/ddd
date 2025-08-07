using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

// Token: 0x0200002D RID: 45
[Token(Token = "0x200002D")]
public class CSetDef
{
	// Token: 0x060000CF RID: 207 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x1C21C0", Offset = "0x1C11C0", VA = "0x101C21C0")]
	public CSetDef()
	{
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x1C2140", Offset = "0x1C1140", VA = "0x101C2140")]
	public CSetDef(string setdefFileName)
	{
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x1C13B0", Offset = "0x1C03B0", VA = "0x101C13B0")]
	public void Load(string setFileName)
	{
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x1C2230", Offset = "0x1C1230", VA = "0x101C2230")]
	private void tFILEの指定があるのにLxLABELが省略されているときはデフォルトの名前をセットする(CSetDef.CBlock block)
	{
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000D3")]
	[Address(RVA = "0x1C25A0", Offset = "0x1C15A0", VA = "0x101C25A0")]
	private void tLxLABELの指定があるのにFILEが省略されているときはなかったものとする(CSetDef.CBlock block)
	{
	}

	// Token: 0x040000F6 RID: 246
	[Token(Token = "0x40000F6")]
	[FieldOffset(Offset = "0x8")]
	public System.Collections.Generic.List<CSetDef.CBlock> blocks;

	// Token: 0x0200002E RID: 46
	[Token(Token = "0x200002E")]
	public class CBlock
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000023E8 File Offset: 0x000005E8
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001C")]
		public bool isUse
		{
			[Token(Token = "0x60000D4")]
			[Address(RVA = "0x1C1390", Offset = "0x1C0390", VA = "0x101C1390")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000D5")]
			[Address(RVA = "0x1C13A0", Offset = "0x1C03A0", VA = "0x101C13A0")]
			[System.Runtime.CompilerServices.CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D6")]
		[Address(RVA = "0x1C12D0", Offset = "0x1C02D0", VA = "0x101C12D0")]
		public CBlock()
		{
		}

		// Token: 0x040000F8 RID: 248
		[Token(Token = "0x40000F8")]
		[FieldOffset(Offset = "0xC")]
		public string[] files;

		// Token: 0x040000F9 RID: 249
		[Token(Token = "0x40000F9")]
		[FieldOffset(Offset = "0x10")]
		public string[] label;

		// Token: 0x040000FA RID: 250
		[Token(Token = "0x40000FA")]
		[FieldOffset(Offset = "0x14")]
		public string title;

		// Token: 0x040000FB RID: 251
		[Token(Token = "0x40000FB")]
		[FieldOffset(Offset = "0x18")]
		public string combo;

		// Token: 0x040000FC RID: 252
		[Token(Token = "0x40000FC")]
		[FieldOffset(Offset = "0x1C")]
		public string mpeg;

		// Token: 0x040000FD RID: 253
		[Token(Token = "0x40000FD")]
		[FieldOffset(Offset = "0x20")]
		public string bgmFile;

		// Token: 0x040000FE RID: 254
		[Token(Token = "0x40000FE")]
		[FieldOffset(Offset = "0x24")]
		public int bgmOffset;

		// Token: 0x040000FF RID: 255
		[Token(Token = "0x40000FF")]
		[FieldOffset(Offset = "0x28")]
		public string bgImage;

		// Token: 0x04000100 RID: 256
		[Token(Token = "0x4000100")]
		[FieldOffset(Offset = "0x2C")]
		public string preImage;

		// Token: 0x04000101 RID: 257
		[Token(Token = "0x4000101")]
		[FieldOffset(Offset = "0x30")]
		public string preSound;

		// Token: 0x04000102 RID: 258
		[Token(Token = "0x4000102")]
		[FieldOffset(Offset = "0x34")]
		public string skin;

		// Token: 0x04000103 RID: 259
		[Token(Token = "0x4000103")]
		[FieldOffset(Offset = "0x38")]
		public string metro;

		// Token: 0x04000104 RID: 260
		[Token(Token = "0x4000104")]
		[FieldOffset(Offset = "0x3C")]
		public string is3D;

		// Token: 0x04000105 RID: 261
		[Token(Token = "0x4000105")]
		[FieldOffset(Offset = "0x40")]
		public int level;
	}
}
