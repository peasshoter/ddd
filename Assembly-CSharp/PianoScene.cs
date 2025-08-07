using System;
using System.Collections.Generic;
using DTXLite;
using Il2CppDummyDll;
using UnityEngine;

// Token: 0x02000070 RID: 112
[Token(Token = "0x2000070")]
public class PianoScene : BaseScene
{
	// Token: 0x060002E0 RID: 736 RVA: 0x00002718 File Offset: 0x00000918
	[Token(Token = "0x60002E0")]
	[Address(RVA = "0x241650", Offset = "0x240650", VA = "0x10241650")]
	private bool IsWhiteKey(int note)
	{
		return default(bool);
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x60002E1")]
	[Address(RVA = "0x240DB0", Offset = "0x23FDB0", VA = "0x10240DB0")]
	public static BaseScene Create()
	{
		return null;
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002E2")]
	[Address(RVA = "0x240F80", Offset = "0x23FF80", VA = "0x10240F80", Slot = "4")]
	public override void Init(BaseGameLogic logic)
	{
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002E3")]
	[Address(RVA = "0x240B60", Offset = "0x23FB60", VA = "0x10240B60")]
	public void CreateGuideLine(float Y)
	{
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002E4")]
	[Address(RVA = "0x2403E0", Offset = "0x23F3E0", VA = "0x102403E0")]
	public void CreateAllNotes()
	{
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002E5")]
	[Address(RVA = "0x241EF0", Offset = "0x240EF0", VA = "0x10241EF0", Slot = "5")]
	public override void Show()
	{
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002E6")]
	[Address(RVA = "0x240EF0", Offset = "0x23FEF0", VA = "0x10240EF0", Slot = "6")]
	public override void Hide()
	{
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002E7")]
	[Address(RVA = "0x240E60", Offset = "0x23FE60", VA = "0x10240E60", Slot = "7")]
	public override void Destroy()
	{
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002E8")]
	[Address(RVA = "0x241680", Offset = "0x240680", VA = "0x10241680")]
	public void MoveCamera(float dy)
	{
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002E9")]
	[Address(RVA = "0x241880", Offset = "0x240880", VA = "0x10241880")]
	public void NoteOn(HitEvent hitEvt)
	{
	}

	// Token: 0x060002EA RID: 746 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002EA")]
	[Address(RVA = "0x2416F0", Offset = "0x2406F0", VA = "0x102416F0")]
	public void NoteOff(HitEvent hitEvt)
	{
	}

	// Token: 0x060002EB RID: 747 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002EB")]
	[Address(RVA = "0x241B70", Offset = "0x240B70", VA = "0x10241B70")]
	public void ResetAllKeyState()
	{
	}

	// Token: 0x060002EC RID: 748 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002EC")]
	[Address(RVA = "0x241A40", Offset = "0x240A40", VA = "0x10241A40")]
	public void OnKeyHold(float LastedTime_ms, CChip pChip)
	{
	}

	// Token: 0x060002ED RID: 749 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002ED")]
	[Address(RVA = "0x2419C0", Offset = "0x2409C0", VA = "0x102419C0", Slot = "10")]
	public override void On3D(bool perspective)
	{
	}

	// Token: 0x060002EE RID: 750 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002EE")]
	[Address(RVA = "0x241F90", Offset = "0x240F90", VA = "0x10241F90")]
	public PianoScene()
	{
	}

	// Token: 0x04000302 RID: 770
	[Token(Token = "0x4000302")]
	public const float PIANO_SCROLL_FACTOR = 0.00164531241f;

	// Token: 0x04000303 RID: 771
	[Token(Token = "0x4000303")]
	public const int PIANO_KEY_NUMBER = 88;

	// Token: 0x04000304 RID: 772
	[Token(Token = "0x4000304")]
	public const int PIANO_WHITE_KEY_NUMBER = 52;

	// Token: 0x04000305 RID: 773
	[Token(Token = "0x4000305")]
	public const float WHITE_KEY_WIDTH = 0.34f;

	// Token: 0x04000306 RID: 774
	[Token(Token = "0x4000306")]
	public const float BLACK_KEY_WIDTH = 0.22f;

	// Token: 0x04000307 RID: 775
	[Token(Token = "0x4000307")]
	[FieldOffset(Offset = "0x10")]
	public float PIANO_KEYBOARD_WIDTH;

	// Token: 0x04000308 RID: 776
	[Token(Token = "0x4000308")]
	[FieldOffset(Offset = "0x14")]
	private float PIANO_41_KEY_OFFSET;

	// Token: 0x04000309 RID: 777
	[Token(Token = "0x4000309")]
	[FieldOffset(Offset = "0x18")]
	private bool is41Key;

	// Token: 0x0400030A RID: 778
	[Token(Token = "0x400030A")]
	[FieldOffset(Offset = "0x1C")]
	private int m_41KeyStart;

	// Token: 0x0400030B RID: 779
	[Token(Token = "0x400030B")]
	[FieldOffset(Offset = "0x20")]
	private int m_41KeyEnd;

	// Token: 0x0400030C RID: 780
	[Token(Token = "0x400030C")]
	[FieldOffset(Offset = "0x24")]
	public Transform m_CameraRoot;

	// Token: 0x0400030D RID: 781
	[Token(Token = "0x400030D")]
	[FieldOffset(Offset = "0x28")]
	public GameObject m_Camera1;

	// Token: 0x0400030E RID: 782
	[Token(Token = "0x400030E")]
	[FieldOffset(Offset = "0x2C")]
	public GameObject m_Camera2;

	// Token: 0x0400030F RID: 783
	[Token(Token = "0x400030F")]
	[FieldOffset(Offset = "0x30")]
	public SpriteRenderer m_Mask;

	// Token: 0x04000310 RID: 784
	[Token(Token = "0x4000310")]
	[FieldOffset(Offset = "0x34")]
	public Transform m_LinesRoot;

	// Token: 0x04000311 RID: 785
	[Token(Token = "0x4000311")]
	[FieldOffset(Offset = "0x38")]
	public GameObject m_LineTemp;

	// Token: 0x04000312 RID: 786
	[Token(Token = "0x4000312")]
	[FieldOffset(Offset = "0x3C")]
	public Transform m_KeyboardRoot;

	// Token: 0x04000313 RID: 787
	[Token(Token = "0x4000313")]
	[FieldOffset(Offset = "0x40")]
	public GameObject m_WhiteKeyTemp;

	// Token: 0x04000314 RID: 788
	[Token(Token = "0x4000314")]
	[FieldOffset(Offset = "0x44")]
	public GameObject m_BlackKeyTemp;

	// Token: 0x04000315 RID: 789
	[Token(Token = "0x4000315")]
	[FieldOffset(Offset = "0x48")]
	public GameObject m_GuideLineTemp;

	// Token: 0x04000316 RID: 790
	[Token(Token = "0x4000316")]
	[FieldOffset(Offset = "0x4C")]
	public GameObject m_BarLineTemp;

	// Token: 0x04000317 RID: 791
	[Token(Token = "0x4000317")]
	[FieldOffset(Offset = "0x50")]
	public Color m_WhiteLineColor;

	// Token: 0x04000318 RID: 792
	[Token(Token = "0x4000318")]
	[FieldOffset(Offset = "0x60")]
	public Color m_BlackLineColor;

	// Token: 0x04000319 RID: 793
	[Token(Token = "0x4000319")]
	[FieldOffset(Offset = "0x70")]
	public Color m_WhiteLineColor_L;

	// Token: 0x0400031A RID: 794
	[Token(Token = "0x400031A")]
	[FieldOffset(Offset = "0x80")]
	public Color m_BlackLineColor_L;

	// Token: 0x0400031B RID: 795
	[Token(Token = "0x400031B")]
	[FieldOffset(Offset = "0x90")]
	public Color m_WhiteKeyPressColor;

	// Token: 0x0400031C RID: 796
	[Token(Token = "0x400031C")]
	[FieldOffset(Offset = "0xA0")]
	public Color m_BlackKeyPressColor;

	// Token: 0x0400031D RID: 797
	[Token(Token = "0x400031D")]
	[FieldOffset(Offset = "0xB0")]
	public SpriteRenderer m_JudgeLine;

	// Token: 0x0400031E RID: 798
	[Token(Token = "0x400031E")]
	[FieldOffset(Offset = "0xB4")]
	private byte[] m_PianoKeyColor;

	// Token: 0x0400031F RID: 799
	[Token(Token = "0x400031F")]
	[FieldOffset(Offset = "0xB8")]
	private System.Collections.Generic.List<byte> m_PianoKeyValue;

	// Token: 0x04000320 RID: 800
	[Token(Token = "0x4000320")]
	[FieldOffset(Offset = "0xBC")]
	private System.Collections.Generic.List<string> m_PinaoKeyName;

	// Token: 0x04000321 RID: 801
	[Token(Token = "0x4000321")]
	[FieldOffset(Offset = "0xC0")]
	private System.Collections.Generic.Dictionary<int, GameObject> m_Lines;

	// Token: 0x04000322 RID: 802
	[Token(Token = "0x4000322")]
	[FieldOffset(Offset = "0xC4")]
	private System.Collections.Generic.Dictionary<int, SpriteRenderer> m_BgLines;

	// Token: 0x04000323 RID: 803
	[Token(Token = "0x4000323")]
	[FieldOffset(Offset = "0xC8")]
	private System.Collections.Generic.Dictionary<int, SpriteRenderer> m_PianoKeys;

	// Token: 0x04000324 RID: 804
	[Token(Token = "0x4000324")]
	[FieldOffset(Offset = "0xCC")]
	private System.Collections.Generic.Dictionary<int, ParticleSystem> m_VFX;

	// Token: 0x04000325 RID: 805
	[Token(Token = "0x4000325")]
	[FieldOffset(Offset = "0xD0")]
	private System.Collections.Generic.Dictionary<int, SpriteRenderer> m_GuideLines;

	// Token: 0x04000326 RID: 806
	[Token(Token = "0x4000326")]
	[FieldOffset(Offset = "0xD4")]
	private System.Collections.Generic.List<float> m_LineTrackPosX;

	// Token: 0x04000327 RID: 807
	[Token(Token = "0x4000327")]
	[FieldOffset(Offset = "0xD8")]
	private float m_OriginalCameraY;
}
