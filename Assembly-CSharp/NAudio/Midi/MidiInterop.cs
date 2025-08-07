using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace NAudio.Midi
{
	// Token: 0x0200018B RID: 395
	[Token(Token = "0x200018B")]
	public class MidiInterop
	{
		// Token: 0x06000A0E RID: 2574
		[Token(Token = "0x6000A0E")]
		[Address(RVA = "0x2C3460", Offset = "0x2C2460", VA = "0x102C3460")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiConnect(System.IntPtr hMidiIn, System.IntPtr hMidiOut, System.IntPtr pReserved);

		// Token: 0x06000A0F RID: 2575
		[Token(Token = "0x6000A0F")]
		[Address(RVA = "0x2C34C0", Offset = "0x2C24C0", VA = "0x102C34C0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiDisconnect(System.IntPtr hMidiIn, System.IntPtr hMidiOut, System.IntPtr pReserved);

		// Token: 0x06000A10 RID: 2576
		[Token(Token = "0x6000A10")]
		[Address(RVA = "0x2C3520", Offset = "0x2C2520", VA = "0x102C3520")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiInAddBuffer(System.IntPtr hMidiIn, ref MidiInterop.MIDIHDR lpMidiInHdr, int uSize);

		// Token: 0x06000A11 RID: 2577
		[Token(Token = "0x6000A11")]
		[Address(RVA = "0x2C35F0", Offset = "0x2C25F0", VA = "0x102C35F0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiInClose(System.IntPtr hMidiIn);

		// Token: 0x06000A12 RID: 2578
		[Token(Token = "0x6000A12")]
		[Address(RVA = "0x2C3650", Offset = "0x2C2650", VA = "0x102C3650")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiInGetDevCaps(System.IntPtr deviceId, out MidiInCapabilities capabilities, int size);

		// Token: 0x06000A13 RID: 2579
		[Token(Token = "0x6000A13")]
		[Address(RVA = "0x2C3710", Offset = "0x2C2710", VA = "0x102C3710")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiInGetErrorText(int err, string lpText, int uSize);

		// Token: 0x06000A14 RID: 2580
		[Token(Token = "0x6000A14")]
		[Address(RVA = "0x2C37A0", Offset = "0x2C27A0", VA = "0x102C37A0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiInGetID(System.IntPtr hMidiIn, out int lpuDeviceId);

		// Token: 0x06000A15 RID: 2581
		[Token(Token = "0x6000A15")]
		[Address(RVA = "0x2C3300", Offset = "0x2C2300", VA = "0x102C3300")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern int midiInGetNumDevs();

		// Token: 0x06000A16 RID: 2582
		[Token(Token = "0x6000A16")]
		[Address(RVA = "0x2C3800", Offset = "0x2C2800", VA = "0x102C3800")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiInMessage(System.IntPtr hMidiIn, int msg, System.IntPtr dw1, System.IntPtr dw2);

		// Token: 0x06000A17 RID: 2583
		[Token(Token = "0x6000A17")]
		[Address(RVA = "0x2C38E0", Offset = "0x2C28E0", VA = "0x102C38E0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiInOpen(out System.IntPtr hMidiIn, System.IntPtr uDeviceID, MidiInterop.MidiInCallback callback, System.IntPtr dwInstance, int dwFlags);

		// Token: 0x06000A18 RID: 2584
		[Token(Token = "0x6000A18")]
		[Address(RVA = "0x2C3870", Offset = "0x2C2870", VA = "0x102C3870")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiInOpenWindow(out System.IntPtr hMidiIn, System.IntPtr uDeviceID, System.IntPtr callbackWindowHandle, System.IntPtr dwInstance, int dwFlags);

		// Token: 0x06000A19 RID: 2585
		[Token(Token = "0x6000A19")]
		[Address(RVA = "0x2C3960", Offset = "0x2C2960", VA = "0x102C3960")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiInPrepareHeader(System.IntPtr hMidiIn, ref MidiInterop.MIDIHDR lpMidiInHdr, int uSize);

		// Token: 0x06000A1A RID: 2586
		[Token(Token = "0x6000A1A")]
		[Address(RVA = "0x2C3A30", Offset = "0x2C2A30", VA = "0x102C3A30")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiInReset(System.IntPtr hMidiIn);

		// Token: 0x06000A1B RID: 2587
		[Token(Token = "0x6000A1B")]
		[Address(RVA = "0x2C3A90", Offset = "0x2C2A90", VA = "0x102C3A90")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiInStart(System.IntPtr hMidiIn);

		// Token: 0x06000A1C RID: 2588
		[Token(Token = "0x6000A1C")]
		[Address(RVA = "0x2C3AF0", Offset = "0x2C2AF0", VA = "0x102C3AF0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiInStop(System.IntPtr hMidiIn);

		// Token: 0x06000A1D RID: 2589
		[Token(Token = "0x6000A1D")]
		[Address(RVA = "0x2C3B50", Offset = "0x2C2B50", VA = "0x102C3B50")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiInUnprepareHeader(System.IntPtr hMidiIn, ref MidiInterop.MIDIHDR lpMidiInHdr, int uSize);

		// Token: 0x06000A1E RID: 2590
		[Token(Token = "0x6000A1E")]
		[Address(RVA = "0x2C3C20", Offset = "0x2C2C20", VA = "0x102C3C20")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutCacheDrumPatches(System.IntPtr hMidiOut, int uPatch, System.IntPtr lpKeyArray, int uFlags);

		// Token: 0x06000A1F RID: 2591
		[Token(Token = "0x6000A1F")]
		[Address(RVA = "0x2C3C90", Offset = "0x2C2C90", VA = "0x102C3C90")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutCachePatches(System.IntPtr hMidiOut, int uBank, System.IntPtr lpPatchArray, int uFlags);

		// Token: 0x06000A20 RID: 2592
		[Token(Token = "0x6000A20")]
		[Address(RVA = "0x2C3D00", Offset = "0x2C2D00", VA = "0x102C3D00")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutClose(System.IntPtr hMidiOut);

		// Token: 0x06000A21 RID: 2593
		[Token(Token = "0x6000A21")]
		[Address(RVA = "0x2C3D60", Offset = "0x2C2D60", VA = "0x102C3D60")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutGetErrorText(System.IntPtr err, string lpText, int uSize);

		// Token: 0x06000A22 RID: 2594
		[Token(Token = "0x6000A22")]
		[Address(RVA = "0x2C3DF0", Offset = "0x2C2DF0", VA = "0x102C3DF0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutGetID(System.IntPtr hMidiOut, out int lpuDeviceID);

		// Token: 0x06000A23 RID: 2595
		[Token(Token = "0x6000A23")]
		[Address(RVA = "0x2C3E50", Offset = "0x2C2E50", VA = "0x102C3E50")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern int midiOutGetNumDevs();

		// Token: 0x06000A24 RID: 2596
		[Token(Token = "0x6000A24")]
		[Address(RVA = "0x2C3EB0", Offset = "0x2C2EB0", VA = "0x102C3EB0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutGetVolume(System.IntPtr uDeviceID, ref int lpdwVolume);

		// Token: 0x06000A25 RID: 2597
		[Token(Token = "0x6000A25")]
		[Address(RVA = "0x2C3F10", Offset = "0x2C2F10", VA = "0x102C3F10")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutLongMsg(System.IntPtr hMidiOut, ref MidiInterop.MIDIHDR lpMidiOutHdr, int uSize);

		// Token: 0x06000A26 RID: 2598
		[Token(Token = "0x6000A26")]
		[Address(RVA = "0x2C3FE0", Offset = "0x2C2FE0", VA = "0x102C3FE0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutMessage(System.IntPtr hMidiOut, int msg, System.IntPtr dw1, System.IntPtr dw2);

		// Token: 0x06000A27 RID: 2599
		[Token(Token = "0x6000A27")]
		[Address(RVA = "0x2C4050", Offset = "0x2C3050", VA = "0x102C4050")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutOpen(out System.IntPtr lphMidiOut, System.IntPtr uDeviceID, MidiInterop.MidiOutCallback dwCallback, System.IntPtr dwInstance, int dwFlags);

		// Token: 0x06000A28 RID: 2600
		[Token(Token = "0x6000A28")]
		[Address(RVA = "0x2C40D0", Offset = "0x2C30D0", VA = "0x102C40D0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutPrepareHeader(System.IntPtr hMidiOut, ref MidiInterop.MIDIHDR lpMidiOutHdr, int uSize);

		// Token: 0x06000A29 RID: 2601
		[Token(Token = "0x6000A29")]
		[Address(RVA = "0x2C41A0", Offset = "0x2C31A0", VA = "0x102C41A0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutReset(System.IntPtr hMidiOut);

		// Token: 0x06000A2A RID: 2602
		[Token(Token = "0x6000A2A")]
		[Address(RVA = "0x2C4200", Offset = "0x2C3200", VA = "0x102C4200")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutSetVolume(System.IntPtr hMidiOut, int dwVolume);

		// Token: 0x06000A2B RID: 2603
		[Token(Token = "0x6000A2B")]
		[Address(RVA = "0x2C4260", Offset = "0x2C3260", VA = "0x102C4260")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutShortMsg(System.IntPtr hMidiOut, int dwMsg);

		// Token: 0x06000A2C RID: 2604
		[Token(Token = "0x6000A2C")]
		[Address(RVA = "0x2C42C0", Offset = "0x2C32C0", VA = "0x102C42C0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiOutUnprepareHeader(System.IntPtr hMidiOut, ref MidiInterop.MIDIHDR lpMidiOutHdr, int uSize);

		// Token: 0x06000A2D RID: 2605
		[Token(Token = "0x6000A2D")]
		[Address(RVA = "0x2C4390", Offset = "0x2C3390", VA = "0x102C4390")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiStreamClose(System.IntPtr hMidiStream);

		// Token: 0x06000A2E RID: 2606
		[Token(Token = "0x6000A2E")]
		[Address(RVA = "0x2C43F0", Offset = "0x2C33F0", VA = "0x102C43F0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiStreamOpen(out System.IntPtr hMidiStream, System.IntPtr puDeviceID, int cMidi, System.IntPtr dwCallback, System.IntPtr dwInstance, int fdwOpen);

		// Token: 0x06000A2F RID: 2607
		[Token(Token = "0x6000A2F")]
		[Address(RVA = "0x2C4460", Offset = "0x2C3460", VA = "0x102C4460")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiStreamOut(System.IntPtr hMidiStream, ref MidiInterop.MIDIHDR pmh, int cbmh);

		// Token: 0x06000A30 RID: 2608
		[Token(Token = "0x6000A30")]
		[Address(RVA = "0x2C4530", Offset = "0x2C3530", VA = "0x102C4530")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiStreamPause(System.IntPtr hMidiStream);

		// Token: 0x06000A31 RID: 2609
		[Token(Token = "0x6000A31")]
		[Address(RVA = "0x2C4590", Offset = "0x2C3590", VA = "0x102C4590")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiStreamPosition(System.IntPtr hMidiStream, ref MidiInterop.MMTIME lpmmt, int cbmmt);

		// Token: 0x06000A32 RID: 2610
		[Token(Token = "0x6000A32")]
		[Address(RVA = "0x2C45F0", Offset = "0x2C35F0", VA = "0x102C45F0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiStreamProperty(System.IntPtr hMidiStream, System.IntPtr lppropdata, int dwProperty);

		// Token: 0x06000A33 RID: 2611
		[Token(Token = "0x6000A33")]
		[Address(RVA = "0x2C4650", Offset = "0x2C3650", VA = "0x102C4650")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiStreamRestart(System.IntPtr hMidiStream);

		// Token: 0x06000A34 RID: 2612
		[Token(Token = "0x6000A34")]
		[Address(RVA = "0x2C46B0", Offset = "0x2C36B0", VA = "0x102C46B0")]
		[System.Runtime.InteropServices.PreserveSig]
		public static extern MmResult midiStreamStop(System.IntPtr hMidiStream);

		// Token: 0x06000A35 RID: 2613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A35")]
		[Address(RVA = "0x1BFE80", Offset = "0x1BEE80", VA = "0x101BFE80")]
		public MidiInterop()
		{
		}

		// Token: 0x04000A93 RID: 2707
		[Token(Token = "0x4000A93")]
		public const int CALLBACK_FUNCTION = 196608;

		// Token: 0x04000A94 RID: 2708
		[Token(Token = "0x4000A94")]
		public const int CALLBACK_NULL = 0;

		// Token: 0x0200018C RID: 396
		[Token(Token = "0x200018C")]
		public enum MidiInMessage
		{
			// Token: 0x04000A96 RID: 2710
			[Token(Token = "0x4000A96")]
			Open = 961,
			// Token: 0x04000A97 RID: 2711
			[Token(Token = "0x4000A97")]
			Close,
			// Token: 0x04000A98 RID: 2712
			[Token(Token = "0x4000A98")]
			Data,
			// Token: 0x04000A99 RID: 2713
			[Token(Token = "0x4000A99")]
			LongData,
			// Token: 0x04000A9A RID: 2714
			[Token(Token = "0x4000A9A")]
			Error,
			// Token: 0x04000A9B RID: 2715
			[Token(Token = "0x4000A9B")]
			LongError,
			// Token: 0x04000A9C RID: 2716
			[Token(Token = "0x4000A9C")]
			MoreData = 972
		}

		// Token: 0x0200018D RID: 397
		[Token(Token = "0x200018D")]
		public enum MidiOutMessage
		{
			// Token: 0x04000A9E RID: 2718
			[Token(Token = "0x4000A9E")]
			Open = 967,
			// Token: 0x04000A9F RID: 2719
			[Token(Token = "0x4000A9F")]
			Close,
			// Token: 0x04000AA0 RID: 2720
			[Token(Token = "0x4000AA0")]
			Done
		}

		// Token: 0x0200018E RID: 398
		// (Invoke) Token: 0x06000A37 RID: 2615
		[Token(Token = "0x200018E")]
		public delegate void MidiInCallback(System.IntPtr midiInHandle, MidiInterop.MidiInMessage message, System.IntPtr userData, System.IntPtr messageParameter1, System.IntPtr messageParameter2);

		// Token: 0x0200018F RID: 399
		// (Invoke) Token: 0x06000A3B RID: 2619
		[Token(Token = "0x200018F")]
		public delegate void MidiOutCallback(System.IntPtr midiInHandle, MidiInterop.MidiOutMessage message, System.IntPtr userData, System.IntPtr messageParameter1, System.IntPtr messageParameter2);

		// Token: 0x02000190 RID: 400
		[Token(Token = "0x2000190")]
		public struct MMTIME
		{
			// Token: 0x04000AA1 RID: 2721
			[Token(Token = "0x4000AA1")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int wType;

			// Token: 0x04000AA2 RID: 2722
			[Token(Token = "0x4000AA2")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
			public int u;
		}

		// Token: 0x02000191 RID: 401
		[Token(Token = "0x2000191")]
		public struct MIDIEVENT
		{
			// Token: 0x04000AA3 RID: 2723
			[Token(Token = "0x4000AA3")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int dwDeltaTime;

			// Token: 0x04000AA4 RID: 2724
			[Token(Token = "0x4000AA4")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
			public int dwStreamID;

			// Token: 0x04000AA5 RID: 2725
			[Token(Token = "0x4000AA5")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
			public int dwEvent;

			// Token: 0x04000AA6 RID: 2726
			[Token(Token = "0x4000AA6")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
			public int dwParms;
		}

		// Token: 0x02000192 RID: 402
		[Token(Token = "0x2000192")]
		public struct MIDIHDR
		{
			// Token: 0x04000AA7 RID: 2727
			[Token(Token = "0x4000AA7")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public System.IntPtr lpData;

			// Token: 0x04000AA8 RID: 2728
			[Token(Token = "0x4000AA8")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
			public int dwBufferLength;

			// Token: 0x04000AA9 RID: 2729
			[Token(Token = "0x4000AA9")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
			public int dwBytesRecorded;

			// Token: 0x04000AAA RID: 2730
			[Token(Token = "0x4000AAA")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
			public System.IntPtr dwUser;

			// Token: 0x04000AAB RID: 2731
			[Token(Token = "0x4000AAB")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			public int dwFlags;

			// Token: 0x04000AAC RID: 2732
			[Token(Token = "0x4000AAC")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
			public System.IntPtr lpNext;

			// Token: 0x04000AAD RID: 2733
			[Token(Token = "0x4000AAD")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			public System.IntPtr reserved;

			// Token: 0x04000AAE RID: 2734
			[Token(Token = "0x4000AAE")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
			public int dwOffset;

			// Token: 0x04000AAF RID: 2735
			[Token(Token = "0x4000AAF")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			public System.IntPtr[] dwReserved;
		}

		// Token: 0x02000193 RID: 403
		[Token(Token = "0x2000193")]
		public struct MIDIPROPTEMPO
		{
			// Token: 0x04000AB0 RID: 2736
			[Token(Token = "0x4000AB0")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int cbStruct;

			// Token: 0x04000AB1 RID: 2737
			[Token(Token = "0x4000AB1")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
			public int dwTempo;
		}
	}
}
