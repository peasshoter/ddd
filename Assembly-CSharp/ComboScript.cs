using System;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x020000D5 RID: 213
[Token(Token = "0x20000D5")]
public class ComboScript : MonoBehaviour
{
	// Token: 0x0600057A RID: 1402 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600057A")]
	[Address(RVA = "0x279C00", Offset = "0x278C00", VA = "0x10279C00")]
	public void On3D(bool bPerspective)
	{
	}

	// Token: 0x0600057B RID: 1403 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600057B")]
	[Address(RVA = "0x279B30", Offset = "0x278B30", VA = "0x10279B30")]
	private void FixedUpdate()
	{
	}

	// Token: 0x0600057C RID: 1404 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600057C")]
	[Address(RVA = "0x279E90", Offset = "0x278E90", VA = "0x10279E90")]
	public ComboScript()
	{
	}

	// Token: 0x0400056D RID: 1389
	[Token(Token = "0x400056D")]
	[FieldOffset(Offset = "0xC")]
	public GameObject m_Camera1;

	// Token: 0x0400056E RID: 1390
	[Token(Token = "0x400056E")]
	[FieldOffset(Offset = "0x10")]
	public GameObject m_Camera2;

	// Token: 0x0400056F RID: 1391
	[Token(Token = "0x400056F")]
	[FieldOffset(Offset = "0x14")]
	private float m_Speed;

	// Token: 0x04000570 RID: 1392
	[Token(Token = "0x4000570")]
	[FieldOffset(Offset = "0x18")]
	private bool m_Perspective;

	// Token: 0x04000571 RID: 1393
	[Token(Token = "0x4000571")]
	[FieldOffset(Offset = "0x1C")]
	private float m_Angle;

	// Token: 0x04000572 RID: 1394
	[Token(Token = "0x4000572")]
	[FieldOffset(Offset = "0x20")]
	private int m_Dir;
}
