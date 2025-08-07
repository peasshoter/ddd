using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace SpMsh
{
	// Token: 0x02000172 RID: 370
	[Token(Token = "0x2000172")]
	[System.Serializable]
	public class TrackSegment
	{
		// Token: 0x06000974 RID: 2420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000974")]
		[Address(RVA = "0x2CB140", Offset = "0x2CA140", VA = "0x102CB140")]
		public TrackSegment()
		{
		}

		// Token: 0x04000965 RID: 2405
		[Token(Token = "0x4000965")]
		[FieldOffset(Offset = "0x8")]
		public System.Collections.Generic.List<TransformedMesh> transformedMeshes;
	}
}
