using System;
using Il2CppDummyDll;
using UnityEngine;

namespace MidiJack
{
	// Token: 0x0200019E RID: 414
	[Token(Token = "0x200019E")]
	public class MidiStateUpdater : MonoBehaviour
	{
		// Token: 0x06000A84 RID: 2692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A84")]
		[Address(RVA = "0x2C4C60", Offset = "0x2C3C60", VA = "0x102C4C60")]
		public static void CreateGameObject(MidiStateUpdater.Callback callback)
		{
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A85")]
		[Address(RVA = "0x2C4D10", Offset = "0x2C3D10", VA = "0x102C4D10")]
		private void Update()
		{
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A86")]
		[Address(RVA = "0x1C0B60", Offset = "0x1BFB60", VA = "0x101C0B60")]
		public MidiStateUpdater()
		{
		}

		// Token: 0x04000AD4 RID: 2772
		[Token(Token = "0x4000AD4")]
		[FieldOffset(Offset = "0xC")]
		private MidiStateUpdater.Callback _callback;

		// Token: 0x0200019F RID: 415
		// (Invoke) Token: 0x06000A88 RID: 2696
		[Token(Token = "0x200019F")]
		public delegate void Callback();
	}
}
