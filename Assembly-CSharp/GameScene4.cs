using System;
using System.Collections.Generic;
using DTXLite;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000066 RID: 102
[Token(Token = "0x2000066")]
public class GameScene4 : BaseGameScene
{
	// Token: 0x0600027A RID: 634 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600027A")]
	[Address(RVA = "0x233660", Offset = "0x232660", VA = "0x10233660")]
	public static BaseGameScene Create()
	{
		return null;
	}

	// Token: 0x0600027B RID: 635 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600027B")]
	[Address(RVA = "0x232DF0", Offset = "0x231DF0", VA = "0x10232DF0")]
	private void Awake()
	{
	}

	// Token: 0x0600027C RID: 636 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600027C")]
	[Address(RVA = "0x234B90", Offset = "0x233B90", VA = "0x10234B90")]
	public static string ToZZ(int n)
	{
		return null;
	}

	// Token: 0x0600027D RID: 637 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600027D")]
	[Address(RVA = "0x1C1160", Offset = "0x1C0160", VA = "0x101C1160", Slot = "19")]
	public override void CreateEffects(System.Collections.Generic.List<CChip> list)
	{
	}

	// Token: 0x0600027E RID: 638 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600027E")]
	[Address(RVA = "0x234450", Offset = "0x233450", VA = "0x10234450", Slot = "20")]
	public override void PlayEffect(CChip chip)
	{
	}

	// Token: 0x0600027F RID: 639 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600027F")]
	[Address(RVA = "0x233170", Offset = "0x232170", VA = "0x10233170", Slot = "14")]
	public override void CreateChipGameObject(CChip pChip)
	{
	}

	// Token: 0x06000280 RID: 640 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000280")]
	[Address(RVA = "0x233B10", Offset = "0x232B10", VA = "0x10233B10", Slot = "16")]
	public override void DestoryChipGameObject(CChip chip)
	{
	}

	// Token: 0x06000281 RID: 641 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000281")]
	[Address(RVA = "0x2338E0", Offset = "0x2328E0", VA = "0x102338E0", Slot = "18")]
	public override void DestoryAllChipsGameObject()
	{
	}

	// Token: 0x06000282 RID: 642 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000282")]
	[Address(RVA = "0x2347F0", Offset = "0x2337F0", VA = "0x102347F0", Slot = "17")]
	public override void ResetAllChipsGameObjectPos()
	{
	}

	// Token: 0x06000283 RID: 643 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000283")]
	[Address(RVA = "0x234340", Offset = "0x233340", VA = "0x10234340", Slot = "23")]
	public override void OnHitEvent(EInputDevice type, HitEvent evt)
	{
	}

	// Token: 0x06000284 RID: 644 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000284")]
	[Address(RVA = "0x233D00", Offset = "0x232D00", VA = "0x10233D00")]
	private void DoHitEvent(HitEvent evt)
	{
	}

	// Token: 0x06000285 RID: 645 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000285")]
	[Address(RVA = "0x232F00", Offset = "0x231F00", VA = "0x10232F00")]
	private void ChipFlyToUI(CChip chip)
	{
	}

	// Token: 0x06000286 RID: 646 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000286")]
	[Address(RVA = "0x234110", Offset = "0x233110", VA = "0x10234110")]
	private void OnCurveMoveFinish(object obj)
	{
	}

	// Token: 0x06000287 RID: 647 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000287")]
	[Address(RVA = "0x234530", Offset = "0x233530", VA = "0x10234530")]
	private void PlayHitLightEffect(HitEvent evt)
	{
	}

	// Token: 0x06000288 RID: 648 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000288")]
	[Address(RVA = "0x234C80", Offset = "0x233C80", VA = "0x10234C80", Slot = "8")]
	public override void _FixedUpdate()
	{
	}

	// Token: 0x06000289 RID: 649 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000289")]
	[Address(RVA = "0x233DE0", Offset = "0x232DE0", VA = "0x10233DE0", Slot = "4")]
	public override void Init(BaseGameLogic logic)
	{
	}

	// Token: 0x0600028A RID: 650 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600028A")]
	[Address(RVA = "0x233FB0", Offset = "0x232FB0", VA = "0x10233FB0", Slot = "15")]
	public override void MoveChipGameObject(CChip pChip)
	{
	}

	// Token: 0x0600028B RID: 651 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600028B")]
	[Address(RVA = "0x234B60", Offset = "0x233B60", VA = "0x10234B60", Slot = "5")]
	public override void Show()
	{
	}

