using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000D8 RID: 216
[Token(Token = "0x20000D8")]
public class TaiGuTopBG : MonoBehaviour
{
	// Token: 0x06000584 RID: 1412 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000584")]
	[Address(RVA = "0x280E40", Offset = "0x27FE40", VA = "0x10280E40")]
	private void Start()
	{
	}

	// Token: 0x06000585 RID: 1413 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000585")]
	[Address(RVA = "0x280B70", Offset = "0x27FB70", VA = "0x10280B70")]
	private System.Collections.IEnumerator Change2()
	{
		return null;
	}

	// Token: 0x06000586 RID: 1414 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000586")]
	[Address(RVA = "0x280BD0", Offset = "0x27FBD0", VA = "0x10280BD0")]
	private System.Collections.IEnumerator Change3()
	{
		return null;
	}

	// Token: 0x06000587 RID: 1415 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000587")]
	[Address(RVA = "0x280C30", Offset = "0x27FC30", VA = "0x10280C30")]
	private System.Collections.IEnumerator Change4()
	{
		return null;
	}

	// Token: 0x06000588 RID: 1416 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000588")]
	[Address(RVA = "0x280C90", Offset = "0x27FC90", VA = "0x10280C90")]
	private System.Collections.IEnumerator Change5()
	{
		return null;
	}

	// Token: 0x06000589 RID: 1417 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000589")]
	[Address(RVA = "0x280A60", Offset = "0x27FA60", VA = "0x10280A60")]
	private void AutoPlayEffect()
	{
	}

	// Token: 0x0600058A RID: 1418 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600058A")]
	[Address(RVA = "0x280CF0", Offset = "0x27FCF0", VA = "0x10280CF0")]
	private void FixedUpdate()
	{
	}

	// Token: 0x0600058B RID: 1419 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600058B")]
	[Address(RVA = "0x281400", Offset = "0x280400", VA = "0x10281400")]
	public TaiGuTopBG()
	{
	}

	// Token: 0x0400057B RID: 1403
	[Token(Token = "0x400057B")]
	[FieldOffset(Offset = "0xC")]
	private GameObject m_TempCell;

	// Token: 0x0400057C RID: 1404
	[Token(Token = "0x400057C")]
	[FieldOffset(Offset = "0x10")]
	private float m_Alpha;

	// Token: 0x0400057D RID: 1405
	[Token(Token = "0x400057D")]
	[FieldOffset(Offset = "0x14")]
	private int m_Column;

	// Token: 0x0400057E RID: 1406
	[Token(Token = "0x400057E")]
	[FieldOffset(Offset = "0x18")]
	private int m_Row;

	// Token: 0x0400057F RID: 1407
	[Token(Token = "0x400057F")]
	[FieldOffset(Offset = "0x1C")]
	private int m_Spacing;

	// Token: 0x04000580 RID: 1408
	[Token(Token = "0x4000580")]
	[FieldOffset(Offset = "0x20")]
	private int m_CellSize;

	// Token: 0x04000581 RID: 1409
	[Token(Token = "0x4000581")]
	[FieldOffset(Offset = "0x24")]
	private float m_EffectInterval;

	// Token: 0x04000582 RID: 1410
	[Token(Token = "0x4000582")]
	[FieldOffset(Offset = "0x28")]
	private System.Collections.Generic.List<TaiGuTopBG.Cell> m_CellList;

	// Token: 0x04000583 RID: 1411
	[Token(Token = "0x4000583")]
	[FieldOffset(Offset = "0x2C")]
	private float m_CellAngle;

	// Token: 0x04000584 RID: 1412
	[Token(Token = "0x4000584")]
	[FieldOffset(Offset = "0x30")]
	private int m_CellScale;

	// Token: 0x04000585 RID: 1413
	[Token(Token = "0x4000585")]
	[FieldOffset(Offset = "0x34")]
	private float m_AutoEffectTimer;

	// Token: 0x04000586 RID: 1414
	[Token(Token = "0x4000586")]
	[FieldOffset(Offset = "0x38")]
	private int clickCount;

	// Token: 0x020000D9 RID: 217
	[Token(Token = "0x20000D9")]
	private class Cell
	{
		// Token: 0x0600058C RID: 1420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600058C")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public Cell()
		{
		}

		// Token: 0x04000587 RID: 1415
		[Token(Token = "0x4000587")]
		[FieldOffset(Offset = "0x8")]
		public bool IsUsed;

		// Token: 0x04000588 RID: 1416
		[Token(Token = "0x4000588")]
		[FieldOffset(Offset = "0xC")]
		public Image img;

		// Token: 0x04000589 RID: 1417
		[Token(Token = "0x4000589")]
		[FieldOffset(Offset = "0x10")]
		public int posX;

		// Token: 0x0400058A RID: 1418
		[Token(Token = "0x400058A")]
		[FieldOffset(Offset = "0x14")]
		public int posY;
	}
}
