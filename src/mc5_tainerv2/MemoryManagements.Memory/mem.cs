using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using G5gHbMB3ATdq0HH3IlY;

namespace MemoryManagements.Memory;

public class mem
{
	[Flags]
	private enum wmBKsHmZ9mgMLqMoBNb : uint
	{

	}

	private struct ACv4gTmG77sZoW6rDDd
	{
		public nint ynWmX14shs;

		public nint pRkmhehF2d;

		public uint EefmejekTl;

		public nint jUUmxJgYDA;

		public uint V7HmCmtbEf;

		public uint fctm4EYjpD;

		public uint cQTmy6teSX;
	}

	public static nint hProcess;

	public static int pid;

	internal static mem xUVq8oGsOjwboDSYPtA;

	[DllImport("kernel32.dll", EntryPoint = "VirtualAllocEx", ExactSpelling = true, SetLastError = true)]
	private static extern nint JENmtNxR6F(nint P_0, nint P_1, uint P_2, uint P_3, uint P_4);

	[DllImport("kernel32.dll", EntryPoint = "OpenProcess", SetLastError = true)]
	private static extern nint ED5maOd1mS(wmBKsHmZ9mgMLqMoBNb P_0, bool P_1, int P_2);

	[DllImport("kernel32.dll", EntryPoint = "ReadProcessMemory", SetLastError = true)]
	private static extern bool QJGmEPAjHh(nint P_0, nint P_1, byte[] P_2, int P_3, out nint P_4);

	[DllImport("kernel32.dll", EntryPoint = "WriteProcessMemory", SetLastError = true)]
	private static extern bool zyGmPqrnAL(nint P_0, nint P_1, byte[] P_2, int P_3, out nint P_4);

	[DllImport("kernel32.dll", EntryPoint = "VirtualQueryEx", SetLastError = true)]
	private static extern bool i6cmq3fafu(nint P_0, nint P_1, out ACv4gTmG77sZoW6rDDd P_2, uint P_3);

