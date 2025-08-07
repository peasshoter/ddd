using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace Staff
{
	// Token: 0x02000286 RID: 646
	[Token(Token = "0x2000286")]
	public class BarInfo
	{
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000F24 RID: 3876 RVA: 0x00005A78 File Offset: 0x00003C78
		// (set) Token: 0x06000F25 RID: 3877 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E6")]
		public float X
		{
			[Token(Token = "0x6000F24")]
			[Address(RVA = "0x20BDF0", Offset = "0x20ADF0", VA = "0x1020BDF0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000F25")]
			[Address(RVA = "0x20BF00", Offset = "0x20AF00", VA = "0x1020BF00")]
			set
			{
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000F26 RID: 3878 RVA: 0x00005A90 File Offset: 0x00003C90
		// (set) Token: 0x06000F27 RID: 3879 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E7")]
		public float Y
		{
			[Token(Token = "0x6000F26")]
			[Address(RVA = "0x20BE20", Offset = "0x20AE20", VA = "0x1020BE20")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000F27")]
			[Address(RVA = "0x20BF50", Offset = "0x20AF50", VA = "0x1020BF50")]
			set
			{
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000F28 RID: 3880 RVA: 0x00005AA8 File Offset: 0x00003CA8
		// (set) Token: 0x06000F29 RID: 3881 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E8")]
		public float Width
		{
			[Token(Token = "0x6000F28")]
			[Address(RVA = "0x20BDC0", Offset = "0x20ADC0", VA = "0x1020BDC0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000F29")]
			[Address(RVA = "0x20BEB0", Offset = "0x20AEB0", VA = "0x1020BEB0")]
			set
			{
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000F2A RID: 3882 RVA: 0x00005AC0 File Offset: 0x00003CC0
		// (set) Token: 0x06000F2B RID: 3883 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E9")]
		public float Height
		{
			[Token(Token = "0x6000F2A")]
			[Address(RVA = "0x20BD50", Offset = "0x20AD50", VA = "0x1020BD50")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000F2B")]
			[Address(RVA = "0x20BE50", Offset = "0x20AE50", VA = "0x1020BE50")]
			set
			{
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000F2C RID: 3884 RVA: 0x00005AD8 File Offset: 0x00003CD8
		[Token(Token = "0x170001EA")]
		public float RealityWidth
		{
			[Token(Token = "0x6000F2C")]
			[Address(RVA = "0x20BD80", Offset = "0x20AD80", VA = "0x1020BD80")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F2D")]
		[Address(RVA = "0x20BA60", Offset = "0x20AA60", VA = "0x1020BA60")]
		public BarInfo(GameObject go)
		{
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F2E")]
		[Address(RVA = "0x20B970", Offset = "0x20A970", VA = "0x1020B970")]
		public void ResetBgColor()
		{
		}

		// Token: 0x04000EE5 RID: 3813
		[Token(Token = "0x4000EE5")]
		[FieldOffset(Offset = "0x8")]
		public int barNumber;

		// Token: 0x04000EE6 RID: 3814
		[Token(Token = "0x4000EE6")]
		[FieldOffset(Offset = "0xC")]
		public GameObject gameObject;

		// Token: 0x04000EE7 RID: 3815
		[Token(Token = "0x4000EE7")]
		[FieldOffset(Offset = "0x10")]
		public RectTransform rectTrans;

		// Token: 0x04000EE8 RID: 3816
		[Token(Token = "0x4000EE8")]
		[FieldOffset(Offset = "0x14")]
		public int lineNum;

		// Token: 0x04000EE9 RID: 3817
		[Token(Token = "0x4000EE9")]
		[FieldOffset(Offset = "0x18")]
		public Text barNumText;

		// Token: 0x04000EEA RID: 3818
		[Token(Token = "0x4000EEA")]
		[FieldOffset(Offset = "0x1C")]
		public Transform noteParent;

		// Token: 0x04000EEB RID: 3819
		[Token(Token = "0x4000EEB")]
		[FieldOffset(Offset = "0x20")]
		public GameObject startFlag;

		// Token: 0x04000EEC RID: 3820
		[Token(Token = "0x4000EEC")]
		[FieldOffset(Offset = "0x24")]
		public Text beatText;

		// Token: 0x04000EED RID: 3821
		[Token(Token = "0x4000EED")]
		[FieldOffset(Offset = "0x28")]
		public GameObject endMark;

		// Token: 0x04000EEE RID: 3822
		[Token(Token = "0x4000EEE")]
		[FieldOffset(Offset = "0x2C")]
		public Image barSelectBG;

		// Token: 0x04000EEF RID: 3823
		[Token(Token = "0x4000EEF")]
		[FieldOffset(Offset = "0x30")]
		public Button barSelectButton;

		// Token: 0x04000EF0 RID: 3824
		[Token(Token = "0x4000EF0")]
		[FieldOffset(Offset = "0x34")]
		private Color defaultColor;

		// Token: 0x04000EF1 RID: 3825
		[Token(Token = "0x4000EF1")]
		[FieldOffset(Offset = "0x44")]
		public Color changeColor;
	}
}
