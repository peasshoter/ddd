using System;
using System.Collections.Generic;
using DTXLite;
using Il2CppDummyDll;
using SpMsh;
using UnityEngine;

// Token: 0x0200005D RID: 93
[Token(Token = "0x200005D")]
public class GameScene1 : BaseGameScene
{
	// Token: 0x0600021A RID: 538 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x600021A")]
	[Address(RVA = "0x1DE080", Offset = "0x1DD080", VA = "0x101DE080")]
	public static BaseGameScene Create()
	{
		return null;
	}

	// Token: 0x0600021B RID: 539 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600021B")]
	[Address(RVA = "0x1DD0F0", Offset = "0x1DC0F0", VA = "0x101DD0F0")]
	private void Awake()
	{
	}

	// Token: 0x0600021C RID: 540 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600021C")]
	[Address(RVA = "0x1E02D0", Offset = "0x1DF2D0", VA = "0x101E02D0")]
	private void Start()
	{
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600021D")]
	[Address(RVA = "0x1DDCC0", Offset = "0x1DCCC0", VA = "0x101DDCC0", Slot = "19")]
	public override void CreateEffects(System.Collections.Generic.List<CChip> list)
	{
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600021E")]
	[Address(RVA = "0x1DFB30", Offset = "0x1DEB30", VA = "0x101DFB30", Slot = "20")]
	public override void PlayEffect(CChip chip)
	{
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600021F")]
	[Address(RVA = "0x1DFC20", Offset = "0x1DEC20", VA = "0x101DFC20")]
	public void PlayEffect(int id)
	{
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000220")]
	[Address(RVA = "0x1DD4C0", Offset = "0x1DC4C0", VA = "0x101DD4C0", Slot = "14")]
	public override void CreateChipGameObject(CChip pChip)
	{
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000221")]
	[Address(RVA = "0x1DF0F0", Offset = "0x1DE0F0", VA = "0x101DF0F0", Slot = "15")]
	public override void MoveChipGameObject(CChip pChip)
	{
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000222")]
	[Address(RVA = "0x1DE360", Offset = "0x1DD360", VA = "0x101DE360", Slot = "16")]
	public override void DestoryChipGameObject(CChip chip)
	{
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000223")]
	[Address(RVA = "0x1DE130", Offset = "0x1DD130", VA = "0x101DE130", Slot = "18")]
	public override void DestoryAllChipsGameObject()
	{
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000224")]
	[Address(RVA = "0x1DFFA0", Offset = "0x1DEFA0", VA = "0x101DFFA0", Slot = "17")]
	public override void ResetAllChipsGameObjectPos()
	{
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000225")]
	[Address(RVA = "0x1DF760", Offset = "0x1DE760", VA = "0x101DF760", Slot = "23")]
	public override void OnHitEvent(EInputDevice type, HitEvent evt)
	{
	}

	// Token: 0x06000226 RID: 550 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000226")]
	[Address(RVA = "0x1DFCB0", Offset = "0x1DECB0", VA = "0x101DFCB0")]
	private void PlayHitLightEffect(HitEvent evt)
	{
	}

	// Token: 0x06000227 RID: 551 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000227")]
	[Address(RVA = "0x1E0B50", Offset = "0x1DFB50", VA = "0x101E0B50", Slot = "8")]
	public override void _FixedUpdate()
	{
	}

	// Token: 0x06000228 RID: 552 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000228")]
	[Address(RVA = "0x1E0EA0", Offset = "0x1DFEA0", VA = "0x101E0EA0", Slot = "9")]
	public override void _Update()
	{
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000229")]
	[Address(RVA = "0x1E03D0", Offset = "0x1DF3D0", VA = "0x101E03D0")]
	private void TouchHoldChangeGameMode()
	{
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600022A")]
	[Address(RVA = "0x1DE600", Offset = "0x1DD600", VA = "0x101DE600", Slot = "4")]
	public override void Init(BaseGameLogic logic)
	{
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600022B")]
	[Address(RVA = "0x1E01B0", Offset = "0x1DF1B0", VA = "0x101E01B0")]
	private void SpecialEffect1()
	{
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600022C")]
	[Address(RVA = "0x1E0220", Offset = "0x1DF220", VA = "0x101E0220")]
	private void SpecialEffect2()
	{
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600022D")]
	[Address(RVA = "0x1E0130", Offset = "0x1DF130", VA = "0x101E0130", Slot = "5")]
	public override void Show()
	{
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600022E")]
	[Address(RVA = "0x1DE580", Offset = "0x1DD580", VA = "0x101DE580", Slot = "6")]
	public override void Hide()
	{
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600022F")]
	[Address(RVA = "0x1DE4F0", Offset = "0x1DD4F0", VA = "0x101DE4F0", Slot = "7")]
	public override void Destroy()
	{
	}

	// Token: 0x06000230 RID: 560 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000230")]
	[Address(RVA = "0x1DF8C0", Offset = "0x1DE8C0", VA = "0x101DF8C0")]
	private void PadsAndChipsLookatCamera()
	{
	}

	// Token: 0x06000231 RID: 561 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000231")]
	[Address(RVA = "0x1E0810", Offset = "0x1DF810", VA = "0x101E0810")]
	public void TouchPad(string lane, string fore)
	{
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000232")]
	[Address(RVA = "0x1E1090", Offset = "0x1E0090", VA = "0x101E1090")]
	public GameScene1()
	{
	}

	// Token: 0x04000226 RID: 550
	[Token(Token = "0x4000226")]
	[FieldOffset(Offset = "0x30")]
	public Camera m_Camera1;

	// Token: 0x04000227 RID: 551
	[Token(Token = "0x4000227")]
	[FieldOffset(Offset = "0x34")]
	public Animation m_CameraAnim1;

	// Token: 0x04000228 RID: 552
	[Token(Token = "0x4000228")]
	[FieldOffset(Offset = "0x38")]
	private int Step;

	// Token: 0x04000229 RID: 553
	[Token(Token = "0x4000229")]
	[FieldOffset(Offset = "0x3C")]
	public Spl m_Spline;

	// Token: 0x0400022A RID: 554
	[Token(Token = "0x400022A")]
	[FieldOffset(Offset = "0x40")]
	public SineLine[] m_SineLines;

	// Token: 0x0400022B RID: 555
	[Token(Token = "0x400022B")]
	[FieldOffset(Offset = "0x44")]
	private CurveSample[] samples;

	// Token: 0x0400022C RID: 556
	[Token(Token = "0x400022C")]
	[FieldOffset(Offset = "0x48")]
	public Transform lineListRoot;

	// Token: 0x0400022D RID: 557
	[Token(Token = "0x400022D")]
	[FieldOffset(Offset = "0x4C")]
	public Transform laneListRoot;

	// Token: 0x0400022E RID: 558
	[Token(Token = "0x400022E")]
	[FieldOffset(Offset = "0x50")]
	public Transform judgeTextRoot;

	// Token: 0x0400022F RID: 559
	[Token(Token = "0x400022F")]
	[FieldOffset(Offset = "0x54")]
	private System.Collections.Generic.List<GameScene1.UILane> uiLanes;

	// Token: 0x04000230 RID: 560
	[Token(Token = "0x4000230")]
	[FieldOffset(Offset = "0x58")]
	private System.Collections.Generic.Dictionary<CChip, GameObject> m_VisableChips;

	// Token: 0x04000231 RID: 561
	[Token(Token = "0x4000231")]
	[FieldOffset(Offset = "0x5C")]
	private System.Collections.Generic.Dictionary<EChannel, Queue<GameObject>> m_ObjPool;

	// Token: 0x04000232 RID: 562
	[Token(Token = "0x4000232")]
	[FieldOffset(Offset = "0x60")]
	private System.Collections.Generic.Dictionary<ELane, System.Collections.Generic.List<Animation>> m_JudgeAnims;

	// Token: 0x04000233 RID: 563
	[Token(Token = "0x4000233")]
	[FieldOffset(Offset = "0x64")]
	private int m_Flip;

	// Token: 0x04000234 RID: 564
	[Token(Token = "0x4000234")]
	[FieldOffset(Offset = "0x68")]
	private System.Collections.Generic.List<HitEvent> m_HitSpecialEvent;

	// Token: 0x04000235 RID: 565
	[Token(Token = "0x4000235")]
	[FieldOffset(Offset = "0x6C")]
	private float fristHitTime;

	// Token: 0x04000236 RID: 566
	[Token(Token = "0x4000236")]
	[FieldOffset(Offset = "0x70")]
	private Vector3 m_Pos1;

	// Token: 0x04000237 RID: 567
	[Token(Token = "0x4000237")]
	[FieldOffset(Offset = "0x7C")]
	private Vector3 m_Rot1;

	// Token: 0x04000238 RID: 568
	[Token(Token = "0x4000238")]
	[FieldOffset(Offset = "0x88")]
	private Vector3 m_Pos3;

	// Token: 0x04000239 RID: 569
	[Token(Token = "0x4000239")]
	[FieldOffset(Offset = "0x94")]
	private Vector3 m_Rot3;

	// Token: 0x0400023A RID: 570
	[Token(Token = "0x400023A")]
	[FieldOffset(Offset = "0xA0")]
	private float m_Fov1;

	// Token: 0x0400023B RID: 571
	[Token(Token = "0x400023B")]
	[FieldOffset(Offset = "0xA4")]
	private float m_Fov3;

	// Token: 0x0400023C RID: 572
	[Token(Token = "0x400023C")]
	[FieldOffset(Offset = "0xA8")]
	private System.Collections.Generic.Dictionary<int, ParticleSystem> m_Effects;

	// Token: 0x0400023D RID: 573
	[Token(Token = "0x400023D")]
	[FieldOffset(Offset = "0xAC")]
	private System.Collections.Generic.Dictionary<int, CChip> m_FiChip;

	// Token: 0x0400023E RID: 574
	[Token(Token = "0x400023E")]
	[FieldOffset(Offset = "0xB0")]
	private System.Collections.Generic.Dictionary<ELane, float> m_LanePosition;

	// Token: 0x0400023F RID: 575
	[Token(Token = "0x400023F")]
	[FieldOffset(Offset = "0xB4")]
	public Transform m_EffectRoot;

	// Token: 0x04000240 RID: 576
	[Token(Token = "0x4000240")]
	[FieldOffset(Offset = "0xB8")]
	public GameObject m_BarLine;

	// Token: 0x04000241 RID: 577
	[Token(Token = "0x4000241")]
	[FieldOffset(Offset = "0xBC")]
	private Vector2 m_OrigHoldPos;

	// Token: 0x04000242 RID: 578
	[Token(Token = "0x4000242")]
	[FieldOffset(Offset = "0xC4")]
	private float m_OrigCameraScale;

	// Token: 0x04000243 RID: 579
	[Token(Token = "0x4000243")]
	[FieldOffset(Offset = "0xC8")]
	private float m_CameraScale;

	// Token: 0x04000244 RID: 580
	[Token(Token = "0x4000244")]
	[FieldOffset(Offset = "0xCC")]
	private float m_HoldTimer;

	// Token: 0x0200005E RID: 94
	[Token(Token = "0x200005E")]
	public class UILane
	{
		// Token: 0x06000233 RID: 563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000233")]
		[Address(RVA = "0x1EC0C0", Offset = "0x1EB0C0", VA = "0x101EC0C0")]
		public UILane(Transform lane, float w)
		{
		}

		// Token: 0x04000245 RID: 581
		[Token(Token = "0x4000245")]
		[FieldOffset(Offset = "0x8")]
		public Transform self;

		// Token: 0x04000246 RID: 582
		[Token(Token = "0x4000246")]
		[FieldOffset(Offset = "0xC")]
		public Transform drum;

		// Token: 0x04000247 RID: 583
		[Token(Token = "0x4000247")]
		[FieldOffset(Offset = "0x10")]
		public Animation drumHitAnim;

		// Token: 0x04000248 RID: 584
		[Token(Token = "0x4000248")]
		[FieldOffset(Offset = "0x14")]
		public Animation trackLightEffect;

		// Token: 0x04000249 RID: 585
		[Token(Token = "0x4000249")]
		[FieldOffset(Offset = "0x18")]
		public ParticleSystem hitLightEffect;
	}
}
