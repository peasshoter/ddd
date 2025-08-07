using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

// Token: 0x0200012B RID: 299
[Token(Token = "0x200012B")]
public struct MsgData
{
	// Token: 0x17000099 RID: 153
	// (get) Token: 0x06000778 RID: 1912 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x06000779 RID: 1913 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x17000099")]
	public string title
	{
		[Token(Token = "0x6000778")]
		[Address(RVA = "0x290E00", Offset = "0x28FE00", VA = "0x10290E00")]
		[System.Runtime.CompilerServices.IsReadOnly]
		[System.Runtime.CompilerServices.CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6000779")]
		[Address(RVA = "0x20B940", Offset = "0x20A940", VA = "0x1020B940")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		set
		{
		}
	}

	// Token: 0x1700009A RID: 154
	// (get) Token: 0x0600077A RID: 1914 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x0600077B RID: 1915 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x1700009A")]
	public string des
	{
		[Token(Token = "0x600077A")]
		[Address(RVA = "0x290DF0", Offset = "0x28FDF0", VA = "0x10290DF0")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		[System.Runtime.CompilerServices.IsReadOnly]
		get
		{
			return null;
		}
		[Token(Token = "0x600077B")]
		[Address(RVA = "0x290E10", Offset = "0x28FE10", VA = "0x10290E10")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		set
		{
		}
	}

	// Token: 0x1700009B RID: 155
	// (get) Token: 0x0600077C RID: 1916 RVA: 0x00003000 File Offset: 0x00001200
	// (set) Token: 0x0600077D RID: 1917 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x1700009B")]
	public MessageBoxType type
	{
		[Token(Token = "0x600077C")]
		[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
		[System.Runtime.CompilerServices.IsReadOnly]
		[System.Runtime.CompilerServices.CompilerGenerated]
		get
		{
			return MessageBoxType.None;
		}
		[Token(Token = "0x600077D")]
		[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		set
		{
		}
	}

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x0600077E RID: 1918 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x0600077F RID: 1919 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x1700009C")]
	public System.Action confirm
	{
		[Token(Token = "0x600077E")]
		[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
		[System.Runtime.CompilerServices.IsReadOnly]
		[System.Runtime.CompilerServices.CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x600077F")]
		[Address(RVA = "0x1F0760", Offset = "0x1EF760", VA = "0x101F0760")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		set
		{
		}
	}

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x06000780 RID: 1920 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x06000781 RID: 1921 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x1700009D")]
	public System.Action cancel
	{
		[Token(Token = "0x6000780")]
		[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
		[System.Runtime.CompilerServices.IsReadOnly]
		[System.Runtime.CompilerServices.CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6000781")]
		[Address(RVA = "0x1C7F50", Offset = "0x1C6F50", VA = "0x101C7F50")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		set
		{
		}
	}

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x06000782 RID: 1922 RVA: 0x00003018 File Offset: 0x00001218
	// (set) Token: 0x06000783 RID: 1923 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x1700009E")]
	public float delayHide
	{
		[Token(Token = "0x6000782")]
		[Address(RVA = "0x205D80", Offset = "0x204D80", VA = "0x10205D80")]
		[System.Runtime.CompilerServices.IsReadOnly]
		[System.Runtime.CompilerServices.CompilerGenerated]
		get
		{
			return 0f;
		}
		[Token(Token = "0x6000783")]
		[Address(RVA = "0x205DB0", Offset = "0x204DB0", VA = "0x10205DB0")]
		[System.Runtime.CompilerServices.CompilerGenerated]
		set
		{
		}
	}

	// Token: 0x0400072B RID: 1835
	[Token(Token = "0x400072B")]
	[FieldOffset(Offset = "0x18")]
	public int fontSize;
}
