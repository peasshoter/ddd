using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x0200003E RID: 62
[Token(Token = "0x200003E")]
public class EventTriggerListener : EventTrigger
{
	// Token: 0x06000123 RID: 291 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000123")]
	[Address(RVA = "0x1C7070", Offset = "0x1C6070", VA = "0x101C7070")]
	public static EventTriggerListener Get(GameObject go)
	{
		return null;
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000124")]
	[Address(RVA = "0x1C7100", Offset = "0x1C6100", VA = "0x101C7100", Slot = "27")]
	public override void OnPointerClick(PointerEventData eventData)
	{
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000125")]
	[Address(RVA = "0x1C7130", Offset = "0x1C6130", VA = "0x101C7130", Slot = "25")]
	public override void OnPointerDown(PointerEventData eventData)
	{
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000126")]
	[Address(RVA = "0x1C7160", Offset = "0x1C6160", VA = "0x101C7160", Slot = "21")]
	public override void OnPointerEnter(PointerEventData eventData)
	{
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000127")]
	[Address(RVA = "0x1C7190", Offset = "0x1C6190", VA = "0x101C7190", Slot = "22")]
	public override void OnPointerExit(PointerEventData eventData)
	{
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000128")]
	[Address(RVA = "0x1C71C0", Offset = "0x1C61C0", VA = "0x101C71C0", Slot = "26")]
	public override void OnPointerUp(PointerEventData eventData)
	{
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000129")]
	[Address(RVA = "0x1C71F0", Offset = "0x1C61F0", VA = "0x101C71F0", Slot = "28")]
	public override void OnSelect(BaseEventData eventData)
	{
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600012A")]
	[Address(RVA = "0x1C7220", Offset = "0x1C6220", VA = "0x101C7220", Slot = "32")]
	public override void OnUpdateSelected(BaseEventData eventData)
	{
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600012B")]
	[Address(RVA = "0x1C7250", Offset = "0x1C6250", VA = "0x101C7250")]
	public EventTriggerListener()
	{
	}

	// Token: 0x04000135 RID: 309
	[Token(Token = "0x4000135")]
	[FieldOffset(Offset = "0x10")]
	public EventTriggerListener.VoidDelegate onClick;

	// Token: 0x04000136 RID: 310
	[Token(Token = "0x4000136")]
	[FieldOffset(Offset = "0x14")]
	public EventTriggerListener.VoidDelegate onDown;

	// Token: 0x04000137 RID: 311
	[Token(Token = "0x4000137")]
	[FieldOffset(Offset = "0x18")]
	public EventTriggerListener.VoidDelegate onEnter;

	// Token: 0x04000138 RID: 312
	[Token(Token = "0x4000138")]
	[FieldOffset(Offset = "0x1C")]
	public EventTriggerListener.VoidDelegate onExit;

	// Token: 0x04000139 RID: 313
	[Token(Token = "0x4000139")]
	[FieldOffset(Offset = "0x20")]
	public EventTriggerListener.VoidDelegate onUp;

	// Token: 0x0400013A RID: 314
	[Token(Token = "0x400013A")]
	[FieldOffset(Offset = "0x24")]
	public EventTriggerListener.VoidDelegate onSelect;

	// Token: 0x0400013B RID: 315
	[Token(Token = "0x400013B")]
	[FieldOffset(Offset = "0x28")]
	public EventTriggerListener.VoidDelegate onUpdateSelect;

	// Token: 0x0200003F RID: 63
	// (Invoke) Token: 0x0600012D RID: 301
	[Token(Token = "0x200003F")]
	public delegate void VoidDelegate(GameObject go);
}
