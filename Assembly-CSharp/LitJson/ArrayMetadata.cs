using System;
using Il2CppDummyDll;

namespace LitJson
{
	// Token: 0x02000293 RID: 659
	[Token(Token = "0x2000293")]
	internal struct ArrayMetadata
	{
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000FD8 RID: 4056 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000215")]
		public System.Type ElementType
		{
			[Token(Token = "0x6000FD7")]
			[Address(RVA = "0x20B890", Offset = "0x20A890", VA = "0x1020B890")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000FD8")]
			[Address(RVA = "0x20B940", Offset = "0x20A940", VA = "0x1020B940")]
			set
			{
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x00005FD0 File Offset: 0x000041D0
		// (set) Token: 0x06000FDA RID: 4058 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000216")]
		public bool IsArray
		{
			[Token(Token = "0x6000FD9")]
			[Address(RVA = "0x20B920", Offset = "0x20A920", VA = "0x1020B920")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000FDA")]
			[Address(RVA = "0x20B950", Offset = "0x20A950", VA = "0x1020B950")]
			set
			{
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000FDB RID: 4059 RVA: 0x00005FE8 File Offset: 0x000041E8
		// (set) Token: 0x06000FDC RID: 4060 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000217")]
		public bool IsList
		{
			[Token(Token = "0x6000FDB")]
			[Address(RVA = "0x20B930", Offset = "0x20A930", VA = "0x1020B930")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000FDC")]
			[Address(RVA = "0x20B960", Offset = "0x20A960", VA = "0x1020B960")]
			set
			{
			}
		}

		// Token: 0x04000F38 RID: 3896
		[Token(Token = "0x4000F38")]
		[FieldOffset(Offset = "0x0")]
		private System.Type element_type;

		// Token: 0x04000F39 RID: 3897
		[Token(Token = "0x4000F39")]
		[FieldOffset(Offset = "0x4")]
		private bool is_array;

		// Token: 0x04000F3A RID: 3898
		[Token(Token = "0x4000F3A")]
		[FieldOffset(Offset = "0x5")]
		private bool is_list;
	}
}
