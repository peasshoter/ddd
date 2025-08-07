using System;
using Il2CppDummyDll;

// Token: 0x0200001C RID: 28
[Token(Token = "0x200001C")]
public class KeyConfig
{
	// Token: 0x06000097 RID: 151 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000097")]
	[Address(RVA = "0x1CB240", Offset = "0x1CA240", VA = "0x101CB240")]
	public static void Init(string key)
	{
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000098")]
	[Address(RVA = "0x1CB4E0", Offset = "0x1CA4E0", VA = "0x101CB4E0")]
	private static void SetDefaultKeyAssign(string deviceName)
	{
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000099")]
	[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
	public KeyConfig()
	{
	}

	// Token: 0x04000073 RID: 115
	[Token(Token = "0x4000073")]
	[FieldOffset(Offset = "0x0")]
	public static STPadValue<CKeyAssign[]> keyAssign;
}
