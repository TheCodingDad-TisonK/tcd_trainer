using System;
using G5gHbMB3ATdq0HH3IlY;
using MemoryManagements.Memory;

namespace mc5_tainerv2;

public class Offcets
{
	public nint module_handle;

	public nint radarAllocatedMemory;

	public nint wallhackAllocatedMemory;

	public nint amo1AllocatedMemory;

	public nint amo2AllocatedMemory;

	public nint speedAllocatedMemory;

	public nint vip10AllocatedMemory;

	public nint endmissionAllocatedMemory;

	public nint battalpassAllocatedMemory;

	public nint norecoilAllocatedMemory;

	public nint crditAllocatedMemory;

	public nint moreamoAllocatedMemory;

	public nint TotalGrenadekillsAllocatedMemory;

	public nint HeadshootsAllocatedMemory;

	public nint timeAllocatedMemory;

	public nint headshootAllocatedMemory;

	public nint disconnectAllocatedMemory;

	public nint clampAllocatedMemory;

	public nint skipAllocatedMemory;

	public nint nogravAllocatedMemory;

	public nint unlookAllocatedMemory;

	public int radarOffset;

	public byte[] originalradar;

	public int wallhackOffset;

	public byte[] originalwallhack;

	public int amo1Offset;

	public byte[] originalamo1;

	public int amo2Offset;

	public byte[] originalamo2;

	public int speedOffset;

	public byte[] originalspeed;

	public int vipOffset;

	public byte[] originalvip;

	public int endmissionOffset;

	public byte[] originalendmission;

	public int battalpassOffset;

	public byte[] originalbattalpass;

	public int norecoilOffset;

	public int crditOffset;

	public byte[] originalcrdit;

	public int moreamoOffset;

	public byte[] originalmoreamo;

	public int TotalGrenadekillsOffset;

	public byte[] originalTotalGrenadekills;

	public int HeadshootsOffset;

	public byte[] originalHeadshoots;

	public int timeOffset;

	public byte[] originaltime;

	public int headshootOffset;

	public byte[] originalheadshoot;

	public int disconnectOffset;

	public byte[] originaldisconnect;

	public int clampOffset;

	public byte[] originalclamp;

	public int skipOffset;

	public byte[] originalskip;

	public int unlookOffset;

	public byte[] originalunlook;

	public int nogravOffset;

	private static Offcets yQRs0aZFXMbxVyqLp2S;

	public Offcets()
	{
		KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
		module_handle = IntPtr.Zero;
		radarAllocatedMemory = IntPtr.Zero;
		wallhackAllocatedMemory = IntPtr.Zero;
		amo1AllocatedMemory = IntPtr.Zero;
		amo2AllocatedMemory = IntPtr.Zero;
		speedAllocatedMemory = IntPtr.Zero;
		vip10AllocatedMemory = IntPtr.Zero;
		endmissionAllocatedMemory = IntPtr.Zero;
		battalpassAllocatedMemory = IntPtr.Zero;
		norecoilAllocatedMemory = IntPtr.Zero;
		crditAllocatedMemory = IntPtr.Zero;
		moreamoAllocatedMemory = IntPtr.Zero;
		TotalGrenadekillsAllocatedMemory = IntPtr.Zero;
		HeadshootsAllocatedMemory = IntPtr.Zero;
		timeAllocatedMemory = IntPtr.Zero;
		headshootAllocatedMemory = IntPtr.Zero;
		disconnectAllocatedMemory = IntPtr.Zero;
		clampAllocatedMemory = IntPtr.Zero;
		skipAllocatedMemory = IntPtr.Zero;
		nogravAllocatedMemory = IntPtr.Zero;
		unlookAllocatedMemory = IntPtr.Zero;
		radarOffset = 5949553;
		wallhackOffset = 1389851;
		amo1Offset = 2164250;
		amo2Offset = 2163032;
		speedOffset = 3750326;
		vipOffset = 6900087;
		endmissionOffset = 1161529;
		battalpassOffset = 848236;
		norecoilOffset = 3855463;
		crditOffset = 1894406;
		moreamoOffset = 2173524;
		TotalGrenadekillsOffset = 1234639;
		HeadshootsOffset = 1234495;
		timeOffset = 6897655;
		headshootOffset = 11445313;
		disconnectOffset = 2193475;
		clampOffset = 2171212;
		skipOffset = 8102005;
		unlookOffset = 7727201;
		nogravOffset = 3750649;
		
		int num = 15;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 11:
				vip10AllocatedMemory = mem.AllocateMemory(module_handle);
				num = 22;
				break;
			case 18:
				HeadshootsAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_36bed8dfbad44f35b66bda0a319d325c != 0)
				{
					num = 1;
				}
				break;
			case 12:
			{
				crditAllocatedMemory = mem.AllocateMemory(module_handle);
				int num2 = 2;
				num = num2;
				break;
			}
			case 9:
				clampAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 3;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_fbc575b43baf476aa071a8ce942aff9f == 0)
				{
					num = 17;
				}
				break;
			case 21:
				amo2AllocatedMemory = mem.AllocateMemory(module_handle);
				num = 8;
				break;
			case 20:
				headshootAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 6;
				break;
			case 6:
				disconnectAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 9;
				break;
			case 13:
				nogravAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f3021a68ebeb4ddc82783929333bab3a == 0)
				{
					num = 3;
				}
				break;
			case 22:
				endmissionAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c6df5de9c1bd490596ea98330335fbfb != 0)
				{
					num = 5;
				}
				break;
			case 17:
				skipAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 13;
				break;
			case 2:
				moreamoAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 19;
				break;
			case 15:
				mem.AttachProcess("WindowsEntryPoint.Windows_W10");
				num = 14;
				break;
			case 4:
				radarAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 4;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3f4185dd1e3a4d288f3d78b338756245 == 0)
				{
					num = 7;
				}
				break;
			case 5:
				battalpassAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 16;
				break;
			case 7:
				wallhackAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 10;
				break;
			case 0:
				return;
			case 14:
				module_handle = mem.GetModuleAddress("WindowsEntryPoint.Windows_W10", "WindowsEntryPoint.Windows_W10");
				num = 4;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_13e4a1b2efd84d9d98d5c32091e0ef0b == 0)
				{
					num = 1;
				}
				break;
			case 10:
				amo1AllocatedMemory = mem.AllocateMemory(module_handle);
				num = 21;
				break;
			case 1:
				timeAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 13;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_25323fbc22454f5e992edde16692fefa != 0)
				{
					num = 20;
				}
				break;
			case 8:
				speedAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 11;
				break;
			case 19:
				TotalGrenadekillsAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 15;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_dba8c9565d9546968f6de807a802b620 != 0)
				{
					num = 18;
				}
				break;
			case 16:
				norecoilAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6565c4ac9b56433ca46d113e407c860f == 0)
				{
					num = 12;
				}
				break;
			case 3:
				unlookAllocatedMemory = mem.AllocateMemory(module_handle);
				num = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_4221ef75c67149a3bdfbd5301ca7e579 == 0)
				{
					num = 0;
				}
				break;
			}
		}
	}

	internal static bool HC25huZkIbwxW5fL36M()
	{
		return yQRs0aZFXMbxVyqLp2S == null;
	}

	internal static Offcets q016UeZdYOm7VMCO9Gr()
	{
		return yQRs0aZFXMbxVyqLp2S;
	}
}
