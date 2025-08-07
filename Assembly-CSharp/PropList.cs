using System;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000E6 RID: 230
[Token(Token = "0x20000E6")]
public class PropList : MonoBehaviour
{
	// Token: 0x17000064 RID: 100
	// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000064")]
	public static PropList Instance
	{
		[Token(Token = "0x60005E3")]
		[Address(RVA = "0x27EA10", Offset = "0x27DA10", VA = "0x1027EA10")]
		get
		{
			return null;
		}
	}

	// Token: 0x060005E4 RID: 1508 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005E4")]
	[Address(RVA = "0x27E9E0", Offset = "0x27D9E0", VA = "0x1027E9E0")]
	private void Start()
	{
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60005E5")]
	[Address(RVA = "0x27E9B0", Offset = "0x27D9B0", VA = "0x1027E9B0")]
	public Sprite GetPropSprite(int id)
	{
		return null;
	}

	// Token: 0x060005E6 RID: 1510 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005E6")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public PropList()
	{
	}

	// Token: 0x040005B4 RID: 1460
	[Token(Token = "0x40005B4")]
	[FieldOffset(Offset = "0x0")]
	private static PropList mInstance;

	// Token: 0x040005B5 RID: 1461
	[Token(Token = "0x40005B5")]
	[FieldOffset(Offset = "0xC")]
	public Sprite[] m_PropSprite;

	// Token: 0x020000E7 RID: 231
	[Token(Token = "0x20000E7")]
	public enum PropID
	{
		// Token: 0x040005B7 RID: 1463
		[Token(Token = "0x40005B7")]
		Unknown,
		// Token: 0x040005B8 RID: 1464
		[Token(Token = "0x40005B8")]
		Gold,
		// Token: 0x040005B9 RID: 1465
		[Token(Token = "0x40005B9")]
		Diamonds,
		// Token: 0x040005BA RID: 1466
		[Token(Token = "0x40005BA")]
		VIP
	}
}
