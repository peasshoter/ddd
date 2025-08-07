using System;
using Il2CppDummyDll;

// Token: 0x02000021 RID: 33
[Token(Token = "0x2000021")]
public class IntCrypto : TCrypto<int>
{
	// Token: 0x060000AD RID: 173 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000AD")]
	[Address(RVA = "0x1CB1A0", Offset = "0x1CA1A0", VA = "0x101CB1A0")]
	public IntCrypto()
	{
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000AE")]
	[Address(RVA = "0x1CB1F0", Offset = "0x1CA1F0", VA = "0x101CB1F0")]
	public IntCrypto(int n)
	{
	}

	// Token: 0x060000AF RID: 175 RVA: 0x000022C8 File Offset: 0x000004C8
	[Token(Token = "0x60000AF")]
	[Address(RVA = "0x1CB160", Offset = "0x1CA160", VA = "0x101CB160", Slot = "4")]
	protected sealed override int Crypto_Get(long n)
	{
		return 0;
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x000022E0 File Offset: 0x000004E0
	[Token(Token = "0x60000B0")]
	[Address(RVA = "0x1CB180", Offset = "0x1CA180", VA = "0x101CB180", Slot = "5")]
	protected sealed override long Crypto_Set(int t)
	{
		return 0L;
	}
}
