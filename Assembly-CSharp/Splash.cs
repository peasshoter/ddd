using System;
using System.Collections;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000EE RID: 238
[Token(Token = "0x20000EE")]
public class Splash : MonoBehaviour
{
	// Token: 0x1700006C RID: 108
	// (get) Token: 0x06000611 RID: 1553 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x1700006C")]
	public static Splash Instance
	{
		[Token(Token = "0x6000611")]
		[Address(RVA = "0x280A30", Offset = "0x27FA30", VA = "0x10280A30")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000612 RID: 1554 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000612")]
	[Address(RVA = "0x280970", Offset = "0x27F970", VA = "0x10280970")]
	private System.Collections.IEnumerator Start()
	{
		return null;
	}

	// Token: 0x06000613 RID: 1555 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000613")]
	[Address(RVA = "0x2807F0", Offset = "0x27F7F0", VA = "0x102807F0")]
	private System.Collections.IEnumerator LoadChanINI()
	{
		return null;
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000614")]
	[Address(RVA = "0x280840", Offset = "0x27F840", VA = "0x10280840")]
	private System.Collections.IEnumerator LoadPadINI()
	{
		return null;
	}

	// Token: 0x06000615 RID: 1557 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000615")]
	[Address(RVA = "0x280890", Offset = "0x27F890", VA = "0x10280890")]
	private System.Collections.IEnumerator LoadScene()
	{
		return null;
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000616")]
	[Address(RVA = "0x2809D0", Offset = "0x27F9D0", VA = "0x102809D0")]
	private System.Collections.IEnumerator TweenLogo()
	{
		return null;
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000617")]
	[Address(RVA = "0x2808F0", Offset = "0x27F8F0", VA = "0x102808F0")]
	public static void NotifyCrack()
	{
	}

	// Token: 0x06000618 RID: 1560 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000618")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public Splash()
	{
	}

	// Token: 0x040005D9 RID: 1497
	[Token(Token = "0x40005D9")]
	[FieldOffset(Offset = "0x0")]
	private static Splash m_Instance;

	// Token: 0x040005DA RID: 1498
	[Token(Token = "0x40005DA")]
	[FieldOffset(Offset = "0xC")]
	[SerializeField]
	public ServerAndress Server;

	// Token: 0x040005DB RID: 1499
	[Token(Token = "0x40005DB")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	public ServerAndress VsServer;

	// Token: 0x040005DC RID: 1500
	[Token(Token = "0x40005DC")]
	[FieldOffset(Offset = "0x14")]
	public Image logo;

	// Token: 0x040005DD RID: 1501
	[Token(Token = "0x40005DD")]
	[FieldOffset(Offset = "0x18")]
	public Image bg;

	// Token: 0x040005DE RID: 1502
	[Token(Token = "0x40005DE")]
	[FieldOffset(Offset = "0x1C")]
	public GameObject m_ProgressRoot;

	// Token: 0x040005DF RID: 1503
	[Token(Token = "0x40005DF")]
	[FieldOffset(Offset = "0x20")]
	public Image m_Slider;
}
