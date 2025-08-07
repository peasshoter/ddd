using System;
using System.Collections.Generic;
using DTXLite;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x02000068 RID: 104
[Token(Token = "0x2000068")]
public class GameScene5 : BaseGameScene
{
	// Token: 0x06000295 RID: 661 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x6000295")]
	[Address(RVA = "0x235110", Offset = "0x234110", VA = "0x10235110")]
	public static BaseGameScene Create()
	{
		return null;
	}

	// Token: 0x06000296 RID: 662 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000296")]
	[Address(RVA = "0x2350B0", Offset = "0x2340B0", VA = "0x102350B0", Slot = "19")]
	public override void CreateEffects(System.Collections.Generic.List<CChip> FillInList)
	{
	}

	// Token: 0x06000297 RID: 663 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000297")]
	[Address(RVA = "0x235050", Offset = "0x234050", VA = "0x10235050", Slot = "14")]
	public override void CreateChipGameObject(CChip pChip)
	{
	}

	// Token: 0x06000298 RID: 664 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000298")]
	[Address(RVA = "0x235E30", Offset = "0x234E30", VA = "0x10235E30", Slot = "15")]
	public override void MoveChipGameObject(CChip pChip)
	{
	}

	// Token: 0x06000299 RID: 665 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000299")]
	[Address(RVA = "0x235220", Offset = "0x234220", VA = "0x10235220", Slot = "16")]
	public override void DestoryChipGameObject(CChip chip)
	{
	}

	// Token: 0x0600029A RID: 666 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600029A")]
	[Address(RVA = "0x2351C0", Offset = "0x2341C0", VA = "0x102351C0", Slot = "18")]
	public override void DestoryAllChipsGameObject()
	{
	}

	// Token: 0x0600029B RID: 667 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600029B")]
	[Address(RVA = "0x236080", Offset = "0x235080", VA = "0x10236080", Slot = "17")]
	public override void ResetAllChipsGameObjectPos()
	{
	}

	// Token: 0x0600029C RID: 668 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600029C")]
	[Address(RVA = "0x235EE0", Offset = "0x234EE0", VA = "0x10235EE0", Slot = "23")]
	public override void OnHitEvent(EInputDevice type, HitEvent evt)
	{
	}

	// Token: 0x0600029D RID: 669 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600029D")]
	[Address(RVA = "0x235300", Offset = "0x234300", VA = "0x10235300", Slot = "4")]
	public override void Init(BaseGameLogic logic)
	{
	}

	// Token: 0x0600029E RID: 670 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600029E")]
	[Address(RVA = "0x2360E0", Offset = "0x2350E0", VA = "0x102360E0", Slot = "5")]
	public override void Show()
	{
	}

