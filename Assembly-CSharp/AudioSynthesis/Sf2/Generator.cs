using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000227 RID: 551
	[Token(Token = "0x2000227")]
	public class Generator
	{
		// Token: 0x06000CDA RID: 3290 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CDA")]
		[Address(RVA = "0x1F0390", Offset = "0x1EF390", VA = "0x101F0390")]
		public Generator(System.IO.BinaryReader reader)
		{
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x00004BD8 File Offset: 0x00002DD8
		// (set) Token: 0x06000CDC RID: 3292 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700014E")]
		public GeneratorEnum GeneratorType
		{
			[Token(Token = "0x6000CDB")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return GeneratorEnum.StartAddressOffset;
			}
			[Token(Token = "0x6000CDC")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			set
			{
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x00004BF0 File Offset: 0x00002DF0
		// (set) Token: 0x06000CDE RID: 3294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700014F")]
		public short AmountInt16
		{
			[Token(Token = "0x6000CDD")]
			[Address(RVA = "0x1F03F0", Offset = "0x1EF3F0", VA = "0x101F03F0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000CDE")]
			[Address(RVA = "0x1F0410", Offset = "0x1EF410", VA = "0x101F0410")]
			set
			{
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x00004C08 File Offset: 0x00002E08
		// (set) Token: 0x06000CE0 RID: 3296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000150")]
		public byte LowByteAmount
		{
			[Token(Token = "0x6000CDF")]
			[Address(RVA = "0x1CD740", Offset = "0x1CC740", VA = "0x101CD740")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000CE0")]
			[Address(RVA = "0x1F0440", Offset = "0x1EF440", VA = "0x101F0440")]
			set
			{
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x00004C20 File Offset: 0x00002E20
		// (set) Token: 0x06000CE2 RID: 3298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000151")]
		public byte HighByteAmount
		{
			[Token(Token = "0x6000CE1")]
			[Address(RVA = "0x1F0400", Offset = "0x1EF400", VA = "0x101F0400")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000CE2")]
			[Address(RVA = "0x1F0420", Offset = "0x1EF420", VA = "0x101F0420")]
			set
			{
			}
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000CE3")]
		[Address(RVA = "0x1F0310", Offset = "0x1EF310", VA = "0x101F0310", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000CB6 RID: 3254
		[Token(Token = "0x4000CB6")]
		[FieldOffset(Offset = "0x8")]
		private GeneratorEnum gentype;

		// Token: 0x04000CB7 RID: 3255
		[Token(Token = "0x4000CB7")]
		[FieldOffset(Offset = "0xC")]
		private ushort rawAmount;
	}
}
