using System;
using System.Collections;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x02000049 RID: 73
[Token(Token = "0x2000049")]
public class BaseScene : MonoBehaviour
{
	// Token: 0x0600017D RID: 381 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600017D")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "4")]
	public virtual void Init(BaseGameLogic scene)
	{
	}

	// Token: 0x0600017E RID: 382 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600017E")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "5")]
	public virtual void Show()
	{
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600017F")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "6")]
	public virtual void Hide()
	{
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000180")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "7")]
	public virtual void Destroy()
	{
	}

	// Token: 0x06000181 RID: 385 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000181")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "8")]
	public virtual void _FixedUpdate()
	{
	}

	// Token: 0x06000182 RID: 386 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000182")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "9")]
	public virtual void _Update()
	{
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000183")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "10")]
	public virtual void On3D(bool bPerspective)
	{
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000184")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "11")]
	public virtual void OnShowMask()
	{
	}

	// Token: 0x06000185 RID: 389 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000185")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "12")]
	public virtual void OnTest(bool val)
	{
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000186")]
	[Address(RVA = "0x1C1180", Offset = "0x1C0180", VA = "0x101C1180", Slot = "13")]
	public virtual System.Collections.IEnumerator LoadSkin(string skin, string keyNumber)
	{
		return null;
	}

	// Token: 0x06000187 RID: 391 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000187")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public BaseScene()
	{
	}

	// Token: 0x04000176 RID: 374
	[Token(Token = "0x4000176")]
	[FieldOffset(Offset = "0xC")]
	protected BaseGameLogic m_Logic;
}
