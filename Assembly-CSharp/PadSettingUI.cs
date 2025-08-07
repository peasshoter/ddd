using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000145 RID: 325
[Token(Token = "0x2000145")]
public class PadSettingUI : BaseUI
{
	// Token: 0x170000AE RID: 174
	// (get) Token: 0x06000860 RID: 2144 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x170000AE")]
	public static PadSettingUI Instance
	{
		[Token(Token = "0x6000860")]
		[Address(RVA = "0x2A71F0", Offset = "0x2A61F0", VA = "0x102A71F0")]
		get
		{
			return null;
		}
	}

	// Token: 0x06000861 RID: 2145 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000861")]
	[Address(RVA = "0x2A40B0", Offset = "0x2A30B0", VA = "0x102A40B0", Slot = "4")]
	protected override void Awake()
	{
	}

	// Token: 0x06000862 RID: 2146 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000862")]
	[Address(RVA = "0x2A6550", Offset = "0x2A5550", VA = "0x102A6550", Slot = "7")]
	public override void Show()
	{
	}

	// Token: 0x06000863 RID: 2147 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000863")]
	[Address(RVA = "0x273F80", Offset = "0x272F80", VA = "0x10273F80")]
	public void Hide(GameObject go)
	{
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000864")]
	[Address(RVA = "0x2A4CA0", Offset = "0x2A3CA0", VA = "0x102A4CA0", Slot = "8")]
	public override void Hide()
	{
	}

	// Token: 0x06000865 RID: 2149 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000865")]
	[Address(RVA = "0x2A45F0", Offset = "0x2A35F0", VA = "0x102A45F0")]
	private void CreatRightDrum()
	{
	}

	// Token: 0x06000866 RID: 2150 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000866")]
	[Address(RVA = "0x2A4800", Offset = "0x2A3800", VA = "0x102A4800")]
	private void CreateLeftDrumSetting()
	{
	}

	// Token: 0x06000867 RID: 2151 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000867")]
	[Address(RVA = "0x2A6080", Offset = "0x2A5080", VA = "0x102A6080")]
	public void RefreshLeftItem2(int id, int deviceID)
	{
	}

	// Token: 0x06000868 RID: 2152 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000868")]
	[Address(RVA = "0x2A5520", Offset = "0x2A4520", VA = "0x102A5520")]
	private void OnMidiEvent(EInputDevice device, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x06000869 RID: 2153 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000869")]
	[Address(RVA = "0x2A5700", Offset = "0x2A4700", VA = "0x102A5700")]
	private void PadDetection(EInputDevice device, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x0600086A RID: 2154 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600086A")]
	[Address(RVA = "0x2A5670", Offset = "0x2A4670", VA = "0x102A5670", Slot = "6")]
	protected override void OnPadEventUI(EInputDevice type, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600086B")]
	[Address(RVA = "0x2A4F20", Offset = "0x2A3F20", VA = "0x102A4F20", Slot = "5")]
	protected override void OnKeyboardEventUI(EInputDevice device, int deviceID, STInputEvent evt)
	{
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600086C")]
	[Address(RVA = "0x2A4D80", Offset = "0x2A3D80", VA = "0x102A4D80")]
	private void LeftIsOnRefresh()
	{
	}

	// Token: 0x0600086D RID: 2157 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600086D")]
	[Address(RVA = "0x2A63A0", Offset = "0x2A53A0", VA = "0x102A63A0")]
	private void SetToggleIsOn(int keycode)
	{
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600086E")]
	[Address(RVA = "0x2A3DE0", Offset = "0x2A2DE0", VA = "0x102A3DE0")]
	private void AutoScrollView(int nowItem)
	{
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600086F")]
	[Address(RVA = "0x2A6DD0", Offset = "0x2A5DD0", VA = "0x102A6DD0")]
	public PadSettingUI()
	{
	}

	// Token: 0x04000815 RID: 2069
	[Token(Token = "0x4000815")]
	[FieldOffset(Offset = "0x0")]
	private static PadSettingUI m_Instance;

	// Token: 0x04000816 RID: 2070
	[Token(Token = "0x4000816")]
	[FieldOffset(Offset = "0x14")]
	public Button m_Help;

	// Token: 0x04000817 RID: 2071
	[Token(Token = "0x4000817")]
	[FieldOffset(Offset = "0x18")]
	public Image m_SignalFlag;

	// Token: 0x04000818 RID: 2072
	[Token(Token = "0x4000818")]
	[FieldOffset(Offset = "0x1C")]
	public Button m_DefaultSettingButton;

	// Token: 0x04000819 RID: 2073
	[Token(Token = "0x4000819")]
	[FieldOffset(Offset = "0x20")]
	public Transform m_RightPadRoot;

	// Token: 0x0400081A RID: 2074
	[Token(Token = "0x400081A")]
	[FieldOffset(Offset = "0x24")]
	public Transform[] m_RightPad;

	// Token: 0x0400081B RID: 2075
	[Token(Token = "0x400081B")]
	[FieldOffset(Offset = "0x28")]
	public Dropdown BrandChange;

	// Token: 0x0400081C RID: 2076
	[Token(Token = "0x400081C")]
	[FieldOffset(Offset = "0x2C")]
	public VerticalLayoutGroup layoutGroup;

	// Token: 0x0400081D RID: 2077
	[Token(Token = "0x400081D")]
	[FieldOffset(Offset = "0x30")]
	private RectTransform viewRect;

	// Token: 0x0400081E RID: 2078
	[Token(Token = "0x400081E")]
	[FieldOffset(Offset = "0x34")]
	private RectTransform itemRect;

	// Token: 0x0400081F RID: 2079
	[Token(Token = "0x400081F")]
	[FieldOffset(Offset = "0x38")]
	public PadSettingUI.PanelEnum currmenu;

	// Token: 0x04000820 RID: 2080
	[Token(Token = "0x4000820")]
	[FieldOffset(Offset = "0x3C")]
	private System.Collections.Generic.List<string> m_EPadTitleList;

	// Token: 0x04000821 RID: 2081
	[Token(Token = "0x4000821")]
	[FieldOffset(Offset = "0x40")]
	private System.Collections.Generic.List<string> m_EPadText;

	// Token: 0x04000822 RID: 2082
	[Token(Token = "0x4000822")]
	[FieldOffset(Offset = "0x4")]
	private static System.Collections.Generic.List<EPad> m_EPadList;

	// Token: 0x04000823 RID: 2083
	[Token(Token = "0x4000823")]
	[FieldOffset(Offset = "0x44")]
	private System.Collections.Generic.List<PadSettingUI.LeftItem> m_LeftItemList;

	// Token: 0x04000824 RID: 2084
	[Token(Token = "0x4000824")]
	[FieldOffset(Offset = "0x48")]
	private System.Collections.Generic.List<RightItem> m_RightItemList;

	// Token: 0x04000825 RID: 2085
	[Token(Token = "0x4000825")]
	[FieldOffset(Offset = "0x4C")]
	private System.Collections.Generic.Dictionary<PadSettingUI.PanelEnum, int> m_SelectIndex;

	// Token: 0x04000826 RID: 2086
	[Token(Token = "0x4000826")]
	[FieldOffset(Offset = "0x50")]
	private int midi_id;

	// Token: 0x04000827 RID: 2087
	[Token(Token = "0x4000827")]
	[FieldOffset(Offset = "0x54")]
	private int min;

	// Token: 0x04000828 RID: 2088
	[Token(Token = "0x4000828")]
	[FieldOffset(Offset = "0x58")]
	private int max;

	// Token: 0x04000829 RID: 2089
	[Token(Token = "0x4000829")]
	[FieldOffset(Offset = "0x5C")]
	private int nowItem;

	// Token: 0x0400082A RID: 2090
	[Token(Token = "0x400082A")]
	[FieldOffset(Offset = "0x60")]
	private bool isJump;

	// Token: 0x0400082B RID: 2091
	[Token(Token = "0x400082B")]
	[FieldOffset(Offset = "0x64")]
	private float m_PadDetectionTimer;

	// Token: 0x02000146 RID: 326
	[Token(Token = "0x2000146")]
	public enum PanelEnum
	{
		// Token: 0x0400082D RID: 2093
		[Token(Token = "0x400082D")]
		Left,
		// Token: 0x0400082E RID: 2094
		[Token(Token = "0x400082E")]
		Right
	}

	// Token: 0x02000147 RID: 327
	[Token(Token = "0x2000147")]
	public class LeftItem
	{
		// Token: 0x06000878 RID: 2168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000878")]
		[Address(RVA = "0x2A39D0", Offset = "0x2A29D0", VA = "0x102A39D0")]
		public LeftItem(Transform trans, int id, string text)
		{
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000879")]
		[Address(RVA = "0x2A3590", Offset = "0x2A2590", VA = "0x102A3590")]
		public void RefreshLeftItem(bool ison)
		{
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600087A")]
		[Address(RVA = "0x2A35C0", Offset = "0x2A25C0", VA = "0x102A35C0")]
		public void SetText(string name, int idx, EInputDevice Device, int ID, int code)
		{
		}

		// Token: 0x0400082F RID: 2095
		[Token(Token = "0x400082F")]
		[FieldOffset(Offset = "0x8")]
		public int ItemID;

		// Token: 0x04000830 RID: 2096
		[Token(Token = "0x4000830")]
		[FieldOffset(Offset = "0xC")]
		public GameObject gameobject;

		// Token: 0x04000831 RID: 2097
		[Token(Token = "0x4000831")]
		[FieldOffset(Offset = "0x10")]
		public GameObject choose;

		// Token: 0x04000832 RID: 2098
		[Token(Token = "0x4000832")]
		[FieldOffset(Offset = "0x14")]
		public Text label;

		// Token: 0x04000833 RID: 2099
		[Token(Token = "0x4000833")]
		[FieldOffset(Offset = "0x18")]
		public Transform keyTxt;

		// Token: 0x04000834 RID: 2100
		[Token(Token = "0x4000834")]
		[FieldOffset(Offset = "0x1C")]
		public Transform MIDIIn_1;

		// Token: 0x04000835 RID: 2101
		[Token(Token = "0x4000835")]
		[FieldOffset(Offset = "0x20")]
		public Transform MIDIIn_2;

		// Token: 0x04000836 RID: 2102
		[Token(Token = "0x4000836")]
		[FieldOffset(Offset = "0x24")]
		public Transform MIDIIn_3;

		// Token: 0x04000837 RID: 2103
		[Token(Token = "0x4000837")]
		[FieldOffset(Offset = "0x28")]
		public Text sensitivity;

		// Token: 0x04000838 RID: 2104
		[Token(Token = "0x4000838")]
		[FieldOffset(Offset = "0x2C")]
		public Toggle toggle;

		// Token: 0x04000839 RID: 2105
		[Token(Token = "0x4000839")]
		[FieldOffset(Offset = "0x30")]
		public Image bgColor;

		// Token: 0x0400083A RID: 2106
		[Token(Token = "0x400083A")]
		[FieldOffset(Offset = "0x34")]
		public Button m_Add;

		// Token: 0x0400083B RID: 2107
		[Token(Token = "0x400083B")]
		[FieldOffset(Offset = "0x38")]
		public Button m_Sub;

		// Token: 0x0400083C RID: 2108
		[Token(Token = "0x400083C")]
		[FieldOffset(Offset = "0x3C")]
		public System.Collections.Generic.List<Transform> setMIDIList;

		// Token: 0x0400083D RID: 2109
		[Token(Token = "0x400083D")]
		[FieldOffset(Offset = "0x40")]
		public PadSettingUI.LeftItem.SignalNumber signalNum;

		// Token: 0x02000148 RID: 328
		[Token(Token = "0x2000148")]
		public enum SignalNumber
		{
			// Token: 0x0400083F RID: 2111
			[Token(Token = "0x400083F")]
			aSignal,
			// Token: 0x04000840 RID: 2112
			[Token(Token = "0x4000840")]
			twoSignals,
			// Token: 0x04000841 RID: 2113
			[Token(Token = "0x4000841")]
			threeSignals
		}
	}
}
