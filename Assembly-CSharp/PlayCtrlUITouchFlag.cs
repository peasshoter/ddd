using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000139 RID: 313
[Token(Token = "0x2000139")]
public class PlayCtrlUITouchFlag : MonoBehaviour
{
	// Token: 0x06000803 RID: 2051 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000803")]
	[Address(RVA = "0x292710", Offset = "0x291710", VA = "0x10292710")]
	private void Awake()
	{
	}

	// Token: 0x06000804 RID: 2052 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000804")]
	[Address(RVA = "0x2928D0", Offset = "0x2918D0", VA = "0x102928D0")]
	public void Init()
	{
	}

	// Token: 0x06000805 RID: 2053 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000805")]
	[Address(RVA = "0x292970", Offset = "0x291970", VA = "0x10292970")]
	private void Update()
	{
	}

	// Token: 0x06000806 RID: 2054 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000806")]
	[Address(RVA = "0x292D20", Offset = "0x291D20", VA = "0x10292D20")]
	public PlayCtrlUITouchFlag()
	{
	}

	// Token: 0x040007AA RID: 1962
	[Token(Token = "0x40007AA")]
	[FieldOffset(Offset = "0xC")]
	public GameObject m_Temp;

	// Token: 0x040007AB RID: 1963
	[Token(Token = "0x40007AB")]
	[FieldOffset(Offset = "0x10")]
	public Image m_HoldFlag;

	// Token: 0x040007AC RID: 1964
	[Token(Token = "0x40007AC")]
	[FieldOffset(Offset = "0x14")]
	private System.Collections.Generic.List<Animation> m_ObjList;

	// Token: 0x040007AD RID: 1965
	[Token(Token = "0x40007AD")]
	[FieldOffset(Offset = "0x18")]
	private int m_IconCount;

	// Token: 0x040007AE RID: 1966
	[Token(Token = "0x40007AE")]
	[FieldOffset(Offset = "0x1C")]
	private float m_HoldTimer;
}
