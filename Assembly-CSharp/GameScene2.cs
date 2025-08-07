using System;
using System.Collections.Generic;
using DTXLite;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200005F RID: 95
[Token(Token = "0x200005F")]
public class GameScene2 : BaseGameScene
{
	// Token: 0x06000234 RID: 564 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000234")]
	[Address(RVA = "0x1E1DF0", Offset = "0x1E0DF0", VA = "0x101E1DF0")]
	public static BaseGameScene Create()
	{
		return null;
	}

	// Token: 0x06000235 RID: 565 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000235")]
	[Address(RVA = "0x1E1910", Offset = "0x1E0910", VA = "0x101E1910")]
	private void Awake()
	{
	}

	// Token: 0x06000236 RID: 566 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000236")]
	[Address(RVA = "0x1E2480", Offset = "0x1E1480", VA = "0x101E2480", Slot = "4")]
	public override void Init(BaseGameLogic logic)
	{
	}

	// Token: 0x06000237 RID: 567 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000237")]
	[Address(RVA = "0x1E1AE0", Offset = "0x1E0AE0", VA = "0x101E1AE0", Slot = "14")]
	public override void CreateChipGameObject(CChip pChip)
	{
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000238")]
	[Address(RVA = "0x1E2690", Offset = "0x1E1690", VA = "0x101E2690", Slot = "15")]
	public override void MoveChipGameObject(CChip pChip)
	{
	}

	// Token: 0x06000239 RID: 569 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000239")]
	[Address(RVA = "0x1E2290", Offset = "0x1E1290", VA = "0x101E2290", Slot = "16")]
	public override void DestoryChipGameObject(CChip chip)
	{
	}

	// Token: 0x0600023A RID: 570 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600023A")]
	[Address(RVA = "0x1E2070", Offset = "0x1E1070", VA = "0x101E2070", Slot = "18")]
	public override void DestoryAllChipsGameObject()
	{
	}

	// Token: 0x0600023B RID: 571 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600023B")]
	[Address(RVA = "0x1E2A20", Offset = "0x1E1A20", VA = "0x101E2A20", Slot = "17")]
	public override void ResetAllChipsGameObjectPos()
	{
	}

	// Token: 0x0600023C RID: 572 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600023C")]
	[Address(RVA = "0x1E2770", Offset = "0x1E1770", VA = "0x101E2770", Slot = "23")]
	public override void OnHitEvent(EInputDevice type, HitEvent evt)
	{
	}

	// Token: 0x0600023D RID: 573 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600023D")]
	[Address(RVA = "0x1E28C0", Offset = "0x1E18C0", VA = "0x101E28C0")]
	private void PlayHitLightEffect(HitEvent evt)
	{
	}

	// Token: 0x0600023E RID: 574 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600023E")]
	[Address(RVA = "0x1E2840", Offset = "0x1E1840", VA = "0x101E2840")]
	public void PlayDrumAnim(int lane)
	{
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600023F")]
	[Address(RVA = "0x1E2BB0", Offset = "0x1E1BB0", VA = "0x101E2BB0")]
	public void SetComboNum(int combo)
	{
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000240")]
	[Address(RVA = "0x1E2C40", Offset = "0x1E1C40", VA = "0x101E2C40")]
	public void SetScoreNum(int score)
	{
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000241")]
	[Address(RVA = "0x1E2CB0", Offset = "0x1E1CB0", VA = "0x101E2CB0", Slot = "8")]
	public override void _FixedUpdate()
	{
	}

	// Token: 0x06000242 RID: 578 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000242")]
	[Address(RVA = "0x1E2C80", Offset = "0x1E1C80", VA = "0x101E2C80", Slot = "5")]
	public override void Show()
	{
	}

	// Token: 0x06000243 RID: 579 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000243")]
	[Address(RVA = "0x1E2420", Offset = "0x1E1420", VA = "0x101E2420", Slot = "7")]
	public override void Destroy()
	{
	}

	// Token: 0x06000244 RID: 580 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000244")]
	[Address(RVA = "0x1E2D30", Offset = "0x1E1D30", VA = "0x101E2D30")]
	public GameScene2()
	{
	}

	// Token: 0x0400024A RID: 586
	[Token(Token = "0x400024A")]
	[FieldOffset(Offset = "0x30")]
	public Animation[] m_Drums;

	// Token: 0x0400024B RID: 587
	[Token(Token = "0x400024B")]
	[FieldOffset(Offset = "0x34")]
	public System.Collections.Generic.List<ParticleSystem> m_Eff;

	// Token: 0x0400024C RID: 588
	[Token(Token = "0x400024C")]
	[FieldOffset(Offset = "0x38")]
	public Animation comboAnim;

	// Token: 0x0400024D RID: 589
	[Token(Token = "0x400024D")]
	[FieldOffset(Offset = "0x3C")]
	public GameObject m_ComboRoot;

	// Token: 0x0400024E RID: 590
	[Token(Token = "0x400024E")]
	[FieldOffset(Offset = "0x40")]
	public Text m_ComboNumber;

	// Token: 0x0400024F RID: 591
	[Token(Token = "0x400024F")]
	[FieldOffset(Offset = "0x44")]
	public Text m_ScoreNumber;

	// Token: 0x04000250 RID: 592
	[Token(Token = "0x4000250")]
	[FieldOffset(Offset = "0x48")]
	public Animation m_ComboImg_Anim;

	// Token: 0x04000251 RID: 593
	[Token(Token = "0x4000251")]
	[FieldOffset(Offset = "0x4C")]
	public Animation m_ComboText_Anim;

	// Token: 0x04000252 RID: 594
	[Token(Token = "0x4000252")]
	[FieldOffset(Offset = "0x50")]
	private float m_ComboTimer;

	// Token: 0x04000253 RID: 595
	[Token(Token = "0x4000253")]
	[FieldOffset(Offset = "0x54")]
	private System.Collections.Generic.List<HitEvent> m_HitEvent;

	// Token: 0x04000254 RID: 596
	[Token(Token = "0x4000254")]
	[FieldOffset(Offset = "0x58")]
	public GameObject m_BarLineTemp;

	// Token: 0x04000255 RID: 597
	[Token(Token = "0x4000255")]
	[FieldOffset(Offset = "0x5C")]
	public GameObject m_BeatLineTemp;

	// Token: 0x04000256 RID: 598
	[Token(Token = "0x4000256")]
	[FieldOffset(Offset = "0x60")]
	public GameObject m_LaneListRoot;

	// Token: 0x04000257 RID: 599
	[Token(Token = "0x4000257")]
	[FieldOffset(Offset = "0x64")]
	public GameObject m_LineListRoot;

	// Token: 0x04000258 RID: 600
	[Token(Token = "0x4000258")]
	[FieldOffset(Offset = "0x68")]
	private System.Collections.Generic.Dictionary<CChip, GameObject> m_VisableChips;

	// Token: 0x04000259 RID: 601
	[Token(Token = "0x4000259")]
	[FieldOffset(Offset = "0x6C")]
	private System.Collections.Generic.Dictionary<EChannel, Queue<GameObject>> m_ObjPool;

	// Token: 0x0400025A RID: 602
	[Token(Token = "0x400025A")]
	[FieldOffset(Offset = "0x70")]
	private System.Collections.Generic.List<Transform> m_ChipRoot;

	// Token: 0x0400025B RID: 603
	[Token(Token = "0x400025B")]
	[FieldOffset(Offset = "0x74")]
	private System.Collections.Generic.List<Animation> m_TrackLight;
}
