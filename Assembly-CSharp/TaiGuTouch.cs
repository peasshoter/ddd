using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x020000DE RID: 222
[Token(Token = "0x20000DE")]
public class TaiGuTouch : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	// Token: 0x060005A5 RID: 1445 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005A5")]
	[Address(RVA = "0x281490", Offset = "0x280490", VA = "0x10281490", Slot = "4")]
	public void OnPointerDown(PointerEventData eventData)
	{
	}

	// Token: 0x060005A6 RID: 1446 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60005A6")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public TaiGuTouch()
	{
	}

	// Token: 0x040005A1 RID: 1441
	[Token(Token = "0x40005A1")]
	[FieldOffset(Offset = "0xC")]
	public RectTransform m_ButtonBD;

	// Token: 0x040005A2 RID: 1442
	[Token(Token = "0x40005A2")]
	[FieldOffset(Offset = "0x10")]
	public RectTransform m_ButtonSD;
}
