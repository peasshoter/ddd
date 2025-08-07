using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Staff
{
	// Token: 0x02000284 RID: 644
	[Token(Token = "0x2000284")]
	public class RedNote
	{
		// Token: 0x06000F23 RID: 3875 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F23")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public RedNote()
		{
		}

		// Token: 0x04000EDF RID: 3807
		[Token(Token = "0x4000EDF")]
		[FieldOffset(Offset = "0x8")]
		public GameObject gameObject;

		// Token: 0x04000EE0 RID: 3808
		[Token(Token = "0x4000EE0")]
		[FieldOffset(Offset = "0xC")]
		public CNote noteInfo;

		// Token: 0x04000EE1 RID: 3809
		[Token(Token = "0x4000EE1")]
		[FieldOffset(Offset = "0x10")]
		public int hitState;

		// Token: 0x04000EE2 RID: 3810
		[Token(Token = "0x4000EE2")]
		[FieldOffset(Offset = "0x14")]
		public float xOffset;
	}
}
