using System;
using Il2CppDummyDll;

// Token: 0x02000022 RID: 34
[Token(Token = "0x2000022")]
public class LongCrypto : TCrypto<long>
{
	// Token: 0x060000B1 RID: 177 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000B1")]
	[Address(RVA = "0x1CC5C0", Offset = "0x1CB5C0", VA = "0x101CC5C0")]
	public LongCrypto()
	{
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x1CC610", Offset = "0x1CB610", VA = "0x101CC610")]
	public LongCrypto(long n)
	{
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x000022F8 File Offset: 0x000004F8
	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x1CC5A0", Offset = "0x1CB5A0", VA = "0x101CC5A0", Slot = "4")]
	protected sealed override long Crypto_Get(long n)
	{
		return 0L;
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00002310 File Offset: 0x00000510
	[Token(Token = "0x60000B4")]
	[Address(RVA = "0x1CC5A0", Offset = "0x1CB5A0", VA = "0x101CC5A0", Slot = "5")]
	protected sealed override long Crypto_Set(long t)
	{
		return 0L;
	}
}
