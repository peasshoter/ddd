using System;
using AudioSynthesis.Bank;
using AudioSynthesis.Synthesis;
using Il2CppDummyDll;
using UnityEngine;
using UnityMidi;

// Token: 0x0200006C RID: 108
[Token(Token = "0x200006C")]
public class MidiPlayer : MonoBehaviour
{
	// Token: 0x1700002C RID: 44
	// (get) Token: 0x060002BC RID: 700 RVA: 0x00002052 File Offset: 0x00000252
	[Token(Token = "0x1700002C")]
	public static MidiPlayer Instance
	{
		[Token(Token = "0x60002BC")]
		[Address(RVA = "0x23E7E0", Offset = "0x23D7E0", VA = "0x1023E7E0")]
		get
		{
			return null;
		}
	}

	// Token: 0x060002BD RID: 701 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002BD")]
	[Address(RVA = "0x23E4E0", Offset = "0x23D4E0", VA = "0x1023E4E0")]
	public void Awake()
	{
	}

	// Token: 0x060002BE RID: 702 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002BE")]
	[Address(RVA = "0x23E5D0", Offset = "0x23D5D0", VA = "0x1023E5D0")]
	public void LoadBank(PatchBank bank)
	{
	}

	// Token: 0x060002BF RID: 703 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002BF")]
	[Address(RVA = "0x23E750", Offset = "0x23D750", VA = "0x1023E750")]
	public void Stop()
	{
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002C0")]
	[Address(RVA = "0x23E720", Offset = "0x23D720", VA = "0x1023E720")]
	public void Play()
	{
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002C1")]
	[Address(RVA = "0x23E640", Offset = "0x23D640", VA = "0x1023E640")]
	public void NoteOn(int channel, int note, int velocity)
	{
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002C2")]
	[Address(RVA = "0x23E610", Offset = "0x23D610", VA = "0x1023E610")]
	public void NoteOff(int channel, int note)
	{
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002C3")]
	[Address(RVA = "0x23E670", Offset = "0x23D670", VA = "0x1023E670")]
	private void OnAudioFilterRead(float[] data, int channel)
	{
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x60002C4")]
	[Address(RVA = "0x23E7B0", Offset = "0x23D7B0", VA = "0x1023E7B0")]
	public MidiPlayer()
	{
	}

	// Token: 0x040002EF RID: 751
	[Token(Token = "0x40002EF")]
	[FieldOffset(Offset = "0x0")]
	private static MidiPlayer m_Instance;

	// Token: 0x040002F0 RID: 752
	[Token(Token = "0x40002F0")]
	[FieldOffset(Offset = "0xC")]
	[SerializeField]
	private StreamingAssetResouce bankSource;

	// Token: 0x040002F1 RID: 753
	[Token(Token = "0x40002F1")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	private int channel;

	// Token: 0x040002F2 RID: 754
	[Token(Token = "0x40002F2")]
	[FieldOffset(Offset = "0x14")]
	[SerializeField]
	private int sampleRate;

	// Token: 0x040002F3 RID: 755
	[Token(Token = "0x40002F3")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private int bufferSize;

	// Token: 0x040002F4 RID: 756
	[Token(Token = "0x40002F4")]
	[FieldOffset(Offset = "0x1C")]
	private Synthesizer synthesizer;

	// Token: 0x040002F5 RID: 757
	[Token(Token = "0x40002F5")]
	[FieldOffset(Offset = "0x20")]
	private AudioSource audioSource;

	// Token: 0x040002F6 RID: 758
	[Token(Token = "0x40002F6")]
	[FieldOffset(Offset = "0x24")]
	private PatchBank patchBank;

	// Token: 0x040002F7 RID: 759
	[Token(Token = "0x40002F7")]
	[FieldOffset(Offset = "0x28")]
	private int bufferHead;

	// Token: 0x040002F8 RID: 760
	[Token(Token = "0x40002F8")]
	[FieldOffset(Offset = "0x2C")]
	private float[] currentBuffer;
}
