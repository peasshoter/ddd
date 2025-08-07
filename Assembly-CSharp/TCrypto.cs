using System;
using Il2CppDummyDll;

// Token: 0x02000025 RID: 37
[Token(Token = "0x2000025")]
public class TCrypto<T> : CryptoBase
{
	// Token: 0x1700001A RID: 26
	// (get) Token: 0x060000BB RID: 187 RVA: 0x00002052 File Offset: 0x00000252
	// (set) Token: 0x060000BC RID: 188 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x1700001A")]
	public T Value
	{
		[Token(Token = "0x60000BB")]
		get
		{
			return null;
		}
		[Token(Token = "0x60000BC")]
		set
		{
		}
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000BD")]
	public TCrypto()
	{
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60000BE")]
	protected virtual T Crypto_Get(long n)
	{
		return null;
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00002328 File Offset: 0x00000528
	[Token(Token = "0x60000BF")]
	protected virtual long Crypto_Set(T t)
	{
		return 0L;
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00002340 File Offset: 0x00000540
	[Token(Token = "0x60000C0")]
	private byte GetChecksum(long n)
	{
		return 0;
	}

	// Token: 0x0400009D RID: 157
	[Token(Token = "0x400009D")]
	[FieldOffset(Offset = "0x0")]
	protected byte CheckCode;

	// Token: 0x0400009E RID: 158
	[Token(Token = "0x400009E")]
	[FieldOffset(Offset = "0x0")]
	protected long InternalValue;

	// Token: 0x0400009F RID: 159
	[Token(Token = "0x400009F")]
	[FieldOffset(Offset = "0x0")]
	private object Locker;

	// Token: 0x040000A0 RID: 160
	[Token(Token = "0x40000A0")]
	[FieldOffset(Offset = "0x0")]
	protected long tick;

	// Token: 0x040000A1 RID: 161
	[Token(Token = "0x40000A1")]
	[FieldOffset(Offset = "0x0")]
	protected byte[] bytes;
}
