using System;
using System.Collections.Generic;
using Il2CppDummyDll;

// Token: 0x020000BF RID: 191
[Token(Token = "0x20000BF")]
public class CSV
{
	// Token: 0x060004B3 RID: 1203 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60004B3")]
	[Address(RVA = "0x25BDB0", Offset = "0x25ADB0", VA = "0x1025BDB0")]
	public static CSV GetInstancce()
	{
		return null;
	}

	// Token: 0x060004B4 RID: 1204 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004B4")]
	[Address(RVA = "0x25C000", Offset = "0x25B000", VA = "0x1025C000")]
	private CSV()
	{
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60004B5")]
	[Address(RVA = "0x25BE60", Offset = "0x25AE60", VA = "0x1025BE60")]
	public void LoadFile(string path, string fileName)
	{
	}

	// Token: 0x04000516 RID: 1302
	[Token(Token = "0x4000516")]
	[FieldOffset(Offset = "0x0")]
	private static CSV csv;

	// Token: 0x04000517 RID: 1303
	[Token(Token = "0x4000517")]
	[FieldOffset(Offset = "0x8")]
	public System.Collections.Generic.List<string[]> m_ArrayData;
}
