using System;
using System.Collections;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000E8 RID: 232
[Token(Token = "0x20000E8")]
public class AutoRobot : MonoBehaviour
{
	// Token: 0x17000065 RID: 101
	// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x17000065")]
	public static AutoRobot Instance
	{
		[Token(Token = "0x60005E7")]
		[Address(RVA = "0x276B80", Offset = "0x275B80", VA = "0x10276B80")]
		get
		{
			return null;
		}
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005E8")]
	[Address(RVA = "0x2766F0", Offset = "0x2756F0", VA = "0x102766F0")]
	private void Awake()
	{
	}

	// Token: 0x060005E9 RID: 1513 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005E9")]
	[Address(RVA = "0x276A60", Offset = "0x275A60", VA = "0x10276A60")]
	public void StartAutoRobot()
	{
	}

	// Token: 0x060005EA RID: 1514 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005EA")]
	[Address(RVA = "0x276780", Offset = "0x275780", VA = "0x10276780")]
	private void Move(int dir)
	{
	}

	// Token: 0x060005EB RID: 1515 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60005EB")]
	[Address(RVA = "0x2768E0", Offset = "0x2758E0", VA = "0x102768E0")]
	private System.Collections.IEnumerator SelectSongPkg()
	{
		return null;
	}

	// Token: 0x060005EC RID: 1516 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005EC")]
	[Address(RVA = "0x276940", Offset = "0x275940", VA = "0x10276940")]
	public void SelectSong()
	{
	}

	// Token: 0x060005ED RID: 1517 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60005ED")]
	[Address(RVA = "0x276890", Offset = "0x275890", VA = "0x10276890")]
	private System.Collections.IEnumerator SelectSongInSubFolder()
	{
		return null;
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005EE")]
	[Address(RVA = "0x2769D0", Offset = "0x2759D0", VA = "0x102769D0")]
	public void Settlement()
	{
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60005EF")]
	[Address(RVA = "0x276720", Offset = "0x275720", VA = "0x10276720")]
	private System.Collections.IEnumerator BackToHome()
	{
		return null;
	}

	// Token: 0x060005F0 RID: 1520 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005F0")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public AutoRobot()
	{
	}

	// Token: 0x040005BB RID: 1467
	[Token(Token = "0x40005BB")]
	[FieldOffset(Offset = "0x0")]
	private static AutoRobot m_Instance;

	// Token: 0x040005BC RID: 1468
	[Token(Token = "0x40005BC")]
	[FieldOffset(Offset = "0x4")]
	public static bool m_IsAutoPlay;
}
