using System;
using Il2CppDummyDll;

// Token: 0x02000020 RID: 32
[Token(Token = "0x2000020")]
public class FloatCrypto : TCrypto<float>
{
	// Token: 0x060000A9 RID: 169 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000A9")]
	[Address(RVA = "0x1C81C0", Offset = "0x1C71C0", VA = "0x101C81C0")]
	public FloatCrypto()
	{
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60000AA")]
	[Address(RVA = "0x1C8130", Offset = "0x1C7130", VA = "0x101C8130")]
	public FloatCrypto(float n)
	{
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00002298 File Offset: 0x00000498
	[Token(Token = "0x60000AB")]
	[Address(RVA = "0x1C7F70", Offset = "0x1C6F70", VA = "0x101C7F70", Slot = "4")]
	protected sealed override float Crypto_Get(long n)
	{
		return 0f;
	}

	// Token: 0x060000AC RID: 172 RVA: 0x000022B0 File Offset: 0x000004B0
	[Token(Token = "0x60000AC")]
	[Address(RVA = "0x1C8050", Offset = "0x1C7050", VA = "0x101C8050", Slot = "5")]
	protected sealed override long Crypto_Set(float n)
	{
		return 0L;
	}

	// Token: 0x0400009A RID: 154
	[Token(Token = "0x400009A")]
	[FieldOffset(Offset = "0x30")]
	private byte[] buff0;

	// Token: 0x0400009B RID: 155
	[Token(Token = "0x400009B")]
	[FieldOffset(Offset = "0x34")]
	private byte[] buff1;
}
