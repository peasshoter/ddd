using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace LitJson
{
	// Token: 0x02000294 RID: 660
	[Token(Token = "0x2000294")]
	internal struct ObjectMetadata
	{
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000FDD RID: 4061 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000FDE RID: 4062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000218")]
		public System.Type ElementType
		{
			[Token(Token = "0x6000FDD")]
			[Address(RVA = "0x2158F0", Offset = "0x2148F0", VA = "0x102158F0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000FDE")]
			[Address(RVA = "0x20B940", Offset = "0x20A940", VA = "0x1020B940")]
			set
			{
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x00006000 File Offset: 0x00004200
		// (set) Token: 0x06000FE0 RID: 4064 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000219")]
		public bool IsDictionary
		{
			[Token(Token = "0x6000FDF")]
			[Address(RVA = "0x20B920", Offset = "0x20A920", VA = "0x1020B920")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000FE0")]
			[Address(RVA = "0x20B950", Offset = "0x20A950", VA = "0x1020B950")]
			set
			{
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000FE2 RID: 4066 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700021A")]
		public System.Collections.Generic.IDictionary<string, PropertyMetadata> Properties
		{
			[Token(Token = "0x6000FE1")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000FE2")]
			[Address(RVA = "0x1C7F40", Offset = "0x1C6F40", VA = "0x101C7F40")]
			set
			{
			}
		}

		// Token: 0x04000F3B RID: 3899
		[Token(Token = "0x4000F3B")]
		[FieldOffset(Offset = "0x0")]
		private System.Type element_type;

		// Token: 0x04000F3C RID: 3900
		[Token(Token = "0x4000F3C")]
		[FieldOffset(Offset = "0x4")]
		private bool is_dictionary;

		// Token: 0x04000F3D RID: 3901
		[Token(Token = "0x4000F3D")]
		[FieldOffset(Offset = "0x8")]
		private System.Collections.Generic.IDictionary<string, PropertyMetadata> properties;
	}
}
