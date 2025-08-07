using System;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000228 RID: 552
	[Token(Token = "0x2000228")]
	public class Instrument
	{
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000152")]
		public string Name
		{
			[Token(Token = "0x6000CE4")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000CE5")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			set
			{
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000153")]
		public Zone[] Zones
		{
			[Token(Token = "0x6000CE6")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000CE7")]
			[Address(RVA = "0x1F0760", Offset = "0x1EF760", VA = "0x101F0760")]
			set
			{
			}
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000CE8")]
		[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CE9")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public Instrument()
		{
		}

		// Token: 0x04000CB8 RID: 3256
		[Token(Token = "0x4000CB8")]
		[FieldOffset(Offset = "0x8")]
		private string name;

		// Token: 0x04000CB9 RID: 3257
		[Token(Token = "0x4000CB9")]
		[FieldOffset(Offset = "0xC")]
		private Zone[] zones;
	}
}
