using System;
using AudioSynthesis.Bank.Patches;
using Il2CppDummyDll;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x02000219 RID: 537
	[Token(Token = "0x2000219")]
	internal class Voice
	{
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000149")]
		public Patch Patch
		{
			[Token(Token = "0x6000CB2")]
			[Address(RVA = "0x1BF240", Offset = "0x1BE240", VA = "0x101BF240")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700014A")]
		public VoiceParameters VoiceParams
		{
			[Token(Token = "0x6000CB3")]
			[Address(RVA = "0x1D0AB0", Offset = "0x1CFAB0", VA = "0x101D0AB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CB4")]
		[Address(RVA = "0x2D9410", Offset = "0x2D8410", VA = "0x102D9410")]
		public Voice()
		{
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CB5")]
		[Address(RVA = "0x2D92D0", Offset = "0x2D82D0", VA = "0x102D92D0")]
		public void Start()
		{
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CB6")]
		[Address(RVA = "0x2D9340", Offset = "0x2D8340", VA = "0x102D9340")]
		public void Stop()
		{
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CB7")]
		[Address(RVA = "0x2D9320", Offset = "0x2D8320", VA = "0x102D9320")]
		public void StopImmediately()
		{
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CB8")]
		[Address(RVA = "0x2D9290", Offset = "0x2D8290", VA = "0x102D9290")]
		public void Process(int startIndex, int endIndex)
		{
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CB9")]
		[Address(RVA = "0x2D9200", Offset = "0x2D8200", VA = "0x102D9200")]
		public void Configure(int channel, int note, int velocity, Patch patch, SynthParameters synthParams)
		{
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000CBA")]
		[Address(RVA = "0x2D9380", Offset = "0x2D8380", VA = "0x102D9380", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000BDD RID: 3037
		[Token(Token = "0x4000BDD")]
		[FieldOffset(Offset = "0x8")]
		private Patch patch;

		// Token: 0x04000BDE RID: 3038
		[Token(Token = "0x4000BDE")]
		[FieldOffset(Offset = "0xC")]
		private VoiceParameters voiceparams;
	}
}
