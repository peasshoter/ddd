using System;
using Il2CppDummyDll;

// Token: 0x0200001E RID: 30
[Token(Token = "0x200001E")]
public class BoolCrypto : TCrypto<bool>
{
	// Token: 0x0600009E RID: 158 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600009E")]
	[Address(RVA = "0x1C1280", Offset = "0x1C0280", VA = "0x101C1280")]
	public BoolCrypto()
	{
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600009F")]
	[Address(RVA = "0x1C1230", Offset = "0x1C0230", VA = "0x101C1230")]
	public BoolCrypto(bool b)
	{
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00002268 File Offset: 0x00000468
	[Token(Token = "0x60000A0")]
	[Address(RVA = "0x1C11D0", Offset = "0x1C01D0", VA = "0x101C11D0", Slot = "4")]
	protected sealed override bool Crypto_Get(long n)
	{
		return default(bool);
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00002280 File Offset: 0x00000480
	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x1C1200", Offset = "0x1C0200", VA = "0x101C1200", Slot = "5")]
	protected sealed override long Crypto_Set(bool n)
	{
		return 0L;
	}
}
