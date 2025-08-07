using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace NAudio.Midi
{
	// Token: 0x02000189 RID: 393
	[Token(Token = "0x2000189")]
	[StructLayout(LayoutKind.Sequential, CharSet = System.Runtime.InteropServices.CharSet.Auto)]
	public struct MidiInCapabilities
	{
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x00003780 File Offset: 0x00001980
		[Token(Token = "0x170000D6")]
		public Manufacturers Manufacturer
		{
			[Token(Token = "0x6000A04")]
			[Address(RVA = "0x2C28C0", Offset = "0x2C18C0", VA = "0x102C28C0")]
			get
			{
				return (Manufacturers)0;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x00003798 File Offset: 0x00001998
		[Token(Token = "0x170000D7")]
		public int ProductId
		{
			[Token(Token = "0x6000A05")]
			[Address(RVA = "0x2C28D0", Offset = "0x2C18D0", VA = "0x102C28D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000D8")]
		public string ProductName
		{
			[Token(Token = "0x6000A06")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000A8A RID: 2698
		[Token(Token = "0x4000A8A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		private ushort manufacturerId;

		// Token: 0x04000A8B RID: 2699
		[Token(Token = "0x4000A8B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2")]
		private ushort productId;

		// Token: 0x04000A8C RID: 2700
		[Token(Token = "0x4000A8C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
		private uint driverVersion;

		// Token: 0x04000A8D RID: 2701
		[Token(Token = "0x4000A8D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		private string productName;

		// Token: 0x04000A8E RID: 2702
		[Token(Token = "0x4000A8E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
		private int support;

		// Token: 0x04000A8F RID: 2703
		[Token(Token = "0x4000A8F")]
		private const int MaxProductNameLength = 32;
	}
}
