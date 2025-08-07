using System;
using System.IO;
using Il2CppDummyDll;

namespace AudioSynthesis.Bank.Descriptors
{
	// Token: 0x0200025D RID: 605
	[Token(Token = "0x200025D")]
	public class CustomDescriptor : IDescriptor
	{
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001BA")]
		public string ID
		{
			[Token(Token = "0x6000E0D")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x000053B8 File Offset: 0x000035B8
		[Token(Token = "0x170001BB")]
		public int Size
		{
			[Token(Token = "0x6000E0E")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001BC")]
		public object[] Objects
		{
			[Token(Token = "0x6000E0F")]
			[Address(RVA = "0x1C7EB0", Offset = "0x1C6EB0", VA = "0x101C7EB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E10")]
		[Address(RVA = "0x201BE0", Offset = "0x200BE0", VA = "0x10201BE0")]
		public CustomDescriptor(string id, int size, object[] objs)
		{
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E11")]
		[Address(RVA = "0x201C10", Offset = "0x200C10", VA = "0x10201C10")]
		public CustomDescriptor(string id, int size)
		{
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E12")]
		[Address(RVA = "0x201370", Offset = "0x200370", VA = "0x10201370", Slot = "4")]
		public void Read(string[] description)
		{
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x000053D0 File Offset: 0x000035D0
		[Token(Token = "0x6000E13")]
		[Address(RVA = "0x2010B0", Offset = "0x2000B0", VA = "0x102010B0", Slot = "5")]
		public int Read(System.IO.BinaryReader reader)
		{
			return 0;
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x000053E8 File Offset: 0x000035E8
		[Token(Token = "0x6000E14")]
		[Address(RVA = "0x201750", Offset = "0x200750", VA = "0x10201750", Slot = "6")]
		public int Write(System.IO.BinaryWriter writer)
		{
			return 0;
		}

		// Token: 0x04000DE7 RID: 3559
		[Token(Token = "0x4000DE7")]
		[FieldOffset(Offset = "0x8")]
		private string id;

		// Token: 0x04000DE8 RID: 3560
		[Token(Token = "0x4000DE8")]
		[FieldOffset(Offset = "0xC")]
		private int size;

		// Token: 0x04000DE9 RID: 3561
		[Token(Token = "0x4000DE9")]
		[FieldOffset(Offset = "0x10")]
		private object[] objs;
	}
}
