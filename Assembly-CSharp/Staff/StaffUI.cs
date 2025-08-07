using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace Staff
{
	// Token: 0x0200028B RID: 651
	[Token(Token = "0x200028B")]
	public class StaffUI : BaseUI
	{
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000F4E RID: 3918 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001EB")]
		public static StaffUI Instance
		{
			[Token(Token = "0x6000F4E")]
			[Address(RVA = "0x221D20", Offset = "0x220D20", VA = "0x10221D20")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F4F")]
		[Address(RVA = "0x2217B0", Offset = "0x2207B0", VA = "0x102217B0", Slot = "4")]
		protected override void Awake()
		{
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F50")]
		[Address(RVA = "0x221C80", Offset = "0x220C80", VA = "0x10221C80")]
		private void Update()
		{
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F51")]
		[Address(RVA = "0x221B70", Offset = "0x220B70", VA = "0x10221B70", Slot = "7")]
		public override void Show()
		{
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F52")]
		[Address(RVA = "0x221CD0", Offset = "0x220CD0", VA = "0x10221CD0")]
		public StaffUI()
		{
		}

		// Token: 0x04000F0E RID: 3854
		[Token(Token = "0x4000F0E")]
		[FieldOffset(Offset = "0x0")]
		private static StaffUI m_Instance;

		// Token: 0x04000F0F RID: 3855
		[Token(Token = "0x4000F0F")]
		[FieldOffset(Offset = "0x14")]
		public Text m_Title;

		// Token: 0x04000F10 RID: 3856
		[Token(Token = "0x4000F10")]
		[FieldOffset(Offset = "0x18")]
		public Text m_BPM;

		// Token: 0x04000F11 RID: 3857
		[Token(Token = "0x4000F11")]
		[FieldOffset(Offset = "0x1C")]
		public StaffLogic m_Logic;

		// Token: 0x04000F12 RID: 3858
		[Token(Token = "0x4000F12")]
		[FieldOffset(Offset = "0x20")]
		public Button m_Left;

		// Token: 0x04000F13 RID: 3859
		[Token(Token = "0x4000F13")]
		[FieldOffset(Offset = "0x24")]
		public Button m_Right;

		// Token: 0x04000F14 RID: 3860
		[Token(Token = "0x4000F14")]
		[FieldOffset(Offset = "0x28")]
		public RectTransform m_StaffBG;

		// Token: 0x04000F15 RID: 3861
		[Token(Token = "0x4000F15")]
		[FieldOffset(Offset = "0x2C")]
		public RectTransform m_StaffRoot;

		// Token: 0x04000F16 RID: 3862
		[Token(Token = "0x4000F16")]
		[FieldOffset(Offset = "0x30")]
		public RectTransform m_ScrollView;

		// Token: 0x04000F17 RID: 3863
		[Token(Token = "0x4000F17")]
		[FieldOffset(Offset = "0x34")]
		public RectTransform m_Content;

		// Token: 0x04000F18 RID: 3864
		[Token(Token = "0x4000F18")]
		[FieldOffset(Offset = "0x38")]
		public RectTransform m_MainPanel;

		// Token: 0x04000F19 RID: 3865
		[Token(Token = "0x4000F19")]
		[FieldOffset(Offset = "0x3C")]
		public RectTransform m_LeftNotes;

		// Token: 0x04000F1A RID: 3866
		[Token(Token = "0x4000F1A")]
		[FieldOffset(Offset = "0x40")]
		public RectTransform m_RightNotes;

		// Token: 0x04000F1B RID: 3867
		[Token(Token = "0x4000F1B")]
		[FieldOffset(Offset = "0x44")]
		public RectTransform m_TimeLine;

		// Token: 0x04000F1C RID: 3868
		[Token(Token = "0x4000F1C")]
		[FieldOffset(Offset = "0x48")]
		public RectTransform m_RedDot;
	}
}
