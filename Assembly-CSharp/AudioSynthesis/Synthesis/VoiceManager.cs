using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x0200021A RID: 538
	[Token(Token = "0x200021A")]
	internal class VoiceManager
	{
		// Token: 0x06000CBB RID: 3259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CBB")]
		[Address(RVA = "0x2D8770", Offset = "0x2D7770", VA = "0x102D8770")]
		public VoiceManager(int voiceCount)
		{
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000CBC")]
		[Address(RVA = "0x2D7EC0", Offset = "0x2D6EC0", VA = "0x102D7EC0")]
		public Voice GetFreeVoice()
		{
			return null;
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CBD")]
		[Address(RVA = "0x2D7CD0", Offset = "0x2D6CD0", VA = "0x102D7CD0")]
		public void AddToRegistry(Voice voice)
		{
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CBE")]
		[Address(RVA = "0x2D8100", Offset = "0x2D7100", VA = "0x102D8100")]
		public void RemoveFromRegistry(int channel, int note)
		{
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CBF")]
		[Address(RVA = "0x2D81B0", Offset = "0x2D71B0", VA = "0x102D81B0")]
		public void RemoveFromRegistry(Voice voice)
		{
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CC0")]
		[Address(RVA = "0x2D7DA0", Offset = "0x2D6DA0", VA = "0x102D7DA0")]
		public void ClearRegistry()
		{
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CC1")]
		[Address(RVA = "0x2D85D0", Offset = "0x2D75D0", VA = "0x102D85D0")]
		public void UnloadPatches()
		{
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000CC2")]
		[Address(RVA = "0x2D83E0", Offset = "0x2D73E0", VA = "0x102D83E0")]
		private Voice StealOldest()
		{
			return null;
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000CC3")]
		[Address(RVA = "0x2D84B0", Offset = "0x2D74B0", VA = "0x102D84B0")]
		private Voice StealQuietestVoice()
		{
			return null;
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000CC4")]
		[Address(RVA = "0x2D82C0", Offset = "0x2D72C0", VA = "0x102D82C0")]
		private Voice StealLowestScore()
		{
			return null;
		}

		// Token: 0x04000BDF RID: 3039
		[Token(Token = "0x4000BDF")]
		[FieldOffset(Offset = "0x8")]
		public VoiceStealEnum stealingMethod;

		// Token: 0x04000BE0 RID: 3040
		[Token(Token = "0x4000BE0")]
		[FieldOffset(Offset = "0xC")]
		public int polyphony;

		// Token: 0x04000BE1 RID: 3041
		[Token(Token = "0x4000BE1")]
		[FieldOffset(Offset = "0x10")]
		public LinkedList<Voice> freeVoices;

		// Token: 0x04000BE2 RID: 3042
		[Token(Token = "0x4000BE2")]
		[FieldOffset(Offset = "0x14")]
		public LinkedList<Voice> activeVoices;

		// Token: 0x04000BE3 RID: 3043
		[Token(Token = "0x4000BE3")]
		[FieldOffset(Offset = "0x18")]
		public VoiceManager.VoiceNode[,] registry;

		// Token: 0x04000BE4 RID: 3044
		[Token(Token = "0x4000BE4")]
		[FieldOffset(Offset = "0x1C")]
		private Voice[] voicePool;

		// Token: 0x04000BE5 RID: 3045
		[Token(Token = "0x4000BE5")]
		[FieldOffset(Offset = "0x20")]
		private Stack<VoiceManager.VoiceNode> vnodes;

		// Token: 0x0200021B RID: 539
		[Token(Token = "0x200021B")]
		public class VoiceNode
		{
			// Token: 0x06000CC5 RID: 3269 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000CC5")]
			[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
			public VoiceNode()
			{
			}

			// Token: 0x04000BE6 RID: 3046
			[Token(Token = "0x4000BE6")]
			[FieldOffset(Offset = "0x8")]
			public Voice Value;

			// Token: 0x04000BE7 RID: 3047
			[Token(Token = "0x4000BE7")]
			[FieldOffset(Offset = "0xC")]
			public VoiceManager.VoiceNode Next;
		}
	}
}
