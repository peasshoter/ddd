using System;
using Il2CppDummyDll;
using UnityEngine;

namespace SpMsh
{
	// Token: 0x02000182 RID: 386
	[Token(Token = "0x2000182")]
	public static class UOUtility
	{
		// Token: 0x060009D8 RID: 2520 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60009D8")]
		[Address(RVA = "0x2CC290", Offset = "0x2CB290", VA = "0x102CC290")]
		public static GameObject Create(string name, GameObject parent, params System.Type[] components)
		{
			return null;
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60009D9")]
		[Address(RVA = "0x2CC6D0", Offset = "0x2CB6D0", VA = "0x102CC6D0")]
		public static GameObject Instantiate(GameObject prefab, Transform parent)
		{
			return null;
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009DA")]
		[Address(RVA = "0x2CC5F0", Offset = "0x2CB5F0", VA = "0x102CC5F0")]
		public static void Destroy(GameObject go)
		{
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009DB")]
		[Address(RVA = "0x2CC660", Offset = "0x2CB660", VA = "0x102CC660")]
		public static void Destroy(Component comp)
		{
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009DC")]
		[Address(RVA = "0x2CC410", Offset = "0x2CB410", VA = "0x102CC410")]
		public static void DestroyChildren(GameObject go)
		{
		}
	}
}
