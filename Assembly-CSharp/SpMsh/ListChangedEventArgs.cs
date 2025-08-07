using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace SpMsh
{
	// Token: 0x02000167 RID: 359
	[Token(Token = "0x2000167")]
	public class ListChangedEventArgs<T> : System.EventArgs
	{
		// Token: 0x06000930 RID: 2352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000930")]
		public ListChangedEventArgs()
		{
		}

		// Token: 0x04000929 RID: 2345
		[Token(Token = "0x4000929")]
		[FieldOffset(Offset = "0x0")]
		public ListChangeType type;

		// Token: 0x0400092A RID: 2346
		[Token(Token = "0x400092A")]
		[FieldOffset(Offset = "0x0")]
		public System.Collections.Generic.List<T> newItems;

		// Token: 0x0400092B RID: 2347
		[Token(Token = "0x400092B")]
		[FieldOffset(Offset = "0x0")]
		public System.Collections.Generic.List<T> removedItems;

		// Token: 0x0400092C RID: 2348
		[Token(Token = "0x400092C")]
		[FieldOffset(Offset = "0x0")]
		public int insertIndex;

		// Token: 0x0400092D RID: 2349
		[Token(Token = "0x400092D")]
		[FieldOffset(Offset = "0x0")]
		public int removeIndex;
	}
}