	// Token: 0x0600028C RID: 652 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600028C")]
	[Address(RVA = "0x233DB0", Offset = "0x232DB0", VA = "0x10233DB0", Slot = "6")]
	public override void Hide()
	{
	}

	// Token: 0x0600028D RID: 653 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600028D")]
	[Address(RVA = "0x233CA0", Offset = "0x232CA0", VA = "0x10233CA0", Slot = "7")]
	public override void Destroy()
	{
	}

	// Token: 0x0600028E RID: 654 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600028E")]
	[Address(RVA = "0x234980", Offset = "0x233980", VA = "0x10234980")]
	public void Reset()
	{
	}

	// Token: 0x0600028F RID: 655 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600028F")]
	[Address(RVA = "0x234260", Offset = "0x233260", VA = "0x10234260")]
	public void OnCurveMoveFinish(CChip chip)
	{
	}

	// Token: 0x06000290 RID: 656 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000290")]
	[Address(RVA = "0x234B20", Offset = "0x233B20", VA = "0x10234B20")]
	public void SetScoreNum(int score)
	{
	}

	// Token: 0x06000291 RID: 657 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000291")]
	[Address(RVA = "0x234A50", Offset = "0x233A50", VA = "0x10234A50")]
	public void SetComboNum(int combo)
	{
	}

	// Token: 0x06000292 RID: 658 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000292")]
	[Address(RVA = "0x234E00", Offset = "0x233E00", VA = "0x10234E00")]
	public GameScene4()
	{
	}

	// Token: 0x040002A0 RID: 672
	[Token(Token = "0x40002A0")]
	[FieldOffset(Offset = "0x30")]
	public GameObject[] line;

	// Token: 0x040002A1 RID: 673
	[Token(Token = "0x40002A1")]
	[FieldOffset(Offset = "0x34")]
	public GameObject[] decision;

	// Token: 0x040002A2 RID: 674
	[Token(Token = "0x40002A2")]
	[FieldOffset(Offset = "0x38")]
	public GameObject lineListRoot;

	// Token: 0x040002A3 RID: 675
	[Token(Token = "0x40002A3")]
	[FieldOffset(Offset = "0x3C")]
	public GameObject laneListRoot;

	// Token: 0x040002A4 RID: 676
	[Token(Token = "0x40002A4")]
	[FieldOffset(Offset = "0x40")]
	private System.Collections.Generic.List<GameScene4.UILane> uiLanes;

	// Token: 0x040002A5 RID: 677
	[Token(Token = "0x40002A5")]
	[FieldOffset(Offset = "0x44")]
	private System.Collections.Generic.Dictionary<CChip, GameObject> m_VisableChips;

	// Token: 0x040002A6 RID: 678
	[Token(Token = "0x40002A6")]
	[FieldOffset(Offset = "0x48")]
	private System.Collections.Generic.List<CChip> m_FlyDoneChipList;

	// Token: 0x040002A7 RID: 679
	[Token(Token = "0x40002A7")]
	[FieldOffset(Offset = "0x4C")]
	private System.Collections.Generic.Dictionary<EChannel, Queue<GameObject>> m_ObjPool;

	// Token: 0x040002A8 RID: 680
	[Token(Token = "0x40002A8")]
	[FieldOffset(Offset = "0x50")]
	private System.Collections.Generic.List<HitEvent> m_HitSpecialEvent;

	// Token: 0x040002A9 RID: 681
	[Token(Token = "0x40002A9")]
	[FieldOffset(Offset = "0x54")]
	private System.Collections.Generic.List<HitEvent> m_HitEffectEvent;

	// Token: 0x040002AA RID: 682
	[Token(Token = "0x40002AA")]
	[FieldOffset(Offset = "0x58")]
	private float fristHitTime;

	// Token: 0x040002AB RID: 683
	[Token(Token = "0x40002AB")]
	[FieldOffset(Offset = "0x5C")]
	private System.Collections.Generic.Dictionary<int, ParticleSystem> m_Effects;

	// Token: 0x040002AC RID: 684
	[Token(Token = "0x40002AC")]
	[FieldOffset(Offset = "0x60")]
	private System.Collections.Generic.Dictionary<int, CChip> m_FiChip;

	// Token: 0x040002AD RID: 685
	[Token(Token = "0x40002AD")]
	[FieldOffset(Offset = "0x64")]
	public GameObject m_ComboRoot;

