using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x02000061 RID: 97
[Token(Token = "0x2000061")]
public class GameScene2Touch : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	// Token: 0x06000247 RID: 583 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000247")]
	[Address(RVA = "0x1E13A0", Offset = "0x1E03A0", VA = "0x101E13A0", Slot = "4")]
	public void OnPointerDown(PointerEventData eventData)
	{
	}

	// Token: 0x06000248 RID: 584 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000248")]
	[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
	public GameScene2Touch()
	{
	}

	// Token: 0x0400025E RID: 606
	[Token(Token = "0x400025E")]
	[FieldOffset(Offset = "0xC")]
	public RectTransform[] m_Buttons;
}