	// Token: 0x0600029F RID: 671 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600029F")]
	[Address(RVA = "0x233DB0", Offset = "0x232DB0", VA = "0x10233DB0", Slot = "6")]
	public override void Hide()
	{
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002A0")]
	[Address(RVA = "0x235E90", Offset = "0x234E90", VA = "0x10235E90", Slot = "22")]
	public override void OnChangeGameViewMode(GameViewMode mode, bool fever, float duration)
	{
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002A1")]
	[Address(RVA = "0x236120", Offset = "0x235120", VA = "0x10236120")]
	private void SwitchCameraFOV(int type)
	{
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002A2")]
	[Address(RVA = "0x235000", Offset = "0x234000", VA = "0x10235000")]
	private void Awake()
	{
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002A3")]
	[Address(RVA = "0x235280", Offset = "0x234280", VA = "0x10235280", Slot = "7")]
	public override void Destroy()
	{
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002A4")]
	[Address(RVA = "0x235FB0", Offset = "0x234FB0", VA = "0x10235FB0")]
	public void OnOtherHitEvent(int hit, int idx, int pad, int dec, int combo, int score, float time)
	{
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002A5")]
	[Address(RVA = "0x2362B0", Offset = "0x2352B0", VA = "0x102362B0", Slot = "8")]
	public override void _FixedUpdate()
	{
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002A6")]
	[Address(RVA = "0x236510", Offset = "0x235510", VA = "0x10236510")]
	public GameScene5()
	{
	}

	// Token: 0x040002C4 RID: 708
	[Token(Token = "0x40002C4")]
	[FieldOffset(Offset = "0x30")]
	public Animation m_CameraAnim;

	// Token: 0x040002C5 RID: 709
	[Token(Token = "0x40002C5")]
	[FieldOffset(Offset = "0x34")]
	public Camera m_Camera;

	// Token: 0x040002C6 RID: 710
	[Token(Token = "0x40002C6")]
	[FieldOffset(Offset = "0x38")]
	public Transform m_TrackLeft;

	// Token: 0x040002C7 RID: 711
	[Token(Token = "0x40002C7")]
	[FieldOffset(Offset = "0x3C")]
	public Transform m_TrackRight;

	// Token: 0x040002C8 RID: 712
	[Token(Token = "0x40002C8")]
	[FieldOffset(Offset = "0x40")]
	private GameScene5.Track[] m_Tracks;

	// Token: 0x040002C9 RID: 713
	[Token(Token = "0x40002C9")]
	[FieldOffset(Offset = "0x44")]
	private Vector3 m_Cam2_1;

	// Token: 0x040002CA RID: 714
	[Token(Token = "0x40002CA")]
	[FieldOffset(Offset = "0x50")]
	private Vector3 m_Cam2_2;

	// Token: 0x040002CB RID: 715
	[Token(Token = "0x40002CB")]
	[FieldOffset(Offset = "0x5C")]
	private System.Collections.Generic.List<HitEvent> m_OtherHitEvent;

	// Token: 0x02000069 RID: 105
	[Token(Token = "0x2000069")]
	public class Track
	{
		// Token: 0x060002A7 RID: 679 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A7")]
		[Address(RVA = "0x245D20", Offset = "0x244D20", VA = "0x10245D20")]
		public Track(BaseGameLogic logic, Transform root, System.Collections.Generic.List<ELane> oLanes, float[] laneW, GameObject[] nTemp)
		{
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A8")]
		[Address(RVA = "0x245AB0", Offset = "0x244AB0", VA = "0x10245AB0")]
		public void _FixedUpdate()
		{
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A9")]
		[Address(RVA = "0x244960", Offset = "0x243960", VA = "0x10244960")]
		public void CreateEffects(System.Collections.Generic.List<CChip> FillInList)
		{
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AA")]
		[Address(RVA = "0x244530", Offset = "0x243530", VA = "0x10244530")]
		public void CreateChipGameObject(CChip pChip)
		{
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AB")]
		[Address(RVA = "0x244D00", Offset = "0x243D00", VA = "0x10244D00")]
		public void DestoryChipGameObject(CChip chip)
		{
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AC")]
		[Address(RVA = "0x244AE0", Offset = "0x243AE0", VA = "0x10244AE0")]
		public void DestoryAllChipsGameObject()
		{
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AD")]
		[Address(RVA = "0x2451E0", Offset = "0x2441E0", VA = "0x102451E0")]
		public void MoveChipGameObject(CChip pChip)
		{
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AE")]
		[Address(RVA = "0x245730", Offset = "0x244730", VA = "0x10245730")]
		public void ResetAllChipsGameObjectPos()
		{
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002AF")]
		[Address(RVA = "0x244E60", Offset = "0x243E60", VA = "0x10244E60")]
		private GameObject GetObjFromPool(EChannel chan, float m_BarLineWidth)
		{
			return null;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B0")]
		[Address(RVA = "0x244470", Offset = "0x243470", VA = "0x10244470")]
		public void AddHitEvent(HitEvent evt)
		{
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B1")]
		[Address(RVA = "0x2452C0", Offset = "0x2442C0", VA = "0x102452C0")]
		public void PlayLaneEffect(HitEvent evt)
		{
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B2")]
		[Address(RVA = "0x2458C0", Offset = "0x2448C0", VA = "0x102458C0")]
		public void SpecialEffect1()
		{
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B3")]
		[Address(RVA = "0x245A30", Offset = "0x244A30", VA = "0x10245A30")]
		public void SpecialEffect2()
		{
		}

		// Token: 0x040002CC RID: 716
		[Token(Token = "0x40002CC")]
		[FieldOffset(Offset = "0x8")]
		public BaseGameLogic m_Logic;

		// Token: 0x040002CD RID: 717
		[Token(Token = "0x40002CD")]
		[FieldOffset(Offset = "0xC")]
		private readonly Transform laneRoot;

		// Token: 0x040002CE RID: 718
		[Token(Token = "0x40002CE")]
		[FieldOffset(Offset = "0x10")]
		private readonly Transform linesRoot;

		// Token: 0x040002CF RID: 719
		[Token(Token = "0x40002CF")]
		[FieldOffset(Offset = "0x14")]
		private readonly SpriteRenderer mask;

		// Token: 0x040002D0 RID: 720
		[Token(Token = "0x40002D0")]
		[FieldOffset(Offset = "0x18")]
		private readonly Transform lineListRoot;

		// Token: 0x040002D1 RID: 721
		[Token(Token = "0x40002D1")]
		[FieldOffset(Offset = "0x1C")]
		private readonly Transform effectRoot;

		// Token: 0x040002D2 RID: 722
		[Token(Token = "0x40002D2")]
		[FieldOffset(Offset = "0x20")]
		private readonly SpriteRenderer judgeLine;

		// Token: 0x040002D3 RID: 723
		[Token(Token = "0x40002D3")]
		[FieldOffset(Offset = "0x24")]
		private readonly GameObject barLineTemp;

		// Token: 0x040002D4 RID: 724
		[Token(Token = "0x40002D4")]
		[FieldOffset(Offset = "0x28")]
		private readonly GameObject beatLineTemp;

		// Token: 0x040002D5 RID: 725
		[Token(Token = "0x40002D5")]
		[FieldOffset(Offset = "0x2C")]
		private readonly GameObject[] noteTemp;

		// Token: 0x040002D6 RID: 726
		[Token(Token = "0x40002D6")]
		[FieldOffset(Offset = "0x30")]
		private readonly System.Collections.Generic.Dictionary<int, CChip> m_FiChip;

		// Token: 0x040002D7 RID: 727
		[Token(Token = "0x40002D7")]
		[FieldOffset(Offset = "0x34")]
		private readonly System.Collections.Generic.Dictionary<int, ParticleSystem> m_Effects;

		// Token: 0x040002D8 RID: 728
		[Token(Token = "0x40002D8")]
		[FieldOffset(Offset = "0x38")]
		private readonly System.Collections.Generic.Dictionary<CChip, GameObject> m_VisableChips;

		// Token: 0x040002D9 RID: 729
		[Token(Token = "0x40002D9")]
		[FieldOffset(Offset = "0x3C")]
		private readonly System.Collections.Generic.Dictionary<EChannel, Queue<GameObject>> m_ObjPool;

		// Token: 0x040002DA RID: 730
		[Token(Token = "0x40002DA")]
		[FieldOffset(Offset = "0x40")]
		private readonly System.Collections.Generic.List<GameScene5.UILane> uiLanes;

		// Token: 0x040002DB RID: 731
		[Token(Token = "0x40002DB")]
		[FieldOffset(Offset = "0x44")]
		private readonly System.Collections.Generic.List<ELane> openLanes;

		// Token: 0x040002DC RID: 732
		[Token(Token = "0x40002DC")]
		[FieldOffset(Offset = "0x48")]
		private readonly System.Collections.Generic.List<SpriteRenderer> vertLine;

		// Token: 0x040002DD RID: 733
		[Token(Token = "0x40002DD")]
		[FieldOffset(Offset = "0x4C")]
		private readonly System.Collections.Generic.List<HitEvent> m_HitSpecialEvent;

		// Token: 0x040002DE RID: 734
		[Token(Token = "0x40002DE")]
		[FieldOffset(Offset = "0x50")]
		public readonly float barLineWidth;

		// Token: 0x040002DF RID: 735
		[Token(Token = "0x40002DF")]
		[FieldOffset(Offset = "0x54")]
		private float fristHitTime;
	}

	// Token: 0x0200006A RID: 106
	[Token(Token = "0x200006A")]
	public class UILane
	{
		// Token: 0x060002B4 RID: 692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B4")]
		[Address(RVA = "0x246CE0", Offset = "0x245CE0", VA = "0x10246CE0")]
		public UILane(Transform lane, float w)
		{
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B5")]
		[Address(RVA = "0x246C20", Offset = "0x245C20", VA = "0x10246C20")]
		public void PlayJudge(Judge d)
		{
		}

		// Token: 0x040002E0 RID: 736
		[Token(Token = "0x40002E0")]
		[FieldOffset(Offset = "0x8")]
		public Transform self;

		// Token: 0x040002E1 RID: 737
		[Token(Token = "0x40002E1")]
		[FieldOffset(Offset = "0xC")]
		public Transform chipRoot;

		// Token: 0x040002E2 RID: 738
		[Token(Token = "0x40002E2")]
		[FieldOffset(Offset = "0x10")]
		public Transform drum;

		// Token: 0x040002E3 RID: 739
		[Token(Token = "0x40002E3")]
		[FieldOffset(Offset = "0x14")]
		public Animation drumHitAnim;

		// Token: 0x040002E4 RID: 740
		[Token(Token = "0x40002E4")]
		[FieldOffset(Offset = "0x18")]
		public Animation trackLightEffect;

		// Token: 0x040002E5 RID: 741
		[Token(Token = "0x40002E5")]
		[FieldOffset(Offset = "0x1C")]
		public ParticleSystem hitLightEffect;

		// Token: 0x040002E6 RID: 742
		[Token(Token = "0x40002E6")]
		[FieldOffset(Offset = "0x20")]
		private Animation[] m_Judge;
	}
}
