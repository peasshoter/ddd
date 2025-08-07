using System;
using System.Collections.Generic;
using FMOD;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000141 RID: 321
[Token(Token = "0x2000141")]
public class DelayTestUI : BaseUI
{
	// Token: 0x170000AC RID: 172
	// (get) Token: 0x06000838 RID: 2104 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000AC")]
	public static DelayTestUI Instance
	{
		[Token(Token = "0x6000838")]
		[Address(RVA = "0x289B00", Offset = "0x288B00", VA = "0x10289B00")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000839 RID: 2105 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000839")]
	[Address(RVA = "0x2885E0", Offset = "0x2875E0", VA = "0x102885E0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600083A")]
	[Address(RVA = "0x2896A0", Offset = "0x2886A0", VA = "0x102896A0")]
	private void Start()
	{
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600083B")]
	[Address(RVA = "0x288810", Offset = "0x287810", VA = "0x10288810")]
	public void DeleyChanged(float t)
	{
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600083C")]
	[Address(RVA = "0x288750", Offset = "0x287750", VA = "0x10288750")]
	public void BgmOffsetChanged(float t)
	{
	}

	// Token: 0x0600083D RID: 2109 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600083D")]
	[Address(RVA = "0x2891F0", Offset = "0x2881F0", VA = "0x102891F0", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x0600083E RID: 2110 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600083E")]
	[Address(RVA = "0x273F80", Offset = "0x272F80", VA = "0x10273F80")]
	public void Hide(GameObject go)
	{
	}

	// Token: 0x0600083F RID: 2111 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600083F")]
	[Address(RVA = "0x2889D0", Offset = "0x2879D0", VA = "0x102889D0", Slot = "8")]
	public override void Hide()
	{
	}

	// Token: 0x06000840 RID: 2112 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000840")]
	[Address(RVA = "0x289060", Offset = "0x288060", VA = "0x10289060")]
	public void OnPadEvent(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000841 RID: 2113 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000841")]
	[Address(RVA = "0x288C10", Offset = "0x287C10", VA = "0x10288C10", Slot = "6")]
	protected override void OnPadEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000842 RID: 2114 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000842")]
	[Address(RVA = "0x288B40", Offset = "0x287B40", VA = "0x10288B40", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice device, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000843 RID: 2115 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000843")]
	[Address(RVA = "0x2894E0", Offset = "0x2884E0", VA = "0x102894E0")]
	private void StartTest(GameObject go)
	{
	}

	// Token: 0x06000844 RID: 2116 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000844")]
	[Address(RVA = "0x2898B0", Offset = "0x2888B0", VA = "0x102898B0")]
	private void Update()
	{
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000845")]
	[Address(RVA = "0x289A70", Offset = "0x288A70", VA = "0x10289A70")]
	public DelayTestUI()
	{
	}

	// Token: 0x040007E7 RID: 2023
	[Token(Token = "0x40007E7")]
	[FieldOffset(Offset = "0x0")]
	private static DelayTestUI m_Instance;

	// Token: 0x040007E8 RID: 2024
	[Token(Token = "0x40007E8")]
	[FieldOffset(Offset = "0x14")]
	public Slider m_DeleySlider;

	// Token: 0x040007E9 RID: 2025
	[Token(Token = "0x40007E9")]
	[FieldOffset(Offset = "0x18")]
	public Slider m_BgmOffsetSlider;

	// Token: 0x040007EA RID: 2026
	[Token(Token = "0x40007EA")]
	[FieldOffset(Offset = "0x1C")]
	public Text m_BPM;

	// Token: 0x040007EB RID: 2027
	[Token(Token = "0x40007EB")]
	[FieldOffset(Offset = "0x20")]
	public Transform m_MoveLine;

	// Token: 0x040007EC RID: 2028
	[Token(Token = "0x40007EC")]
	[FieldOffset(Offset = "0x24")]
	public Image m_MoveLineShadow;

	// Token: 0x040007ED RID: 2029
	[Token(Token = "0x40007ED")]
	[FieldOffset(Offset = "0x28")]
	public Button m_StartTestBtn;

	// Token: 0x040007EE RID: 2030
	[Token(Token = "0x40007EE")]
	[FieldOffset(Offset = "0x2C")]
	public Text m_StartTestBtnText;

	// Token: 0x040007EF RID: 2031
	[Token(Token = "0x40007EF")]
	[FieldOffset(Offset = "0x30")]
	public Text m_Delay;

	// Token: 0x040007F0 RID: 2032
	[Token(Token = "0x40007F0")]
	[FieldOffset(Offset = "0x34")]
	public Text m_CheckDelay;

	// Token: 0x040007F1 RID: 2033
	[Token(Token = "0x40007F1")]
	[FieldOffset(Offset = "0x38")]
	public Toggle m_UseMidiSound;

	// Token: 0x040007F2 RID: 2034
	[Token(Token = "0x40007F2")]
	[FieldOffset(Offset = "0x3C")]
	public Text m_BgmOffset;

	// Token: 0x040007F3 RID: 2035
	[Token(Token = "0x40007F3")]
	[FieldOffset(Offset = "0x40")]
	public Sound m_ClickSound1;

	// Token: 0x040007F4 RID: 2036
	[Token(Token = "0x40007F4")]
	[FieldOffset(Offset = "0x44")]
	public Sound m_ClickSound2;

	// Token: 0x040007F5 RID: 2037
	[Token(Token = "0x40007F5")]
	[FieldOffset(Offset = "0x48")]
	private System.Collections.Generic.List<int> m_DelayList;

	// Token: 0x040007F6 RID: 2038
	[Token(Token = "0x40007F6")]
	[FieldOffset(Offset = "0x4C")]
	private int midiDelay;

	// Token: 0x040007F7 RID: 2039
	[Token(Token = "0x40007F7")]
	[FieldOffset(Offset = "0x50")]
	private float m_NowTime;

	// Token: 0x040007F8 RID: 2040
	[Token(Token = "0x40007F8")]
	[FieldOffset(Offset = "0x54")]
	private bool isShowing;

	// Token: 0x040007F9 RID: 2041
	[Token(Token = "0x40007F9")]
	[FieldOffset(Offset = "0x58")]
	private float m_Bpm;

	// Token: 0x040007FA RID: 2042
	[Token(Token = "0x40007FA")]
	[FieldOffset(Offset = "0x5C")]
	private float m_StartTime;

	// Token: 0x040007FB RID: 2043
	[Token(Token = "0x40007FB")]
	[FieldOffset(Offset = "0x60")]
	private float m_BeatCount;

	// Token: 0x040007FC RID: 2044
	[Token(Token = "0x40007FC")]
	[FieldOffset(Offset = "0x64")]
	private float m_BeatTime;

	// Token: 0x040007FD RID: 2045
	[Token(Token = "0x40007FD")]
	[FieldOffset(Offset = "0x68")]
	private float m_Speed;

	// Token: 0x040007FE RID: 2046
	[Token(Token = "0x40007FE")]
	[FieldOffset(Offset = "0x6C")]
	private bool m_IsTesting;
}
