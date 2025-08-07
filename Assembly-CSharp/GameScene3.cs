using System;
using System.Collections.Generic;
using DG.Tweening;
using DTXLite;
using Il2CppDummyDll;
using SpMsh;
using UnityEngine;

// Token: 0x02000062 RID: 98
[Token(Token = "0x2000062")]
public class GameScene3 : BaseGameScene
{
	// Token: 0x06000249 RID: 585 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000249")]
	[Address(RVA = "0x1E40D0", Offset = "0x1E30D0", VA = "0x101E40D0")]
	public static BaseGameScene Create()
	{
		return null;
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600024A")]
	[Address(RVA = "0x1E2ED0", Offset = "0x1E1ED0", VA = "0x101E2ED0")]
	private void Awake()
	{
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600024B")]
	[Address(RVA = "0x1E3D10", Offset = "0x1E2D10", VA = "0x101E3D10", Slot = "19")]
	public override void CreateEffects(System.Collections.Generic.List<CChip> list)
	{
	}

	// Token: 0x0600024C RID: 588 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600024C")]
	[Address(RVA = "0x1E6520", Offset = "0x1E5520", VA = "0x101E6520", Slot = "20")]
	public override void PlayEffect(CChip chip)
	{
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600024D")]
	[Address(RVA = "0x1E6490", Offset = "0x1E5490", VA = "0x101E6490")]
	public void PlayEffect(int id)
	{
	}

	// Token: 0x0600024E RID: 590 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600024E")]
	[Address(RVA = "0x1E34F0", Offset = "0x1E24F0", VA = "0x101E34F0", Slot = "14")]
	public override void CreateChipGameObject(CChip pChip)
	{
	}

	// Token: 0x0600024F RID: 591 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600024F")]
	[Address(RVA = "0x1E5500", Offset = "0x1E4500", VA = "0x101E5500", Slot = "15")]
	public override void MoveChipGameObject(CChip pChip)
	{
	}

	// Token: 0x06000250 RID: 592 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000250")]
	[Address(RVA = "0x1E43B0", Offset = "0x1E33B0", VA = "0x101E43B0", Slot = "16")]
	public override void DestoryChipGameObject(CChip chip)
	{
	}

	// Token: 0x06000251 RID: 593 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000251")]
	[Address(RVA = "0x1E4180", Offset = "0x1E3180", VA = "0x101E4180", Slot = "18")]
	public override void DestoryAllChipsGameObject()
	{
	}

	// Token: 0x06000252 RID: 594 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000252")]
	[Address(RVA = "0x1E68B0", Offset = "0x1E58B0", VA = "0x101E68B0", Slot = "17")]
	public override void ResetAllChipsGameObjectPos()
	{
	}

	// Token: 0x06000253 RID: 595 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000253")]
	[Address(RVA = "0x1E5FC0", Offset = "0x1E4FC0", VA = "0x101E5FC0", Slot = "23")]
	public override void OnHitEvent(EInputDevice type, HitEvent evt)
	{
	}

	// Token: 0x06000254 RID: 596 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000254")]
	[Address(RVA = "0x1E6610", Offset = "0x1E5610", VA = "0x101E6610")]
	private void PlayHitLightEffect(HitEvent evt)
	{
	}

	// Token: 0x06000255 RID: 597 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000255")]
	[Address(RVA = "0x1E7E40", Offset = "0x1E6E40", VA = "0x101E7E40", Slot = "8")]
	public override void _FixedUpdate()
	{
	}

	// Token: 0x06000256 RID: 598 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000256")]
	[Address(RVA = "0x1E8910", Offset = "0x1E7910", VA = "0x101E8910", Slot = "9")]
	public override void _Update()
	{
	}

	// Token: 0x06000257 RID: 599 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000257")]
	[Address(RVA = "0x1E7600", Offset = "0x1E6600", VA = "0x101E7600")]
	private void TouchHoldChangeGameMode()
	{
	}

	// Token: 0x06000258 RID: 600 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000258")]
	[Address(RVA = "0x1E4700", Offset = "0x1E3700", VA = "0x101E4700", Slot = "4")]
	public override void Init(BaseGameLogic logic)
	{
	}

	// Token: 0x06000259 RID: 601 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000259")]
	[Address(RVA = "0x1E32C0", Offset = "0x1E22C0", VA = "0x101E32C0")]
	private void ComeDown()
	{
	}

	// Token: 0x0600025A RID: 602 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600025A")]
	[Address(RVA = "0x1E45D0", Offset = "0x1E35D0", VA = "0x101E45D0", Slot = "21")]
	public override void Flip(bool flip)
	{
	}

	// Token: 0x0600025B RID: 603 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600025B")]
	[Address(RVA = "0x1E5EF0", Offset = "0x1E4EF0", VA = "0x101E5EF0", Slot = "22")]
	public override void OnChangeGameViewMode(GameViewMode mode, bool fever, float duration)
	{
	}

	// Token: 0x0600025C RID: 604 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600025C")]
	[Address(RVA = "0x1E5E20", Offset = "0x1E4E20", VA = "0x101E5E20", Slot = "10")]
	public override void On3D(bool perspective)
	{
	}

	// Token: 0x0600025D RID: 605 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600025D")]
	[Address(RVA = "0x1E6120", Offset = "0x1E5120", VA = "0x101E6120", Slot = "11")]
	public override void OnShowMask()
	{
	}

	// Token: 0x0600025E RID: 606 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600025E")]
	[Address(RVA = "0x1E6AC0", Offset = "0x1E5AC0", VA = "0x101E6AC0")]
	private void SpecialEffect1()
	{
	}

	// Token: 0x0600025F RID: 607 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600025F")]
	[Address(RVA = "0x1E6B30", Offset = "0x1E5B30", VA = "0x101E6B30")]
	private void SpecialEffect2()
	{
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000260")]
	[Address(RVA = "0x1E6A40", Offset = "0x1E5A40", VA = "0x101E6A40", Slot = "5")]
	public override void Show()
	{
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000261")]
	[Address(RVA = "0x1E4640", Offset = "0x1E3640", VA = "0x101E4640", Slot = "6")]
	public override void Hide()
	{
	}

	// Token: 0x06000262 RID: 610 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000262")]
	[Address(RVA = "0x1E4540", Offset = "0x1E3540", VA = "0x101E4540", Slot = "7")]
	public override void Destroy()
	{
	}

	// Token: 0x06000263 RID: 611 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000263")]
	[Address(RVA = "0x1E6220", Offset = "0x1E5220", VA = "0x101E6220")]
	private void PadsAndChipsLookatCamera()
	{
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000264")]
	[Address(RVA = "0x1E6BE0", Offset = "0x1E5BE0", VA = "0x101E6BE0")]
	private void SwitchCameraFOV(GameScene3.CameraPosition type, float duration)
	{
	}

	// Token: 0x06000265 RID: 613 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000265")]
	[Address(RVA = "0x1E7A40", Offset = "0x1E6A40", VA = "0x101E7A40")]
	public void TouchPad(string lane, string fore)
	{
	}

	// Token: 0x06000266 RID: 614 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000266")]
	[Address(RVA = "0x1E8B10", Offset = "0x1E7B10", VA = "0x101E8B10")]
	public GameScene3()
	{
	}

	// Token: 0x0400025F RID: 607
	[Token(Token = "0x400025F")]
	[FieldOffset(Offset = "0x30")]
	public Camera m_Camera1;

	// Token: 0x04000260 RID: 608
	[Token(Token = "0x4000260")]
	[FieldOffset(Offset = "0x34")]
	public Camera m_Camera2;

	// Token: 0x04000261 RID: 609
	[Token(Token = "0x4000261")]
	[FieldOffset(Offset = "0x38")]
	public Animation m_CameraAnim1;

	// Token: 0x04000262 RID: 610
	[Token(Token = "0x4000262")]
	[FieldOffset(Offset = "0x3C")]
	public Animation m_CameraAnim2;

	// Token: 0x04000263 RID: 611
	[Token(Token = "0x4000263")]
	[FieldOffset(Offset = "0x40")]
	public GameObject[] line;

	// Token: 0x04000264 RID: 612
	[Token(Token = "0x4000264")]
	[FieldOffset(Offset = "0x44")]
	public SineLine[] verticalLines;

	// Token: 0x04000265 RID: 613
	[Token(Token = "0x4000265")]
	[FieldOffset(Offset = "0x48")]
	public GameObject VLineRoot;

	// Token: 0x04000266 RID: 614
	[Token(Token = "0x4000266")]
	[FieldOffset(Offset = "0x4C")]
	public GameObject lineListRoot;

	// Token: 0x04000267 RID: 615
	[Token(Token = "0x4000267")]
	[FieldOffset(Offset = "0x50")]
	public GameObject laneListRoot;

	// Token: 0x04000268 RID: 616
	[Token(Token = "0x4000268")]
	[FieldOffset(Offset = "0x54")]
	private System.Collections.Generic.List<GameScene3.UILane> uiLanes;

	// Token: 0x04000269 RID: 617
	[Token(Token = "0x4000269")]
	[FieldOffset(Offset = "0x58")]
	private System.Collections.Generic.Dictionary<CChip, GameObject> m_VisableChips;

	// Token: 0x0400026A RID: 618
	[Token(Token = "0x400026A")]
	[FieldOffset(Offset = "0x5C")]
	private System.Collections.Generic.Dictionary<EChannel, Queue<GameObject>> m_ObjPool;

	// Token: 0x0400026B RID: 619
	[Token(Token = "0x400026B")]
	[FieldOffset(Offset = "0x60")]
	private float m_BarLineWidth;

	// Token: 0x0400026C RID: 620
	[Token(Token = "0x400026C")]
	[FieldOffset(Offset = "0x64")]
	private int m_Flip;

	// Token: 0x0400026D RID: 621
	[Token(Token = "0x400026D")]
	[FieldOffset(Offset = "0x68")]
	private System.Collections.Generic.List<HitEvent> m_HitSpecialEvent;

	// Token: 0x0400026E RID: 622
	[Token(Token = "0x400026E")]
	[FieldOffset(Offset = "0x6C")]
	private float fristHitTime;

	// Token: 0x0400026F RID: 623
	[Token(Token = "0x400026F")]
	[FieldOffset(Offset = "0x70")]
	private Vector3 m_Pos1;

	// Token: 0x04000270 RID: 624
	[Token(Token = "0x4000270")]
	[FieldOffset(Offset = "0x7C")]
	private Vector3 m_Rot1;

	// Token: 0x04000271 RID: 625
	[Token(Token = "0x4000271")]
	[FieldOffset(Offset = "0x88")]
	private Vector3 m_Pos2;

	// Token: 0x04000272 RID: 626
	[Token(Token = "0x4000272")]
	[FieldOffset(Offset = "0x94")]
	private Vector3 m_Rot2;

	// Token: 0x04000273 RID: 627
	[Token(Token = "0x4000273")]
	[FieldOffset(Offset = "0xA0")]
	private Vector3 m_Pos3;

	// Token: 0x04000274 RID: 628
	[Token(Token = "0x4000274")]
	[FieldOffset(Offset = "0xAC")]
	private Vector3 m_Rot3;

	// Token: 0x04000275 RID: 629
	[Token(Token = "0x4000275")]
	[FieldOffset(Offset = "0xB8")]
	private Vector3 m_Pos4;

	// Token: 0x04000276 RID: 630
	[Token(Token = "0x4000276")]
	[FieldOffset(Offset = "0xC4")]
	private Vector3 m_Rot4;

	// Token: 0x04000277 RID: 631
	[Token(Token = "0x4000277")]
	[FieldOffset(Offset = "0xD0")]
	private Vector3 m_Pos5;

	// Token: 0x04000278 RID: 632
	[Token(Token = "0x4000278")]
	[FieldOffset(Offset = "0xDC")]
	private Vector3 m_Rot5;

	// Token: 0x04000279 RID: 633
	[Token(Token = "0x4000279")]
	[FieldOffset(Offset = "0xE8")]
	private Vector3 m_Cam2_1;

	// Token: 0x0400027A RID: 634
	[Token(Token = "0x400027A")]
	[FieldOffset(Offset = "0xF4")]
	private Vector3 m_Cam2_2;

	// Token: 0x0400027B RID: 635
	[Token(Token = "0x400027B")]
	[FieldOffset(Offset = "0x100")]
	private float m_Fov1;

	// Token: 0x0400027C RID: 636
	[Token(Token = "0x400027C")]
	[FieldOffset(Offset = "0x104")]
	private float m_Fov3;

	// Token: 0x0400027D RID: 637
	[Token(Token = "0x400027D")]
	[FieldOffset(Offset = "0x108")]
	public Transform m_EffectRoot;

	// Token: 0x0400027E RID: 638
	[Token(Token = "0x400027E")]
	[FieldOffset(Offset = "0x10C")]
	private System.Collections.Generic.Dictionary<int, ParticleSystem> m_Effects;

	// Token: 0x0400027F RID: 639
	[Token(Token = "0x400027F")]
	[FieldOffset(Offset = "0x110")]
	private System.Collections.Generic.Dictionary<int, CChip> m_FiChip;

	// Token: 0x04000280 RID: 640
	[Token(Token = "0x4000280")]
	[FieldOffset(Offset = "0x114")]
	private System.Collections.Generic.Dictionary<ELane, float> m_LanePosition;

	// Token: 0x04000281 RID: 641
	[Token(Token = "0x4000281")]
	[FieldOffset(Offset = "0x118")]
	public Spl m_Spline;

	// Token: 0x04000282 RID: 642
	[Token(Token = "0x4000282")]
	[FieldOffset(Offset = "0x11C")]
	public SpCtrl m_SplineCtrl;

	// Token: 0x04000283 RID: 643
	[Token(Token = "0x4000283")]
	[FieldOffset(Offset = "0x120")]
	public SplineMeshTiling m_Mask;

	// Token: 0x04000284 RID: 644
	[Token(Token = "0x4000284")]
	[FieldOffset(Offset = "0x124")]
	public GameObject m_MaskObj;

	// Token: 0x04000285 RID: 645
	[Token(Token = "0x4000285")]
	[FieldOffset(Offset = "0x128")]
	public SpriteRenderer m_MaskOld;

	// Token: 0x04000286 RID: 646
	[Token(Token = "0x4000286")]
	private const int Step = 170;

	// Token: 0x04000287 RID: 647
	[Token(Token = "0x4000287")]
	[FieldOffset(Offset = "0x12C")]
	private CurveSample[] samples;

	// Token: 0x04000288 RID: 648
	[Token(Token = "0x4000288")]
	[FieldOffset(Offset = "0x130")]
	private Vector2 m_OrigHoldPos;

	// Token: 0x04000289 RID: 649
	[Token(Token = "0x4000289")]
	[FieldOffset(Offset = "0x138")]
	private float m_OrigCameraScale;

	// Token: 0x0400028A RID: 650
	[Token(Token = "0x400028A")]
	[FieldOffset(Offset = "0x13C")]
	private float m_CameraScale;

	// Token: 0x0400028B RID: 651
	[Token(Token = "0x400028B")]
	[FieldOffset(Offset = "0x140")]
	private float m_HoldTimer;

	// Token: 0x0400028C RID: 652
	[Token(Token = "0x400028C")]
	[FieldOffset(Offset = "0x144")]
	private Tweener m_Cam1Move;

	// Token: 0x0400028D RID: 653
	[Token(Token = "0x400028D")]
	[FieldOffset(Offset = "0x148")]
	private Tweener m_Cam2Move;

	// Token: 0x0400028E RID: 654
	[Token(Token = "0x400028E")]
	[FieldOffset(Offset = "0x14C")]
	private Tweener m_Cam1Rot;

	// Token: 0x0400028F RID: 655
	[Token(Token = "0x400028F")]
	[FieldOffset(Offset = "0x150")]
	private Tweener m_Cam1Fov;

	// Token: 0x02000063 RID: 99
	[Token(Token = "0x2000063")]
	public enum CameraPosition
	{
		// Token: 0x04000291 RID: 657
		[Token(Token = "0x4000291")]
		Default,
		// Token: 0x04000292 RID: 658
		[Token(Token = "0x4000292")]
		Flip,
		// Token: 0x04000293 RID: 659
		[Token(Token = "0x4000293")]
		TouchScreen,
		// Token: 0x04000294 RID: 660
		[Token(Token = "0x4000294")]
		Mix,
		// Token: 0x04000295 RID: 661
		[Token(Token = "0x4000295")]
		Fever
	}

	// Token: 0x02000064 RID: 100
	[Token(Token = "0x2000064")]
	public class UILane
	{
		// Token: 0x06000276 RID: 630 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000276")]
		[Address(RVA = "0x247380", Offset = "0x246380", VA = "0x10247380")]
		public UILane(Transform lane, float w)
		{
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000277")]
		[Address(RVA = "0x246C80", Offset = "0x245C80", VA = "0x10246C80")]
		public void PlayJudge(Judge d)
		{
		}

		// Token: 0x04000296 RID: 662
		[Token(Token = "0x4000296")]
		[FieldOffset(Offset = "0x8")]
		public Transform self;

		// Token: 0x04000297 RID: 663
		[Token(Token = "0x4000297")]
		[FieldOffset(Offset = "0xC")]
		public Transform drum;

		// Token: 0x04000298 RID: 664
		[Token(Token = "0x4000298")]
		[FieldOffset(Offset = "0x10")]
		public Animation drumHitAnim;

		// Token: 0x04000299 RID: 665
		[Token(Token = "0x4000299")]
		[FieldOffset(Offset = "0x14")]
		public Animation trackLightEffect;

		// Token: 0x0400029A RID: 666
		[Token(Token = "0x400029A")]
		[FieldOffset(Offset = "0x18")]
		public ParticleSystem hitLightEffect;

		// Token: 0x0400029B RID: 667
		[Token(Token = "0x400029B")]
		[FieldOffset(Offset = "0x1C")]
		private Animation[] m_Judge;
	}
}
