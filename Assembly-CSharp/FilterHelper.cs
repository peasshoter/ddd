using System;
using System.Collections.Generic;
using Il2CppDummyDll;

// Token: 0x02000015 RID: 21
[Token(Token = "0x2000015")]
public class FilterHelper
{
	// Token: 0x06000072 RID: 114 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000072")]
	[Address(RVA = "0x1C7D40", Offset = "0x1C6D40", VA = "0x101C7D40")]
	public FilterHelper()
	{
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000073")]
	[Address(RVA = "0x1C7DF0", Offset = "0x1C6DF0", VA = "0x101C7DF0")]
	public FilterHelper(string dictionaryPath)
	{
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x06000074 RID: 116 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x06000075 RID: 117 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x17000016")]
	public string DictionaryPath
	{
		[Token(Token = "0x6000074")]
		[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000075")]
		[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
		set
		{
		}
	}

	// Token: 0x17000017 RID: 23
	// (get) Token: 0x06000076 RID: 118 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x06000077 RID: 119 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x17000017")]
	public string SourctText
	{
		[Token(Token = "0x6000076")]
		[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000077")]
		[Address(RVA = "0x1C7F50", Offset = "0x1C6F50", VA = "0x101C7F50")]
		set
		{
		}
	}

	// Token: 0x17000018 RID: 24
	// (get) Token: 0x06000078 RID: 120 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000018")]
	public System.Collections.Generic.List<string> IllegalWords
	{
		[Token(Token = "0x6000078")]
		[Address(RVA = "0x1C7EA0", Offset = "0x1C6EA0", VA = "0x101C7EA0")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000079 RID: 121 RVA: 0x000021C0 File Offset: 0x000003C0
	[Token(Token = "0x6000079")]
	[Address(RVA = "0x1C7EF0", Offset = "0x1C6EF0", VA = "0x101C7EF0")]
	private bool isCHS(char character)
	{
		return default(bool);
	}

	// Token: 0x0600007A RID: 122 RVA: 0x000021D8 File Offset: 0x000003D8
	[Token(Token = "0x600007A")]
	[Address(RVA = "0x1C7F20", Offset = "0x1C6F20", VA = "0x101C7F20")]
	private bool isNum(char character)
	{
		return default(bool);
	}

	// Token: 0x0600007B RID: 123 RVA: 0x000021F0 File Offset: 0x000003F0
	[Token(Token = "0x600007B")]
	[Address(RVA = "0x1C7EC0", Offset = "0x1C6EC0", VA = "0x101C7EC0")]
	private bool isAlphabet(char character)
	{
		return default(bool);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600007C")]
	[Address(RVA = "0x1C7C90", Offset = "0x1C6C90", VA = "0x101C7C90")]
	private string ToDBC(string input)
	{
		return null;
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600007D")]
	[Address(RVA = "0x1C7730", Offset = "0x1C6730", VA = "0x101C7730")]
	private void LoadDictionary()
	{
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00002208 File Offset: 0x00000408
	[Token(Token = "0x600007E")]
	[Address(RVA = "0x1C73E0", Offset = "0x1C63E0", VA = "0x101C73E0")]
	private bool Check(string blackWord)
	{
		return default(bool);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600007F")]
	[Address(RVA = "0x1C7530", Offset = "0x1C6530", VA = "0x101C7530")]
	public string Filter(char replaceChar)
	{
		return null;
	}

	// Token: 0x0400005A RID: 90
	[Token(Token = "0x400005A")]
	[FieldOffset(Offset = "0x8")]
	private string dictionaryPath;

	// Token: 0x0400005B RID: 91
	[Token(Token = "0x400005B")]
	[FieldOffset(Offset = "0xC")]
	private WordGroup[] MEMORYLEXICON;

	// Token: 0x0400005C RID: 92
	[Token(Token = "0x400005C")]
	[FieldOffset(Offset = "0x10")]
	private string sourctText;

	// Token: 0x0400005D RID: 93
	[Token(Token = "0x400005D")]
	[FieldOffset(Offset = "0x14")]
	private int cursor;

	// Token: 0x0400005E RID: 94
	[Token(Token = "0x400005E")]
	[FieldOffset(Offset = "0x18")]
	private int wordlenght;

	// Token: 0x0400005F RID: 95
	[Token(Token = "0x400005F")]
	[FieldOffset(Offset = "0x1C")]
	private int nextCursor;

	// Token: 0x04000060 RID: 96
	[Token(Token = "0x4000060")]
	[FieldOffset(Offset = "0x20")]
	private System.Collections.Generic.List<string> illegalWords;
}