	public static bool AttachProcess(string P_0)
	{
		int num = 5;
		int num2 = num;
		Process process = default(Process);
		int num3 = default(int);
		Process[] processes = default(Process[]);
		while (true)
		{
			switch (num2)
			{
			case 3:
				if (process.ProcessName.Equals(P_0))
				{
					num2 = 7;
					break;
				}
				num3++;
				num2 = 2;
				break;
			case 9:
				return true;
			case 4:
				num3 = 0;
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57df97b2c6684a98b942858080c6765d == 0)
				{
					num2 = 0;
				}
				break;
			case 5:
				processes = Process.GetProcesses();
				num2 = 4;
				break;
			case 8:
				return false;
			case 6:
				process = processes[num3];
				num2 = 3;
				break;
			default:
				hProcess = ED5maOd1mS((wmBKsHmZ9mgMLqMoBNb)2035711u, false, pid);
				num2 = 9;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f3021a68ebeb4ddc82783929333bab3a != 0)
				{
					num2 = 1;
				}
				break;
			case 1:
			case 2:
				if (num3 >= processes.Length)
				{
					num2 = 8;
					break;
				}
				goto case 6;
			case 7:
				pid = process.Id;
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b6d0562dbf1e48018c3332793abf363f == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	public static nint GetModuleAddress(string P_0, string P_1)
	{
		int num = 3;
		int num2 = num;
		nint result = default(nint);
		IEnumerator enumerator = default(IEnumerator);
		ProcessModule processModule = default(ProcessModule);
		while (true)
		{
			switch (num2)
			{
			case 1:
				return result;
			case 3:
				result = IntPtr.Zero;
				num2 = 2;
				break;
			default:
				try
				{
					while (true)
					{
						IL_0087:
						int num3;
						if (!enumerator.MoveNext())
						{
							num3 = 0;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_105154cf179944479c7eea999dc17879 != 0)
							{
								num3 = 0;
							}
							goto IL_0069;
						}
						goto IL_00b2;
						IL_00b2:
						processModule = (ProcessModule)enumerator.Current;
						num3 = 4;
						goto IL_0069;
						IL_0069:
						while (true)
						{
							switch (num3)
							{
							case 3:
								goto IL_0087;
							case 2:
								goto IL_00b2;
							case 1:
								result = processModule.BaseAddress;
								num3 = 3;
								continue;
							case 4:
								if (processModule.ModuleName.Equals(P_1.Insert(P_1.Length, ".exe")))
								{
									num3 = 1;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3cc187b0df4a455fba6023e6d7379f05 == 0)
									{
										num3 = 1;
									}
									continue;
								}
								goto IL_0087;
							case 0:
								break;
							}
							break;
						}
						break;
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					int num4 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b663a81713804952a6281ee599436bb0 != 0)
					{
						num4 = 1;
					}
					while (true)
					{
						switch (num4)
						{
						case 1:
							if (disposable != null)
							{
								num4 = 2;
								continue;
							}
							break;
						case 2:
							disposable.Dispose();
							num4 = 0;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_20aa6cdb97ee4fc0a07da03481632afa == 0)
							{
								num4 = 0;
							}
							continue;
						case 0:
							break;
						}
						break;
					}
				}
				goto case 1;
			case 2:
				enumerator = Process.GetProcessesByName(P_0)[0].Modules.GetEnumerator();
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3c7f5a383944b7ea173a90ece22bb55 != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	public static byte[] ReadBytes(nint P_0, int P_1)
	{
		int num = 2;
		int num2 = num;
		byte[] array = default(byte[]);
		while (true)
		{
			nint zero;
			switch (num2)
			{
			default:
				QJGmEPAjHh(hProcess, P_0, array, P_1, out zero);
				num2 = 3;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_44043613aa264975a024a0108e975714 == 0)
				{
					num2 = 2;
				}
				break;
			case 3:
				return array;
			case 1:
				zero = IntPtr.Zero;
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e7980496027c409c82bab99792284b7a == 0)
				{
					num2 = 0;
				}
				break;
			case 2:
				array = new byte[P_1];
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_a775e3ec516a4da8bd5738b98afe392f == 0)
				{
					num2 = 1;
				}
				break;
			}
		}
	}

	public static void WriteBytes(nint P_0, byte[] P_1, int P_2)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			nint zero;
			switch (num2)
			{
			case 2:
				return;
			case 1:
				zero = IntPtr.Zero;
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0ad16ac7138447ffb00cde4c97f222c3 == 0)
				{
					num2 = 0;
				}
				break;
			default:
				zyGmPqrnAL(hProcess, P_0, P_1, P_2, out zero);
				num2 = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_fbc575b43baf476aa071a8ce942aff9f == 0)
				{
					num2 = 2;
				}
				break;
			}
		}
	}

	private static nint f9Bmmq3mKa(nint P_0)
	{
		int num = 6;
		int num2 = num;
		long num5 = default(long);
		nint num4 = default(nint);
		nint num6 = default(nint);
		nint num3 = default(nint);
		while (true)
		{
			switch (num2)
			{
			case 5:
				num5 = 0L;
				num2 = 3;
				continue;
			case 3:
			case 8:
				if (num5 >= 15728640)
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d688d1abc37a49558e324695bc8ee2c4 == 0)
					{
						num2 = 0;
					}
					continue;
				}
				break;
			case 9:
				return num4;
			case 6:
				num6 = P_0;
				num2 = 4;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f5bee73e1d56447e9d034f2acdc9b285 == 0)
				{
					num2 = 5;
				}
				continue;
			case 4:
				num4 = BhGmB9MMqT(IntPtr.Subtract(num6, (int)num5));
				num2 = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d5e5ca4998b845e684de47988a4c0387 == 0)
				{
					num2 = 2;
				}
				continue;
			case 2:
				if (c0XmgDL0uq(hProcess, num3))
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_935d6d0c6492448e8af00a5f54e3f7b8 == 0)
					{
						num2 = 1;
					}
				}
				else if (!c0XmgDL0uq(hProcess, num4))
				{
					num5 += 4096;
					num2 = 6;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6e73af95b89e468dac846fac10dfe0c2 == 0)
					{
						num2 = 8;
					}
				}
				else
				{
					num2 = 9;
				}
				continue;
			default:
				return IntPtr.Zero;
			case 1:
				return num3;
			case 7:
				break;
			}
			num3 = BhGmB9MMqT(IntPtr.Add(num6, (int)num5));
			num2 = 4;
		}
	}

	private static nint BhGmB9MMqT(nint P_0)
	{
		return (nint)(((IntPtr)P_0).ToInt64() & -4096);
	}

	private static bool c0XmgDL0uq(nint P_0, nint P_1)
	{
		int num = 2;
		int num2 = num;
		ACv4gTmG77sZoW6rDDd aCv4gTmG77sZoW6rDDd = default(ACv4gTmG77sZoW6rDDd);
		while (true)
		{
			switch (num2)
			{
			default:
				return aCv4gTmG77sZoW6rDDd.V7HmCmtbEf == 65536;
			case 3:
				return false;
			case 2:
				aCv4gTmG77sZoW6rDDd = default(ACv4gTmG77sZoW6rDDd);
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_a94e62e413214b79a92962e4c04ae572 == 0)
				{
					num2 = 1;
				}
				break;
			case 1:
				if (!i6cmq3fafu(P_0, P_1, out aCv4gTmG77sZoW6rDDd, (uint)Marshal.SizeOf(typeof(ACv4gTmG77sZoW6rDDd))))
				{
					num2 = 3;
					break;
				}
				goto default;
			}
		}
	}

	public static nint AllocateMemory(nint P_0)
	{
		int num = 1;
		int num2 = num;
		nint num3 = default(nint);
		while (true)
		{
			switch (num2)
			{
			case 2:
				return JENmtNxR6F(hProcess, num3, 4096u, 12288u, 64u);
			case 1:
				num3 = f9Bmmq3mKa(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57f90b24cbf34e718bd7370c78cef7a4 == 0)
				{
					num2 = 0;
				}
				continue;
			}
			if (num3 == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			num2 = 2;
			if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3c7f5a383944b7ea173a90ece22bb55 != 0)
			{
				num2 = 2;
			}
		}
	}

	public static void CodeInjection32Bit(nint P_0, nint P_1, int P_2, byte[] P_3)
	{
		int num = 6;
		int num2 = num;
		int num3 = default(int);
		List<byte> list = default(List<byte>);
		List<byte> list2 = default(List<byte>);
		while (true)
		{
			switch (num2)
			{
			case 13:
				num3++;
				num2 = 3;
				break;
			case 2:
				num3 = 0;
				num2 = 8;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f3021a68ebeb4ddc82783929333bab3a != 0)
				{
					num2 = 4;
				}
				break;
			case 7:
			case 11:
				list = new List<byte> { 233 };
				num2 = 15;
				break;
			case 1:
				WriteBytes(P_0, list2.ToArray(), list2.Count);
				num2 = 10;
				break;
			case 10:
				return;
			case 5:
				list2.AddRange(BitConverter.GetBytes((int)((long)P_1 - (long)P_0) - 5));
				num2 = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57df97b2c6684a98b942858080c6765d != 0)
				{
					num2 = 4;
				}
				break;
			case 6:
				list2 = new List<byte> { 233 };
				num2 = 5;
				break;
			case 14:
				WriteBytes(P_1 + P_3.Length, list.ToArray(), 5);
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d5e5ca4998b845e684de47988a4c0387 != 0)
				{
					num2 = 1;
				}
				break;
			default:
				WriteBytes(P_1, P_3, P_3.Length);
				num2 = 14;
				break;
			case 3:
			case 8:
				if (num3 < P_2 - 5)
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3d4ebb93078429c89f054f752090175 == 0)
					{
						num2 = 12;
					}
					break;
				}
				goto case 7;
			case 9:
			case 12:
				list2.Add(144);
				num2 = 10;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_381eb5a8c0ca41779c5115eb66299868 == 0)
				{
					num2 = 13;
				}
				break;
			case 4:
				if (P_2 <= 5)
				{
					num2 = 11;
					break;
				}
				goto case 2;
			case 15:
				list.AddRange(BitConverter.GetBytes((int)((long)P_0 + (long)P_2 - ((long)P_1 + (long)P_3.Length)) - 5));
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_07245b7d3dfb4424a13ebc481abd10bb == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	public static void CodeInjection64Bit(nint P_0, nint P_1, int P_2, byte[] P_3)
	{
		int num = 9;
		long num4 = default(long);
		List<byte> list2 = default(List<byte>);
		long num5 = default(long);
		List<byte> list = default(List<byte>);
		int num3 = default(int);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 8:
					if (num4 < -2147483648)
					{
						num2 = 17;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_4221ef75c67149a3bdfbd5301ca7e579 == 0)
						{
							num2 = 9;
						}
						continue;
					}
					goto case 22;
				case 6:
					WriteBytes(P_1 + P_3.Length, list2.ToArray(), list2.Count);
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_eb54be1a794a45a8a29ae2ae334c457f == 0)
					{
						num2 = 1;
					}
					continue;
				case 10:
					list2.AddRange(BitConverter.GetBytes((int)num5));
					num2 = 20;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3f4185dd1e3a4d288f3d78b338756245 != 0)
					{
						num2 = 17;
					}
					continue;
				case 11:
					if (P_2 > 5)
					{
						num2 = 3;
						continue;
					}
					goto case 21;
				case 23:
					if (num5 <= 2147483647)
					{
						num2 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b01146c1d1054c13a53225ec9e6f5f8a != 0)
						{
							num2 = 0;
						}
						continue;
					}
					goto case 5;
				case 14:
					return;
				case 5:
					throw new Exception("Jump back offset is out of 32-bit range. Injection address too far.");
				default:
					list2 = new List<byte> { 233 };
					num2 = 10;
					continue;
				case 16:
				case 17:
					throw new Exception("Jump offset is out of 32-bit range. Injection address too far.");
				case 13:
					list = new List<byte> { 233 };
					num2 = 3;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c6df5de9c1bd490596ea98330335fbfb != 0)
					{
						num2 = 15;
					}
					continue;
				case 3:
					num3 = 0;
					num2 = 11;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6e73af95b89e468dac846fac10dfe0c2 == 0)
					{
						num2 = 12;
					}
					continue;
				case 19:
					if (num5 >= -2147483648)
					{
						num2 = 23;
						continue;
					}
					goto case 5;
				case 1:
					WriteBytes(P_0, list.ToArray(), list.Count);
					num2 = 14;
					continue;
				case 9:
					break;
				case 20:
					WriteBytes(P_1, P_3, P_3.Length);
					num2 = 6;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3ede170b705e4be88b2c0c7537279d4c == 0)
					{
						num2 = 4;
					}
					continue;
				case 15:
					list.AddRange(BitConverter.GetBytes((int)num4));
					num2 = 8;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f5bee73e1d56447e9d034f2acdc9b285 == 0)
					{
						num2 = 11;
					}
					continue;
				case 22:
					if (num4 <= 2147483647)
					{
						num2 = 11;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5b25b3850c244a53aef57ffee988fed5 != 0)
						{
							num2 = 13;
						}
						continue;
					}
					goto case 16;
				case 18:
					num3++;
					num2 = 4;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_a775e3ec516a4da8bd5738b98afe392f == 0)
					{
						num2 = 4;
					}
					continue;
				case 2:
				case 7:
					list.Add(144);
					num2 = 18;
					continue;
				case 21:
					num5 = (long)P_0 + (long)P_2 - ((long)P_1 + (long)P_3.Length) - 5;
					num2 = 19;
					continue;
				case 4:
				case 12:
					if (num3 < P_2 - 5)
					{
						num2 = 7;
						continue;
					}
					goto case 21;
				}
				break;
			}
			num4 = (long)P_1 - (long)P_0 - 5;
			num = 8;
		}
	}

	static mem()
	{
		int num = 3;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 3:
				KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
				num2 = 2;
				break;
			case 1:
				pid = 0;
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a853baae1c7484abd9948806b6d70cd == 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			case 2:
				hProcess = IntPtr.Zero;
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67964ca2efc248ef84d7a9c4e2ea45d2 == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	internal static bool I5XHElGfkmJ9Cim7vZy()
	{
		return xUVq8oGsOjwboDSYPtA == null;
	}

	internal static mem kYTNbrGtn3HhnXmUMDp()
	{
		return xUVq8oGsOjwboDSYPtA;
	}
}
