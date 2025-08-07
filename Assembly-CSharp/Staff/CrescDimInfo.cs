using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace Staff
{
	// Token: 0x0200027D RID: 637
	[Token(Token = "0x200027D")]
	public class CrescDimInfo
	{
		// Token: 0x06000EC5 RID: 3781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EC5")]
		[Address(RVA = "0x20C150", Offset = "0x20B150", VA = "0x1020C150")]
		public CrescDimInfo()
		{
		}

		// Token: 0x04000EA5 RID: 3749
		[Token(Token = "0x4000EA5")]
		[FieldOffset(Offset = "0x8")]
		public string name;

		// Token: 0x04000EA6 RID: 3750
		[Token(Token = "0x4000EA6")]
		[FieldOffset(Offset = "0xC")]
		public int count;

		// Token: 0x04000EA7 RID: 3751
		[Token(Token = "0x4000EA7")]
		[FieldOffset(Offset = "0x10")]
		public int curline;

		// Token: 0x04000EA8 RID: 3752
		[Token(Token = "0x4000EA8")]
		[FieldOffset(Offset = "0x14")]
		public Text linkText;

		// Token: 0x04000EA9 RID: 3753
		[Token(Token = "0x4000EA9")]
		[FieldOffset(Offset = "0x18")]
		public RectTransform barObj;

		// Token: 0x04000EAA RID: 3754
		[Token(Token = "0x4000EAA")]
		[FieldOffset(Offset = "0x1C")]
		public RectTransform rectTrans;
	}
}
