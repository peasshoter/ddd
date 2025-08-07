using System;
using Il2CppDummyDll;

namespace Staff
{
	// Token: 0x02000288 RID: 648
	[Token(Token = "0x2000288")]
	public class StaffPlay
	{
		// Token: 0x06000F38 RID: 3896 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F38")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public StaffPlay()
		{
		}

		// Token: 0x04000EF2 RID: 3826
		[Token(Token = "0x4000EF2")]
		[FieldOffset(Offset = "0x8")]
		public CNote targetNote;

		// Token: 0x04000EF3 RID: 3827
		[Token(Token = "0x4000EF3")]
		[FieldOffset(Offset = "0xC")]
		public CNote lastNote;

		// Token: 0x04000EF4 RID: 3828
		[Token(Token = "0x4000EF4")]
		[FieldOffset(Offset = "0x10")]
		public int startBarIdx;

		// Token: 0x04000EF5 RID: 3829
		[Token(Token = "0x4000EF5")]
		[FieldOffset(Offset = "0x14")]
		public int endBarIdx;

		// Token: 0x04000EF6 RID: 3830
		[Token(Token = "0x4000EF6")]
		[FieldOffset(Offset = "0x18")]
		public float savePlayTimeDistanceFromBar;

		// Token: 0x04000EF7 RID: 3831
		[Token(Token = "0x4000EF7")]
		[FieldOffset(Offset = "0x1C")]
		public float restDistance;

		// Token: 0x04000EF8 RID: 3832
		[Token(Token = "0x4000EF8")]
		[FieldOffset(Offset = "0x20")]
		public float lastDistance;

		// Token: 0x04000EF9 RID: 3833
		[Token(Token = "0x4000EF9")]
		[FieldOffset(Offset = "0x24")]
		public float distance;

		// Token: 0x04000EFA RID: 3834
		[Token(Token = "0x4000EFA")]
		[FieldOffset(Offset = "0x28")]
		public float noteStartPos;

		// Token: 0x04000EFB RID: 3835
		[Token(Token = "0x4000EFB")]
		[FieldOffset(Offset = "0x2C")]
		public int redDotIdx;

		// Token: 0x04000EFC RID: 3836
		[Token(Token = "0x4000EFC")]
		[FieldOffset(Offset = "0x30")]
		public bool playIsOver;
	}
}