	// Token: 0x040002AE RID: 686
	[Token(Token = "0x40002AE")]
	[FieldOffset(Offset = "0x68")]
	public Text m_ComboNumber;

	// Token: 0x040002AF RID: 687
	[Token(Token = "0x40002AF")]
	[FieldOffset(Offset = "0x6C")]
	public Text m_ScoreNumber;

	// Token: 0x040002B0 RID: 688
	[Token(Token = "0x40002B0")]
	[FieldOffset(Offset = "0x70")]
	public Animation m_ComboImg_Anim;

	// Token: 0x040002B1 RID: 689
	[Token(Token = "0x40002B1")]
	[FieldOffset(Offset = "0x74")]
	public Animation m_ComboText_Anim;

	// Token: 0x040002B2 RID: 690
	[Token(Token = "0x40002B2")]
	[FieldOffset(Offset = "0x78")]
	public Animation m_SDLight;

	// Token: 0x040002B3 RID: 691
	[Token(Token = "0x40002B3")]
	[FieldOffset(Offset = "0x7C")]
	public Animation m_BDLight;

	// Token: 0x040002B4 RID: 692
	[Token(Token = "0x40002B4")]
	[FieldOffset(Offset = "0x80")]
	public Text m_HitBDSum;

	// Token: 0x040002B5 RID: 693
	[Token(Token = "0x40002B5")]
	[FieldOffset(Offset = "0x84")]
	public Text m_HitSDSum;

	// Token: 0x040002B6 RID: 694
	[Token(Token = "0x40002B6")]
	[FieldOffset(Offset = "0x88")]
	public Transform m_TopBDTrans;

	// Token: 0x040002B7 RID: 695
	[Token(Token = "0x40002B7")]
	[FieldOffset(Offset = "0x8C")]
	public Transform m_TopSDTrans;

	// Token: 0x040002B8 RID: 696
	[Token(Token = "0x40002B8")]
	[FieldOffset(Offset = "0x90")]
	public Animation m_SDButtonAnim;

	// Token: 0x040002B9 RID: 697
	[Token(Token = "0x40002B9")]
	[FieldOffset(Offset = "0x94")]
	public Animation m_BDButtonAnim;

	// Token: 0x040002BA RID: 698
	[Token(Token = "0x40002BA")]
	[FieldOffset(Offset = "0x98")]
	public Text m_SongTitle;

	// Token: 0x040002BB RID: 699
	[Token(Token = "0x40002BB")]
	[FieldOffset(Offset = "0x9C")]
	private float m_ComboTimer;

	// Token: 0x040002BC RID: 700
	[Token(Token = "0x40002BC")]
	[FieldOffset(Offset = "0xA0")]
	private int m_BDSum;

	// Token: 0x040002BD RID: 701
	[Token(Token = "0x40002BD")]
	[FieldOffset(Offset = "0xA4")]
	private int m_SDSum;

	// Token: 0x02000067 RID: 103
	[Token(Token = "0x2000067")]
	public class UILane
	{
		// Token: 0x06000293 RID: 659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000293")]
		[Address(RVA = "0x2470B0", Offset = "0x2460B0", VA = "0x102470B0")]
		public UILane(Transform lane, float w)
		{
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000294")]
		[Address(RVA = "0x246C80", Offset = "0x245C80", VA = "0x10246C80")]
		public void PlayJudge(Judge d)
		{
		}

		// Token: 0x040002BE RID: 702
		[Token(Token = "0x40002BE")]
		[FieldOffset(Offset = "0x8")]
		public Transform self;

		// Token: 0x040002BF RID: 703
		[Token(Token = "0x40002BF")]
		[FieldOffset(Offset = "0xC")]
		public Transform chipRoot;

		// Token: 0x040002C0 RID: 704
		[Token(Token = "0x40002C0")]
		[FieldOffset(Offset = "0x10")]
		public Animation drumHitAnim;

		// Token: 0x040002C1 RID: 705
		[Token(Token = "0x40002C1")]
		[FieldOffset(Offset = "0x14")]
		public Animation trackLightEffect;

		// Token: 0x040002C2 RID: 706
		[Token(Token = "0x40002C2")]
		[FieldOffset(Offset = "0x18")]
		public ParticleSystem hitLightEffect;

		// Token: 0x040002C3 RID: 707
		[Token(Token = "0x40002C3")]
		[FieldOffset(Offset = "0x1C")]
		private Animation[] m_Judge;
	}
}
