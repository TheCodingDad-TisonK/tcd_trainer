using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using ClickableTransparentOverlay;
using G5gHbMB3ATdq0HH3IlY;
using ImGuiNET;
using MemoryManagements.Memory;
using Swed64;
using WindowsInput;
using mSeb5vPPNcFIqkWb1hG;
using mc5_tainerv2;
using vkMNNaPWorOEFH9ULQQ;

namespace mc5;

public class Program : Overlay
{
	public struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private sealed class I75stuaJyGSNCd8TD37<s0KUgeaNSvgZjidHMAN> : IProgress<s0KUgeaNSvgZjidHMAN>
	{
		private readonly Action<s0KUgeaNSvgZjidHMAN> F8gaktpjh9;

		public I75stuaJyGSNCd8TD37(Action<s0KUgeaNSvgZjidHMAN> P_0)
		{
			KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
			
			F8gaktpjh9 = P_0;
		}

		public void Report(s0KUgeaNSvgZjidHMAN lMvusvaFoV2uXAL8rQI)
		{
			F8gaktpjh9(lMvusvaFoV2uXAL8rQI);
		}
	}

	public struct WindowInfo
	{
		public Vector2 Center;

		public Vector2 Size;

		public float Top;

		public float Left;
	}

	[StructLayout(3)]
	[CompilerGenerated]
	private struct _003C_003CRender_003Eb__160_42_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Program _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private static object bBguHcgRyu66yXSlToU;

		private void MoveNext()
		{
			int num = 2;
			int num3 = default(int);
			TaskAwaiter awaiter = default(TaskAwaiter);
			List<Player> list = default(List<Player>);
			Program program = default(Program);
			Player player = default(Player);
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 4:
						_003C_003E1__state = -2;
						num2 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_01e155062d964bc883ad24414b674327 != 0)
						{
							num2 = 0;
						}
						continue;
					case 3:
						return;
					case 2:
						num3 = _003C_003E1__state;
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_13e4a1b2efd84d9d98d5c32091e0ef0b != 0)
						{
							num2 = 1;
						}
						continue;
					case 5:
						try
						{
							int num4;
							if (num3 != 0)
							{
								num4 = 3;
								goto IL_00b9;
							}
							goto IL_02e3;
							IL_02e3:
							awaiter = _003C_003Eu__1;
							num4 = 8;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_be6269c949cf468fa5c3b7df441a9f3e == 0)
							{
								num4 = 14;
							}
							goto IL_00b9;
							IL_00b9:
							while (true)
							{
								switch (num4)
								{
								case 18:
									return;
								case 1:
									num3 = (_003C_003E1__state = -1);
									num4 = 1;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_344c425bfc554ea388b617d7c3cde033 == 0)
									{
										num4 = 5;
									}
									continue;
								default:
									num3 = (_003C_003E1__state = 0);
									num4 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_dd51e8d1eebc46daae26b15388213ffc != 0)
									{
										num4 = 11;
									}
									continue;
								case 4:
									if (list.Count == 0)
									{
										num4 = 8;
										continue;
									}
									goto case 9;
								case 9:
									program.rOED9TJC8(player, list[0]);
									num4 = 10;
									continue;
								case 16:
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									num4 = 18;
									continue;
								case 11:
									_003C_003Eu__1 = awaiter;
									num4 = 16;
									continue;
								case 2:
								case 3:
									if (!program.lHrascsSEo)
									{
										num4 = 6;
										if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_69e3175474ef4938ac8cff7e673b5f65 != 0)
										{
											num4 = 12;
										}
										continue;
									}
									goto case 17;
								case 14:
									_003C_003Eu__1 = default(TaskAwaiter);
									num4 = 1;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e7980496027c409c82bab99792284b7a == 0)
									{
										num4 = 1;
									}
									continue;
								case 7:
									if (awaiter.IsCompleted)
									{
										num4 = 15;
										continue;
									}
									goto default;
								case 5:
								case 15:
									awaiter.GetResult();
									num4 = 2;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c886a5a353bc4e0ba9b37714fcb447e8 == 0)
									{
										num4 = 0;
									}
									continue;
								case 8:
								case 10:
									awaiter = Task.Delay(50).GetAwaiter();
									num4 = 7;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0ad16ac7138447ffb00cde4c97f222c3 == 0)
									{
										num4 = 4;
									}
									continue;
								case 17:
									player = program.gus7VIFuZ();
									num4 = 6;
									continue;
								case 13:
									break;
								case 6:
									list = (from o in program.DQtSg3YUe(player)
										orderby o.magnitude
										select o).ToList();
									num4 = 4;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c8f8739884c44db9a565300ca2e41f9a == 0)
									{
										num4 = 4;
									}
									continue;
								case 12:
									goto end_IL_00b9;
								}
								goto IL_02e3;
								continue;
								end_IL_00b9:
								break;
							}
						}
						catch (Exception exception)
						{
							int num5 = 0;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_14de74af21604d8eb10ae37092fdc6ad != 0)
							{
								num5 = 0;
							}
							while (true)
							{
								switch (num5)
								{
								case 1:
									return;
								case 2:
									_003C_003Et__builder.SetException(exception);
									num5 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c886a5a353bc4e0ba9b37714fcb447e8 != 0)
									{
										num5 = 1;
									}
									break;
								default:
									_003C_003E1__state = -2;
									num5 = 2;
									break;
								}
							}
						}
						goto case 4;
					case 1:
						program = _003C_003E4__this;
						num2 = 5;
						continue;
					}
					break;
				}
				_003C_003Et__builder.SetResult();
				num = 3;
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		internal static bool JnL86ZgL6J3fjbX1tXJ()
		{
			return bBguHcgRyu66yXSlToU == null;
		}

		internal static object hQmgusgK2wtCMbXrXAC()
		{
			return bBguHcgRyu66yXSlToU;
		}
	
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(3)]
	[CompilerGenerated]
	private struct _003C_003CRender_003Eb__160_44_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Program _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		internal static object ICve8PgwIPWKSB8Es7W;

		private void MoveNext()
		{
			int num = 1;
			int num2 = num;
			int num3 = default(int);
			Program program = default(Program);
			List<Player> list = default(List<Player>);
			TaskAwaiter awaiter = default(TaskAwaiter);
			Player player = default(Player);
			while (true)
			{
				switch (num2)
				{
				case 1:
					num3 = _003C_003E1__state;
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_15fe72c5fea948b488c94344a7d01f17 == 0)
					{
						num2 = 0;
					}
					continue;
				default:
					program = _003C_003E4__this;
					num2 = 3;
					continue;
				case 5:
					return;
				case 3:
					try
					{
						int num4;
						if (num3 == 0)
						{
							num4 = 8;
							goto IL_008b;
						}
						goto IL_017a;
						IL_0139:
						int num5 = 5;
						goto IL_0087;
						IL_008b:
						while (true)
						{
							switch (num4)
							{
							case 1:
								return;
							case 10:
								_003C_003Eu__1 = default(TaskAwaiter);
								num4 = 12;
								continue;
							case 12:
								num3 = (_003C_003E1__state = -1);
								num4 = 16;
								continue;
							case 6:
								if (list.Count == 0)
								{
									goto IL_0139;
								}
								goto case 11;
							case 3:
								_003C_003Eu__1 = awaiter;
								num4 = 7;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3ede170b705e4be88b2c0c7537279d4c == 0)
								{
									num4 = 6;
								}
								continue;
							case 7:
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								num4 = 1;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bb1f5d25e2e94368bb8e62432e707b1b == 0)
								{
									num4 = 0;
								}
								continue;
							case 16:
							case 17:
								awaiter.GetResult();
								num4 = 14;
								continue;
							case 8:
							case 9:
								goto IL_020a;
							case 15:
								if (awaiter.IsCompleted)
								{
									num4 = 17;
									continue;
								}
								goto case 4;
							case 2:
							case 5:
								awaiter = Task.Delay(50).GetAwaiter();
								num4 = 15;
								continue;
							case 11:
								program.rOED9TJC8(player, list[0]);
								num4 = 2;
								continue;
							case 4:
								num3 = (_003C_003E1__state = 0);
								num4 = 3;
								continue;
							case 19:
								goto IL_027d;
							case 13:
								list = (from o in program.y6X913OUc(player)
									orderby o.magnitude
									select o).ToList();
								num4 = 1;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_591663eb960647849705680e1167284d == 0)
								{
									num4 = 6;
								}
								continue;
							case 18:
								goto end_IL_0076;
							}
							break;
						}
						goto IL_017a;
						IL_027d:
						player = program.gus7VIFuZ();
						num5 = 13;
						goto IL_0087;
						IL_0087:
						num4 = num5;
						goto IL_008b;
						IL_017a:
						if (!program.isvafEqerS)
						{
							num4 = 10;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9c49d48d4ff04768aa90a68162401b0b != 0)
							{
								num4 = 18;
							}
							goto IL_008b;
						}
						goto IL_027d;
						IL_020a:
						awaiter = _003C_003Eu__1;
						num5 = 10;
						goto IL_0087;
						end_IL_0076:;
					}
					catch (Exception exception)
					{
						int num6 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5f75f286e5d64f00a24416df386ab78e == 0)
						{
							num6 = 1;
						}
						while (true)
						{
							switch (num6)
							{
							case 2:
								return;
							case 1:
								_003C_003E1__state = -2;
								num6 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d5fba6f058a44eaca9c6203f762ed579 != 0)
								{
									num6 = 0;
								}
								break;
							default:
							{
								_003C_003Et__builder.SetException(exception);
								int num7 = 2;
								num6 = num7;
								break;
							}
							}
						}
					}
					break;
				case 2:
					_003C_003Et__builder.SetResult();
					num2 = 5;
					continue;
				case 4:
					break;
				}
				_003C_003E1__state = -2;
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_143c9682809f487eb0d6010dd058cfa7 == 0)
				{
					num2 = 2;
				}
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		internal static bool NCWmJGgnBxCQhZFafeX()
		{
			return ICve8PgwIPWKSB8Es7W == null;
		}

		internal static object lfGZyygHl3KK9E4MmYH()
		{
			return ICve8PgwIPWKSB8Es7W;
		}
	
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass170_0
	{
		public Program oo3EEQguXK;

		public Player Pd7EPbhiA7;

		private static _003C_003Ec__DisplayClass170_0 YSqO4YgivXBFmOR3Aa7;

		public _003C_003Ec__DisplayClass170_0()
		{
			KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
			
			int num = 0;
			if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_087eb8881f03439693e3c8e38f24e8fb != 0)
			{
				num = 0;
			}
			switch (num)
			{
			case 0:
				break;
			}
		}

		internal float UwmEa4GkF8(Player o)
		{
			return oo3EEQguXK.r0x8Hhrcm(Pd7EPbhiA7, o);
		}

		internal static bool WIqCn7gM6CP6ZxOVenO()
		{
			return YSqO4YgivXBFmOR3Aa7 == null;
		}

		internal static _003C_003Ec__DisplayClass170_0 as9p2HgljXvQ7CJtvjy()
		{
			return YSqO4YgivXBFmOR3Aa7;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass177_0
	{
		[StructLayout(3)]
		private struct S7Kpr3EXOpygnH648Z7 : IAsyncStateMachine
		{
			public int YpfEhhEgLb;

			public AsyncTaskMethodBuilder qEPEeMqQCQ;

			public _003C_003Ec__DisplayClass177_0 RJWExiTOEt;

			private TaskAwaiter SVvECodZkq;

			private static object PibFYTgI4oXVRrACBls;

			private void MoveNext()
			{
				int num = 4;
				int num2 = num;
				_003C_003Ec__DisplayClass177_0 rJWExiTOEt = default(_003C_003Ec__DisplayClass177_0);
				int num3 = default(int);
				TaskAwaiter sVvECodZkq = default(TaskAwaiter);
				uint num5 = default(uint);
				while (true)
				{
					switch (num2)
					{
					default:
						qEPEeMqQCQ.SetResult();
						num2 = 5;
						break;
					case 3:
						rJWExiTOEt = RJWExiTOEt;
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_97d201b0242b43bb89607a8a625222ba != 0)
						{
							num2 = 1;
						}
						break;
					case 1:
						try
						{
							int num4;
							if (num3 == 0)
							{
								num4 = 9;
								goto IL_008d;
							}
							goto IL_02f3;
							IL_026a:
							sVvECodZkq = Task.Delay(1).GetAwaiter();
							num4 = 4;
							goto IL_008d;
							IL_008d:
							while (true)
							{
								switch (num4)
								{
								case 1:
									rJWExiTOEt.EaSEZpKZtd.K55tBPgboX.Mouse.LeftButtonUp();
									num4 = 13;
									continue;
								case 2:
									num3 = (YpfEhhEgLb = 0);
									num4 = 11;
									continue;
								case 11:
									SVvECodZkq = sVvECodZkq;
									num4 = 15;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2485be6d3bbf4f4cabb119e9092a7d56 != 0)
									{
										num4 = 15;
									}
									continue;
								case 7:
									if (num5 == 909146845)
									{
										num4 = 0;
										if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_dd51e8d1eebc46daae26b15388213ffc == 0)
										{
											num4 = 0;
										}
										continue;
									}
									goto IL_026a;
								case 6:
								case 9:
									sVvECodZkq = SVvECodZkq;
									num4 = 16;
									continue;
								case 3:
									break;
								default:
									rJWExiTOEt.EaSEZpKZtd.K55tBPgboX.Mouse.LeftButtonDown();
									num4 = 1;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_14de74af21604d8eb10ae37092fdc6ad != 0)
									{
										num4 = 1;
									}
									continue;
								case 16:
									SVvECodZkq = default(TaskAwaiter);
									num4 = 17;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_eb54be1a794a45a8a29ae2ae334c457f == 0)
									{
										num4 = 9;
									}
									continue;
								case 13:
									goto IL_026a;
								case 4:
									if (sVvECodZkq.IsCompleted)
									{
										num4 = 10;
										continue;
									}
									goto case 2;
								case 15:
									qEPEeMqQCQ.AwaitUnsafeOnCompleted(ref sVvECodZkq, ref this);
									num4 = 13;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a2711e675754f18be52b2a28f14ddd2 == 0)
									{
										num4 = 18;
									}
									continue;
								case 8:
								case 10:
									sVvECodZkq.GetResult();
									num4 = 14;
									continue;
								case 18:
									return;
								case 12:
								case 14:
									goto IL_02f3;
								case 17:
									goto IL_030e;
								case 5:
									goto end_IL_0078;
								}
								break;
							}
							goto IL_017c;
							IL_02f3:
							if (rJWExiTOEt.QUEEGDJ4c3.IsCancellationRequested)
							{
								num4 = 5;
								goto IL_008d;
							}
							goto IL_017c;
							IL_030e:
							num3 = (YpfEhhEgLb = -1);
							int num6 = 8;
							goto IL_0089;
							IL_017c:
							uint num7 = rJWExiTOEt.g2sEmgXo0D.ReadUInt(rJWExiTOEt.oCMEBrhnEP, 1264);
							num5 = rJWExiTOEt.g2sEmgXo0D.ReadUInt(rJWExiTOEt.zLhEgjUXlu, 1788);
							if (num7 == 0)
							{
								num6 = 7;
								goto IL_0089;
							}
							goto IL_026a;
							IL_0089:
							num4 = num6;
							goto IL_008d;
							end_IL_0078:;
						}
						catch (Exception exception)
						{
							int num8 = 0;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b3f3f979b287425b9bda41d459d5a631 == 0)
							{
								num8 = 0;
							}
							while (true)
							{
								switch (num8)
								{
								case 1:
									qEPEeMqQCQ.SetException(exception);
									num8 = 2;
									continue;
								case 2:
									return;
								}
								YpfEhhEgLb = -2;
								num8 = 1;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_edd7d3cca84a471d9ea1bfea068080ab != 0)
								{
									num8 = 0;
								}
							}
						}
						goto case 2;
					case 5:
						return;
					case 2:
						YpfEhhEgLb = -2;
						num2 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_ebdb3d343d974b759999952d9375ceb7 == 0)
						{
							num2 = 0;
						}
						break;
					case 4:
						num3 = YpfEhhEgLb;
						num2 = 3;
						break;
					}
				}
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			internal static bool wEZIvagDvWYARP2jaAt()
			{
				return PibFYTgI4oXVRrACBls == null;
			}

			internal static object ISQUpAgvbuNMt196fYA()
			{
				return PibFYTgI4oXVRrACBls;
			}
		
			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		public Swed g2sEmgXo0D;

		public nint oCMEBrhnEP;

		public nint zLhEgjUXlu;

		public Program EaSEZpKZtd;

		public CancellationToken QUEEGDJ4c3;

		private static _003C_003Ec__DisplayClass177_0 fusaMGg7ixbDCvs2FlS;

		public _003C_003Ec__DisplayClass177_0()
		{
			KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
			
			int num = 0;
			if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bb1f5d25e2e94368bb8e62432e707b1b == 0)
			{
				num = 0;
			}
			switch (num)
			{
			case 0:
				break;
			}
		}

		[AsyncStateMachine(typeof(S7Kpr3EXOpygnH648Z7))]
		internal Task? DKrEqOexUn()
		{
			int num = 2;
			int num2 = num;
			S7Kpr3EXOpygnH648Z7 s7Kpr3EXOpygnH648Z = default(S7Kpr3EXOpygnH648Z7);
			while (true)
			{
				switch (num2)
				{
				case 3:
					s7Kpr3EXOpygnH648Z.qEPEeMqQCQ.Start(ref s7Kpr3EXOpygnH648Z);
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_07245b7d3dfb4424a13ebc481abd10bb != 0)
					{
						num2 = 0;
					}
					break;
				case 2:
					s7Kpr3EXOpygnH648Z.qEPEeMqQCQ = AsyncTaskMethodBuilder.Create();
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_dba8c9565d9546968f6de807a802b620 == 0)
					{
						num2 = 1;
					}
					break;
				case 4:
					s7Kpr3EXOpygnH648Z.YpfEhhEgLb = -1;
					num2 = 3;
					break;
				case 1:
					s7Kpr3EXOpygnH648Z.RJWExiTOEt = this;
					num2 = 4;
					break;
				default:
					return s7Kpr3EXOpygnH648Z.qEPEeMqQCQ.Task;
				}
			}
		}

		internal static bool ijFso3g9jhmxRCmDstX()
		{
			return fusaMGg7ixbDCvs2FlS == null;
		}

		internal static _003C_003Ec__DisplayClass177_0 vTJdBFgSmTlkKvxODEN()
		{
			return fusaMGg7ixbDCvs2FlS;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass179_0
	{
		[StructLayout(3)]
		private struct BNt8wDE1T49WMUoHtPN : IAsyncStateMachine
		{
			public int VrNEQbbsWh;

			public AsyncTaskMethodBuilder zQFERDYHt1;

			public _003C_003Ec__DisplayClass179_0 i8fELnIGJt;

			private TaskAwaiter uFpEK98lSM;

			private static object GFiRJ2gVrFUjEny7kjn;

			private void MoveNext()
			{
				int num = 3;
				int num2 = num;
				_003C_003Ec__DisplayClass179_0 _003C_003Ec__DisplayClass179_ = default(_003C_003Ec__DisplayClass179_0);
				int num3 = default(int);
				TaskAwaiter awaiter = default(TaskAwaiter);
				uint num5 = default(uint);
				while (true)
				{
					switch (num2)
					{
					default:
						zQFERDYHt1.SetResult();
						num2 = 4;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e9b87a016e54415bef9e838e0cb1a41 == 0)
						{
							num2 = 2;
						}
						break;
					case 4:
						return;
					case 2:
						_003C_003Ec__DisplayClass179_ = i8fELnIGJt;
						num2 = 5;
						break;
					case 5:
						try
						{
							int num4;
							if (num3 != 0)
							{
								num4 = 28;
								goto IL_008e;
							}
							goto IL_01ce;
							IL_01ce:
							awaiter = uFpEK98lSM;
							num4 = 14;
							goto IL_008e;
							IL_008e:
							while (true)
							{
								switch (num4)
								{
								case 16:
									return;
								case 27:
									return;
								case 3:
									if (num5 == 909146845)
									{
										num4 = 10;
										continue;
									}
									goto case 22;
								case 29:
									zQFERDYHt1.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									num4 = 13;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c0cbdb1d757f4d00a105cac66a2c03bf != 0)
									{
										num4 = 16;
									}
									continue;
								case 19:
									num3 = (VrNEQbbsWh = 1);
									num4 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1c4b1faa05084a6bbb8af95f0af3eede == 0)
									{
										num4 = 0;
									}
									continue;
								case 5:
									awaiter = Task.Delay(100).GetAwaiter();
									num4 = 7;
									continue;
								case 14:
									uFpEK98lSM = default(TaskAwaiter);
									num4 = 6;
									continue;
								case 23:
									break;
								case 15:
									awaiter = uFpEK98lSM;
									num4 = 24;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_36bed8dfbad44f35b66bda0a319d325c == 0)
									{
										num4 = 23;
									}
									continue;
								case 6:
									num3 = (VrNEQbbsWh = -1);
									num4 = 18;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6eec2fe80f0d404f8997be3e2f0c557a != 0)
									{
										num4 = 16;
									}
									continue;
								case 22:
									awaiter = Task.Delay(1).GetAwaiter();
									num4 = 13;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d5fba6f058a44eaca9c6203f762ed579 == 0)
									{
										num4 = 1;
									}
									continue;
								case 12:
									num3 = (VrNEQbbsWh = 0);
									num4 = 1;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2ed055dcf4e346918e77e74da9d569dd == 0)
									{
										num4 = 1;
									}
									continue;
								default:
									uFpEK98lSM = awaiter;
									num4 = 29;
									continue;
								case 18:
									awaiter.GetResult();
									num4 = 2;
									continue;
								case 2:
									_003C_003Ec__DisplayClass179_.unrEOuAouq.K55tBPgboX.Mouse.RightButtonUp();
									num4 = 17;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57df97b2c6684a98b942858080c6765d == 0)
									{
										num4 = 12;
									}
									continue;
								case 21:
								case 25:
									if (_003C_003Ec__DisplayClass179_.ASjETYrskc.IsCancellationRequested)
									{
										num4 = 9;
										continue;
									}
									goto case 20;
								case 26:
									_003C_003Ec__DisplayClass179_.unrEOuAouq.K55tBPgboX.Mouse.LeftButtonUp();
									num4 = 22;
									continue;
								case 17:
								{
									_003C_003Ec__DisplayClass179_.unrEOuAouq.K55tBPgboX.Mouse.LeftButtonDown();
									int num6 = 26;
									num4 = num6;
									continue;
								}
								case 4:
									awaiter.GetResult();
									num4 = 25;
									continue;
								case 13:
									if (!awaiter.IsCompleted)
									{
										num4 = 19;
										continue;
									}
									goto case 4;
								case 7:
									if (!awaiter.IsCompleted)
									{
										num4 = 12;
										continue;
									}
									goto case 18;
								case 8:
									zQFERDYHt1.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									num4 = 7;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e0e457142314fb9997905988dca85eb != 0)
									{
										num4 = 27;
									}
									continue;
								case 28:
									if (num3 != 1)
									{
										num4 = 0;
										if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_be6269c949cf468fa5c3b7df441a9f3e == 0)
										{
											num4 = 21;
										}
										continue;
									}
									goto case 15;
								case 11:
									num3 = (VrNEQbbsWh = -1);
									num4 = 4;
									continue;
								case 10:
									_003C_003Ec__DisplayClass179_.unrEOuAouq.K55tBPgboX.Mouse.RightButtonDown();
									num4 = 1;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_60056cef461249c29a551b037de997be != 0)
									{
										num4 = 5;
									}
									continue;
								case 24:
									uFpEK98lSM = default(TaskAwaiter);
									num4 = 11;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5baa3dc9f50d4922bf37d8a46de38e39 != 0)
									{
										num4 = 11;
									}
									continue;
								case 1:
									uFpEK98lSM = awaiter;
									num4 = 8;
									continue;
								case 20:
								{
									uint num7 = _003C_003Ec__DisplayClass179_.HGvEyKMwJw.ReadUInt(_003C_003Ec__DisplayClass179_.FWwE0DADUV, 80);
									num5 = _003C_003Ec__DisplayClass179_.HGvEyKMwJw.ReadUInt(_003C_003Ec__DisplayClass179_.PmkE2aTVEm, 1788);
									if (num7 == 0)
									{
										num4 = 1;
										if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a2711e675754f18be52b2a28f14ddd2 == 0)
										{
											num4 = 3;
										}
										continue;
									}
									goto case 22;
								}
								case 9:
									goto end_IL_008e;
								}
								goto IL_01ce;
								continue;
								end_IL_008e:
								break;
							}
						}
						catch (Exception exception)
						{
							int num8 = 0;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1c4b1faa05084a6bbb8af95f0af3eede == 0)
							{
								num8 = 1;
							}
							while (true)
							{
								switch (num8)
								{
								default:
									return;
								case 0:
									return;
								case 2:
									zQFERDYHt1.SetException(exception);
									num8 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bff318e52c164b24ae797748346e72f1 == 0)
									{
										num8 = 0;
									}
									break;
								case 1:
									VrNEQbbsWh = -2;
									num8 = 2;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3cc187b0df4a455fba6023e6d7379f05 != 0)
									{
										num8 = 2;
									}
									break;
								}
							}
						}
						goto case 1;
					case 1:
						VrNEQbbsWh = -2;
						num2 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_659376bbff6a46edacd27d928e339176 != 0)
						{
							num2 = 0;
						}
						break;
					case 3:
						num3 = VrNEQbbsWh;
						num2 = 2;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5f75f286e5d64f00a24416df386ab78e != 0)
						{
							num2 = 2;
						}
						break;
					}
				}
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			internal static bool Krf8TbgWdExZJOLCIrg()
			{
				return GFiRJ2gVrFUjEny7kjn == null;
			}

			internal static object skQDFag3L1ubSrv01N9()
			{
				return GFiRJ2gVrFUjEny7kjn;
			}
		
			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		public Swed HGvEyKMwJw;

		public nint FWwE0DADUV;

		public nint PmkE2aTVEm;

		public Program unrEOuAouq;

		public CancellationToken ASjETYrskc;

		internal static _003C_003Ec__DisplayClass179_0 L30wwTg8cguqxu4gr0G;

		public _003C_003Ec__DisplayClass179_0()
		{
			KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
			
			int num = 0;
			if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9330357eb1a040ada361768dd00ca223 != 0)
			{
				num = 0;
			}
			switch (num)
			{
			case 0:
				break;
			}
		}

		[AsyncStateMachine(typeof(BNt8wDE1T49WMUoHtPN))]
		internal Task? KvRE42uBrD()
		{
			int num = 1;
			int num2 = num;
			BNt8wDE1T49WMUoHtPN bNt8wDE1T49WMUoHtPN = default(BNt8wDE1T49WMUoHtPN);
			while (true)
			{
				switch (num2)
				{
				case 3:
					bNt8wDE1T49WMUoHtPN.VrNEQbbsWh = -1;
					num2 = 2;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_4221ef75c67149a3bdfbd5301ca7e579 != 0)
					{
						num2 = 2;
					}
					break;
				case 1:
					bNt8wDE1T49WMUoHtPN.zQFERDYHt1 = AsyncTaskMethodBuilder.Create();
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_36bed8dfbad44f35b66bda0a319d325c == 0)
					{
						num2 = 0;
					}
					break;
				default:
					bNt8wDE1T49WMUoHtPN.i8fELnIGJt = this;
					num2 = 3;
					break;
				case 4:
					return bNt8wDE1T49WMUoHtPN.zQFERDYHt1.Task;
				case 2:
					bNt8wDE1T49WMUoHtPN.zQFERDYHt1.Start(ref bNt8wDE1T49WMUoHtPN);
					num2 = 3;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5baa3dc9f50d4922bf37d8a46de38e39 != 0)
					{
						num2 = 4;
					}
					break;
				}
			}
		}

		internal static bool Oo1UuAg6PgWHXjbXyg7()
		{
			return L30wwTg8cguqxu4gr0G == null;
		}

		internal static _003C_003Ec__DisplayClass179_0 w4PhNtgurWQJMQyWMW0()
		{
			return L30wwTg8cguqxu4gr0G;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass187_0
	{
		public bool yC6EndMeHb;

		internal static _003C_003Ec__DisplayClass187_0 uXi50GgjmJkU9hnwq0U;

		public _003C_003Ec__DisplayClass187_0()
		{
			KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
			
			int num = 0;
			if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a2711e675754f18be52b2a28f14ddd2 != 0)
			{
				num = 0;
			}
			switch (num)
			{
			case 0:
				break;
			}
		}

		internal void qmbEwL7tFe()
		{
			int num = 19;
			Swed swed = default(Swed);
			nint num3 = default(nint);
			nint moduleBase = default(nint);
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 6:
						swed.WriteUInt(num3, 2224, 2313158672u);
						num2 = 21;
						continue;
					case 1:
						swed.WriteUInt(num3, 2656, 2313158672u);
						num2 = 8;
						continue;
					case 2:
						return;
					case 15:
						swed.WriteUInt(num3, 496, 2313158672u);
						num2 = 9;
						continue;
					case 10:
						swed.WriteUInt(num3, 928, 2313158672u);
						num2 = 22;
						continue;
					case 18:
						moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
						num = 12;
						break;
					case 21:
						swed.WriteUInt(num3, 2440, 2313158672u);
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_60056cef461249c29a551b037de997be == 0)
						{
							num2 = 0;
						}
						continue;
					case 7:
						swed.WriteUInt(num3, 1792, 2313158672u);
						num2 = 16;
						continue;
					case 20:
						swed.WriteUInt(num3, 1360, 2313158672u);
						num2 = 13;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3d4ebb93078429c89f054f752090175 == 0)
						{
							num2 = 23;
						}
						continue;
					case 19:
						swed = new Swed("WindowsEntryPoint.Windows_W10");
						num2 = 18;
						continue;
					case 12:
						num3 = swed.ReadPointer(moduleBase, 30375272, 1384);
						num = 17;
						break;
					case 5:
						swed.Nop(moduleBase, 1881725, 4);
						num2 = 13;
						continue;
					case 8:
						swed.WriteUInt(num3, 2872, 2313158672u);
						num2 = 11;
						continue;
					case 11:
						swed.WriteUInt(num3, 3304, 2313158672u);
						num2 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a2711e675754f18be52b2a28f14ddd2 != 0)
						{
							num2 = 0;
						}
						continue;
					case 3:
						swed.WriteUInt(num3, 64, 2313158672u);
						num2 = 4;
						continue;
					default:
						swed.Nop(moduleBase, 1861394, 5);
						num2 = 5;
						continue;
					case 16:
						swed.WriteUInt(num3, 2008, 2313158672u);
						num2 = 6;
						continue;
					case 13:
						Thread.Sleep(100);
						num2 = 12;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67308b15e1984c64aadfd54385e57c11 == 0)
						{
							num2 = 14;
						}
						continue;
					case 4:
						swed.WriteUInt(num3, 280, 2313158672u);
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_8596a93eab6740e786a1464400e33fc5 == 0)
						{
							num2 = 15;
						}
						continue;
					case 23:
						swed.WriteUInt(num3, 1576, 2313158672u);
						num2 = 7;
						continue;
					case 9:
						swed.WriteUInt(num3, 712, 2313158672u);
						num2 = 10;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b3f3f979b287425b9bda41d459d5a631 != 0)
						{
							num2 = 3;
						}
						continue;
					case 22:
						swed.WriteUInt(num3, 1144, 2313158672u);
						num2 = 17;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7f39313f72544f0990f36203cf301b6d == 0)
						{
							num2 = 20;
						}
						continue;
					case 14:
					case 17:
						if (!yC6EndMeHb)
						{
							num2 = 2;
							continue;
						}
						goto case 3;
					}
					break;
				}
			}
		}

		internal static bool oL0bDpg5ORHq26hCgvP()
		{
			return uXi50GgjmJkU9hnwq0U == null;
		}

		internal static _003C_003Ec__DisplayClass187_0 iSNaKdgoiOSGNowwu5w()
		{
			return uXi50GgjmJkU9hnwq0U;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass188_0
	{
		public string uokErDsuAG;

		public Program i01EcGhvdM;

		internal static _003C_003Ec__DisplayClass188_0 QorR7pgAQeUUVZO32Ie;

		public _003C_003Ec__DisplayClass188_0()
		{
			KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
			
			int num = 0;
			if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_69e155de2eef4058985cb1073ef679b5 == 0)
			{
				num = 0;
			}
			switch (num)
			{
			case 0:
				break;
			}
		}

		internal void PayEHJTD8i()
		{
			int num = 4;
			nint moduleBase = default(nint);
			Swed swed = default(Swed);
			Dictionary<string, uint> dictionary = default(Dictionary<string, uint>);
			uint num6 = default(uint);
			nint num4 = default(nint);
			int num5 = default(int);
			int[] array2 = default(int[]);
			int[] array = default(int[]);
			int num3 = default(int);
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						return;
					case 3:
						moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
						num2 = 13;
						continue;
					case 1:
					case 15:
						if (!i01EcGhvdM.SZIacl7IWp)
						{
							num2 = 0;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_13e4a1b2efd84d9d98d5c32091e0ef0b == 0)
							{
								num2 = 0;
							}
							continue;
						}
						goto case 2;
					case 0:
						return;
					case 18:
						dictionary = new Dictionary<string, uint>
						{
							{ "THEZAPPER", 2312114192u },
							{ "k-v4l", 2311061520u },
							{ "THEROASTER", 2308964368u },
							{ "L1N4-588", 2307919888u },
							{ "grinder", 3347325472u },
							{ "THEENFORCER", 2154893584u },
							{ "buckshot", 2165379088u },
							{ "LSN-2SB", 2164264960u },
							{ "bloodywhisperer", 3366199840u },
							{ "JADESTONEWHISPERER", 3331596832u },
							{ "vice", 2174816272u },
							{ "DREADEYE", 2173767696u },
							{ "r.c.f", 2212565264u },
							{ "OR-HE", 2211516432u },
							{ "VERRPOWER", 2220888064u },
							{ "v.l.c", 2230391056u },
							{ "THESTACKER", 2231439632u },
							{ "n.a.z", 2250248192u },
							{ "ruin", 2249195520u },
							{ "cas$poll", 2280718608u },
							{ "Hans&Gret", 2279604496u },
							{ "dbs", 3429924864u },
							{ "VRT-M", 2287997200u },
							{ "blom", 2289045776u }
						};
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_01e155062d964bc883ad24414b674327 == 0)
						{
							num2 = 1;
						}
						continue;
					case 2:
						if (dictionary.TryGetValue(uokErDsuAG, out num6))
						{
							num2 = 5;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_81ead0c9fefe4b378c75463484d6a532 == 0)
							{
								num2 = 3;
							}
							continue;
						}
						goto case 16;
					case 11:
						swed.WriteUInt(num4, num5, num6);
						num2 = 9;
						continue;
					case 5:
						array2 = array;
						num2 = 12;
						continue;
					case 16:
						Thread.Sleep(100);
						num2 = 15;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_381eb5a8c0ca41779c5115eb66299868 != 0)
						{
							num2 = 1;
						}
						continue;
					case 14:
						swed.Nop(moduleBase, 1861394, 5);
						num = 7;
						break;
					case 6:
					case 10:
						if (num3 >= array2.Length)
						{
							num2 = 14;
							continue;
						}
						goto case 17;
					case 4:
						swed = new Swed("WindowsEntryPoint.Windows_W10");
						num2 = 3;
						continue;
					case 8:
						array = new int[15]
						{
							24, 240, 456, 672, 888, 1104, 1320, 1536, 1752, 1968,
							2184, 2400, 2616, 2832, 3264
						};
						num2 = 18;
						continue;
					case 7:
						swed.Nop(moduleBase, 1881725, 4);
						num2 = 16;
						continue;
					case 12:
						num3 = 0;
						num2 = 10;
						continue;
					case 13:
						num4 = swed.ReadPointer(moduleBase, 30375272, 1384);
						num2 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6e73af95b89e468dac846fac10dfe0c2 == 0)
						{
							num2 = 8;
						}
						continue;
					case 9:
						num3++;
						num = 6;
						break;
					case 17:
						num5 = array2[num3];
						num2 = 11;
						continue;
					}
					break;
				}
			}
		}

		internal static bool ficOZmgpJKtLAerko9v()
		{
			return QorR7pgAQeUUVZO32Ie == null;
		}

		internal static _003C_003Ec__DisplayClass188_0 j6DP7rgJpgiJodA7v2V()
		{
			return QorR7pgAQeUUVZO32Ie;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass202_0
	{
		[StructLayout(3)]
		private struct clBFYdE9T4dFAaD5fmk : IAsyncStateMachine
		{
			public int LeyESmxVhg;

			public AsyncTaskMethodBuilder llnEIm2pms;

			public _003C_003Ec__DisplayClass202_0 FZBED4LVCw;

			private TaskAwaiter h8mEvFNPig;

			internal static object vOr3IIgdUQUwRAwRDij;

			private void MoveNext()
			{
				int num = 1;
				int num2 = num;
				_003C_003Ec__DisplayClass202_0 fZBED4LVCw = default(_003C_003Ec__DisplayClass202_0);
				int num3 = default(int);
				TaskAwaiter awaiter = default(TaskAwaiter);
				int num5 = default(int);
				while (true)
				{
					switch (num2)
					{
					case 5:
						LeyESmxVhg = -2;
						num2 = 4;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_13e4a1b2efd84d9d98d5c32091e0ef0b == 0)
						{
							num2 = 0;
						}
						break;
					default:
						fZBED4LVCw = FZBED4LVCw;
						num2 = 3;
						break;
					case 4:
						llnEIm2pms.SetResult();
						num2 = 2;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3c7f5a383944b7ea173a90ece22bb55 == 0)
						{
							num2 = 0;
						}
						break;
					case 3:
						try
						{
							int num4;
							if (num3 != 0)
							{
								num4 = 2;
								goto IL_00b4;
							}
							goto IL_02fc;
							IL_02fc:
							awaiter = h8mEvFNPig;
							num4 = 14;
							goto IL_00b4;
							IL_00b4:
							while (true)
							{
								switch (num4)
								{
								case 1:
									if (num5 != 0)
									{
										num4 = 0;
										if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_be6269c949cf468fa5c3b7df441a9f3e == 0)
										{
											num4 = 0;
										}
										continue;
									}
									goto case 6;
								case 12:
									num3 = (LeyESmxVhg = -1);
									num4 = 16;
									continue;
								case 8:
									if (awaiter.IsCompleted)
									{
										num4 = 2;
										if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_143c9682809f487eb0d6010dd058cfa7 == 0)
										{
											num4 = 5;
										}
										continue;
									}
									goto case 10;
								case 4:
								{
									h8mEvFNPig = awaiter;
									int num6 = 15;
									num4 = num6;
									continue;
								}
								case 6:
									awaiter = Task.Delay(fZBED4LVCw.EFYElFwP72.XFKtyLsRwS).GetAwaiter();
									num4 = 7;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7e1daa14dabf4da0b485395e462a1ebd != 0)
									{
										num4 = 8;
									}
									continue;
								case 5:
								case 16:
									awaiter.GetResult();
									num4 = 3;
									continue;
								case 11:
									return;
								case 17:
									if (num5 != 6)
									{
										num4 = 1;
										if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_07245b7d3dfb4424a13ebc481abd10bb == 0)
										{
											num4 = 1;
										}
										continue;
									}
									goto case 6;
								case 14:
									h8mEvFNPig = default(TaskAwaiter);
									num4 = 12;
									continue;
								default:
									if (num5 != 8)
									{
										num4 = 13;
										continue;
									}
									goto case 6;
								case 10:
									num3 = (LeyESmxVhg = 0);
									num4 = 4;
									continue;
								case 2:
								case 3:
									if (fZBED4LVCw.lj1E7xXuV8.IsCancellationRequested)
									{
										num4 = 5;
										if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c886a5a353bc4e0ba9b37714fcb447e8 != 0)
										{
											num4 = 18;
										}
										continue;
									}
									goto case 7;
								case 7:
									num5 = fZBED4LVCw.d6XEiftYcs.ReadInt(fZBED4LVCw.PtREMMVE4S, 72);
									num4 = 17;
									continue;
								case 13:
									fZBED4LVCw.d6XEiftYcs.WriteInt(fZBED4LVCw.PtREMMVE4S, 72, 3);
									num4 = 6;
									continue;
								case 15:
									llnEIm2pms.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									num4 = 11;
									continue;
								case 9:
									break;
								case 18:
									goto end_IL_00b4;
								}
								goto IL_02fc;
								continue;
								end_IL_00b4:
								break;
							}
						}
						catch (Exception exception)
						{
							int num7 = 1;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0de0760df32d463abd6bd6a251af08d2 == 0)
							{
								num7 = 1;
							}
							while (true)
							{
								switch (num7)
								{
								default:
									llnEIm2pms.SetException(exception);
									num7 = 2;
									break;
								case 1:
									LeyESmxVhg = -2;
									num7 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7eddfa1ec484494da162e2121238503e != 0)
									{
										num7 = 0;
									}
									break;
								case 2:
									return;
								}
							}
						}
						goto case 5;
					case 2:
						return;
					case 1:
						num3 = LeyESmxVhg;
						num2 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e7980496027c409c82bab99792284b7a == 0)
						{
							num2 = 0;
						}
						break;
					}
				}
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			internal static bool FJNJU8gYWP8TMl45odA()
			{
				return vOr3IIgdUQUwRAwRDij == null;
			}

			internal static object IAfp6cgUmPjjud3UE5i()
			{
				return vOr3IIgdUQUwRAwRDij;
			}
		
			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		public Swed d6XEiftYcs;

		public nint PtREMMVE4S;

		public Program EFYElFwP72;

		public CancellationToken lj1E7xXuV8;

		private static _003C_003Ec__DisplayClass202_0 hy20a3gN6NZASxoVHiW;

		public _003C_003Ec__DisplayClass202_0()
		{
			KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
			
			int num = 0;
			if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b01146c1d1054c13a53225ec9e6f5f8a == 0)
			{
				num = 0;
			}
			switch (num)
			{
			case 0:
				break;
			}
		}

		[AsyncStateMachine(typeof(clBFYdE9T4dFAaD5fmk))]
		internal Task? kH5Ebjpjxo()
		{
			int num = 2;
			int num2 = num;
			clBFYdE9T4dFAaD5fmk clBFYdE9T4dFAaD5fmk = default(clBFYdE9T4dFAaD5fmk);
			while (true)
			{
				switch (num2)
				{
				case 3:
					clBFYdE9T4dFAaD5fmk.LeyESmxVhg = -1;
					num2 = 4;
					break;
				case 2:
					clBFYdE9T4dFAaD5fmk.llnEIm2pms = AsyncTaskMethodBuilder.Create();
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57f90b24cbf34e718bd7370c78cef7a4 == 0)
					{
						num2 = 0;
					}
					break;
				case 1:
					clBFYdE9T4dFAaD5fmk.FZBED4LVCw = this;
					num2 = 3;
					break;
				case 4:
					clBFYdE9T4dFAaD5fmk.llnEIm2pms.Start(ref clBFYdE9T4dFAaD5fmk);
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0de0760df32d463abd6bd6a251af08d2 != 0)
					{
						num2 = 0;
					}
					break;
				default:
					return clBFYdE9T4dFAaD5fmk.llnEIm2pms.Task;
				}
			}
		}

		internal static bool tjLBYAgFXeaUkJ1coKE()
		{
			return hy20a3gN6NZASxoVHiW == null;
		}

		internal static _003C_003Ec__DisplayClass202_0 aanR8GgkEq85OFNhS1w()
		{
			return hy20a3gN6NZASxoVHiW;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass208_0
	{
		[StructLayout(3)]
		private struct ybilqhE3X6cZ6Rnfth0 : IAsyncStateMachine
		{
			public int UGNEjtyx0J;

			public AsyncTaskMethodBuilder hn8E5rORVV;

			public _003C_003Ec__DisplayClass208_0 JfJEoqH3Yb;

			private TaskAwaiter VvKEACpeq9;

			internal static object GEEacqZtnyn27oO3VBv;

			private void MoveNext()
			{
				int num = 3;
				int num2 = num;
				int num3 = default(int);
				uint[] ytPE6wo5I = default(uint[]);
				_003C_003Ec__DisplayClass208_0 jfJEoqH3Yb = default(_003C_003Ec__DisplayClass208_0);
				uint num7 = default(uint);
				int num5 = default(int);
				TaskAwaiter vvKEACpeq = default(TaskAwaiter);
				while (true)
				{
					switch (num2)
					{
					case 1:
						try
						{
							int num4;
							if (num3 == 0)
							{
								num4 = 5;
								goto IL_0051;
							}
							goto IL_02d4;
							IL_01b8:
							ytPE6wo5I = jfJEoqH3Yb.YtPE6wo5I2;
							num4 = 15;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e0e457142314fb9997905988dca85eb == 0)
							{
								num4 = 3;
							}
							goto IL_0051;
							IL_0051:
							while (true)
							{
								switch (num4)
								{
								case 11:
									VvKEACpeq9 = default(TaskAwaiter);
									num4 = 4;
									continue;
								case 14:
									jfJEoqH3Yb.ICpEuVNCHQ.WriteUInt(jfJEoqH3Yb.MygEVB0UOy, (int)(616 + num7), 3170524423u);
									num4 = 16;
									continue;
								case 6:
									num7 = ytPE6wo5I[num5];
									num4 = 14;
									continue;
								case 8:
								case 18:
									if (num5 >= ytPE6wo5I.Length)
									{
										num4 = 2;
										continue;
									}
									goto case 6;
								case 15:
									num5 = 0;
									num4 = 8;
									continue;
								default:
									if (!vvKEACpeq.IsCompleted)
									{
										num4 = 9;
										continue;
									}
									goto case 7;
								case 17:
									VvKEACpeq9 = vvKEACpeq;
									num4 = 3;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_36bed8dfbad44f35b66bda0a319d325c == 0)
									{
										num4 = 2;
									}
									continue;
								case 16:
									num5++;
									num4 = 18;
									continue;
								case 12:
									return;
								case 1:
									break;
								case 5:
								case 20:
									vvKEACpeq = VvKEACpeq9;
									num4 = 7;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6760a86784b1479896cd71db59f64fa8 != 0)
									{
										num4 = 11;
									}
									continue;
								case 7:
									vvKEACpeq.GetResult();
									num4 = 19;
									continue;
								case 4:
								{
									num3 = (UGNEjtyx0J = -1);
									int num6 = 7;
									num4 = num6;
									continue;
								}
								case 3:
									hn8E5rORVV.AwaitUnsafeOnCompleted(ref vvKEACpeq, ref this);
									num4 = 1;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_659376bbff6a46edacd27d928e339176 == 0)
									{
										num4 = 12;
									}
									continue;
								case 2:
									vvKEACpeq = Task.Delay(1000).GetAwaiter();
									num4 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_07245b7d3dfb4424a13ebc481abd10bb == 0)
									{
										num4 = 0;
									}
									continue;
								case 9:
									num3 = (UGNEjtyx0J = 0);
									num4 = 17;
									continue;
								case 10:
								case 19:
									goto IL_02d4;
								case 13:
									goto end_IL_003c;
								}
								break;
							}
							goto IL_01b8;
							IL_02d4:
							if (jfJEoqH3Yb.mepEWqVJMd.IsCancellationRequested)
							{
								num4 = 13;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_26e42faac40f40eda1b725d5f46641f2 != 0)
								{
									num4 = 9;
								}
								goto IL_0051;
							}
							goto IL_01b8;
							end_IL_003c:;
						}
						catch (Exception exception)
						{
							int num8 = 0;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2fb71c9973014616b597cd42ac5c9aff != 0)
							{
								num8 = 0;
							}
							while (true)
							{
								switch (num8)
								{
								case 1:
									hn8E5rORVV.SetException(exception);
									num8 = 2;
									continue;
								case 2:
									return;
								}
								UGNEjtyx0J = -2;
								num8 = 1;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_26e42faac40f40eda1b725d5f46641f2 == 0)
								{
									num8 = 1;
								}
							}
						}
						goto default;
					case 4:
						return;
					case 5:
						hn8E5rORVV.SetResult();
						num2 = 4;
						break;
					default:
						UGNEjtyx0J = -2;
						num2 = 5;
						break;
					case 3:
						num3 = UGNEjtyx0J;
						num2 = 2;
						break;
					case 2:
						jfJEoqH3Yb = JfJEoqH3Yb;
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_30e4803211064675a8b2e531a6b53fdc == 0)
						{
							num2 = 1;
						}
						break;
					}
				}
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			internal static bool Jiv1KQZaMyBGJEHDOdi()
			{
				return GEEacqZtnyn27oO3VBv == null;
			}

			internal static object mWBAxYZEpaJr0Ek7Y3x()
			{
				return GEEacqZtnyn27oO3VBv;
			}
		
			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		public uint[] YtPE6wo5I2;

		public Swed ICpEuVNCHQ;

		public nint MygEVB0UOy;

		public CancellationToken mepEWqVJMd;

		internal static _003C_003Ec__DisplayClass208_0 BhxEjhgzIxSjRYs7b48;

		public _003C_003Ec__DisplayClass208_0()
		{
			KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
			
			int num = 0;
			if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7eddfa1ec484494da162e2121238503e == 0)
			{
				num = 0;
			}
			switch (num)
			{
			case 0:
				break;
			}
		}

		[AsyncStateMachine(typeof(ybilqhE3X6cZ6Rnfth0))]
		internal Task? j9cE8yTbGb()
		{
			int num = 2;
			int num2 = num;
			ybilqhE3X6cZ6Rnfth0 ybilqhE3X6cZ6Rnfth = default(ybilqhE3X6cZ6Rnfth0);
			while (true)
			{
				switch (num2)
				{
				case 2:
					ybilqhE3X6cZ6Rnfth.hn8E5rORVV = AsyncTaskMethodBuilder.Create();
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c886a5a353bc4e0ba9b37714fcb447e8 == 0)
					{
						num2 = 1;
					}
					break;
				case 4:
					return ybilqhE3X6cZ6Rnfth.hn8E5rORVV.Task;
				case 1:
					ybilqhE3X6cZ6Rnfth.JfJEoqH3Yb = this;
					num2 = 3;
					break;
				default:
					ybilqhE3X6cZ6Rnfth.hn8E5rORVV.Start(ref ybilqhE3X6cZ6Rnfth);
					num2 = 4;
					break;
				case 3:
					ybilqhE3X6cZ6Rnfth.UGNEjtyx0J = -1;
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_69e3175474ef4938ac8cff7e673b5f65 == 0)
					{
						num2 = 0;
					}
					break;
				}
			}
		}

		internal static bool UCYS4JZsA0UNVjAmDNk()
		{
			return BhxEjhgzIxSjRYs7b48 == null;
		}

		internal static _003C_003Ec__DisplayClass208_0 pWtCBYZfG83NdTim2qL()
		{
			return BhxEjhgzIxSjRYs7b48;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass215_0
	{
		[StructLayout(3)]
		private struct hotrrAEdXZ4U86RhrrV : IAsyncStateMachine
		{
			public int bGdEYwNtN7;

			public AsyncTaskMethodBuilder LMcEUNFoPW;

			public _003C_003Ec__DisplayClass215_0 CnLEzPMACe;

			private TaskAwaiter fRIPssZ4Kw;

			private static object vE3nkTZBaTdGmoyrIRC;

			private void MoveNext()
			{
				int num = 3;
				int num2 = num;
				int num3 = default(int);
				TaskAwaiter awaiter = default(TaskAwaiter);
				float num7 = default(float);
				_003C_003Ec__DisplayClass215_0 cnLEzPMACe = default(_003C_003Ec__DisplayClass215_0);
				nint num5 = default(nint);
				float num11 = default(float);
				float num8 = default(float);
				float num10 = default(float);
				float num6 = default(float);
				float num9 = default(float);
				while (true)
				{
					switch (num2)
					{
					default:
						LMcEUNFoPW.SetResult();
						num2 = 5;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_137976e1a71e403fa8dbd2cf144303bb != 0)
						{
							num2 = 4;
						}
						break;
					case 1:
						bGdEYwNtN7 = -2;
						num2 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bb1f5d25e2e94368bb8e62432e707b1b != 0)
						{
							num2 = 0;
						}
						break;
					case 3:
						num3 = bGdEYwNtN7;
						num2 = 2;
						break;
					case 4:
						try
						{
							int num4;
							if (num3 != 0)
							{
								num4 = 23;
								goto IL_00b4;
							}
							goto IL_01af;
							IL_01af:
							awaiter = fRIPssZ4Kw;
							num4 = 16;
							goto IL_00b4;
							IL_00b4:
							while (true)
							{
								switch (num4)
								{
								case 9:
									num7 = cnLEzPMACe.TqWEJO8adO.ReadFloat(num5, 92);
									num4 = 4;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_457836f4a5d746cda065485bc92b03c8 == 0)
									{
										num4 = 2;
									}
									continue;
								case 10:
									num11 = cnLEzPMACe.GbAEF1txap.hWdt0fAtGk * (float)Math.Cos(num8);
									num4 = 16;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c886a5a353bc4e0ba9b37714fcb447e8 != 0)
									{
										num4 = 19;
									}
									continue;
								case 13:
									cnLEzPMACe.TqWEJO8adO.WriteFloat(num5, 92, num7);
									num4 = 14;
									continue;
								case 18:
									break;
								case 12:
									return;
								case 26:
									num10 = cnLEzPMACe.TqWEJO8adO.ReadFloat(num5, 88);
									num4 = 9;
									continue;
								case 6:
									if (awaiter.IsCompleted)
									{
										num4 = 22;
										continue;
									}
									goto case 20;
								case 17:
									fRIPssZ4Kw = awaiter;
									num4 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3ede170b705e4be88b2c0c7537279d4c != 0)
									{
										num4 = 2;
									}
									continue;
								case 19:
									num7 += num11;
									num4 = 15;
									continue;
								case 11:
								case 22:
									awaiter.GetResult();
									num4 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_dc585d478b724e4fb4263ffad34d7013 == 0)
									{
										num4 = 3;
									}
									continue;
								case 14:
									cnLEzPMACe.TqWEJO8adO.WriteFloat(num5, 88, num10);
									num4 = 24;
									continue;
								case 20:
									num3 = (bGdEYwNtN7 = 0);
									num4 = 17;
									continue;
								case 24:
								case 25:
									awaiter = Task.Delay(80).GetAwaiter();
									num4 = 6;
									continue;
								case 16:
									fRIPssZ4Kw = default(TaskAwaiter);
									num4 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_613befdaf16149769c28c79360f2cb6c == 0)
									{
										num4 = 0;
									}
									continue;
								case 3:
								case 23:
									if (cnLEzPMACe.R0qEkDCaEE.IsCancellationRequested)
									{
										num4 = 1;
										if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b94c5d4ae48a42d79a505554cae476b4 != 0)
										{
											num4 = 1;
										}
										continue;
									}
									goto case 21;
								default:
									num3 = (bGdEYwNtN7 = -1);
									num4 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_60056cef461249c29a551b037de997be != 0)
									{
										num4 = 11;
									}
									continue;
								case 21:
								{
									num5 = cnLEzPMACe.TqWEJO8adO.ReadPointer(cnLEzPMACe.zZEENcRTM6, 30385848, 776, 144);
									int num12 = 26;
									num4 = num12;
									continue;
								}
								case 8:
									num8 = num6 / 57.29578f;
									num4 = 7;
									continue;
								case 5:
									if ((AkY46xTBW(87) & 0x8000) == 0)
									{
										num4 = 25;
										if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_dc585d478b724e4fb4263ffad34d7013 != 0)
										{
											num4 = 25;
										}
										continue;
									}
									goto case 8;
								case 15:
									num10 -= num9;
									num4 = 13;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d5fba6f058a44eaca9c6203f762ed579 == 0)
									{
										num4 = 4;
									}
									continue;
								case 7:
									num9 = cnLEzPMACe.GbAEF1txap.hWdt0fAtGk * (float)Math.Sin(num8);
									num4 = 10;
									continue;
								case 4:
									num6 = cnLEzPMACe.TqWEJO8adO.ReadFloat(num5, 108);
									num4 = 5;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_fdf2cb0b4b2e47a495ae7ef3f0a89b41 == 0)
									{
										num4 = 1;
									}
									continue;
								case 2:
									LMcEUNFoPW.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									num4 = 12;
									continue;
								case 1:
									goto end_IL_00b4;
								}
								goto IL_01af;
								continue;
								end_IL_00b4:
								break;
							}
						}
						catch (Exception exception)
						{
							int num13 = 2;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c8f8739884c44db9a565300ca2e41f9a != 0)
							{
								num13 = 1;
							}
							while (true)
							{
								switch (num13)
								{
								default:
									return;
								case 2:
									bGdEYwNtN7 = -2;
									num13 = 1;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_26e42faac40f40eda1b725d5f46641f2 != 0)
									{
										num13 = 1;
									}
									break;
								case 1:
									LMcEUNFoPW.SetException(exception);
									num13 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_105154cf179944479c7eea999dc17879 == 0)
									{
										num13 = 0;
									}
									break;
								case 0:
									return;
								}
							}
						}
						goto case 1;
					case 2:
						cnLEzPMACe = CnLEzPMACe;
						num2 = 4;
						break;
					case 5:
						return;
					}
				}
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			internal static bool NuV5VSZgny2DFN66UR6()
			{
				return vE3nkTZBaTdGmoyrIRC == null;
			}

			internal static object ioGmL9ZZnlNVkLUYj7C()
			{
				return vE3nkTZBaTdGmoyrIRC;
			}
		
			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		public Swed TqWEJO8adO;

		public nint zZEENcRTM6;

		public Program GbAEF1txap;

		public CancellationToken R0qEkDCaEE;

		private static _003C_003Ec__DisplayClass215_0 Pd7fp1ZPZlor6u6Qj0u;

		public _003C_003Ec__DisplayClass215_0()
		{
			KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
			
			int num = 0;
			if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6eec2fe80f0d404f8997be3e2f0c557a == 0)
			{
				num = 0;
			}
			switch (num)
			{
			case 0:
				break;
			}
		}

		[AsyncStateMachine(typeof(hotrrAEdXZ4U86RhrrV))]
		internal Task? krOEp7GnRg()
		{
			int num = 2;
			int num2 = num;
			hotrrAEdXZ4U86RhrrV hotrrAEdXZ4U86RhrrV = default(hotrrAEdXZ4U86RhrrV);
			while (true)
			{
				switch (num2)
				{
				case 1:
					hotrrAEdXZ4U86RhrrV.CnLEzPMACe = this;
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_30e4803211064675a8b2e531a6b53fdc != 0)
					{
						num2 = 0;
					}
					break;
				default:
					hotrrAEdXZ4U86RhrrV.bGdEYwNtN7 = -1;
					num2 = 4;
					break;
				case 4:
					hotrrAEdXZ4U86RhrrV.LMcEUNFoPW.Start(ref hotrrAEdXZ4U86RhrrV);
					num2 = 3;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3cc187b0df4a455fba6023e6d7379f05 == 0)
					{
						num2 = 3;
					}
					break;
				case 2:
					hotrrAEdXZ4U86RhrrV.LMcEUNFoPW = AsyncTaskMethodBuilder.Create();
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5b25b3850c244a53aef57ffee988fed5 != 0)
					{
						num2 = 1;
					}
					break;
				case 3:
					return hotrrAEdXZ4U86RhrrV.LMcEUNFoPW.Task;
				}
			}
		}

		internal static bool DOhoivZq0d57dTNhq5o()
		{
			return Pd7fp1ZPZlor6u6Qj0u == null;
		}

		internal static _003C_003Ec__DisplayClass215_0 b0sp9YZmWDXdFMXhYc5()
		{
			return Pd7fp1ZPZlor6u6Qj0u;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass216_0
	{
		public Program LDrPtXuwLp;

		public bool KE6Par6e2c;

		internal static _003C_003Ec__DisplayClass216_0 XbYFntZG2kmgD6sh48c;

		public _003C_003Ec__DisplayClass216_0()
		{
			KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
			
			int num = 0;
			if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9330357eb1a040ada361768dd00ca223 == 0)
			{
				num = 0;
			}
			switch (num)
			{
			case 0:
				break;
			}
		}

		internal void jJ1PfieTiV()
		{
			int num = 8;
			int num2 = num;
			Swed swed = default(Swed);
			nint num3 = default(nint);
			float num4 = default(float);
			nint moduleBase = default(nint);
			while (true)
			{
				switch (num2)
				{
				case 9:
					swed.WriteFloat(num3, 96, num4 + 1f);
					num2 = 5;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3d4ebb93078429c89f054f752090175 != 0)
					{
						num2 = 1;
					}
					continue;
				case 4:
				case 5:
					Thread.Sleep(LDrPtXuwLp.vHjt2xTJ1s);
					num2 = 10;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6760a86784b1479896cd71db59f64fa8 == 0)
					{
						num2 = 6;
					}
					continue;
				case 1:
					return;
				case 7:
					moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2ed055dcf4e346918e77e74da9d569dd != 0)
					{
						num2 = 3;
					}
					continue;
				default:
					num4 = swed.ReadFloat(num3, 96);
					num2 = 9;
					continue;
				case 6:
					if ((AkY46xTBW(32) & 0x8000) == 0)
					{
						num2 = 4;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67964ca2efc248ef84d7a9c4e2ea45d2 == 0)
						{
							num2 = 3;
						}
						continue;
					}
					goto default;
				case 3:
				case 10:
					if (!KE6Par6e2c)
					{
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_60056cef461249c29a551b037de997be != 0)
						{
							num2 = 1;
						}
						continue;
					}
					break;
				case 8:
					swed = new Swed("WindowsEntryPoint.Windows_W10");
					num2 = 7;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7e1daa14dabf4da0b485395e462a1ebd == 0)
					{
						num2 = 3;
					}
					continue;
				case 2:
					break;
				}
				num3 = swed.ReadPointer(moduleBase, 30385848, 776, 144);
				num2 = 6;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_37465e58f65d4dc6a971337a288d930a == 0)
				{
					num2 = 1;
				}
			}
		}

		internal static bool DGaIO8ZXqWyLtZsAfIX()
		{
			return XbYFntZG2kmgD6sh48c == null;
		}

		internal static _003C_003Ec__DisplayClass216_0 VNefE0Zhab9urEk4bx7()
		{
			return XbYFntZG2kmgD6sh48c;
		}
	}

	[StructLayout(3)]
	[CompilerGenerated]
	private struct _003CCheckForUpdatesAsync_003Ed__164 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Program _003C_003E4__this;

		private TaskAwaiter<xtfEylPVYa15FsoPQo9.HltgZfqxIKg49oHwKMy> _003C_003Eu__1;

		internal static object dwgod0ZeaoUP3A0twYS;

		private void MoveNext()
		{
			int num = 3;
			int num3 = default(int);
			TaskAwaiter<xtfEylPVYa15FsoPQo9.HltgZfqxIKg49oHwKMy> awaiter = default(TaskAwaiter<xtfEylPVYa15FsoPQo9.HltgZfqxIKg49oHwKMy>);
			I75stuaJyGSNCd8TD37<string> i75stuaJyGSNCd8TD = default(I75stuaJyGSNCd8TD37<string>);
			Program program = default(Program);
			xtfEylPVYa15FsoPQo9.HltgZfqxIKg49oHwKMy result = default(xtfEylPVYa15FsoPQo9.HltgZfqxIKg49oHwKMy);
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						return;
					case 5:
						try
						{
							int num4;
							if (num3 == 0)
							{
								num4 = 1;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_cdaf7ee276224ca1bd26c46c365855c7 != 0)
								{
									num4 = 1;
								}
								goto IL_0066;
							}
							goto IL_044f;
							IL_0066:
							while (true)
							{
								switch (num4)
								{
								default:
									goto end_IL_0066;
								case 1:
								case 2:
									num4 = 4;
									continue;
								case 4:
									try
									{
										int num6;
										if (num3 == 0)
										{
											int num5 = 2;
											num6 = num5;
											goto IL_00b1;
										}
										goto IL_02ed;
										IL_0339:
										Version version;
										awaiter = xtfEylPVYa15FsoPQo9.VoMP3GaTrs(version, i75stuaJyGSNCd8TD, CancellationToken.None).GetAwaiter();
										num6 = 12;
										goto IL_00b1;
										IL_00b1:
										while (true)
										{
											switch (num6)
											{
											case 3:
												_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
												num6 = 5;
												continue;
											case 15:
												program.BEktl7M3KY = result.AvailableUpdate;
												num6 = 17;
												continue;
											case 11:
												program.HestiE8pAf = result.fQYq04Xr2O();
												num6 = 4;
												if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e9b87a016e54415bef9e838e0cb1a41 == 0)
												{
													num6 = 4;
												}
												continue;
											case 17:
												program.HestiE8pAf = null;
												num6 = 14;
												continue;
											case 12:
												if (!awaiter.IsCompleted)
												{
													num6 = 5;
													if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6846c29f72da4b388ee7f4e7052bb871 == 0)
													{
														num6 = 10;
													}
													continue;
												}
												goto case 1;
											case 16:
												break;
											case 8:
												if (result.AvailableUpdate != null)
												{
													num6 = 15;
													continue;
												}
												goto case 11;
											case 6:
												_003C_003Eu__1 = awaiter;
												num6 = 3;
												if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c886a5a353bc4e0ba9b37714fcb447e8 == 0)
												{
													num6 = 3;
												}
												continue;
											case 7:
												num3 = (_003C_003E1__state = -1);
												num6 = 0;
												if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7f39313f72544f0990f36203cf301b6d == 0)
												{
													num6 = 1;
												}
												continue;
											case 2:
											case 9:
												awaiter = _003C_003Eu__1;
												num6 = 13;
												continue;
											case 14:
												program.TBTt7Qof6K = true;
												num6 = 16;
												continue;
											case 1:
												result = awaiter.GetResult();
												num6 = 8;
												if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_625b04957a034c1fb3622d432b91f847 == 0)
												{
													num6 = 0;
												}
												continue;
											case 10:
												num3 = (_003C_003E1__state = 0);
												num6 = 6;
												if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0de0760df32d463abd6bd6a251af08d2 == 0)
												{
													num6 = 2;
												}
												continue;
											case 5:
												return;
											case 13:
												_003C_003Eu__1 = default(TaskAwaiter<xtfEylPVYa15FsoPQo9.HltgZfqxIKg49oHwKMy>);
												num6 = 7;
												if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3f4185dd1e3a4d288f3d78b338756245 == 0)
												{
													num6 = 7;
												}
												continue;
											default:
												goto IL_02ed;
											case 18:
												goto IL_0331;
											case 4:
												break;
											}
											break;
										}
										goto end_IL_0098;
										IL_02ed:
										version = typeof(Program).Assembly.GetName().Version;
										if ((object)version != null)
										{
											goto IL_0339;
										}
										num6 = 18;
										if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3fdb9e223e3547b3ae833afbe35dac63 == 0)
										{
											num6 = 5;
										}
										goto IL_00b1;
										IL_0331:
										version = new Version(1, 0, 0);
										goto IL_0339;
										end_IL_0098:;
									}
									catch (Exception ex)
									{
										int num7 = 0;
										if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9f77d0cdac924c71bb87e44605eac897 == 0)
										{
											num7 = 0;
										}
										while (true)
										{
											switch (num7)
											{
											default:
												program.HestiE8pAf = "Update check failed: " + ex.Message;
												num7 = 0;
												if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_69e155de2eef4058985cb1073ef679b5 == 0)
												{
													num7 = 1;
												}
												continue;
											case 1:
												break;
											}
											break;
										}
									}
									goto end_IL_0066;
								case 3:
									i75stuaJyGSNCd8TD = new I75stuaJyGSNCd8TD37<string>(program.dfptavBcQt);
									num4 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_dba8c9565d9546968f6de807a802b620 != 0)
									{
										num4 = 2;
									}
									continue;
								case 5:
									program.HestiE8pAf = "Checking GitHub for updates...";
									num4 = 3;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_44043613aa264975a024a0108e975714 == 0)
									{
										num4 = 2;
									}
									continue;
								case 6:
									break;
								case 0:
									goto end_IL_0066;
								}
								goto IL_044f;
								continue;
								end_IL_0066:
								break;
							}
							goto end_IL_003c;
							IL_044f:
							program.I3wt90BV0u = false;
							int num8 = 5;
							num4 = num8;
							goto IL_0066;
							end_IL_003c:;
						}
						catch (Exception exception)
						{
							int num9 = 2;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_be6269c949cf468fa5c3b7df441a9f3e != 0)
							{
								num9 = 0;
							}
							while (true)
							{
								switch (num9)
								{
								default:
									return;
								case 1:
									_003C_003Et__builder.SetException(exception);
									num9 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_cdaf7ee276224ca1bd26c46c365855c7 == 0)
									{
										num9 = 0;
									}
									break;
								case 2:
									_003C_003E1__state = -2;
									num9 = 1;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3d4ebb93078429c89f054f752090175 == 0)
									{
										num9 = 1;
									}
									break;
								case 0:
									return;
								}
							}
						}
						goto case 4;
					case 4:
						_003C_003E1__state = -2;
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3cc187b0df4a455fba6023e6d7379f05 != 0)
						{
							num2 = 0;
						}
						continue;
					case 2:
						break;
					case 1:
						_003C_003Et__builder.SetResult();
						num2 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57df97b2c6684a98b942858080c6765d != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
						return;
					case 3:
						num3 = _003C_003E1__state;
						num2 = 2;
						continue;
					}
					break;
				}
				program = _003C_003E4__this;
				num = 5;
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		internal static bool duZNr3ZxTR0k0JuPG1x()
		{
			return dwgod0ZeaoUP3A0twYS == null;
		}

		internal static object koKZAwZCTDnIcjWFKqQ()
		{
			return dwgod0ZeaoUP3A0twYS;
		}
	
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(3)]
	[CompilerGenerated]
	private struct _003CDownloadUpdateAsync_003Ed__165 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Program _003C_003E4__this;

		public xtfEylPVYa15FsoPQo9.Bjum3gPdACNIDpWOfBF update;

		private TaskAwaiter<xtfEylPVYa15FsoPQo9.aDXOPeqQ3hhN42FPqPk> _003C_003Eu__1;

		internal static object Eg1NlGZ4RFjrOO1tZYZ;

		private void MoveNext()
		{
			int num = 5;
			int num2 = num;
			int num3 = default(int);
			TaskAwaiter<xtfEylPVYa15FsoPQo9.aDXOPeqQ3hhN42FPqPk> awaiter = default(TaskAwaiter<xtfEylPVYa15FsoPQo9.aDXOPeqQ3hhN42FPqPk>);
			xtfEylPVYa15FsoPQo9.aDXOPeqQ3hhN42FPqPk result = default(xtfEylPVYa15FsoPQo9.aDXOPeqQ3hhN42FPqPk);
			Program program = default(Program);
			I75stuaJyGSNCd8TD37<string> i75stuaJyGSNCd8TD = default(I75stuaJyGSNCd8TD37<string>);
			while (true)
			{
				switch (num2)
				{
				case 1:
					return;
				case 2:
					try
					{
						int num4;
						if (num3 == 0)
						{
							num4 = 4;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_26e42faac40f40eda1b725d5f46641f2 != 0)
							{
								num4 = 0;
							}
							goto IL_0067;
						}
						goto IL_0390;
						IL_0067:
						while (true)
						{
							switch (num4)
							{
							default:
								try
								{
									int num5;
									if (num3 != 0)
									{
										num5 = 8;
										goto IL_009c;
									}
									goto IL_00f2;
									IL_00f2:
									awaiter = _003C_003Eu__1;
									num5 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b6d0562dbf1e48018c3332793abf363f != 0)
									{
										num5 = 0;
									}
									goto IL_009c;
									IL_009c:
									while (true)
									{
										switch (num5)
										{
										case 9:
											return;
										case 10:
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
											num5 = 9;
											continue;
										case 7:
											break;
										case 2:
										case 12:
											result = awaiter.GetResult();
											num5 = 3;
											if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9330357eb1a040ada361768dd00ca223 == 0)
											{
												num5 = 11;
											}
											continue;
										case 5:
											num3 = (_003C_003E1__state = -1);
											num5 = 1;
											if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f5bee73e1d56447e9d034f2acdc9b285 == 0)
											{
												num5 = 2;
											}
											continue;
										case 4:
											_003C_003Eu__1 = awaiter;
											num5 = 10;
											continue;
										case 11:
											program.HestiE8pAf = result.qcaqwNwsPs();
											num5 = 1;
											if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2c698a80b9ce41a19c5bd918b473ff90 == 0)
											{
												num5 = 0;
											}
											continue;
										default:
											_003C_003Eu__1 = default(TaskAwaiter<xtfEylPVYa15FsoPQo9.aDXOPeqQ3hhN42FPqPk>);
											num5 = 5;
											if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1c4b1faa05084a6bbb8af95f0af3eede == 0)
											{
												num5 = 5;
											}
											continue;
										case 8:
											awaiter = xtfEylPVYa15FsoPQo9.wnfPjh38TV(update, i75stuaJyGSNCd8TD, CancellationToken.None).GetAwaiter();
											num5 = 6;
											continue;
										case 3:
										{
											num3 = (_003C_003E1__state = 0);
											int num6 = 4;
											num5 = num6;
											continue;
										}
										case 6:
											if (awaiter.IsCompleted)
											{
												num5 = 12;
												continue;
											}
											goto case 3;
										case 1:
											goto end_IL_009c;
										}
										goto IL_00f2;
										continue;
										end_IL_009c:
										break;
									}
								}
								catch (Exception ex)
								{
									int num7 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6846c29f72da4b388ee7f4e7052bb871 == 0)
									{
										num7 = 1;
									}
									while (true)
									{
										switch (num7)
										{
										case 1:
											program.HestiE8pAf = "Update failed: " + ex.Message;
											num7 = 0;
											if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3d4ebb93078429c89f054f752090175 == 0)
											{
												num7 = 0;
											}
											continue;
										case 0:
											break;
										}
										break;
									}
								}
								finally
								{
									int num9;
									if (num3 >= 0)
									{
										int num8 = 2;
										num9 = num8;
										goto IL_0324;
									}
									goto IL_035e;
									IL_035e:
									program.I3wt90BV0u = false;
									num9 = 1;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_135f8c702b584f8996ec4c33d3a7771a == 0)
									{
										num9 = 1;
									}
									goto IL_0324;
									IL_0324:
									switch (num9)
									{
									case 2:
										goto end_IL_030a;
									case 1:
										goto end_IL_030a;
									}
									goto IL_035e;
									end_IL_030a:;
								}
								goto end_IL_0067;
							case 1:
								break;
							case 2:
							case 4:
								num4 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_07245b7d3dfb4424a13ebc481abd10bb != 0)
								{
									num4 = 0;
								}
								continue;
							case 3:
								goto end_IL_0067;
							}
							goto IL_0390;
							continue;
							end_IL_0067:
							break;
						}
						goto end_IL_003d;
						IL_0390:
						i75stuaJyGSNCd8TD = new I75stuaJyGSNCd8TD37<string>(program.nqMtE2yJnP);
						num4 = 2;
						goto IL_0067;
						end_IL_003d:;
					}
					catch (Exception exception)
					{
						int num10 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_dc585d478b724e4fb4263ffad34d7013 == 0)
						{
							num10 = 1;
						}
						while (true)
						{
							switch (num10)
							{
							default:
								return;
							case 0:
								return;
							case 2:
								_003C_003Et__builder.SetException(exception);
								num10 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2ed055dcf4e346918e77e74da9d569dd == 0)
								{
									num10 = 0;
								}
								break;
							case 1:
								_003C_003E1__state = -2;
								num10 = 2;
								break;
							}
						}
					}
					goto default;
				case 4:
					program = _003C_003E4__this;
					num2 = 2;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c6df5de9c1bd490596ea98330335fbfb == 0)
					{
						num2 = 2;
					}
					break;
				case 5:
					num3 = _003C_003E1__state;
					num2 = 4;
					break;
				default:
					_003C_003E1__state = -2;
					num2 = 3;
					break;
				case 3:
					_003C_003Et__builder.SetResult();
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_613befdaf16149769c28c79360f2cb6c == 0)
					{
						num2 = 0;
					}
					break;
				}
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		internal static bool iBX8PAZynXXRXbKCreD()
		{
			return Eg1NlGZ4RFjrOO1tZYZ == null;
		}

		internal static object m0HQnGZ0pZF431ASggZ()
		{
			return Eg1NlGZ4RFjrOO1tZYZ;
		}
	
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	private static readonly string[] TpBtPKb8fk;

	private int L4mtqp2KTY;

	private string[] aHytmOOE66;

	private readonly InputSimulator K55tBPgboX;

	private Swed c0Ftgtl3j1;

	private Offcets EoItZlSSw1;

	private Vector4 dJ5tGBvoSx;

	private Vector4 EDZtX4nKgQ;

	private Vector4 dK0thNNFGr;

	private Vector4 kpEteqL4VV;

	private Vector4 hFftxRLTI3;

	private float BqLtC5NUxK;

	private float ksxt4a3qTB;

	private int XFKtyLsRwS;

	private float hWdt0fAtGk;

	private int vHjt2xTJ1s;

	private bool Kc9tO9vBoc;

	private bool HWctTXQYeF;

	private bool qBJt1Sba5l;

	private int Od8tQlvyMV;

	private int EKrtRpSPHk;

	private int F0htL8f1GD;

	private string[] wkXtKwEvDO;

	private bool eYDtw3r7a4;

	private bool QTgtndq3dD;

	private nint DeitHZv3D7;

	private uint KFItrmZNGS;

	private uint Qpdtc7xtfL;

	private string? Myntb1WNHN;

	private volatile string? HestiE8pAf;

	private Task? xEPtMIplG5;

	private xtfEylPVYa15FsoPQo9.Bjum3gPdACNIDpWOfBF? BEktl7M3KY;

	private bool TBTt7Qof6K;

	private bool I3wt90BV0u;

	private bool WUWtSNudZt = true;

	private bool fVZtI7hO4r;

	private bool f7DtDogkSN;

	private bool dwJtvm3umY;

	private bool MwAt80k1Dm;

	private int LKjt66ydxC;

	private bool Go2tuPvmcZ;

	private bool HvmtV5dEDC;

	private bool hYStW6kIXk;

	private bool KPJt3c18sO;

	private bool zeLtjLufim;

	private bool kU3t5xNBK7;

	private bool owvtoXXEKR;

	private bool So9tAdaC4u;

	private bool D4CtpJyVfE;

	private bool veqtJhP55e;

	private bool FbytN0HJwY;

	private bool tZktFge40f;

	private bool PlntkNmVjx;

	private bool TpFtdqFKZK;

	private bool HfTtYtt9Eo;

	private bool iSvtUoAGlQ;

	private bool z7etzTj6Ve;

	private bool lHrascsSEo;

	private bool isvafEqerS;

	private bool WwIattdnoM;

	private bool QEbaaGP6WP;

	private bool vbaaEG60x7;

	private bool PeHaPUvS6h;

	private bool t3uaqYSEyY;

	private bool lMEamm55KP;

	private bool XMpaBRnsIs;

	private bool eaVagIU6At;

	private bool e2RaZAb5ue;

	private bool E3KaGqFn5I;

	private bool uk2aXeg4co;

	private bool jBoahP91vX;

	private bool BXnaeZ6wWR;

	private bool wfxaxIM0bq;

	private bool y7SaC3s5co;

	private bool UA6a42B5K6;

	private bool o2CaytJA8i;

	private bool mtha0jSV27;

	private bool FIra2ctAb8;

	private float dv2aOtIGLo;

	private float tZcaT6k1QE;

	private float KJ9a1TXnEH;

	private float SnUaQj2B6p;

	private float K5HaRbkX7J;

	private float EcoaLPD25G;

	private float UicaK1rWbm;

	private float ligawuHjNF;

	private float S9RanxElNu;

	private float wmPaH8D9aN;

	private float LViarHAFuX;

	private bool SZIacl7IWp;

	private bool mFGab1GC3x;

	private bool HOnaiUkMLN;

	private readonly int[] ROSaM4A9no;

	private readonly int[] PeMalj8PMo;

	private readonly int[] nqga7GUO4J;

	private readonly int[] vcOa9aoPU1;

	private readonly int[] h0xaSjZy2N;

	private readonly int[] LNOaIOnZd9;

	private readonly int[] XRwaD6q7qe;

	private readonly int[] xqkavJPHgk;

	private readonly int[] LbHa8vXJ7g;

	private readonly int[] htCa6wRE3e;

	private readonly int[] ITlautnoS8;

	private CancellationTokenSource RErajLksFY;

	private CancellationTokenSource gWCa5naYVp;

	private CancellationTokenSource P7CaovHBDr;

	private CancellationTokenSource R4MaA3eDqZ;

	private CancellationTokenSource G1Lapgnlyo;

	private bool ShowWelcomeDialog = true;

	internal static Program xeoP5gghL0t1wRhvgMY;

	[DllImport("kernel32.dll", EntryPoint = "GetConsoleWindow")]
	private static extern nint JGchO20X9();

	[DllImport("user32.dll", EntryPoint = "ShowWindow")]
	private static extern bool JmaeFScwX(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "FindWindowEx")]
	private static extern nint x3ZxW8ftT(nint P_0, nint P_1, string? P_2, string? P_3);

	[DllImport("user32.dll", EntryPoint = "GetWindowRect")]
	private static extern bool g4HCEVlhP(nint P_0, ref RECT P_1);

	[DllImport("user32.dll", EntryPoint = "GetAsyncKeyState")]
	private static extern short AkY46xTBW(int P_0);

	private static bool BMPybkAfq()
	{
		return true;
	}

	private void FfV0vdA1P()
	{
		int num = 16;
		int num14 = default(int);
		int[] array = default(int[]);
		int num3 = default(int);
		int num19 = default(int);
		nint num6 = default(nint);
		int num5 = default(int);
		int num7 = default(int);
		int num24 = default(int);
		int num9 = default(int);
		int num4 = default(int);
		int num12 = default(int);
		int num22 = default(int);
		int num21 = default(int);
		int num16 = default(int);
		int num15 = default(int);
		int num13 = default(int);
		int num23 = default(int);
		int num26 = default(int);
		int num25 = default(int);
		int num10 = default(int);
		int num17 = default(int);
		int num20 = default(int);
		int num18 = default(int);
		int num11 = default(int);
		int num8 = default(int);
		nint moduleBase = default(nint);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 72:
					num14 = array[num3];
					num2 = 111;
					continue;
				case 174:
					array = LNOaIOnZd9;
					num2 = 144;
					continue;
				case 46:
					num3 = 0;
					num = 57;
					break;
				case 87:
					num3++;
					num2 = 137;
					continue;
				case 5:
					array = vcOa9aoPU1;
					num2 = 82;
					continue;
				case 145:
					num19 = array[num3];
					num2 = 68;
					continue;
				case 59:
					array = nqga7GUO4J;
					num2 = 38;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_07245b7d3dfb4424a13ebc481abd10bb != 0)
					{
						num2 = 37;
					}
					continue;
				case 158:
					ligawuHjNF = c0Ftgtl3j1.ReadFloat(num6, num5);
					num2 = 124;
					continue;
				case 165:
					SnUaQj2B6p = c0Ftgtl3j1.ReadFloat(num6, num7);
					num2 = 36;
					continue;
				case 53:
					num3++;
					num2 = 134;
					continue;
				case 84:
					c0Ftgtl3j1.WriteFloat(num6, num24, dv2aOtIGLo);
					num2 = 6;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c886a5a353bc4e0ba9b37714fcb447e8 == 0)
					{
						num2 = 6;
					}
					continue;
				case 62:
				case 151:
					if (ImGui.InputFloat(blxOKkC80("Hair Trigger"), ref tZcaT6k1QE))
					{
						num2 = 34;
						continue;
					}
					goto case 169;
				case 168:
					num3 = 0;
					num2 = 95;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_15fe72c5fea948b488c94344a7d01f17 != 0)
					{
						num2 = 9;
					}
					continue;
				case 98:
					if (!ImGui.InputFloat(blxOKkC80("Sixth Sense"), ref dv2aOtIGLo))
					{
						num2 = 14;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3030868c1ad5437f9df20c13eee9d2ed == 0)
						{
							num2 = 62;
						}
						continue;
					}
					goto case 69;
				case 83:
					S9RanxElNu = c0Ftgtl3j1.ReadFloat(num6, num9);
					num2 = 101;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e9b87a016e54415bef9e838e0cb1a41 == 0)
					{
						num2 = 7;
					}
					continue;
				case 80:
					num3 = 0;
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5baa3dc9f50d4922bf37d8a46de38e39 != 0)
					{
						num2 = 12;
					}
					continue;
				case 119:
					num3 = 0;
					num2 = 162;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5baa3dc9f50d4922bf37d8a46de38e39 == 0)
					{
						num2 = 52;
					}
					continue;
				case 2:
					num3 = 0;
					num = 122;
					break;
				case 43:
					tZcaT6k1QE = c0Ftgtl3j1.ReadFloat(num6, num4);
					num2 = 142;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67964ca2efc248ef84d7a9c4e2ea45d2 == 0)
					{
						num2 = 127;
					}
					continue;
				case 63:
					array = LbHa8vXJ7g;
					num2 = 31;
					continue;
				case 117:
					num12 = array[num3];
					num2 = 71;
					continue;
				case 154:
					if (ImGui.InputFloat(blxOKkC80("Armor Piercer"), ref LViarHAFuX))
					{
						num2 = 108;
						continue;
					}
					return;
				case 156:
					num3++;
					num2 = 149;
					continue;
				case 28:
					array = htCa6wRE3e;
					num2 = 40;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b01146c1d1054c13a53225ec9e6f5f8a == 0)
					{
						num2 = 20;
					}
					continue;
				case 12:
				case 116:
					if (num3 >= array.Length)
					{
						num = 154;
						break;
					}
					goto case 74;
				case 147:
				case 155:
					if (num3 >= array.Length)
					{
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7eddfa1ec484494da162e2121238503e != 0)
						{
							num2 = 21;
						}
						continue;
					}
					goto case 113;
				case 9:
					K5HaRbkX7J = c0Ftgtl3j1.ReadFloat(num6, num22);
					num2 = 93;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_13e4a1b2efd84d9d98d5c32091e0ef0b == 0)
					{
						num2 = 10;
					}
					continue;
				case 138:
					c0Ftgtl3j1.WriteFloat(num6, num21, EcoaLPD25G);
					num2 = 126;
					continue;
				case 52:
					num16 = array[num3];
					num2 = 107;
					continue;
				case 159:
					array = PeMalj8PMo;
					num2 = 60;
					continue;
				case 111:
					c0Ftgtl3j1.WriteFloat(num6, num14, SnUaQj2B6p);
					num2 = 32;
					continue;
				case 118:
					array = htCa6wRE3e;
					num2 = 80;
					continue;
				case 130:
					array = LNOaIOnZd9;
					num2 = 119;
					continue;
				case 66:
				case 120:
					if (!ImGui.InputFloat(blxOKkC80("Immortal"), ref S9RanxElNu))
					{
						num2 = 4;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2485be6d3bbf4f4cabb119e9092a7d56 != 0)
						{
							num2 = 51;
						}
						continue;
					}
					goto case 63;
				case 40:
					num3 = 0;
					num2 = 97;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_33a251fd30fb4a5294ef7a4f7be455ac != 0)
					{
						num2 = 102;
					}
					continue;
				case 64:
					array = nqga7GUO4J;
					num = 2;
					break;
				case 153:
					num3 = 0;
					num2 = 19;
					continue;
				case 8:
					c0Ftgtl3j1.WriteFloat(num6, num15, K5HaRbkX7J);
					num2 = 13;
					continue;
				case 86:
				case 135:
					if (!ImGui.InputFloat(blxOKkC80("High Powered"), ref ligawuHjNF))
					{
						num2 = 120;
						continue;
					}
					goto case 41;
				case 170:
					array = ROSaM4A9no;
					num2 = 100;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57f90b24cbf34e718bd7370c78cef7a4 == 0)
					{
						num2 = 31;
					}
					continue;
				case 3:
				case 39:
					if (num3 >= array.Length)
					{
						num2 = 135;
						continue;
					}
					goto case 97;
				case 19:
				case 76:
					if (num3 >= array.Length)
					{
						num2 = 28;
						continue;
					}
					goto case 44;
				case 92:
				case 95:
					if (num3 >= array.Length)
					{
						num = 133;
						break;
					}
					goto case 33;
				case 93:
					num3++;
					num2 = 91;
					continue;
				case 124:
					num3++;
					num2 = 92;
					continue;
				case 18:
					num4 = array[num3];
					num2 = 43;
					continue;
				case 126:
					num3++;
					num2 = 48;
					continue;
				case 31:
					num3 = 0;
					num2 = 109;
					continue;
				default:
					num13 = array[num3];
					num2 = 78;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_105154cf179944479c7eea999dc17879 != 0)
					{
						num2 = 46;
					}
					continue;
				case 121:
					array = XRwaD6q7qe;
					num2 = 173;
					continue;
				case 24:
					c0Ftgtl3j1.WriteFloat(num6, num23, tZcaT6k1QE);
					num2 = 53;
					continue;
				case 81:
					num3 = 0;
					num2 = 2;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6846c29f72da4b388ee7f4e7052bb871 == 0)
					{
						num2 = 7;
					}
					continue;
				case 101:
					num3++;
					num2 = 76;
					continue;
				case 112:
					num3++;
					num2 = 89;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_087eb8881f03439693e3c8e38f24e8fb != 0)
					{
						num2 = 131;
					}
					continue;
				case 152:
					num3++;
					num2 = 31;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_af83f312b9054e0d833919d5501a2b93 == 0)
					{
						num2 = 73;
					}
					continue;
				case 150:
					c0Ftgtl3j1.WriteFloat(num6, num26, LViarHAFuX);
					num2 = 79;
					continue;
				case 50:
				case 164:
					if (num3 >= array.Length)
					{
						num2 = 115;
						continue;
					}
					goto default;
				case 82:
					num3 = 0;
					num2 = 54;
					continue;
				case 105:
					num15 = array[num3];
					num = 8;
					break;
				case 163:
					c0Ftgtl3j1.WriteFloat(num6, num25, ligawuHjNF);
					num2 = 112;
					continue;
				case 7:
				case 104:
					if (num3 >= array.Length)
					{
						num2 = 75;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b3f3f979b287425b9bda41d459d5a631 != 0)
						{
							num2 = 12;
						}
						continue;
					}
					goto case 20;
				case 37:
					num25 = array[num3];
					num = 163;
					break;
				case 51:
				case 85:
					if (ImGui.InputFloat(blxOKkC80("Glutton"), ref wmPaH8D9aN))
					{
						num = 118;
						break;
					}
					goto case 154;
				case 67:
					num3 = 0;
					num2 = 35;
					continue;
				case 108:
					array = ITlautnoS8;
					num2 = 81;
					continue;
				case 122:
				case 137:
					if (num3 >= array.Length)
					{
						num2 = 5;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7e1daa14dabf4da0b485395e462a1ebd != 0)
						{
							num2 = 11;
						}
						continue;
					}
					goto case 167;
				case 23:
					array = ITlautnoS8;
					num2 = 30;
					continue;
				case 35:
				case 58:
					if (num3 >= array.Length)
					{
						num2 = 151;
						continue;
					}
					goto case 127;
				case 32:
					num3++;
					num2 = 17;
					continue;
				case 60:
					num3 = 0;
					num2 = 61;
					continue;
				case 106:
					wmPaH8D9aN = c0Ftgtl3j1.ReadFloat(num6, num10);
					num2 = 156;
					continue;
				case 144:
					num3 = 0;
					num2 = 129;
					continue;
				case 167:
					num17 = array[num3];
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2ed055dcf4e346918e77e74da9d569dd != 0)
					{
						num2 = 1;
					}
					continue;
				case 172:
					num3 = 0;
					num2 = 22;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_07245b7d3dfb4424a13ebc481abd10bb == 0)
					{
						num2 = 39;
					}
					continue;
				case 141:
					num3 = 0;
					num2 = 155;
					continue;
				case 48:
				case 129:
					if (num3 >= array.Length)
					{
						num = 56;
						break;
					}
					goto case 128;
				case 79:
					num3++;
					num2 = 104;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57f90b24cbf34e718bd7370c78cef7a4 == 0)
					{
						num2 = 79;
					}
					continue;
				case 146:
					num23 = array[num3];
					num2 = 24;
					continue;
				case 125:
					num20 = array[num3];
					num2 = 34;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3030868c1ad5437f9df20c13eee9d2ed == 0)
					{
						num2 = 90;
					}
					continue;
				case 77:
				case 148:
					if (num3 >= array.Length)
					{
						num2 = 98;
						continue;
					}
					goto case 52;
				case 139:
					UicaK1rWbm = c0Ftgtl3j1.ReadFloat(num6, num18);
					num2 = 114;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_105154cf179944479c7eea999dc17879 != 0)
					{
						num2 = 62;
					}
					continue;
				case 127:
					num24 = array[num3];
					num2 = 84;
					continue;
				case 22:
				case 162:
					if (num3 >= array.Length)
					{
						num2 = 121;
						continue;
					}
					goto case 125;
				case 110:
					c0Ftgtl3j1.WriteFloat(num6, num11, UicaK1rWbm);
					num = 132;
					break;
				case 171:
					num3++;
					num = 50;
					break;
				case 57:
				case 131:
					if (num3 >= array.Length)
					{
						num2 = 66;
						continue;
					}
					goto case 37;
				case 88:
					num22 = array[num3];
					num2 = 2;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6eec2fe80f0d404f8997be3e2f0c557a == 0)
					{
						num2 = 9;
					}
					continue;
				case 45:
					if (!ImGui.InputFloat(blxOKkC80("Ambusher"), ref EcoaLPD25G))
					{
						num2 = 103;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_fdf2cb0b4b2e47a495ae7ef3f0a89b41 == 0)
						{
							num2 = 18;
						}
						continue;
					}
					goto case 174;
				case 47:
				case 166:
					if (num3 >= array.Length)
					{
						num2 = 45;
						continue;
					}
					goto case 105;
				case 90:
					EcoaLPD25G = c0Ftgtl3j1.ReadFloat(num6, num20);
					num2 = 4;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5baa3dc9f50d4922bf37d8a46de38e39 == 0)
					{
						num2 = 2;
					}
					continue;
				case 75:
					return;
				case 68:
					dv2aOtIGLo = c0Ftgtl3j1.ReadFloat(num6, num19);
					num2 = 152;
					continue;
				case 173:
					num3 = 0;
					num2 = 22;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_38e2700310094090b4161ded7a78219d == 0)
					{
						num2 = 25;
					}
					continue;
				case 115:
					array = vcOa9aoPU1;
					num2 = 5;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_8596a93eab6740e786a1464400e33fc5 == 0)
					{
						num2 = 141;
					}
					continue;
				case 113:
					num7 = array[num3];
					num2 = 40;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_97d201b0242b43bb89607a8a625222ba == 0)
					{
						num2 = 165;
					}
					continue;
				case 6:
					num3++;
					num2 = 58;
					continue;
				case 70:
					num18 = array[num3];
					num2 = 15;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_141415a2b4704c33afee8193a47e79e0 != 0)
					{
						num2 = 139;
					}
					continue;
				case 1:
					c0Ftgtl3j1.WriteFloat(num6, num17, KJ9a1TXnEH);
					num2 = 87;
					continue;
				case 21:
					array = h0xaSjZy2N;
					num2 = 140;
					continue;
				case 133:
					array = LbHa8vXJ7g;
					num2 = 59;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1c4b1faa05084a6bbb8af95f0af3eede == 0)
					{
						num2 = 153;
					}
					continue;
				case 114:
					num3++;
					num2 = 160;
					continue;
				case 74:
					num8 = array[num3];
					num2 = 143;
					continue;
				case 107:
					LViarHAFuX = c0Ftgtl3j1.ReadFloat(num6, num16);
					num2 = 8;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3030868c1ad5437f9df20c13eee9d2ed == 0)
					{
						num2 = 89;
					}
					continue;
				case 27:
				case 134:
					if (num3 >= array.Length)
					{
						num2 = 169;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67964ca2efc248ef84d7a9c4e2ea45d2 == 0)
						{
							num2 = 61;
						}
						continue;
					}
					goto case 146;
				case 128:
					num21 = array[num3];
					num2 = 138;
					continue;
				case 14:
				case 73:
					if (num3 >= array.Length)
					{
						num = 159;
						break;
					}
					goto case 145;
				case 30:
					num3 = 0;
					num2 = 31;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_20aa6cdb97ee4fc0a07da03481632afa == 0)
					{
						num2 = 148;
					}
					continue;
				case 89:
					num3++;
					num2 = 77;
					continue;
				case 36:
					num3++;
					num2 = 147;
					continue;
				case 4:
					num3++;
					num2 = 22;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_ebdb3d343d974b759999952d9375ceb7 == 0)
					{
						num2 = 17;
					}
					continue;
				case 29:
					num3 = 0;
					num2 = 47;
					continue;
				case 11:
					if (!ImGui.InputFloat(blxOKkC80("Evil Eye"), ref SnUaQj2B6p))
					{
						num2 = 123;
						continue;
					}
					goto case 5;
				case 25:
				case 160:
					if (num3 >= array.Length)
					{
						num2 = 65;
						continue;
					}
					goto case 70;
				case 16:
					moduleBase = c0Ftgtl3j1.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
					num2 = 15;
					continue;
				case 78:
					KJ9a1TXnEH = c0Ftgtl3j1.ReadFloat(num6, num13);
					num = 171;
					break;
				case 94:
					if (!FIra2ctAb8)
					{
						num2 = 45;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_01e155062d964bc883ad24414b674327 == 0)
						{
							num2 = 170;
						}
						continue;
					}
					goto case 98;
				case 169:
					if (ImGui.InputFloat(blxOKkC80("Undying"), ref KJ9a1TXnEH))
					{
						num2 = 64;
						continue;
					}
					goto case 11;
				case 71:
					c0Ftgtl3j1.WriteFloat(num6, num12, S9RanxElNu);
					num2 = 96;
					continue;
				case 142:
					num3++;
					num2 = 26;
					continue;
				case 10:
					num3 = 0;
					num2 = 15;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_137976e1a71e403fa8dbd2cf144303bb == 0)
					{
						num2 = 27;
					}
					continue;
				case 56:
				case 103:
					if (!ImGui.InputFloat(blxOKkC80("Scorcher"), ref UicaK1rWbm))
					{
						num2 = 86;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6eec2fe80f0d404f8997be3e2f0c557a != 0)
						{
							num2 = 81;
						}
						continue;
					}
					goto case 42;
				case 132:
					num3++;
					num2 = 3;
					continue;
				case 100:
					num3 = 0;
					num2 = 2;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5f75f286e5d64f00a24416df386ab78e == 0)
					{
						num2 = 14;
					}
					continue;
				case 42:
					array = XRwaD6q7qe;
					num2 = 108;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_137976e1a71e403fa8dbd2cf144303bb == 0)
					{
						num2 = 172;
					}
					continue;
				case 26:
				case 61:
					if (num3 >= array.Length)
					{
						num2 = 26;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7e1daa14dabf4da0b485395e462a1ebd != 0)
						{
							num2 = 59;
						}
						continue;
					}
					goto case 18;
				case 49:
					num10 = array[num3];
					num2 = 106;
					continue;
				case 34:
					array = PeMalj8PMo;
					num2 = 10;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3fdb9e223e3547b3ae833afbe35dac63 != 0)
					{
						num2 = 10;
					}
					continue;
				case 41:
					array = xqkavJPHgk;
					num2 = 46;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0de0760df32d463abd6bd6a251af08d2 == 0)
					{
						num2 = 31;
					}
					continue;
				case 99:
					array = h0xaSjZy2N;
					num = 29;
					break;
				case 143:
					c0Ftgtl3j1.WriteFloat(num6, num8, wmPaH8D9aN);
					num2 = 157;
					continue;
				case 97:
					num11 = array[num3];
					num2 = 110;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_33a251fd30fb4a5294ef7a4f7be455ac == 0)
					{
						num2 = 26;
					}
					continue;
				case 15:
					num6 = c0Ftgtl3j1.ReadPointer(moduleBase, 30387128, 896);
					num2 = 82;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6565c4ac9b56433ca46d113e407c860f == 0)
					{
						num2 = 94;
					}
					continue;
				case 102:
				case 149:
					if (num3 >= array.Length)
					{
						num2 = 23;
						continue;
					}
					goto case 49;
				case 123:
				case 161:
					if (ImGui.InputFloat(blxOKkC80("Specter"), ref K5HaRbkX7J))
					{
						num2 = 99;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_a94e62e413214b79a92962e4c04ae572 != 0)
						{
							num2 = 7;
						}
						continue;
					}
					goto case 45;
				case 91:
				case 136:
					if (num3 >= array.Length)
					{
						num2 = 29;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a853baae1c7484abd9948806b6d70cd == 0)
						{
							num2 = 130;
						}
						continue;
					}
					goto case 88;
				case 96:
					num3++;
					num2 = 55;
					continue;
				case 55:
				case 109:
					if (num3 >= array.Length)
					{
						num2 = 85;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2ed055dcf4e346918e77e74da9d569dd == 0)
						{
							num2 = 15;
						}
						continue;
					}
					goto case 117;
				case 17:
				case 54:
					if (num3 >= array.Length)
					{
						num2 = 87;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1c4b1faa05084a6bbb8af95f0af3eede == 0)
						{
							num2 = 161;
						}
						continue;
					}
					goto case 72;
				case 140:
					num3 = 0;
					num = 136;
					break;
				case 157:
					num3++;
					num2 = 116;
					continue;
				case 33:
					num5 = array[num3];
					num2 = 158;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7e1daa14dabf4da0b485395e462a1ebd == 0)
					{
						num2 = 151;
					}
					continue;
				case 13:
					num3++;
					num2 = 8;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9f77d0cdac924c71bb87e44605eac897 == 0)
					{
						num2 = 166;
					}
					continue;
				case 20:
					num26 = array[num3];
					num2 = 150;
					continue;
				case 44:
					num9 = array[num3];
					num2 = 83;
					continue;
				case 69:
					array = ROSaM4A9no;
					num2 = 67;
					continue;
				case 38:
					num3 = 0;
					num = 164;
					break;
				case 65:
					array = xqkavJPHgk;
					num2 = 168;
					continue;
				}
				break;
			}
		}
	}

	private static string vAn2Uj6iE(int P_0)
	{
		int num = 7;
		string result = default(string);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 5:
					if (P_0 != 2)
					{
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2485be6d3bbf4f4cabb119e9092a7d56 != 0)
						{
							num2 = 1;
						}
						continue;
					}
					goto case 9;
				default:
					return result;
				case 11:
					if (P_0 != 20)
					{
						num2 = 14;
						continue;
					}
					goto case 12;
				case 13:
					result = "Space";
					num2 = 4;
					continue;
				case 14:
					if (P_0 != 32)
					{
						num2 = 10;
						continue;
					}
					goto case 13;
				case 9:
					result = "Right Mouse";
					num2 = 16;
					continue;
				case 1:
				case 3:
				case 10:
					goto end_IL_0012;
				case 7:
					if (P_0 <= 2)
					{
						num2 = 6;
						continue;
					}
					goto case 11;
				case 6:
					if (P_0 != 1)
					{
						num2 = 5;
						continue;
					}
					break;
				case 12:
					result = "Caps Lock";
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_01e155062d964bc883ad24414b674327 != 0)
					{
						num2 = 0;
					}
					continue;
				case 2:
					break;
				}
				result = "Left Mouse";
				num2 = 8;
				continue;
				end_IL_0012:
				break;
			}
			result = "Unknown";
			num = 15;
		}
	}

	private string blxOKkC80(string P_0)
	{
		return DLDuj8PEcHVExWKqc0H.mGwPBFD8k8(P_0, Od8tQlvyMV);
	}

	private string[] iqxTKuFXi()
	{
		int num = 2;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			case 2:
				if (F0htL8f1GD != Od8tQlvyMV)
				{
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_edd7d3cca84a471d9ea1bfea068080ab != 0)
					{
						num2 = 1;
					}
					break;
				}
				goto case 3;
			case 3:
				return wkXtKwEvDO;
			default:
				F0htL8f1GD = Od8tQlvyMV;
				num2 = 3;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d5e5ca4998b845e684de47988a4c0387 == 0)
				{
					num2 = 3;
				}
				break;
			case 1:
				wkXtKwEvDO = TpBtPKb8fk.Select(blxOKkC80).ToArray();
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_659376bbff6a46edacd27d928e339176 == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	private string AV71EIIqR()
	{
		int num = 4;
		string folderPath = default(string);
		string text = default(string);
		int od8tQlvyMV = default(int);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 5:
				case 6:
				case 11:
				case 13:
				case 14:
					return Path.Combine(folderPath, text);
				default:
					text = "Nirmala.ttf";
					num2 = 5;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_a775e3ec516a4da8bd5738b98afe392f != 0)
					{
						num2 = 0;
					}
					break;
				case 8:
					switch (od8tQlvyMV)
					{
					case 17:
						break;
					default:
						goto IL_00a6;
					case 15:
						goto IL_00b0;
					case 14:
						goto IL_00c1;
					case 16:
						goto IL_0117;
					}
					goto default;
				case 2:
				case 7:
					goto IL_00b0;
				case 15:
					goto IL_00c1;
				case 3:
					od8tQlvyMV = Od8tQlvyMV;
					num2 = 4;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_4221ef75c67149a3bdfbd5301ca7e579 != 0)
					{
						num2 = 9;
					}
					break;
				case 1:
					goto IL_0117;
				case 12:
					goto IL_013d;
				case 9:
					if (od8tQlvyMV != 1)
					{
						goto end_IL_0012;
					}
					goto IL_00c1;
				case 4:
					folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
					num2 = 3;
					break;
				case 10:
					{
						switch (od8tQlvyMV)
						{
						case 8:
							break;
						case 6:
							goto IL_00c1;
						case 7:
							goto IL_013d;
						default:
							goto IL_01e3;
						}
						goto default;
					}
					IL_01e3:
					num2 = 6;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_44043613aa264975a024a0108e975714 != 0)
					{
						num2 = 8;
					}
					break;
					IL_00a6:
					num2 = 2;
					break;
					IL_013d:
					text = "YuGothR.ttc";
					num2 = 11;
					break;
					IL_0117:
					text = "tahoma.ttf";
					num2 = 13;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5baa3dc9f50d4922bf37d8a46de38e39 == 0)
					{
						num2 = 10;
					}
					break;
					IL_00c1:
					text = "arial.ttf";
					num2 = 14;
					break;
					IL_00b0:
					text = "arial.ttf";
					num2 = 6;
					break;
				}
				continue;
				end_IL_0012:
				break;
			}
			num = 10;
		}
	}

	private void muZQKEDCf()
	{
		int num = 2;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			case 1:
				return;
			case 2:
				if (SvFReemdm() == IntPtr.Zero)
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e7980496027c409c82bab99792284b7a != 0)
					{
						num2 = 0;
					}
				}
				else
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b3f3f979b287425b9bda41d459d5a631 == 0)
					{
						num2 = 1;
					}
				}
				continue;
			case 3:
				return;
			}
			try
			{
				Process.Start("explorer.exe", "shell:AppsFolder\\A278AB0D.MODERNCOMBAT5BLACKOUT_h6adky7gbf63m!App");
				int num3 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_344c425bfc554ea388b617d7c3cde033 != 0)
				{
					num3 = 0;
				}
				while (true)
				{
					switch (num3)
					{
					case 1:
						return;
					}
					Thread.Sleep(5000);
					num3 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_85732b8b868c44269fb0c9dc145c2669 == 0)
					{
						num3 = 1;
					}
				}
			}
			catch (Exception ex)
			{
				int num4 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a853baae1c7484abd9948806b6d70cd != 0)
				{
					num4 = 1;
				}
				while (true)
				{
					switch (num4)
					{
					default:
						Environment.Exit(0);
						num4 = 2;
						break;
					case 1:
						ImGui.Text("Error while launching the game: " + ex.Message);
						num4 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3d4ebb93078429c89f054f752090175 != 0)
						{
							num4 = 0;
						}
						break;
					case 2:
						return;
					}
				}
			}
		}
	}

	private nint SvFReemdm()
	{
		return x3ZxW8ftT(IntPtr.Zero, IntPtr.Zero, null, "Modern Combat 5: eSports FPS");
	}

	public bool IsGameRunning()
	{
		return SvFReemdm() != IntPtr.Zero;
	}

	private WindowInfo pVwLcLmwI()
	{
		int num = 13;
		WindowInfo result = default(WindowInfo);
		RECT rECT = default(RECT);
		nint num3 = default(nint);
		float num4 = default(float);
		float num5 = default(float);
		float num7 = default(float);
		float num6 = default(float);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 23:
					result = default(WindowInfo);
					num2 = 7;
					continue;
				case 20:
					result.Top = rECT.Top;
					num2 = 2;
					continue;
				case 19:
					return result;
				default:
					result.Size = Vector2.Zero;
					num = 11;
					break;
				case 12:
					if (num3 == IntPtr.Zero)
					{
						num2 = 23;
						continue;
					}
					rECT = default(RECT);
					num2 = 21;
					continue;
				case 4:
					return result;
				case 22:
					result.Size = new Vector2(num4, num5);
					num2 = 3;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57df97b2c6684a98b942858080c6765d != 0)
					{
						num2 = 20;
					}
					continue;
				case 5:
					result = default(WindowInfo);
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_135f8c702b584f8996ec4c33d3a7771a != 0)
					{
						num2 = 1;
					}
					continue;
				case 8:
					num7 = (float)rECT.Top + num5 / 2f;
					num2 = 15;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_a94e62e413214b79a92962e4c04ae572 != 0)
					{
						num2 = 13;
					}
					continue;
				case 15:
					result = default(WindowInfo);
					num2 = 18;
					continue;
				case 18:
					result.Center = new Vector2(num6, num7);
					num2 = 18;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_be6269c949cf468fa5c3b7df441a9f3e == 0)
					{
						num2 = 22;
					}
					continue;
				case 6:
					result.Left = 0f;
					num2 = 9;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3fdb9e223e3547b3ae833afbe35dac63 != 0)
					{
						num2 = 10;
					}
					continue;
				case 16:
					result.Left = 0f;
					num2 = 19;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_fdf2cb0b4b2e47a495ae7ef3f0a89b41 == 0)
					{
						num2 = 13;
					}
					continue;
				case 10:
					return result;
				case 3:
					result.Top = 0f;
					num = 6;
					break;
				case 2:
					result.Left = rECT.Left;
					num2 = 4;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3ede170b705e4be88b2c0c7537279d4c == 0)
					{
						num2 = 3;
					}
					continue;
				case 17:
					num6 = (float)rECT.Left + num4 / 2f;
					num = 8;
					break;
				case 14:
					result.Size = Vector2.Zero;
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_38e2700310094090b4161ded7a78219d == 0)
					{
						num2 = 3;
					}
					continue;
				case 9:
					num5 = rECT.Bottom - rECT.Top;
					num2 = 17;
					continue;
				case 13:
					num3 = SvFReemdm();
					num2 = 12;
					continue;
				case 7:
					result.Center = Vector2.Zero;
					num = 14;
					break;
				case 1:
					result.Center = Vector2.Zero;
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_eb54be1a794a45a8a29ae2ae334c457f == 0)
					{
						num2 = 0;
					}
					continue;
				case 21:
					if (g4HCEVlhP(num3, ref rECT))
					{
						num4 = rECT.Right - rECT.Left;
						num2 = 9;
					}
					else
					{
						num2 = 5;
					}
					continue;
				case 11:
					result.Top = 0f;
					num2 = 16;
					continue;
				}
				break;
			}
		}
	}

	private void apKKQgNtu(string P_0, ref bool P_1, Action<bool>? P_2 = null)
	{
		P_0 = blxOKkC80(P_0);
		if (P_1)
		{
			ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.2f, 0.8f, 0.2f, 1f));
			ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.25f, 0.85f, 0.25f, 1f));
			ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(0.15f, 0.7f, 0.15f, 1f));
		}
		else
		{
			ImGui.PushStyleColor(ImGuiCol.Button, new Vector4(0.8f, 0.2f, 0.2f, 1f));
			ImGui.PushStyleColor(ImGuiCol.ButtonHovered, new Vector4(0.85f, 0.25f, 0.25f, 1f));
			ImGui.PushStyleColor(ImGuiCol.ButtonActive, new Vector4(0.7f, 0.15f, 0.15f, 1f));
		}
		Vector2 vector = new Vector2(200f, 35f);
		if (ImGui.Button(P_0, vector))
		{
			P_1 = !P_1;
			P_2?.Invoke(P_1);
		}
		ImGui.PopStyleColor(3);
	}

	private void Pjaw8HyfB(string P_0, ref bool P_1, Action<bool>? P_2 = null)
	{
		P_0 = blxOKkC80(P_0);
		ImGui.PushStyleColor(ImGuiCol.Text, P_1 ? new Vector4(0f, 1f, 0f, 1f) : new Vector4(1f, 0f, 0f, 1f));
		if (ImGui.Checkbox(P_0, ref P_1))
		{
			P_2?.Invoke(P_1);
		}
		ImGui.PopStyleColor();
	}

	private void RenderWelcomeDialog()
	{
		if (!ShowWelcomeDialog)
		{
			return;
		}
		Vector2 displaySize = ImGui.GetIO().DisplaySize;
		ImGui.SetNextWindowFocus();
		ImGui.SetNextWindowSize(new Vector2(560f, 0f), ImGuiCond.Always);
		ImGui.SetNextWindowPos(new Vector2(displaySize.X * 0.5f, displaySize.Y * 0.5f), ImGuiCond.FirstUseEver, new Vector2(0.5f, 0.5f));
		if (ImGui.Begin("Welcome - tcd_trainer", ref ShowWelcomeDialog, ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoResize))
		{
			ImGui.TextColored(new Vector4(0.25f, 0.75f, 1f, 1f), "Welcome to tcd_trainer");
			ImGui.Separator();
			ImGui.TextWrapped("This plugin has been rewritten. Along the way a few small changes were made here and there: the name, the updater and some tidying up. The menu and features work the same as before.");
			ImGui.NewLine();
			ImGui.TextColored(new Vector4(0.3f, 1f, 0.4f, 1f), "Most important: the miners are gone.");
			ImGui.TextWrapped("The original executable shipped with a hidden crypto-mining payload. That code has been completely removed. There are no miner downloads, no hidden background processes and no startup persistence. Only the trainer overlay remains.");
			ImGui.NewLine();
			ImGui.TextWrapped("Use the tabs to configure the trainer. Enjoy!");
			ImGui.NewLine();
			if (ImGui.Button("OK - Continue", new Vector2(160f, 32f)))
			{
				ShowWelcomeDialog = false;
			}
		}
		ImGui.End();
	}

	private static void ApplyRevampedStyle()
	{
		ImGuiStylePtr style = ImGui.GetStyle();
		style.WindowRounding = 10f;
		style.FrameRounding = 6f;
		style.GrabRounding = 6f;
		style.TabRounding = 6f;
		style.WindowPadding = new Vector2(12f, 10f);
		style.FramePadding = new Vector2(6f, 4f);
		style.ItemSpacing = new Vector2(8f, 6f);
		style.Colors[(int)ImGuiCol.WindowBg] = new Vector4(0.05f, 0.07f, 0.10f, 1f);
		style.Colors[(int)ImGuiCol.ChildBg] = new Vector4(0.07f, 0.09f, 0.13f, 1f);
		style.Colors[(int)ImGuiCol.FrameBg] = new Vector4(0.11f, 0.15f, 0.20f, 1f);
		style.Colors[(int)ImGuiCol.FrameBgHovered] = new Vector4(0.16f, 0.22f, 0.29f, 1f);
		style.Colors[(int)ImGuiCol.Button] = new Vector4(0.10f, 0.35f, 0.55f, 1f);
		style.Colors[(int)ImGuiCol.ButtonHovered] = new Vector4(0.15f, 0.50f, 0.75f, 1f);
		style.Colors[(int)ImGuiCol.ButtonActive] = new Vector4(0.08f, 0.28f, 0.45f, 1f);
		style.Colors[(int)ImGuiCol.Header] = new Vector4(0.12f, 0.40f, 0.62f, 1f);
		style.Colors[(int)ImGuiCol.HeaderHovered] = new Vector4(0.18f, 0.52f, 0.78f, 1f);
		style.Colors[(int)ImGuiCol.HeaderActive] = new Vector4(0.08f, 0.30f, 0.50f, 1f);
		style.Colors[(int)ImGuiCol.Tab] = new Vector4(0.10f, 0.20f, 0.30f, 1f);
		style.Colors[(int)ImGuiCol.TabHovered] = new Vector4(0.15f, 0.45f, 0.70f, 1f);
		style.Colors[(int)ImGuiCol.TabActive] = new Vector4(0.12f, 0.38f, 0.60f, 1f);
		style.Colors[(int)ImGuiCol.Text] = new Vector4(0.92f, 0.96f, 1f, 1f);
		style.Colors[(int)ImGuiCol.TitleBg] = new Vector4(0.06f, 0.16f, 0.25f, 1f);
		style.Colors[(int)ImGuiCol.TitleBgActive] = new Vector4(0.08f, 0.28f, 0.45f, 1f);
		style.Colors[(int)ImGuiCol.Border] = new Vector4(0.20f, 0.45f, 0.65f, 0.6f);
		style.Colors[(int)ImGuiCol.Separator] = new Vector4(0.25f, 0.50f, 0.70f, 0.7f);
	}

	private static void M3Zn4odQY()
	{
		int num = 28;
		ImGuiStylePtr style = default(ImGuiStylePtr);
		RangeAccessor<Vector4> colors = default(RangeAccessor<Vector4>);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 22:
					style.TabBorderSize = 0f;
					num2 = 53;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_38e2700310094090b4161ded7a78219d != 0)
					{
						num2 = 53;
					}
					continue;
				case 40:
					colors[26] = new Vector4(0.32f, 0.32f, 0.32f, 0.54f);
					num = 45;
					break;
				case 37:
					colors[36] = new Vector4(0.1f, 0.1f, 0.1f, 0.97f);
					num2 = 39;
					continue;
				case 21:
					style.WindowPadding = new Vector2(8f, 8f);
					num2 = 15;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_ebdb3d343d974b759999952d9375ceb7 == 0)
					{
						num2 = 2;
					}
					continue;
				case 45:
					colors[27] = new Vector4(0.27f, 0.27f, 0.27f, 0.5f);
					num2 = 36;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0ad16ac7138447ffb00cde4c97f222c3 == 0)
					{
						num2 = 11;
					}
					continue;
				case 15:
					style.FramePadding = new Vector2(4f, 3f);
					num = 48;
					break;
				case 9:
					style.FrameRounding = 3f;
					num2 = 2;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_85732b8b868c44269fb0c9dc145c2669 == 0)
					{
						num2 = 18;
					}
					continue;
				case 17:
					colors[35] = new Vector4(0.2f, 0.2f, 0.2f, 1f);
					num2 = 37;
					continue;
				case 51:
					colors[7] = new Vector4(0.2f, 0.2f, 0.2f, 0.54f);
					num2 = 3;
					continue;
				case 29:
					return;
				case 16:
					style.IndentSpacing = 21f;
					num2 = 43;
					continue;
				case 14:
					colors[22] = new Vector4(0.27f, 0.27f, 0.27f, 0.54f);
					num2 = 46;
					continue;
				case 10:
					colors[9] = new Vector4(0.32f, 0.32f, 0.32f, 0.54f);
					num2 = 24;
					continue;
				case 2:
					colors[1] = new Vector4(0.6f, 0.6f, 0.6f, 1f);
					num2 = 4;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f5bee73e1d56447e9d034f2acdc9b285 != 0)
					{
						num2 = 2;
					}
					continue;
				case 4:
					colors[2] = new Vector4(0.09f, 0.09f, 0.09f, 0.94f);
					num2 = 10;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bf529b501cd94060bab6d165b3cbe881 != 0)
					{
						num2 = 31;
					}
					continue;
				case 49:
					colors[16] = new Vector4(0.4f, 0.4f, 0.4f, 0.54f);
					num2 = 41;
					continue;
				case 32:
					style.ChildRounding = 6f;
					num2 = 9;
					continue;
				case 8:
					colors[11] = new Vector4(0.12f, 0.12f, 0.12f, 1f);
					num2 = 11;
					continue;
				case 35:
					style.WindowBorderSize = 1f;
					num2 = 13;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d5e5ca4998b845e684de47988a4c0387 != 0)
					{
						num2 = 7;
					}
					continue;
				case 23:
					colors[0] = new Vector4(0.9f, 0.9f, 0.9f, 1f);
					num2 = 2;
					continue;
				case 44:
					style.ItemInnerSpacing = new Vector2(4f, 4f);
					num2 = 16;
					continue;
				case 26:
					colors[4] = new Vector4(0.11f, 0.11f, 0.11f, 0.94f);
					num2 = 12;
					continue;
				case 52:
					style.ScrollbarRounding = 9f;
					num2 = 30;
					continue;
				case 7:
					colors[14] = new Vector4(0.05f, 0.05f, 0.05f, 0.54f);
					num2 = 50;
					continue;
				case 31:
					colors[3] = new Vector4(0.11f, 0.11f, 0.11f, 1f);
					num2 = 26;
					continue;
				case 47:
					style.ItemSpacing = new Vector2(8f, 4f);
					num = 44;
					break;
				case 6:
					colors[19] = new Vector4(0.61f, 0.61f, 0.61f, 1f);
					num2 = 38;
					continue;
				case 34:
					colors[34] = new Vector4(0.25f, 0.25f, 0.25f, 0.86f);
					num2 = 17;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_81ead0c9fefe4b378c75463484d6a532 == 0)
					{
						num2 = 16;
					}
					continue;
				case 30:
					style.GrabRounding = 3f;
					num2 = 54;
					continue;
				case 28:
					style = ImGui.GetStyle();
					num2 = 14;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_591663eb960647849705680e1167284d == 0)
					{
						num2 = 27;
					}
					continue;
				case 20:
					colors[18] = new Vector4(0.61f, 0.61f, 0.61f, 1f);
					num2 = 6;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57df97b2c6684a98b942858080c6765d == 0)
					{
						num2 = 0;
					}
					continue;
				case 42:
					colors[25] = new Vector4(0.27f, 0.27f, 0.27f, 0.54f);
					num2 = 40;
					continue;
				case 50:
					colors[15] = new Vector4(0.34f, 0.34f, 0.34f, 0.54f);
					num2 = 49;
					continue;
				default:
					colors[21] = new Vector4(0.2f, 0.2f, 0.2f, 0.34f);
					num2 = 14;
					continue;
				case 39:
					colors[37] = new Vector4(0.15f, 0.15f, 0.15f, 1f);
					num2 = 23;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3d4ebb93078429c89f054f752090175 == 0)
					{
						num2 = 29;
					}
					continue;
				case 54:
					style.TabRounding = 4f;
					num2 = 23;
					continue;
				case 19:
					style.PopupBorderSize = 1f;
					num2 = 33;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_14de74af21604d8eb10ae37092fdc6ad != 0)
					{
						num2 = 23;
					}
					continue;
				case 36:
					colors[33] = new Vector4(0.15f, 0.15f, 0.15f, 0.86f);
					num2 = 34;
					continue;
				case 25:
					colors[24] = new Vector4(0.2f, 0.2f, 0.2f, 0.54f);
					num2 = 42;
					continue;
				case 5:
					style.GrabMinSize = 12f;
					num2 = 35;
					continue;
				case 27:
					colors = style.Colors;
					num2 = 21;
					continue;
				case 46:
					colors[23] = new Vector4(0.32f, 0.32f, 0.32f, 0.54f);
					num2 = 25;
					continue;
				case 18:
					style.PopupRounding = 6f;
					num2 = 52;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9330357eb1a040ada361768dd00ca223 != 0)
					{
						num2 = 37;
					}
					continue;
				case 24:
					colors[10] = new Vector4(0.12f, 0.12f, 0.12f, 1f);
					num2 = 8;
					continue;
				case 48:
					style.CellPadding = new Vector2(4f, 2f);
					num2 = 47;
					continue;
				case 1:
					colors[13] = new Vector4(0.14f, 0.14f, 0.14f, 1f);
					num2 = 7;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_659376bbff6a46edacd27d928e339176 != 0)
					{
						num2 = 6;
					}
					continue;
				case 13:
					style.ChildBorderSize = 1f;
					num2 = 19;
					continue;
				case 33:
					style.FrameBorderSize = 0f;
					num2 = 22;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_af83f312b9054e0d833919d5501a2b93 != 0)
					{
						num2 = 6;
					}
					continue;
				case 12:
					colors[5] = new Vector4(0.27f, 0.27f, 0.27f, 0.5f);
					num2 = 51;
					continue;
				case 38:
					colors[20] = new Vector4(0.66f, 0.66f, 0.66f, 1f);
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bb1f5d25e2e94368bb8e62432e707b1b == 0)
					{
						num2 = 0;
					}
					continue;
				case 11:
					colors[12] = new Vector4(0.12f, 0.12f, 0.12f, 1f);
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a2711e675754f18be52b2a28f14ddd2 == 0)
					{
						num2 = 1;
					}
					continue;
				case 41:
					colors[17] = new Vector4(0.45f, 0.45f, 0.45f, 0.54f);
					num2 = 20;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e9b87a016e54415bef9e838e0cb1a41 == 0)
					{
						num2 = 12;
					}
					continue;
				case 53:
					style.WindowRounding = 6f;
					num2 = 32;
					continue;
				case 43:
					style.ScrollbarSize = 14f;
					num2 = 5;
					continue;
				case 3:
					colors[8] = new Vector4(0.27f, 0.27f, 0.27f, 0.54f);
					num = 10;
					break;
				}
				break;
			}
		}
	}

	protected override void Render()
	{
		RenderWelcomeDialog();
		int num = 87;
		int lKjt66ydxC = default(int);
		ImDrawListPtr backgroundDrawList = default(ImDrawListPtr);
		Vector2 center = default(Vector2);
		WindowInfo windowInfo = default(WindowInfo);
		string text = default(string);
		int num3 = default(int);
		string[] array = default(string[]);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 105:
					ImGui.NewLine();
					num2 = 183;
					continue;
				case 114:
					ImGui.SetNextItemWidth(100f);
					num2 = 76;
					continue;
				case 29:
					Od8tQlvyMV = Math.Clamp(Od8tQlvyMV, 0, ((Array)DLDuj8PEcHVExWKqc0H.QPaP2xLDww).Length - 1);
					num2 = 153;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1cb63ab1766a438cb916d398b5f1e1bd != 0)
					{
						num2 = 162;
					}
					continue;
				case 93:
					apKKQgNtu("Total Grenade kills", ref lMEamm55KP, delegate(bool P_0)
					{
						int num6 = 1;
						int num7 = num6;
						while (true)
						{
							switch (num7)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								NESfXslLSK(P_0);
								num7 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_14de74af21604d8eb10ae37092fdc6ad != 0)
								{
									num7 = 0;
								}
								break;
							}
						}
					});
					num2 = 145;
					continue;
				case 52:
					ImGui.SameLine();
					num2 = 37;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_85732b8b868c44269fb0c9dc145c2669 == 0)
					{
						num2 = 157;
					}
					continue;
				case 133:
					ImGui.SameLine();
					num2 = 4;
					continue;
				case 42:
					apKKQgNtu("Speed", ref KPJt3c18sO, delegate(bool P_0)
					{
						int num46 = 1;
						int num47 = num46;
						while (true)
						{
							switch (num47)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								FIfdigwyo(P_0);
								num47 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_135f8c702b584f8996ec4c33d3a7771a != 0)
								{
									num47 = 0;
								}
								break;
							}
						}
					});
					num2 = 43;
					continue;
				case 84:
					apKKQgNtu("Disconnect Player", ref wfxaxIM0bq, delegate(bool P_0)
					{
						int num66 = 1;
						int num67 = num66;
						while (true)
						{
							switch (num67)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								CYSfsrl3I6(P_0);
								num67 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3cc187b0df4a455fba6023e6d7379f05 != 0)
								{
									num67 = 0;
								}
								break;
							}
						}
					});
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_135f8c702b584f8996ec4c33d3a7771a != 0)
					{
						num2 = 1;
					}
					continue;
				case 75:
					ImGui.SameLine(0f, 20f);
					num2 = 114;
					continue;
				case 18:
					apKKQgNtu("Skip Time Grenade", ref mtha0jSV27, delegate(bool P_0)
					{
						int num80 = 1;
						int num81 = num80;
						while (true)
						{
							switch (num81)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								ycoffkjG1P(P_0);
								num81 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6565c4ac9b56433ca46d113e407c860f != 0)
								{
									num81 = 0;
								}
								break;
							}
						}
					});
					num2 = 54;
					continue;
				case 11:
					ImGui.NewLine();
					num2 = 101;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c8f8739884c44db9a565300ca2e41f9a == 0)
					{
						num2 = 156;
					}
					continue;
				case 23:
					ImGui.SliderFloat(blxOKkC80("FOV"), ref ksxt4a3qTB, 10f, 500f);
					num2 = 17;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67964ca2efc248ef84d7a9c4e2ea45d2 == 0)
					{
						num2 = 2;
					}
					continue;
				case 33:
					ImGui.TextColored(new Vector4(1f, 0.35f, 0.25f, 1f), "The font required for this language is not installed.");
					num2 = 171;
					continue;
				case 35:
					apKKQgNtu("Aimbot", ref Kc9tO9vBoc, delegate(bool P_0)
					{
						int num10 = 2;
						int num11 = num10;
						while (true)
						{
							switch (num11)
							{
							default:
								return;
							case 2:
								if (!P_0)
								{
									return;
								}
								num11 = 1;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_613befdaf16149769c28c79360f2cb6c == 0)
								{
									num11 = 1;
								}
								break;
							case 1:
								HWctTXQYeF = false;
								num11 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3fdb9e223e3547b3ae833afbe35dac63 == 0)
								{
									num11 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 116;
					continue;
				case 9:
					ImGui.SameLine();
					num2 = 33;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_fdf2cb0b4b2e47a495ae7ef3f0a89b41 != 0)
					{
						num2 = 104;
					}
					continue;
				case 78:
					ImGui.SameLine(0f, 20f);
					num2 = 85;
					continue;
				case 108:
					ImGui.SameLine();
					num2 = 72;
					continue;
				case 97:
					ImGui.SameLine();
					num2 = 58;
					continue;
				case 72:
					apKKQgNtu("Wallhack", ref D4CtpJyVfE, delegate(bool P_0)
					{
						int num38 = 1;
						int num39 = num38;
						while (true)
						{
							switch (num39)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								R9CkqDnHl(P_0);
								num39 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67964ca2efc248ef84d7a9c4e2ea45d2 != 0)
								{
									num39 = 0;
								}
								break;
							}
						}
					});
					num2 = 74;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9f77d0cdac924c71bb87e44605eac897 == 0)
					{
						num2 = 74;
					}
					continue;
				case 148:
				case 166:
					lKjt66ydxC = LKjt66ydxC;
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d5e5ca4998b845e684de47988a4c0387 == 0)
					{
						num2 = 6;
					}
					continue;
				case 109:
					ImGui.SameLine();
					num2 = 26;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b01146c1d1054c13a53225ec9e6f5f8a != 0)
					{
						num2 = 27;
					}
					continue;
				case 89:
					apKKQgNtu("Ghost", ref owvtoXXEKR, delegate(bool P_0)
					{
						int num58 = 1;
						int num59 = num58;
						while (true)
						{
							switch (num59)
							{
							default:
								return;
							case 1:
								xdP3Ouarp(P_0);
								num59 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0de0760df32d463abd6bd6a251af08d2 != 0)
								{
									num59 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 45;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2ed055dcf4e346918e77e74da9d569dd == 0)
					{
						num2 = 37;
					}
					continue;
				case 68:
					apKKQgNtu("No Clip", ref Go2tuPvmcZ, delegate(bool P_0)
					{
						int num70 = 1;
						int num71 = num70;
						while (true)
						{
							switch (num71)
							{
							default:
								return;
							case 1:
								L3bfxueRwm(P_0);
								num71 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_fdf2cb0b4b2e47a495ae7ef3f0a89b41 == 0)
								{
									num71 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 9;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_918836741b4b44229ad05976970c7945 == 0)
					{
						num2 = 51;
					}
					continue;
				case 168:
					if (!ImGui.BeginTabItem(blxOKkC80("Aimbot")))
					{
						num2 = 101;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57f90b24cbf34e718bd7370c78cef7a4 == 0)
						{
							num2 = 64;
						}
						continue;
					}
					goto case 35;
				case 180:
					lKjt66ydxC = 1;
					num2 = 15;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_af83f312b9054e0d833919d5501a2b93 == 0)
					{
						num2 = 40;
					}
					continue;
				case 124:
					if (ImGui.BeginTabItem(blxOKkC80("Wall Hack")))
					{
						num2 = 60;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b94c5d4ae48a42d79a505554cae476b4 != 0)
						{
							num2 = 10;
						}
						continue;
					}
					goto case 122;
				case 1:
					ImGui.SameLine();
					num2 = 20;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_20aa6cdb97ee4fc0a07da03481632afa != 0)
					{
						num2 = 8;
					}
					continue;
				case 116:
					Pjaw8HyfB("Aim Through Walls", ref HWctTXQYeF, delegate(bool P_0)
					{
						int num12 = 2;
						int num13 = num12;
						while (true)
						{
							switch (num13)
							{
							default:
								return;
							case 1:
								Kc9tO9vBoc = false;
								num13 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c6df5de9c1bd490596ea98330335fbfb == 0)
								{
									num13 = 0;
								}
								break;
							case 2:
								if (!P_0)
								{
									return;
								}
								num13 = 1;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1cb63ab1766a438cb916d398b5f1e1bd != 0)
								{
									num13 = 1;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num = 184;
					break;
				case 43:
					ImGui.NewLine();
					num2 = 49;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3cc187b0df4a455fba6023e6d7379f05 != 0)
					{
						num2 = 29;
					}
					continue;
				case 15:
					if (!ImGui.BeginTabItem(blxOKkC80("Nucleus")))
					{
						num2 = 99;
						continue;
					}
					goto case 25;
				case 70:
					apKKQgNtu("Time played", ref eaVagIU6At, delegate(bool P_0)
					{
						int num20 = 1;
						int num21 = num20;
						while (true)
						{
							switch (num21)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								YDjf0gPAPB(P_0);
								num21 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_935d6d0c6492448e8af00a5f54e3f7b8 == 0)
								{
									num21 = 0;
								}
								break;
							}
						}
					});
					num2 = 91;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bff318e52c164b24ae797748346e72f1 == 0)
					{
						num2 = 62;
					}
					continue;
				case 120:
					goto IL_0825;
				case 85:
					ImGui.SetNextItemWidth(200f);
					num2 = 71;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f3021a68ebeb4ddc82783929333bab3a == 0)
					{
						num2 = 130;
					}
					continue;
				case 163:
					ImGui.NewLine();
					num2 = 111;
					continue;
				case 3:
					ImGui.SameLine();
					num2 = 138;
					continue;
				case 182:
					ImGui.NewLine();
					num2 = 154;
					continue;
				case 144:
					ImGui.Begin("tcd_trainer");
					num2 = 98;
					continue;
				case 47:
					ImGui.SameLine();
					num2 = 149;
					continue;
				case 123:
					ImGui.SameLine();
					num2 = 66;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_135f8c702b584f8996ec4c33d3a7771a == 0)
					{
						num2 = 44;
					}
					continue;
				case 95:
					backgroundDrawList.AddCircle(center, ksxt4a3qTB, ImGui.ColorConvertFloat4ToU32(dJ5tGBvoSx), 0, BqLtC5NUxK);
					num2 = 37;
					continue;
				case 125:
				case 136:
					if (!ImGui.BeginTabItem(blxOKkC80("Peachy")))
					{
						num2 = 158;
						continue;
					}
					goto case 89;
				case 45:
					ImGui.SameLine();
					num2 = 46;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6760a86784b1479896cd71db59f64fa8 == 0)
					{
						num2 = 31;
					}
					continue;
				case 65:
				case 99:
					ImGui.EndTabBar();
					num2 = 132;
					continue;
				case 115:
				case 152:
					if (WUWtSNudZt)
					{
						num2 = 126;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e9b87a016e54415bef9e838e0cb1a41 == 0)
						{
							num2 = 117;
						}
						continue;
					}
					return;
				case 161:
					ImGui.SameLine();
					num2 = 32;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_a94e62e413214b79a92962e4c04ae572 == 0)
					{
						num2 = 34;
					}
					continue;
				case 30:
					ImGui.SameLine();
					num2 = 8;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_8596a93eab6740e786a1464400e33fc5 == 0)
					{
						num2 = 10;
					}
					continue;
				case 155:
					ImGui.NewLine();
					num2 = 88;
					continue;
				case 39:
					ImGui.NewLine();
					num2 = 131;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2fb71c9973014616b597cd42ac5c9aff == 0)
					{
						num2 = 77;
					}
					continue;
				case 37:
					xFvvR7cdg(windowInfo);
					num2 = 115;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2ed055dcf4e346918e77e74da9d569dd == 0)
					{
						num2 = 28;
					}
					continue;
				case 162:
					EKrtRpSPHk = -1;
					num2 = 110;
					continue;
				case 16:
					ImGui.SameLine(0f, 20f);
					num2 = 106;
					continue;
				case 20:
					apKKQgNtu("Anti Disconnect", ref mFGab1GC3x, delegate(bool P_0)
					{
						int num74 = 1;
						int num75 = num74;
						while (true)
						{
							switch (num75)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								NjwftdUl6V(P_0);
								num75 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2ed055dcf4e346918e77e74da9d569dd != 0)
								{
									num75 = 0;
								}
								break;
							}
						}
					});
					num2 = 79;
					continue;
				case 176:
					if (!HWctTXQYeF)
					{
						num2 = 152;
						continue;
					}
					goto case 63;
				case 54:
					ImGui.SameLine();
					num2 = 84;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_36bed8dfbad44f35b66bda0a319d325c == 0)
					{
						num2 = 76;
					}
					continue;
				case 177:
					ImGui.EndTabItem();
					num2 = 2;
					continue;
				case 12:
					ImGui.NewLine();
					num = 18;
					break;
				case 146:
					apKKQgNtu("Get Offer Bundle", ref o2CaytJA8i, delegate(bool P_0)
					{
						int num4 = 1;
						int num5 = num4;
						while (true)
						{
							switch (num5)
							{
							default:
								return;
							case 1:
								PHPfG32JyT(P_0);
								num5 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_a94e62e413214b79a92962e4c04ae572 == 0)
								{
									num5 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 15;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_918836741b4b44229ad05976970c7945 == 0)
					{
						num2 = 175;
					}
					continue;
				case 63:
					backgroundDrawList = ImGui.GetBackgroundDrawList();
					num2 = 13;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_01e155062d964bc883ad24414b674327 == 0)
					{
						num2 = 95;
					}
					continue;
				case 126:
					Py86QbMOa(windowInfo);
					num2 = 139;
					continue;
				case 69:
				case 188:
					ImGui.EndTabItem();
					num = 181;
					break;
				case 14:
					ImGui.SliderInt(blxOKkC80("Speed rapid"), ref XFKtyLsRwS, 1, 100);
					num2 = 134;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_60056cef461249c29a551b037de997be == 0)
					{
						num2 = 37;
					}
					continue;
				case 90:
					eYDtw3r7a4 = !File.Exists(text);
					num2 = 50;
					continue;
				case 122:
					if (ImGui.BeginTabItem(blxOKkC80("Ammo")))
					{
						num = 137;
						break;
					}
					goto case 55;
				case 92:
					if (EKrtRpSPHk != Od8tQlvyMV)
					{
						num2 = 165;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57f90b24cbf34e718bd7370c78cef7a4 == 0)
						{
							num2 = 67;
						}
						continue;
					}
					goto case 153;
				case 107:
					ImGui.ColorPicker4(blxOKkC80("FOV Color"), ref dJ5tGBvoSx);
					num2 = 21;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6846c29f72da4b388ee7f4e7052bb871 == 0)
					{
						num2 = 61;
					}
					continue;
				case 80:
					ImGui.SameLine();
					num2 = 159;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3c7f5a383944b7ea173a90ece22bb55 == 0)
					{
						num2 = 78;
					}
					continue;
				case 184:
					ImGui.SameLine(0f, 20f);
					num2 = 83;
					continue;
				case 91:
					ImGui.EndTabItem();
					num2 = 143;
					continue;
				case 86:
					if (!qBJt1Sba5l)
					{
						num2 = 5;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7f39313f72544f0990f36203cf301b6d == 0)
						{
							num2 = 8;
						}
						continue;
					}
					goto case 92;
				case 169:
					ImGui.EndTabItem();
					num2 = 56;
					continue;
				case 102:
					apKKQgNtu("VIP 10", ref tZktFge40f, delegate(bool P_0)
					{
						int num8 = 1;
						int num9 = num8;
						while (true)
						{
							switch (num9)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								DHVfmvgTuM(P_0);
								num9 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_97d201b0242b43bb89607a8a625222ba == 0)
								{
									num9 = 0;
								}
								break;
							}
						}
					});
					num = 123;
					break;
				case 8:
					M3Zn4odQY();
					num2 = 121;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c6df5de9c1bd490596ea98330335fbfb == 0)
					{
						num2 = 16;
					}
					continue;
				case 58:
					ImGui.Text("              " + blxOKkC80("or use") + " Key 6");
					num2 = 56;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_15fe72c5fea948b488c94344a7d01f17 == 0)
					{
						num2 = 73;
					}
					continue;
				case 55:
					if (ImGui.BeginTabItem(blxOKkC80("VIP10+Battle Pass")))
					{
						num2 = 102;
						continue;
					}
					goto case 56;
				case 101:
				case 181:
					if (!ImGui.BeginTabItem(blxOKkC80("ESP")))
					{
						num2 = 67;
						continue;
					}
					goto case 173;
				case 134:
					ImGui.EndTabItem();
					num2 = 55;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a853baae1c7484abd9948806b6d70cd != 0)
					{
						num2 = 23;
					}
					continue;
				case 139:
					return;
				case 167:
					ImGui.End();
					num2 = 109;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5f75f286e5d64f00a24416df386ab78e == 0)
					{
						num2 = 164;
					}
					continue;
				case 140:
					ImGui.SameLine();
					num2 = 47;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3030868c1ad5437f9df20c13eee9d2ed == 0)
					{
						num2 = 103;
					}
					continue;
				case 48:
				case 158:
					if (ImGui.BeginTabItem(blxOKkC80("Guns")))
					{
						num = 13;
						break;
					}
					goto case 124;
				case 164:
					if (!Kc9tO9vBoc)
					{
						num2 = 176;
						continue;
					}
					goto case 63;
				case 171:
				case 186:
					ImGui.Separator();
					num2 = 112;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_97d201b0242b43bb89607a8a625222ba != 0)
					{
						num2 = 102;
					}
					continue;
				case 21:
					apKKQgNtu("Battle Pass", ref TpFtdqFKZK, delegate(bool P_0)
					{
						int num14 = 1;
						int num15 = num14;
						while (true)
						{
							switch (num15)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								W0XfgWWjxi(P_0);
								num15 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_01e155062d964bc883ad24414b674327 == 0)
								{
									num15 = 0;
								}
								break;
							}
						}
					});
					num2 = 30;
					continue;
				case 103:
					apKKQgNtu("Tiny Cross", ref HvmtV5dEDC, delegate(bool P_0)
					{
						int num16 = 1;
						int num17 = num16;
						while (true)
						{
							switch (num17)
							{
							default:
								return;
							case 1:
								HjEWv4s5p(P_0);
								num17 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d688d1abc37a49558e324695bc8ee2c4 != 0)
								{
									num17 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7de0670816434470ab2b4aeb995ffaa1 != 0)
					{
						num2 = 0;
					}
					continue;
				case 74:
					ImGui.SameLine();
					num2 = 42;
					continue;
				case 149:
					Pjaw8HyfB("Enemy Dot", ref f7DtDogkSN);
					num2 = 8;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e9b87a016e54415bef9e838e0cb1a41 != 0)
					{
						num2 = 96;
					}
					continue;
				case 27:
					apKKQgNtu("Auto Scope", ref E3KaGqFn5I, delegate(bool P_0)
					{
						int num18 = 1;
						int num19 = num18;
						while (true)
						{
							switch (num19)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								JYSV0FEJY(P_0);
								num19 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_fbc575b43baf476aa071a8ce942aff9f == 0)
								{
									num19 = 0;
								}
								break;
							}
						}
					});
					num2 = 140;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_105154cf179944479c7eea999dc17879 != 0)
					{
						num2 = 83;
					}
					continue;
				case 17:
					ImGui.SliderFloat(blxOKkC80("Circle Thickness"), ref BqLtC5NUxK, 1f, 10f);
					num2 = 41;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6565c4ac9b56433ca46d113e407c860f == 0)
					{
						num2 = 81;
					}
					continue;
				case 64:
					ImGui.NewLine();
					num = 70;
					break;
				case 159:
					apKKQgNtu("Get Any Mask", ref hYStW6kIXk, delegate(bool P_0)
					{
						int num22 = 1;
						int num23 = num22;
						while (true)
						{
							switch (num23)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								dunpVG0x8(P_0);
								num23 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_25323fbc22454f5e992edde16692fefa != 0)
								{
									num23 = 0;
								}
								break;
							}
						}
					});
					num2 = 52;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_eb54be1a794a45a8a29ae2ae334c457f == 0)
					{
						num2 = 45;
					}
					continue;
				case 183:
					apKKQgNtu("Teleport To Peachy", ref lHrascsSEo, delegate
					{
						int num24 = 1;
						int num25 = num24;
						while (true)
						{
							switch (num25)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								Task.Run([AsyncStateMachine(typeof(_003C_003CRender_003Eb__160_42_003Ed))] () =>
								{
									int num26 = 1;
									int num27 = num26;
									_003C_003CRender_003Eb__160_42_003Ed _003C_003CRender_003Eb__160_42_003Ed = default(_003C_003CRender_003Eb__160_42_003Ed);
									while (true)
									{
										switch (num27)
										{
										case 3:
											_003C_003CRender_003Eb__160_42_003Ed._003C_003Et__builder.Start(ref _003C_003CRender_003Eb__160_42_003Ed);
											num27 = 4;
											break;
										case 4:
											return _003C_003CRender_003Eb__160_42_003Ed._003C_003Et__builder.Task;
										case 1:
											_003C_003CRender_003Eb__160_42_003Ed._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
											num27 = 0;
											if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_cdaf7ee276224ca1bd26c46c365855c7 == 0)
											{
												num27 = 0;
											}
											break;
										default:
											_003C_003CRender_003Eb__160_42_003Ed._003C_003E4__this = this;
											num27 = 0;
											if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_60056cef461249c29a551b037de997be != 0)
											{
												num27 = 2;
											}
											break;
										case 2:
											_003C_003CRender_003Eb__160_42_003Ed._003C_003E1__state = -1;
											num27 = 3;
											break;
										}
									}
								});
								num25 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_425e507dcd444819be583d05c6bfab03 != 0)
								{
									num25 = 0;
								}
								break;
							}
						}
					});
					num2 = 97;
					continue;
				case 94:
					if (ImGui.Combo(blxOKkC80("Language"), ref Od8tQlvyMV, (string[])DLDuj8PEcHVExWKqc0H.QPaP2xLDww, ((Array)DLDuj8PEcHVExWKqc0H.QPaP2xLDww).Length))
					{
						num2 = 29;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e7980496027c409c82bab99792284b7a == 0)
						{
							num2 = 1;
						}
						continue;
					}
					goto case 110;
				case 128:
					ImGui.Separator();
					num2 = 78;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0ad16ac7138447ffb00cde4c97f222c3 == 0)
					{
						num2 = 78;
					}
					continue;
				case 28:
					ImGui.NewLine();
					num = 21;
					break;
				default:
					ImGui.EndTabItem();
					num = 125;
					break;
				case 59:
					ImGui.EndTabItem();
					num2 = 65;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5baa3dc9f50d4922bf37d8a46de38e39 == 0)
					{
						num2 = 35;
					}
					continue;
				case 150:
					apKKQgNtu("Speed2", ref BXnaeZ6wWR, delegate(bool P_0)
					{
						int num28 = 1;
						int num29 = num28;
						while (true)
						{
							switch (num29)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								CRyf4AlURb(P_0);
								num29 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_07245b7d3dfb4424a13ebc481abd10bb == 0)
								{
									num29 = 0;
								}
								break;
							}
						}
					});
					num2 = 11;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_135f8c702b584f8996ec4c33d3a7771a == 0)
					{
						num2 = 1;
					}
					continue;
				case 34:
					Pjaw8HyfB("Enemy Distance", ref MwAt80k1Dm);
					num2 = 47;
					continue;
				case 131:
					apKKQgNtu("Rapid Fire", ref FbytN0HJwY, delegate(bool P_0)
					{
						int num30 = 1;
						int num31 = num30;
						while (true)
						{
							switch (num31)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								WpWfqXedG7(P_0);
								num31 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_07245b7d3dfb4424a13ebc481abd10bb != 0)
								{
									num31 = 0;
								}
								break;
							}
						}
					});
					num2 = 16;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d5fba6f058a44eaca9c6203f762ed579 == 0)
					{
						num2 = 7;
					}
					continue;
				case 154:
					ImGui.NewLine();
					num = 179;
					break;
				case 25:
					FfV0vdA1P();
					num2 = 59;
					continue;
				case 66:
					apKKQgNtu("End mission sniper", ref PlntkNmVjx, delegate(bool P_0)
					{
						int num32 = 1;
						int num33 = num32;
						while (true)
						{
							switch (num33)
							{
							default:
								return;
							case 1:
								fF0fBKHVdh(P_0);
								num33 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d688d1abc37a49558e324695bc8ee2c4 != 0)
								{
									num33 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 28;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7e1daa14dabf4da0b485395e462a1ebd == 0)
					{
						num2 = 8;
					}
					continue;
				case 185:
					goto IL_11fc;
				case 4:
					ImGui.EndTabItem();
					num2 = 122;
					continue;
				case 100:
					goto IL_1219;
				case 60:
					apKKQgNtu("Radar", ref So9tAdaC4u, delegate(bool P_0)
					{
						int num34 = 1;
						int num35 = num34;
						while (true)
						{
							switch (num35)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								A6pF1wBtJ(P_0);
								num35 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_30e4803211064675a8b2e531a6b53fdc != 0)
								{
									num35 = 0;
								}
								break;
							}
						}
					});
					num2 = 108;
					continue;
				case 138:
					apKKQgNtu("Headshot", ref y7SaC3s5co, delegate(bool P_0)
					{
						int num36 = 1;
						int num37 = num36;
						while (true)
						{
							switch (num37)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								lF9zQhOwd(P_0);
								num37 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_be6269c949cf468fa5c3b7df441a9f3e == 0)
								{
									num37 = 0;
								}
								break;
							}
						}
					});
					num2 = 12;
					continue;
				case 156:
					apKKQgNtu("Jump", ref jBoahP91vX, delegate(bool P_0)
					{
						int num40 = 1;
						int num41 = num40;
						while (true)
						{
							switch (num41)
							{
							default:
								return;
							case 1:
								fCCfypApnl(P_0);
								num41 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_425e507dcd444819be583d05c6bfab03 != 0)
								{
									num41 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 178;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3ede170b705e4be88b2c0c7537279d4c == 0)
					{
						num2 = 1;
					}
					continue;
				case 145:
					ImGui.SameLine();
					num2 = 26;
					continue;
				case 22:
					apKKQgNtu("Kill from wall", ref iSvtUoAGlQ, delegate(bool P_0)
					{
						int num42 = 1;
						int num43 = num42;
						while (true)
						{
							switch (num43)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								bUBU8FH6m(P_0);
								num43 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7e1daa14dabf4da0b485395e462a1ebd != 0)
								{
									num43 = 0;
								}
								break;
							}
						}
					});
					num2 = 3;
					continue;
				case 36:
				case 143:
					if (ImGui.BeginTabItem(blxOKkC80("Zombie event")))
					{
						num2 = 24;
						continue;
					}
					goto case 15;
				case 81:
					if (ImGui.CollapsingHeader(blxOKkC80("FOV Color")))
					{
						num2 = 107;
						continue;
					}
					goto case 61;
				case 129:
				case 141:
					EKrtRpSPHk = Od8tQlvyMV;
					num2 = 153;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5baa3dc9f50d4922bf37d8a46de38e39 == 0)
					{
						num2 = 25;
					}
					continue;
				case 172:
					apKKQgNtu("Unlock Every Thing", ref HOnaiUkMLN, delegate(bool P_0)
					{
						int num44 = 1;
						int num45 = num44;
						while (true)
						{
							switch (num45)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								pL9fa6FPPv(P_0);
								num45 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f5bee73e1d56447e9d034f2acdc9b285 == 0)
								{
									num45 = 0;
								}
								break;
							}
						}
					});
					num2 = 133;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b6d0562dbf1e48018c3332793abf363f != 0)
					{
						num2 = 79;
					}
					continue;
				case 106:
					ImGui.SetNextItemWidth(200f);
					num2 = 14;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3fdb9e223e3547b3ae833afbe35dac63 == 0)
					{
						num2 = 11;
					}
					continue;
				case 119:
					ImGui.SliderInt(blxOKkC80("Jump value"), ref vHjt2xTJ1s, 1, 100);
					num2 = 64;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_457836f4a5d746cda065485bc92b03c8 == 0)
					{
						num2 = 59;
					}
					continue;
				case 121:
					qBJt1Sba5l = true;
					num2 = 92;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e404cefef2b3437b8b9de9f5f1a821d2 != 0)
					{
						num2 = 80;
					}
					continue;
				case 71:
					ImGui.Separator();
					num2 = 128;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_38e2700310094090b4161ded7a78219d != 0)
					{
						num2 = 100;
					}
					continue;
				case 130:
					ImGui.NewLine();
					num2 = 93;
					continue;
				case 117:
					ImGui.NewLine();
					num2 = 68;
					continue;
				case 153:
					ImGui.SetNextWindowSize(new Vector2(960f, 620f), ImGuiCond.FirstUseEver);
					num2 = 144;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3c7f5a383944b7ea173a90ece22bb55 == 0)
					{
						num2 = 36;
					}
					continue;
				case 83:
					ImGui.SetNextItemWidth(150f);
					num2 = 82;
					continue;
				case 32:
					num3 = Array.IndexOf(TpBtPKb8fk, vAn2Uj6iE(LKjt66ydxC));
					num2 = 174;
					continue;
				case 165:
					text = AV71EIIqR();
					num2 = 90;
					continue;
				case 157:
					apKKQgNtu("Get Frize Gun", ref WwIattdnoM, delegate(bool P_0)
					{
						int num48 = 1;
						int num49 = num48;
						while (true)
						{
							switch (num49)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								LqcJdV5wO(P_0);
								num49 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c8f8739884c44db9a565300ca2e41f9a == 0)
								{
									num49 = 0;
								}
								break;
							}
						}
					});
					num2 = 182;
					continue;
				case 57:
					eYDtw3r7a4 = !ReplaceFont(text, 14, DLDuj8PEcHVExWKqc0H.G51PghnJNu(Od8tQlvyMV));
					num2 = 129;
					continue;
				case 53:
					ImGui.EndTabItem();
					num2 = 48;
					continue;
				case 41:
					ImGui.NewLine();
					num2 = 147;
					continue;
				case 112:
					windowInfo = pVwLcLmwI();
					num2 = 187;
					continue;
				case 179:
					apKKQgNtu("Get Gun", ref SZIacl7IWp, delegate
					{
						int num50 = 2;
						int num51 = num50;
						while (true)
						{
							switch (num51)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								prpNmKxon(aHytmOOE66[L4mtqp2KTY]);
								num51 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bf529b501cd94060bab6d165b3cbe881 != 0)
								{
									num51 = 0;
								}
								break;
							case 2:
								if (!SZIacl7IWp)
								{
									return;
								}
								num51 = 1;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e404cefef2b3437b8b9de9f5f1a821d2 == 0)
								{
									num51 = 1;
								}
								break;
							}
						}
					});
					num2 = 75;
					continue;
				case 5:
					ImGui.SameLine();
					num2 = 150;
					continue;
				case 19:
					ImGui.EndTabItem();
					num2 = 15;
					continue;
				case 147:
					apKKQgNtu("More Ammo", ref t3uaqYSEyY, delegate(bool P_0)
					{
						int num52 = 1;
						int num53 = num52;
						while (true)
						{
							switch (num53)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								ETJfPwksLt(P_0);
								num53 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_81ead0c9fefe4b378c75463484d6a532 == 0)
								{
									num53 = 0;
								}
								break;
							}
						}
					});
					num2 = 39;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5f75f286e5d64f00a24416df386ab78e != 0)
					{
						num2 = 26;
					}
					continue;
				case 137:
					apKKQgNtu("Infinite Ammo", ref veqtJhP55e, delegate(bool P_0)
					{
						int num54 = 1;
						int num55 = num54;
						while (true)
						{
							switch (num55)
							{
							default:
								return;
							case 1:
								CsWfEgmvw1(P_0);
								num55 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c6df5de9c1bd490596ea98330335fbfb == 0)
								{
									num55 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 41;
					continue;
				case 46:
					apKKQgNtu("Only Bots", ref kU3t5xNBK7, delegate(bool P_0)
					{
						int num56 = 1;
						int num57 = num56;
						while (true)
						{
							switch (num57)
							{
							default:
								return;
							case 1:
								f7qjaNDNp(P_0);
								num57 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e7980496027c409c82bab99792284b7a != 0)
								{
									num57 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 163;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3c7f5a383944b7ea173a90ece22bb55 == 0)
					{
						num2 = 37;
					}
					continue;
				case 62:
					ImGui.EndTabItem();
					num2 = 112;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_30e4803211064675a8b2e531a6b53fdc == 0)
					{
						num2 = 124;
					}
					continue;
				case 50:
					if (eYDtw3r7a4)
					{
						num2 = 84;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5f75f286e5d64f00a24416df386ab78e == 0)
						{
							num2 = 141;
						}
						continue;
					}
					goto case 57;
				case 44:
					ImGui.SameLine();
					num2 = 22;
					continue;
				case 2:
				case 67:
					if (!ImGui.BeginTabItem(blxOKkC80("Auto Shoot")))
					{
						num2 = 136;
						continue;
					}
					goto case 170;
				case 56:
					if (!ImGui.BeginTabItem(blxOKkC80("Profile hack")))
					{
						num2 = 36;
						continue;
					}
					goto case 146;
				case 24:
					apKKQgNtu("amo+999", ref UA6a42B5K6, delegate(bool P_0)
					{
						int num62 = 1;
						int num63 = num62;
						while (true)
						{
							switch (num63)
							{
							default:
								return;
							case 1:
								m3qf2wbRhW(P_0);
								num63 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_69e155de2eef4058985cb1073ef679b5 == 0)
								{
									num63 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 19;
					continue;
				case 110:
					if (!eYDtw3r7a4)
					{
						num2 = 186;
						continue;
					}
					goto case 33;
				case 187:
					center = windowInfo.Center;
					num2 = 23;
					continue;
				case 178:
					ImGui.SameLine(0f, 20f);
					num = 77;
					break;
				case 26:
					apKKQgNtu("Headshots", ref XMpaBRnsIs, delegate(bool P_0)
					{
						int num64 = 1;
						int num65 = num64;
						while (true)
						{
							switch (num65)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								Lp8fhJ83Os(P_0);
								num65 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_613befdaf16149769c28c79360f2cb6c != 0)
								{
									num65 = 0;
								}
								break;
							}
						}
					});
					num2 = 9;
					continue;
				case 6:
				case 40:
				case 135:
				case 142:
				case 151:
					LKjt66ydxC = lKjt66ydxC;
					num2 = 69;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bf529b501cd94060bab6d165b3cbe881 == 0)
					{
						num2 = 64;
					}
					continue;
				case 132:
					EfFrSeULg();
					num2 = 118;
					continue;
				case 79:
					ImGui.NewLine();
					num2 = 172;
					continue;
				case 82:
					array = iqxTKuFXi();
					num2 = 32;
					continue;
				case 96:
					ImGui.SameLine();
					num2 = 113;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c8f8739884c44db9a565300ca2e41f9a != 0)
					{
						num2 = 38;
					}
					continue;
				case 61:
					if (ImGui.BeginTabBar("Main Tabs"))
					{
						num2 = 168;
						continue;
					}
					goto case 132;
				case 104:
					apKKQgNtu("Solo Health", ref uk2aXeg4co, delegate(bool P_0)
					{
						int num68 = 1;
						int num69 = num68;
						while (true)
						{
							switch (num69)
							{
							default:
								return;
							case 1:
								cAqfeV0n2U(P_0);
								num69 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5baa3dc9f50d4922bf37d8a46de38e39 != 0)
								{
									num69 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 117;
					continue;
				case 88:
					ImGui.NewLine();
					num2 = 127;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_fbc575b43baf476aa071a8ce942aff9f != 0)
					{
						num2 = 52;
					}
					continue;
				case 174:
					if (!ImGui.Combo(blxOKkC80("Select Aimbot Key"), ref num3, array, array.Length))
					{
						num2 = 188;
						continue;
					}
					goto case 7;
				case 49:
					apKKQgNtu("No Recoil", ref HfTtYtt9Eo, delegate(bool P_0)
					{
						int num72 = 1;
						int num73 = num72;
						while (true)
						{
							switch (num73)
							{
							default:
								return;
							case 1:
								sXNYWe7A1(P_0);
								num73 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b01146c1d1054c13a53225ec9e6f5f8a == 0)
								{
									num73 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 27;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b3f3f979b287425b9bda41d459d5a631 == 0)
					{
						num2 = 44;
					}
					continue;
				case 98:
					ImGui.SetNextItemWidth(180f);
					num2 = 94;
					continue;
				case 51:
					ImGui.SameLine();
					num2 = 31;
					continue;
				case 87:
					JSWH9fxv8();
					num2 = 86;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b3f3f979b287425b9bda41d459d5a631 != 0)
					{
						num2 = 69;
					}
					continue;
				case 118:
					B3vc19TQy();
					num2 = 167;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6bf2fa6966d6445cbe187722c8cc872b == 0)
					{
						num2 = 98;
					}
					continue;
				case 175:
					ImGui.NewLine();
					num2 = 71;
					continue;
				case 173:
					Pjaw8HyfB("ESP", ref WUWtSNudZt);
					num2 = 155;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7eddfa1ec484494da162e2121238503e == 0)
					{
						num2 = 4;
					}
					continue;
				case 7:
					switch (num3)
					{
					case 2:
						break;
					case 0:
						goto IL_0825;
					case 1:
						goto IL_11fc;
					case 3:
						goto IL_1219;
					default:
						goto IL_19f7;
					}
					goto case 180;
				case 113:
					Pjaw8HyfB("Enemy Health", ref dwJtvm3umY);
					num = 177;
					break;
				case 73:
					apKKQgNtu("Teleport To Enemy", ref isvafEqerS, delegate
					{
						int num76 = 1;
						int num77 = num76;
						while (true)
						{
							switch (num77)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								Task.Run([AsyncStateMachine(typeof(_003C_003CRender_003Eb__160_44_003Ed))] () =>
								{
									int num78 = 1;
									_003C_003CRender_003Eb__160_44_003Ed _003C_003CRender_003Eb__160_44_003Ed = default(_003C_003CRender_003Eb__160_44_003Ed);
									while (true)
									{
										int num79 = num78;
										while (true)
										{
											switch (num79)
											{
											case 4:
												_003C_003CRender_003Eb__160_44_003Ed._003C_003E1__state = -1;
												num79 = 3;
												continue;
											case 3:
												_003C_003CRender_003Eb__160_44_003Ed._003C_003Et__builder.Start(ref _003C_003CRender_003Eb__160_44_003Ed);
												num79 = 2;
												if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3c7f5a383944b7ea173a90ece22bb55 == 0)
												{
													num79 = 1;
												}
												continue;
											case 2:
												return _003C_003CRender_003Eb__160_44_003Ed._003C_003Et__builder.Task;
											case 1:
												_003C_003CRender_003Eb__160_44_003Ed._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
												num79 = 0;
												if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bff318e52c164b24ae797748346e72f1 == 0)
												{
													num79 = 0;
												}
												continue;
											}
											break;
										}
										_003C_003CRender_003Eb__160_44_003Ed._003C_003E4__this = this;
										num78 = 4;
									}
								});
								num77 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_85732b8b868c44269fb0c9dc145c2669 == 0)
								{
									num77 = 0;
								}
								break;
							}
						}
					});
					num2 = 53;
					continue;
				case 77:
					ImGui.SetNextItemWidth(200f);
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b6d0562dbf1e48018c3332793abf363f == 0)
					{
						num2 = 119;
					}
					continue;
				case 170:
					apKKQgNtu("Auto Shoot", ref e2RaZAb5ue, delegate(bool P_0)
					{
						int num60 = 1;
						int num61 = num60;
						while (true)
						{
							switch (num61)
							{
							default:
								return;
							case 1:
								VQjuExnF7(P_0);
								num61 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_591663eb960647849705680e1167284d == 0)
								{
									num61 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 109;
					continue;
				case 31:
					apKKQgNtu("No Gravity", ref PeHaPUvS6h, delegate(bool P_0)
					{
						int num82 = 1;
						int num83 = num82;
						while (true)
						{
							switch (num83)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								L0RfCIBHSh(P_0);
								num83 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a853baae1c7484abd9948806b6d70cd == 0)
								{
									num83 = 0;
								}
								break;
							}
						}
					});
					num2 = 5;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_fdf2cb0b4b2e47a495ae7ef3f0a89b41 == 0)
					{
						num2 = 2;
					}
					continue;
				case 10:
					apKKQgNtu("Credit +999", ref vbaaEG60x7, delegate(bool P_0)
					{
						int num84 = 1;
						int num85 = num84;
						while (true)
						{
							switch (num85)
							{
							default:
								return;
							case 1:
								RqAfZOcqhX(P_0);
								num85 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_25323fbc22454f5e992edde16692fefa == 0)
								{
									num85 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 169;
					continue;
				case 76:
					ImGui.Combo(blxOKkC80("Select Gun"), ref L4mtqp2KTY, aHytmOOE66, aHytmOOE66.Length);
					num2 = 55;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3f4185dd1e3a4d288f3d78b338756245 == 0)
					{
						num2 = 62;
					}
					continue;
				case 160:
					ImGui.SameLine();
					num2 = 4;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_135f8c702b584f8996ec4c33d3a7771a != 0)
					{
						num2 = 38;
					}
					continue;
				case 127:
					Pjaw8HyfB("Enemy Line", ref fVZtI7hO4r);
					num2 = 161;
					continue;
				case 38:
					apKKQgNtu("End Event Peachy", ref z7etzTj6Ve, delegate(bool P_0)
					{
						int num86 = 1;
						int num87 = num86;
						while (true)
						{
							switch (num87)
							{
							default:
								return;
							case 1:
								ClOo3oE7B(P_0);
								num87 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_935d6d0c6492448e8af00a5f54e3f7b8 == 0)
								{
									num87 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					});
					num2 = 105;
					continue;
				case 111:
					apKKQgNtu("No Respawn Time", ref zeLtjLufim, delegate(bool P_0)
					{
						int num88 = 1;
						int num89 = num88;
						while (true)
						{
							switch (num89)
							{
							default:
								return;
							case 0:
								return;
							case 1:
								BjU5rvqmK(P_0);
								num89 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3ede170b705e4be88b2c0c7537279d4c != 0)
								{
									num89 = 0;
								}
								break;
							}
						}
					});
					num2 = 69;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6e73af95b89e468dac846fac10dfe0c2 == 0)
					{
						num2 = 160;
					}
					continue;
				case 13:
					{
						apKKQgNtu("Get Any Gun", ref QEbaaGP6WP, delegate(bool P_0)
						{
							int num90 = 1;
							int num91 = num90;
							while (true)
							{
								switch (num91)
								{
								default:
									return;
								case 0:
									return;
								case 1:
									beEAedjt9(P_0);
									num91 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57df97b2c6684a98b942858080c6765d == 0)
									{
										num91 = 0;
									}
									break;
								}
							}
						});
						num2 = 69;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_20aa6cdb97ee4fc0a07da03481632afa == 0)
						{
							num2 = 80;
						}
						continue;
					}
					IL_19f7:
					num2 = 166;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_457836f4a5d746cda065485bc92b03c8 == 0)
					{
						num2 = 163;
					}
					continue;
					IL_1219:
					lKjt66ydxC = 20;
					num2 = 142;
					continue;
					IL_11fc:
					lKjt66ydxC = 32;
					num2 = 135;
					continue;
					IL_0825:
					lKjt66ydxC = 2;
					num2 = 151;
					continue;
				}
				break;
			}
		}
	}

	private void JSWH9fxv8()
	{
		int num = 8;
		int num2 = num;
		string text = default(string);
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 12:
				Myntb1WNHN = "The artwork file could not be loaded.";
				num2 = 4;
				break;
			case 13:
				if (DeitHZv3D7 != IntPtr.Zero)
				{
					num2 = 11;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2fb71c9973014616b597cd42ac5c9aff == 0)
					{
						num2 = 10;
					}
					break;
				}
				goto case 12;
			case 1:
				Myntb1WNHN = "Artwork file not found: " + text;
				num2 = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7eddfa1ec484494da162e2121238503e == 0)
				{
					num2 = 0;
				}
				break;
			case 8:
				if (!QTgtndq3dD)
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e0e457142314fb9997905988dca85eb != 0)
					{
						num2 = 7;
					}
					break;
				}
				return;
			case 9:
				text = Path.Combine(AppContext.BaseDirectory, "trainer-artwork.png");
				num2 = 3;
				break;
			case 0:
				return;
			case 4:
				return;
			case 2:
				return;
			case 5:
				AddOrGetImagePointer(text, false, out DeitHZv3D7, out KFItrmZNGS, out Qpdtc7xtfL);
				num2 = 8;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6760a86784b1479896cd71db59f64fa8 != 0)
				{
					num2 = 13;
				}
				break;
			case 3:
				if (File.Exists(text))
				{
					num2 = 5;
					break;
				}
				goto case 1;
			case 10:
				return;
			case 7:
				QTgtndq3dD = true;
				num2 = 9;
				break;
			case 6:
				if (Qpdtc7xtfL != 0)
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_425e507dcd444819be583d05c6bfab03 == 0)
					{
						num2 = 0;
					}
					break;
				}
				goto case 12;
			case 11:
				if (KFItrmZNGS != 0)
				{
					num2 = 6;
					break;
				}
				goto case 12;
			}
		}
	}

	private void EfFrSeULg()
	{
		int num = 5;
		float num3 = default(float);
		Vector2 contentRegionAvail = default(Vector2);
		Vector2 vector = default(Vector2);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 9:
					num3 = Math.Min(260f / (float)KFItrmZNGS, Math.Min(250f / (float)Qpdtc7xtfL, contentRegionAvail.X / (float)KFItrmZNGS));
					num2 = 2;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3d4ebb93078429c89f054f752090175 == 0)
					{
						num2 = 8;
					}
					break;
				case 5:
					if (Myntb1WNHN == null)
					{
						goto end_IL_0012;
					}
					goto case 1;
				case 3:
					ImGui.Image(DeitHZv3D7, vector);
					num2 = 2;
					break;
				case 7:
					return;
				case 8:
					vector = new Vector2((float)KFItrmZNGS * num3, (float)Qpdtc7xtfL * num3);
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_918836741b4b44229ad05976970c7945 == 0)
					{
						num2 = 0;
					}
					break;
				case 1:
					ImGui.TextDisabled(Myntb1WNHN);
					num2 = 6;
					break;
				case 6:
					return;
				case 4:
					if (DeitHZv3D7 != IntPtr.Zero)
					{
						contentRegionAvail = ImGui.GetContentRegionAvail();
						num2 = 9;
					}
					else
					{
						num2 = 7;
					}
					break;
				default:
					ImGui.SetCursorPosX(ImGui.GetCursorPosX() + Math.Max(0f, (contentRegionAvail.X - vector.X) / 2f));
					num2 = 3;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_a775e3ec516a4da8bd5738b98afe392f != 0)
					{
						num2 = 3;
					}
					break;
				case 2:
					return;
				}
				continue;
				end_IL_0012:
				break;
			}
			num = 4;
		}
	}

	private void B3vc19TQy()
	{
		int num = 21;
		xtfEylPVYa15FsoPQo9.Bjum3gPdACNIDpWOfBF bEktl7M3KY = default(xtfEylPVYa15FsoPQo9.Bjum3gPdACNIDpWOfBF);
		ImGuiStylePtr style = default(ImGuiStylePtr);
		string text = default(string);
		Task task = default(Task);
		Vector2 windowSize = default(Vector2);
		bool flag = default(bool);
		Vector2 vector = default(Vector2);
		xtfEylPVYa15FsoPQo9.Bjum3gPdACNIDpWOfBF bjum3gPdACNIDpWOfBF = default(xtfEylPVYa15FsoPQo9.Bjum3gPdACNIDpWOfBF);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3;
				string text2;
				switch (num2)
				{
				case 10:
					ImGui.SameLine();
					num2 = 11;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3f4185dd1e3a4d288f3d78b338756245 == 0)
					{
						num2 = 40;
					}
					continue;
				case 36:
					if (bEktl7M3KY == null)
					{
						num2 = 24;
						continue;
					}
					goto case 18;
				case 43:
					ImGui.CloseCurrentPopup();
					num2 = 23;
					continue;
				case 5:
					ImGui.PopTextWrapPos();
					num2 = 14;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_07245b7d3dfb4424a13ebc481abd10bb == 0)
					{
						num2 = 22;
					}
					continue;
				case 7:
					style = ImGui.GetStyle();
					num2 = 44;
					continue;
				case 2:
					BEktl7M3KY = null;
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_457836f4a5d746cda065485bc92b03c8 != 0)
					{
						num2 = 0;
					}
					continue;
				case 11:
				case 14:
					if (!string.IsNullOrEmpty(HestiE8pAf))
					{
						num2 = 42;
						continue;
					}
					return;
				case 23:
				case 35:
					ImGui.EndPopup();
					num = 14;
					break;
				case 34:
					ImGui.TextDisabled(HestiE8pAf);
					num = 5;
					break;
				case 33:
					ImGui.OpenPopup(text);
					num2 = 29;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f5d5028188504ced8fc939ed7a10793b == 0)
					{
						num2 = 5;
					}
					continue;
				case 1:
					text = blxOKkC80("Update") + "###update-confirmation";
					num2 = 41;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d5fba6f058a44eaca9c6203f762ed579 == 0)
					{
						num2 = 7;
					}
					continue;
				case 15:
					task = xEPtMIplG5;
					num2 = 10;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67964ca2efc248ef84d7a9c4e2ea45d2 != 0)
					{
						num2 = 13;
					}
					continue;
				case 26:
					BEktl7M3KY = null;
					num2 = 45;
					continue;
				case 18:
					ImGui.TextWrapped(DLDuj8PEcHVExWKqc0H.YGJPqneOVN(bEktl7M3KY.JIZqsfLtp0(), Od8tQlvyMV));
					num2 = 8;
					continue;
				case 16:
					ImGui.EndDisabled();
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_33a251fd30fb4a5294ef7a4f7be455ac == 0)
					{
						num2 = 0;
					}
					continue;
				case 31:
					if (bEktl7M3KY == null)
					{
						num2 = 4;
						continue;
					}
					goto case 37;
				case 42:
					style = ImGui.GetStyle();
					num2 = 19;
					continue;
				case 27:
					num3 = ((!task.IsCompleted) ? 1 : 0);
					if (num3 != 0)
					{
						ImGui.BeginDisabled();
					}
					goto IL_0652;
				case 45:
					HestiE8pAf = null;
					num = 11;
					break;
				case 19:
					ImGui.SetCursorPos(new Vector2(style.WindowPadding.X, Math.Max(0f, windowSize.Y - ImGui.GetFrameHeightWithSpacing() - 12f)));
					num2 = 7;
					continue;
				case 37:
					if (ImGui.BeginPopupModal(text, ref flag, ImGuiWindowFlags.AlwaysAutoResize))
					{
						goto case 36;
					}
					goto case 4;
				case 3:
				{
					float num6 = windowSize.X - vector.X;
					style = ImGui.GetStyle();
					ImGui.SetCursorPos(new Vector2(Math.Max(0f, num6 - style.WindowPadding.X), Math.Max(0f, windowSize.Y - vector.Y - 12f)));
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6e73af95b89e468dac846fac10dfe0c2 == 0)
					{
						num2 = 15;
					}
					continue;
				}
				case 29:
					TBTt7Qof6K = false;
					num2 = 25;
					continue;
				case 21:
					windowSize = ImGui.GetWindowSize();
					num2 = 20;
					continue;
				case 17:
					bjum3gPdACNIDpWOfBF = bEktl7M3KY;
					num2 = 12;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7e1daa14dabf4da0b485395e462a1ebd == 0)
					{
						num2 = 9;
					}
					continue;
				case 30:
					bEktl7M3KY = BEktl7M3KY;
					num2 = 31;
					continue;
				default:
					HestiE8pAf = null;
					num = 43;
					break;
				case 13:
					if (task == null)
					{
						num2 = 28;
						continue;
					}
					goto case 27;
				case 40:
					if (!ImGui.Button(DLDuj8PEcHVExWKqc0H.LR8Pm5hgCx(false, Od8tQlvyMV), new Vector2(120f, 0f)))
					{
						num2 = 20;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_97d201b0242b43bb89607a8a625222ba == 0)
						{
							num2 = 35;
						}
						continue;
					}
					goto case 2;
				case 9:
					I3wt90BV0u = true;
					num2 = 6;
					continue;
				case 24:
				case 38:
				case 39:
					if (!flag)
					{
						num2 = 4;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7f39313f72544f0990f36203cf301b6d == 0)
						{
							num2 = 26;
						}
						continue;
					}
					goto case 11;
				case 25:
					flag = true;
					num = 30;
					break;
				case 22:
					return;
				case 32:
					xEPtMIplG5 = Nu4iYwwUH(bjum3gPdACNIDpWOfBF);
					num2 = 10;
					continue;
				case 8:
					if (ImGui.Button(DLDuj8PEcHVExWKqc0H.LR8Pm5hgCx(true, Od8tQlvyMV), new Vector2(120f, 0f)))
					{
						num2 = 17;
						continue;
					}
					goto case 10;
				case 41:
					if (TBTt7Qof6K)
					{
						num2 = 33;
						continue;
					}
					goto case 25;
				case 6:
					ImGui.CloseCurrentPopup();
					num = 32;
					break;
				case 20:
					vector = new Vector2(120f, 32f);
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7de0670816434470ab2b4aeb995ffaa1 != 0)
					{
						num2 = 3;
					}
					continue;
				case 44:
				{
					float num4 = style.WindowPadding.X + 1f;
					float num5 = windowSize.X - vector.X;
					style = ImGui.GetStyle();
					ImGui.PushTextWrapPos(Math.Max(num4, num5 - style.WindowPadding.X - 12f));
					num2 = 34;
					continue;
				}
				case 12:
					BEktl7M3KY = null;
					num = 9;
					break;
				case 28:
					num3 = 0;
					goto IL_0652;
				case 4:
					{
						num2 = 38;
						continue;
					}
					IL_0652:
					text2 = ((num3 == 0) ? "Update" : (I3wt90BV0u ? "Downloading..." : "Checking..."));
					if (ImGui.Button(blxOKkC80(text2), vector))
					{
						xEPtMIplG5 = NYVbhYeQY();
					}
					if (num3 != 0)
					{
						num2 = 16;
						continue;
					}
					goto case 1;
				}
				break;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCheckForUpdatesAsync_003Ed__164))]
	private Task NYVbhYeQY()
	{
		int num = 2;
		_003CCheckForUpdatesAsync_003Ed__164 _003CCheckForUpdatesAsync_003Ed__ = default(_003CCheckForUpdatesAsync_003Ed__164);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					_003CCheckForUpdatesAsync_003Ed__._003C_003Et__builder.Start(ref _003CCheckForUpdatesAsync_003Ed__);
					num2 = 4;
					continue;
				case 1:
					break;
				case 4:
					return _003CCheckForUpdatesAsync_003Ed__._003C_003Et__builder.Task;
				case 3:
					_003CCheckForUpdatesAsync_003Ed__._003C_003E1__state = -1;
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f5bee73e1d56447e9d034f2acdc9b285 == 0)
					{
						num2 = 0;
					}
					continue;
				case 2:
					_003CCheckForUpdatesAsync_003Ed__._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_918836741b4b44229ad05976970c7945 != 0)
					{
						num2 = 0;
					}
					continue;
				}
				break;
			}
			_003CCheckForUpdatesAsync_003Ed__._003C_003E4__this = this;
			num = 3;
		}
	}

	[AsyncStateMachine(typeof(_003CDownloadUpdateAsync_003Ed__165))]
	private Task Nu4iYwwUH(xtfEylPVYa15FsoPQo9.Bjum3gPdACNIDpWOfBF P_0)
	{
		int num = 2;
		int num2 = num;
		_003CDownloadUpdateAsync_003Ed__165 _003CDownloadUpdateAsync_003Ed__ = default(_003CDownloadUpdateAsync_003Ed__165);
		while (true)
		{
			switch (num2)
			{
			case 4:
				return _003CDownloadUpdateAsync_003Ed__._003C_003Et__builder.Task;
			case 1:
				_003CDownloadUpdateAsync_003Ed__._003C_003E4__this = this;
				num2 = 4;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9330357eb1a040ada361768dd00ca223 == 0)
				{
					num2 = 5;
				}
				break;
			case 2:
				_003CDownloadUpdateAsync_003Ed__._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_25323fbc22454f5e992edde16692fefa == 0)
				{
					num2 = 1;
				}
				break;
			case 5:
				_003CDownloadUpdateAsync_003Ed__.update = P_0;
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9602097f8c35479d8f4dea4ed51e1c55 != 0)
				{
					num2 = 0;
				}
				break;
			default:
				_003CDownloadUpdateAsync_003Ed__._003C_003E1__state = -1;
				num2 = 3;
				break;
			case 3:
				_003CDownloadUpdateAsync_003Ed__._003C_003Et__builder.Start(ref _003CDownloadUpdateAsync_003Ed__);
				num2 = 4;
				break;
			}
		}
	}

	private float[] t0pMJrm07()
	{
		int num = 4;
		int num2 = num;
		float[] array = default(float[]);
		int num3 = default(int);
		nint num4 = default(nint);
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			default:
				array = new float[16];
				num2 = 8;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57df97b2c6684a98b942858080c6765d == 0)
				{
					num2 = 8;
				}
				break;
			case 6:
				array[num3] = c0Ftgtl3j1.ReadFloat(num4, num3 * 4);
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_425e507dcd444819be583d05c6bfab03 == 0)
				{
					num2 = 1;
				}
				break;
			case 2:
			case 7:
				if (num3 >= 16)
				{
					num2 = 5;
					break;
				}
				goto case 6;
			case 1:
				num3++;
				num2 = 2;
				break;
			case 4:
				moduleBase = c0Ftgtl3j1.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_be6269c949cf468fa5c3b7df441a9f3e == 0)
				{
					num2 = 3;
				}
				break;
			case 3:
				num4 = c0Ftgtl3j1.ReadPointer(moduleBase, 30114120, 32, 48, 56, 272, 384) + 324;
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57df97b2c6684a98b942858080c6765d == 0)
				{
					num2 = 0;
				}
				break;
			case 5:
				return array;
			case 8:
				num3 = 0;
				num2 = 7;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f3021a68ebeb4ddc82783929333bab3a != 0)
				{
					num2 = 5;
				}
				break;
			}
		}
	}

	private static bool R3KlttcL3(object P_0, float P_1, float P_2, float P_3, WindowInfo P_4, ref Point P_5)
	{
		int num = 3;
		float num5 = default(float);
		int num6 = default(int);
		float num4 = default(float);
		float x = default(float);
		float num3 = default(float);
		int num7 = default(int);
		float y = default(float);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 4:
					num5 = ((float[])P_0)[3] * P_1 + ((float[])P_0)[7] * P_2 + ((float[])P_0)[11] * P_3 + ((float[])P_0)[15];
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_659376bbff6a46edacd27d928e339176 == 0)
					{
						num2 = 13;
					}
					continue;
				case 10:
					P_5.X = num6 + (int)P_4.Left;
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_fdf2cb0b4b2e47a495ae7ef3f0a89b41 == 0)
					{
						num2 = 1;
					}
					continue;
				case 11:
					num4 /= num5;
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0ad16ac7138447ffb00cde4c97f222c3 != 0)
					{
						num2 = 7;
					}
					continue;
				case 12:
					break;
				case 13:
					if (num5 < 0.1f)
					{
						num2 = 5;
						continue;
					}
					num4 = ((float[])P_0)[0] * P_1 + ((float[])P_0)[4] * P_2 + ((float[])P_0)[8] * P_3 + ((float[])P_0)[12];
					num2 = 8;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9602097f8c35479d8f4dea4ed51e1c55 != 0)
					{
						num2 = 8;
					}
					continue;
				case 5:
					return false;
				case 2:
					x = P_4.Size.X;
					num2 = 12;
					continue;
				case 7:
					num3 /= num5;
					num2 = 6;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_69e155de2eef4058985cb1073ef679b5 != 0)
					{
						num2 = 3;
					}
					continue;
				default:
					num7 = (int)(y / 2f - num3 * (y / 2f));
					num2 = 10;
					continue;
				case 1:
					P_5.Y = num7 + (int)P_4.Top;
					num2 = 9;
					continue;
				case 9:
					return true;
				case 6:
					num6 = (int)(x / 2f + num4 * (x / 2f));
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_33a251fd30fb4a5294ef7a4f7be455ac != 0)
					{
						num2 = 0;
					}
					continue;
				case 3:
					P_5 = Point.Empty;
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_26e42faac40f40eda1b725d5f46641f2 == 0)
					{
						num2 = 2;
					}
					continue;
				case 8:
					num3 = ((float[])P_0)[1] * P_1 + ((float[])P_0)[5] * P_2 + ((float[])P_0)[9] * P_3 + ((float[])P_0)[13];
					num2 = 11;
					continue;
				}
				break;
			}
			y = P_4.Size.Y;
			num = 4;
		}
	}

	private Player gus7VIFuZ()
	{
		int num = 1;
		int num2 = num;
		nint num3 = default(nint);
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			case 2:
				return new Player
				{
					x = c0Ftgtl3j1.ReadFloat(num3, 88),
					y = c0Ftgtl3j1.ReadFloat(num3, 92),
					z = c0Ftgtl3j1.ReadFloat(num3, 96),
					team = c0Ftgtl3j1.ReadInt(num3, 160)
				};
			default:
				num3 = c0Ftgtl3j1.ReadPointer(moduleBase, 30385848, 776, 144);
				num2 = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7e1daa14dabf4da0b485395e462a1ebd != 0)
				{
					num2 = 2;
				}
				break;
			case 1:
				moduleBase = c0Ftgtl3j1.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_613befdaf16149769c28c79360f2cb6c == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	private List<Player> y6X913OUc(Player P_0)
	{
		nint moduleBase = c0Ftgtl3j1.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
		nint num = c0Ftgtl3j1.ReadPointer(moduleBase, 30386144, 96, 832);
		List<Player> list = new List<Player>(100);
		for (int i = 0; i < 100; i++)
		{
			int num2 = i * 8;
			nint num3 = c0Ftgtl3j1.ReadPointer(num, num2, 408, 120, 0, 16, 144);
			nint num4 = c0Ftgtl3j1.ReadPointer(num, num2, 424);
			nint num5 = c0Ftgtl3j1.ReadPointer(num, num2);
			nint num6 = c0Ftgtl3j1.ReadPointer(num, num2, 352, 88);
			Player player = new Player
			{
				x = c0Ftgtl3j1.ReadFloat(num3, 100),
				y = c0Ftgtl3j1.ReadFloat(num3, 104),
				z = c0Ftgtl3j1.ReadFloat(num3, 108),
				health = c0Ftgtl3j1.ReadFloat(num4, 40),
				team = c0Ftgtl3j1.ReadInt(num5, 160),
				playerhere = c0Ftgtl3j1.ReadInt(num5, 632),
				wall = c0Ftgtl3j1.ReadInt(num6, 132)
			};
			if (player.team != P_0.team && player.health > 34f && player.playerhere == 1)
			{
				list.Add(player);
			}
		}
		return list;
	}

	private List<Player> DQtSg3YUe(Player P_0)
	{
		_003C_003Ec__DisplayClass170_0 CS_0024_003C_003E8__locals0 = new _003C_003Ec__DisplayClass170_0();
		CS_0024_003C_003E8__locals0.oo3EEQguXK = this;
		CS_0024_003C_003E8__locals0.Pd7EPbhiA7 = P_0;
		Swed swed = new Swed("WindowsEntryPoint.Windows_W10");
		nint moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
		nint num = swed.ReadPointer(moduleBase, 29855312, 0, 112);
		List<Player> list = new List<Player>();
		for (int i = 0; i < 2; i++)
		{
			nint num2 = swed.ReadPointer(num, 8, 408, 120, 0, 16, 144);
			Player player = new Player
			{
				x = swed.ReadFloat(num2, 100),
				y = swed.ReadFloat(num2, 104),
				z = swed.ReadFloat(num2, 108)
			};
			list.Add(player);
		}
		return list.OrderBy((Player o) => CS_0024_003C_003E8__locals0.oo3EEQguXK.r0x8Hhrcm(CS_0024_003C_003E8__locals0.Pd7EPbhiA7, o)).ToList();
	}

	private void FNVIcNSGM(Player P_0, List<Player> P_1)
	{
		nint moduleBase = c0Ftgtl3j1.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
		nint num = c0Ftgtl3j1.ReadPointer(moduleBase, 30385848, 1792, 16, 224, 8);
		nint num2 = c0Ftgtl3j1.ReadPointer(moduleBase, 30385848, 1792, 16, 208);
		nint num3 = c0Ftgtl3j1.ReadPointer(moduleBase, 30385848, 1792, 0, 1536);
		float num4 = c0Ftgtl3j1.ReadFloat(num3, 224);
		for (int i = 0; i < P_1.Count; i++)
		{
			float num5 = P_1[i].x - P_0.x;
			float num6 = P_1[i].y - P_0.y;
			float num7 = P_1[i].z - P_0.z;
			float num8 = (float)(Math.Atan2(num6, num5) * 180.0 / Math.PI) + 270f;
			double num9 = Math.Sqrt(num5 * num5 + num6 * num6);
			float num10 = (float)(Math.Atan2(num7 - num4, num9) * 180.0 / Math.PI);
			c0Ftgtl3j1.WriteFloat(num, 108, num8);
			c0Ftgtl3j1.WriteFloat(num2, 1584, num10);
		}
	}

	private void rOED9TJC8(Player P_0, Player P_1)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
			{
				Swed swed = new Swed("WindowsEntryPoint.Windows_W10");
				nint moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				nint num3 = swed.ReadPointer(moduleBase, 30385848, 776, 144);
				nint moduleBase2 = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				nint num4 = swed.ReadPointer(moduleBase2, 30385848, 1792, 16, 224, 8);
				nint num5 = swed.ReadPointer(moduleBase2, 30385848, 1792, 16, 208);
				nint num6 = swed.ReadPointer(moduleBase2, 30385848, 1792, 0, 1536);
				float num7 = swed.ReadFloat(num6, 224);
				float num8 = P_1.x - P_0.x;
				float num9 = P_1.y - P_0.y;
				float num10 = (float)(Math.Atan2(num9, num8) * 180.0 / Math.PI) + 270f;
				float num11 = P_1.z - P_0.z;
				double num12 = Math.Sqrt(num8 * num8 + num9 * num9);
				float num13 = (float)(Math.Atan2(num11 - num7, num12) * 180.0 / Math.PI);
				swed.WriteFloat(num4, 108, num10);
				swed.WriteFloat(num5, 1584, num13);
				swed.WriteFloat(num3, 88, P_1.x);
				swed.WriteFloat(num3, 92, P_1.y);
				swed.WriteFloat(num3, 96, P_1.z);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7de0670816434470ab2b4aeb995ffaa1 == 0)
				{
					num2 = 0;
				}
				break;
			}
			}
		}
	}

	private void xFvvR7cdg(WindowInfo P_0)
	{
		int num = 3;
		int num2 = num;
		List<Player>.Enumerator enumerator = default(List<Player>.Enumerator);
		Player current = default(Player);
		double num4 = default(double);
		double num8 = default(double);
		float num3 = default(float);
		Player player2 = default(Player);
		float num6 = default(float);
		Vector2 center = default(Vector2);
		Point point = default(Point);
		float num7 = default(float);
		float[] array = default(float[]);
		Player player = default(Player);
		while (true)
		{
			switch (num2)
			{
			case 5:
				try
				{
					while (true)
					{
						IL_0197:
						int num5;
						if (!enumerator.MoveNext())
						{
							num5 = 0;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_659376bbff6a46edacd27d928e339176 != 0)
							{
								num5 = 0;
							}
							goto IL_004c;
						}
						goto IL_0184;
						IL_0184:
						current = enumerator.Current;
						num5 = 10;
						goto IL_004c;
						IL_004c:
						while (true)
						{
							switch (num5)
							{
							case 4:
								num4 = num8;
								num5 = 4;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_69e155de2eef4058985cb1073ef679b5 == 0)
								{
									num5 = 11;
								}
								continue;
							case 12:
								if (num8 <= (double)num3)
								{
									num5 = 7;
									continue;
								}
								goto IL_0197;
							case 11:
								player2 = current;
								num5 = 9;
								continue;
							case 3:
								if (current.wall == 0)
								{
									num5 = 1;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_26e42faac40f40eda1b725d5f46641f2 != 0)
									{
										num5 = 0;
									}
									continue;
								}
								goto IL_0197;
							case 10:
								if (!HWctTXQYeF)
								{
									num5 = 2;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_087eb8881f03439693e3c8e38f24e8fb != 0)
									{
										num5 = 3;
									}
									continue;
								}
								goto case 1;
							case 5:
								num6 = center.X - (float)point.X;
								num5 = 2;
								continue;
							case 2:
								num7 = center.Y - (float)point.Y;
								num5 = 5;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5baa3dc9f50d4922bf37d8a46de38e39 != 0)
								{
									num5 = 6;
								}
								continue;
							case 7:
								if (num8 < num4)
								{
									num5 = 4;
									continue;
								}
								goto IL_0197;
							case 8:
								goto IL_0184;
							case 9:
								goto IL_0197;
							case 6:
								num8 = Math.Sqrt(num6 * num6 + num7 * num7);
								num5 = 12;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_625b04957a034c1fb3622d432b91f847 == 0)
								{
									num5 = 12;
								}
								continue;
							case 1:
								if (R3KlttcL3(array, current.x, current.y, current.z, P_0, ref point))
								{
									num5 = 5;
									continue;
								}
								goto IL_0197;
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
					((IDisposable)enumerator).Dispose();
					int num9 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_381eb5a8c0ca41779c5115eb66299868 == 0)
					{
						num9 = 0;
					}
					switch (num9)
					{
					case 0:
						break;
					}
				}
				goto default;
			case 4:
				FNVIcNSGM(player, new List<Player> { player2 });
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67964ca2efc248ef84d7a9c4e2ea45d2 == 0)
				{
					num2 = 0;
				}
				break;
			case 6:
			{
				List<Player> list = y6X913OUc(player);
				center = P_0.Center;
				num3 = ksxt4a3qTB;
				player2 = null;
				num4 = 1.7976931348623157E+308;
				array = t0pMJrm07();
				enumerator = list.GetEnumerator();
				num2 = 5;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_01e155062d964bc883ad24414b674327 != 0)
				{
					num2 = 3;
				}
				break;
			}
			default:
				if (player2 != null)
				{
					num2 = 4;
					break;
				}
				return;
			case 3:
				if (AkY46xTBW(LKjt66ydxC) >= 0)
				{
					num2 = 2;
					break;
				}
				player = gus7VIFuZ();
				num2 = 6;
				break;
			case 1:
				return;
			case 2:
				return;
			}
		}
	}

	private float r0x8Hhrcm(Player P_0, Player P_1)
	{
		return (float)Math.Sqrt(Math.Pow(P_1.x - P_0.x, 2.0) + Math.Pow(P_1.y - P_0.y, 2.0) + Math.Pow(P_1.z - P_0.z, 2.0));
	}

	private void Py86QbMOa(WindowInfo P_0)
	{
		int num = 3;
		int num2 = num;
		List<Player>.Enumerator enumerator = default(List<Player>.Enumerator);
		ImDrawListPtr backgroundDrawList = default(ImDrawListPtr);
		float num8 = default(float);
		float num5 = default(float);
		float num18 = default(float);
		float num17 = default(float);
		float num12 = default(float);
		float num10 = default(float);
		float num4 = default(float);
		Player player = default(Player);
		Player current = default(Player);
		double num11 = default(double);
		float num13 = default(float);
		float top = default(float);
		Point point = default(Point);
		float num6 = default(float);
		float num9 = default(float);
		float[] array = default(float[]);
		List<Player> list = default(List<Player>);
		while (true)
		{
			switch (num2)
			{
			case 8:
				try
				{
					while (true)
					{
						int num3;
						if (!enumerator.MoveNext())
						{
							num3 = 14;
							goto IL_0058;
						}
						goto IL_02ea;
						IL_0058:
						while (true)
						{
							int num7;
							switch (num3)
							{
							case 9:
								backgroundDrawList = ImGui.GetBackgroundDrawList();
								num3 = 7;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_137976e1a71e403fa8dbd2cf144303bb != 0)
								{
									num3 = 6;
								}
								continue;
							default:
								num8 = 8f;
								num7 = 10;
								goto IL_0054;
							case 16:
								num5 = 50f;
								num3 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_14de74af21604d8eb10ae37092fdc6ad == 0)
								{
									num3 = 0;
								}
								continue;
							case 4:
								num18 = Math.Clamp(num17, P_0.Left, P_0.Left + P_0.Size.X);
								num3 = 15;
								continue;
							case 6:
								num12 = num10 - 30f;
								num3 = 13;
								continue;
							case 3:
								backgroundDrawList.AddCircleFilled(new Vector2(num4, num10), 5f, ImGui.ColorConvertFloat4ToU32(dK0thNNFGr));
								num3 = 12;
								continue;
							case 22:
							{
								float num14 = player.x - current.x;
								float num15 = player.y - current.y;
								float num16 = player.z - current.z;
								num11 = Math.Sqrt(num14 * num14 + num15 * num15 + num16 * num16);
								num3 = 23;
								continue;
							}
							case 15:
								num13 = Math.Clamp(top, P_0.Top, P_0.Top + P_0.Size.Y);
								num3 = 5;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_135f8c702b584f8996ec4c33d3a7771a == 0)
								{
									num3 = 4;
								}
								continue;
							case 12:
							case 24:
								break;
							case 21:
							case 26:
								if (MwAt80k1Dm)
								{
									num7 = 22;
									goto IL_0054;
								}
								goto case 8;
							case 1:
								num10 = Math.Clamp(point.Y, P_0.Top, P_0.Top + P_0.Size.Y);
								num3 = 9;
								continue;
							case 18:
								backgroundDrawList.AddLine(new Vector2(num18, num13), new Vector2(num4, num10), ImGui.ColorConvertFloat4ToU32(kpEteqL4VV), 2f);
								num3 = 5;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3030868c1ad5437f9df20c13eee9d2ed == 0)
								{
									num3 = 26;
								}
								continue;
							case 19:
							case 20:
								if (!f7DtDogkSN)
								{
									num3 = 24;
									continue;
								}
								goto case 3;
							case 11:
								goto IL_02ea;
							case 17:
								backgroundDrawList.AddRectFilled(new Vector2(num6, num12), new Vector2(num6 + num5 * num9, num12 + num8), ImGui.ColorConvertFloat4ToU32(hFftxRLTI3));
								num3 = 12;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_14de74af21604d8eb10ae37092fdc6ad == 0)
								{
									num3 = 25;
								}
								continue;
							case 25:
								backgroundDrawList.AddText(new Vector2(num6 + num5 + 5f, num12), ImGui.ColorConvertFloat4ToU32(new Vector4(1f, 1f, 1f, 1f)), current.health.ToString("0"));
								num3 = 17;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3cc187b0df4a455fba6023e6d7379f05 == 0)
								{
									num3 = 20;
								}
								continue;
							case 7:
								if (!fVZtI7hO4r)
								{
									num3 = 21;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2c698a80b9ce41a19c5bd918b473ff90 == 0)
									{
										num3 = 21;
									}
									continue;
								}
								goto case 18;
							case 5:
								num4 = Math.Clamp(point.X, P_0.Left, P_0.Left + P_0.Size.X);
								num3 = 1;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_36bed8dfbad44f35b66bda0a319d325c == 0)
								{
									num3 = 1;
								}
								continue;
							case 2:
								backgroundDrawList.AddRectFilled(new Vector2(num6, num12), new Vector2(num6 + num5, num12 + num8), ImGui.ColorConvertFloat4ToU32(new Vector4(0f, 0f, 0f, 0.5f)));
								num3 = 17;
								continue;
							case 23:
								backgroundDrawList.AddText(new Vector2(num4 - 20f, num10 + 10f), ImGui.ColorConvertFloat4ToU32(EDZtX4nKgQ), $"{num11:0.0}m");
								num7 = 8;
								goto IL_0054;
							case 8:
								if (!dwJtvm3umY)
								{
									num3 = 19;
									continue;
								}
								goto case 16;
							case 13:
								num9 = Math.Clamp(current.health / 100f, 0f, 1f);
								num3 = 2;
								continue;
							case 27:
								if (R3KlttcL3(array, current.x, current.y, current.z, P_0, ref point))
								{
									num3 = 4;
									continue;
								}
								break;
							case 10:
								num6 = num4 - num5 / 2f;
								num7 = 6;
								goto IL_0054;
							case 14:
								return;
								IL_0054:
								num3 = num7;
								continue;
							}
							break;
						}
						continue;
						IL_02ea:
						current = enumerator.Current;
						num3 = 27;
						goto IL_0058;
					}
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
					int num19 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_087eb8881f03439693e3c8e38f24e8fb != 0)
					{
						num19 = 0;
					}
					switch (num19)
					{
					case 0:
						break;
					}
				}
			case 2:
				list = y6X913OUc(player);
				num2 = 5;
				break;
			case 9:
				return;
			case 7:
				return;
			default:
				array = t0pMJrm07();
				num2 = 6;
				break;
			case 1:
				enumerator = list.GetEnumerator();
				num2 = 7;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_44043613aa264975a024a0108e975714 != 0)
				{
					num2 = 8;
				}
				break;
			case 6:
				num17 = P_0.Left + P_0.Size.X / 2f;
				num2 = 4;
				break;
			case 5:
				if (list.Count == 0)
				{
					return;
				}
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_36bed8dfbad44f35b66bda0a319d325c == 0)
				{
					num2 = 0;
				}
				break;
			case 3:
				player = gus7VIFuZ();
				num2 = 2;
				break;
			case 4:
				top = P_0.Top;
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_69e155de2eef4058985cb1073ef679b5 == 0)
				{
					num2 = 1;
				}
				break;
			}
		}
	}

	private void VQjuExnF7(bool P_0)
	{
		int num = 5;
		int num2 = num;
		_003C_003Ec__DisplayClass177_0 _003C_003Ec__DisplayClass177_ = default(_003C_003Ec__DisplayClass177_0);
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			case 1:
				return;
			case 8:
				_003C_003Ec__DisplayClass177_.zLhEgjUXlu = _003C_003Ec__DisplayClass177_.g2sEmgXo0D.ReadPointer(moduleBase, 30386488);
				num2 = 7;
				break;
			case 5:
				_003C_003Ec__DisplayClass177_ = new _003C_003Ec__DisplayClass177_0();
				num2 = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2fb71c9973014616b597cd42ac5c9aff != 0)
				{
					num2 = 4;
				}
				break;
			case 3:
				_003C_003Ec__DisplayClass177_.oCMEBrhnEP = _003C_003Ec__DisplayClass177_.g2sEmgXo0D.ReadPointer(moduleBase, 29883032, 8);
				num2 = 8;
				break;
			case 11:
				if (!P_0)
				{
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_81ead0c9fefe4b378c75463484d6a532 != 0)
					{
						num2 = 10;
					}
					break;
				}
				RErajLksFY = new CancellationTokenSource();
				num2 = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3d4ebb93078429c89f054f752090175 != 0)
				{
					num2 = 0;
				}
				break;
			case 10:
				RErajLksFY.Cancel();
				num2 = 6;
				break;
			case 6:
				return;
			case 2:
				_003C_003Ec__DisplayClass177_.QUEEGDJ4c3 = RErajLksFY.Token;
				num2 = 9;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1cb63ab1766a438cb916d398b5f1e1bd != 0)
				{
					num2 = 9;
				}
				break;
			case 4:
				_003C_003Ec__DisplayClass177_.EaSEZpKZtd = this;
				num2 = 11;
				break;
			case 7:
				Task.Run(_003C_003Ec__DisplayClass177_.DKrEqOexUn, _003C_003Ec__DisplayClass177_.QUEEGDJ4c3);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f5d5028188504ced8fc939ed7a10793b != 0)
				{
					num2 = 1;
				}
				break;
			default:
				moduleBase = _003C_003Ec__DisplayClass177_.g2sEmgXo0D.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2c698a80b9ce41a19c5bd918b473ff90 != 0)
				{
					num2 = 3;
				}
				break;
			case 9:
				_003C_003Ec__DisplayClass177_.g2sEmgXo0D = new Swed("WindowsEntryPoint.Windows_W10");
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_69e3175474ef4938ac8cff7e673b5f65 != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	private void JYSV0FEJY(bool P_0)
	{
		int num = 6;
		_003C_003Ec__DisplayClass179_0 _003C_003Ec__DisplayClass179_ = default(_003C_003Ec__DisplayClass179_0);
		nint moduleBase = default(nint);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 5:
					_003C_003Ec__DisplayClass179_.unrEOuAouq = this;
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c6df5de9c1bd490596ea98330335fbfb == 0)
					{
						num2 = 0;
					}
					break;
				case 1:
					moduleBase = _003C_003Ec__DisplayClass179_.HGvEyKMwJw.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
					num2 = 3;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_af83f312b9054e0d833919d5501a2b93 != 0)
					{
						num2 = 0;
					}
					break;
				case 7:
					_003C_003Ec__DisplayClass179_.PmkE2aTVEm = _003C_003Ec__DisplayClass179_.HGvEyKMwJw.ReadPointer(moduleBase, 30386488);
					num2 = 8;
					break;
				default:
					if (P_0)
					{
						gWCa5naYVp = new CancellationTokenSource();
						num2 = 11;
						break;
					}
					goto end_IL_0012;
				case 2:
					_003C_003Ec__DisplayClass179_.HGvEyKMwJw = new Swed("WindowsEntryPoint.Windows_W10");
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3f4185dd1e3a4d288f3d78b338756245 == 0)
					{
						num2 = 1;
					}
					break;
				case 4:
					gWCa5naYVp.Cancel();
					num2 = 10;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0de0760df32d463abd6bd6a251af08d2 == 0)
					{
						num2 = 4;
					}
					break;
				case 11:
					_003C_003Ec__DisplayClass179_.ASjETYrskc = gWCa5naYVp.Token;
					num2 = 2;
					break;
				case 10:
					return;
				case 9:
					return;
				case 8:
					Task.Run(_003C_003Ec__DisplayClass179_.KvRE42uBrD, _003C_003Ec__DisplayClass179_.ASjETYrskc);
					num2 = 9;
					break;
				case 6:
					_003C_003Ec__DisplayClass179_ = new _003C_003Ec__DisplayClass179_0();
					num2 = 4;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_81ead0c9fefe4b378c75463484d6a532 != 0)
					{
						num2 = 5;
					}
					break;
				case 3:
					_003C_003Ec__DisplayClass179_.FWwE0DADUV = _003C_003Ec__DisplayClass179_.HGvEyKMwJw.ReadPointer(moduleBase, 29883032, 416);
					num2 = 7;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9602097f8c35479d8f4dea4ed51e1c55 != 0)
					{
						num2 = 0;
					}
					break;
				}
				continue;
				end_IL_0012:
				break;
			}
			num = 4;
		}
	}

	private void HjEWv4s5p(bool P_0)
	{
		int num = 2;
		int num2 = num;
		Swed swed = default(Swed);
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 2:
				swed = new Swed("WindowsEntryPoint.Windows_W10");
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c8f8739884c44db9a565300ca2e41f9a != 0)
				{
					num2 = 1;
				}
				break;
			case 5:
				return;
			case 4:
				if (!P_0)
				{
					num2 = 6;
					break;
				}
				goto case 3;
			case 3:
				swed.WriteBytes(moduleBase, 6296384, "c3 90 90 90 90");
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_344c425bfc554ea388b617d7c3cde033 == 0)
				{
					num2 = 0;
				}
				break;
			case 1:
				moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 4;
				break;
			case 0:
				return;
			case 6:
				swed.WriteBytes(moduleBase, 6296384, "48 89 5C 24 18");
				num2 = 5;
				break;
			}
		}
	}

	private void xdP3Ouarp(bool P_0)
	{
		int num = 3;
		int num2 = num;
		Swed swed = default(Swed);
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			case 3:
				swed = new Swed("WindowsEntryPoint.Windows_W10");
				num2 = 2;
				break;
			case 1:
				return;
			default:
				swed.WriteBytes(moduleBase, 3764816, "c3 89 5C 24 18");
				num2 = 5;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_15fe72c5fea948b488c94344a7d01f17 != 0)
				{
					num2 = 0;
				}
				break;
			case 5:
				return;
			case 6:
				swed.WriteBytes(moduleBase, 3764816, "48 89 5C 24 18");
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6bf2fa6966d6445cbe187722c8cc872b == 0)
				{
					num2 = 1;
				}
				break;
			case 4:
				if (!P_0)
				{
					num2 = 4;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_344c425bfc554ea388b617d7c3cde033 == 0)
					{
						num2 = 6;
					}
					break;
				}
				goto default;
			case 2:
				moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 4;
				break;
			}
		}
	}

	private void f7qjaNDNp(bool P_0)
	{
		int num = 6;
		int num2 = num;
		Swed swed = default(Swed);
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			case 2:
				return;
			case 4:
				swed.WriteBytes(moduleBase, 7384108, "74 63");
				num2 = 3;
				break;
			default:
				swed.Nop(moduleBase, 7384108, 2);
				num2 = 2;
				break;
			case 5:
				moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6e73af95b89e468dac846fac10dfe0c2 != 0)
				{
					num2 = 1;
				}
				break;
			case 1:
				if (!P_0)
				{
					num2 = 4;
					break;
				}
				goto default;
			case 3:
				return;
			case 6:
				swed = new Swed("WindowsEntryPoint.Windows_W10");
				num2 = 5;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_137976e1a71e403fa8dbd2cf144303bb != 0)
				{
					num2 = 3;
				}
				break;
			}
		}
	}

	private void BjU5rvqmK(bool P_0)
	{
		int num = 4;
		int num2 = num;
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			default:
				c0Ftgtl3j1.WriteBytes(moduleBase, 7083186, "31 D2");
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5baa3dc9f50d4922bf37d8a46de38e39 != 0)
				{
					num2 = 1;
				}
				break;
			case 3:
				if (P_0)
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_20aa6cdb97ee4fc0a07da03481632afa != 0)
					{
						num2 = 0;
					}
				}
				else
				{
					c0Ftgtl3j1.WriteBytes(moduleBase, 7083186, "03 D0");
					num2 = 2;
				}
				break;
			case 4:
				moduleBase = c0Ftgtl3j1.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_cdaf7ee276224ca1bd26c46c365855c7 == 0)
				{
					num2 = 3;
				}
				break;
			case 1:
				return;
			case 2:
				return;
			}
		}
	}

	private void ClOo3oE7B(bool P_0)
	{
		int num = 2;
		Swed swed = default(Swed);
		nint num3 = default(nint);
		uint num4 = default(uint);
		nint moduleBase = default(nint);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 8:
					swed.WriteUInt(num3, 8, 1812300751u);
					num2 = 7;
					continue;
				case 2:
					swed = new Swed("WindowsEntryPoint.Windows_W10");
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57f90b24cbf34e718bd7370c78cef7a4 == 0)
					{
						num2 = 0;
					}
					continue;
				case 3:
					return;
				case 4:
					num4 = swed.ReadUInt(num3, 8);
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d5e5ca4998b845e684de47988a4c0387 != 0)
					{
						num2 = 0;
					}
					continue;
				case 7:
					return;
				case 6:
					break;
				case 1:
					moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
					num2 = 5;
					continue;
				default:
					if (!P_0)
					{
						num2 = 6;
						continue;
					}
					goto case 8;
				case 5:
					num3 = swed.ReadPointer(moduleBase, 30386448, 488);
					num2 = 4;
					continue;
				}
				break;
			}
			swed.WriteUInt(num3, 8, num4);
			num = 3;
		}
	}

	private void beEAedjt9(bool P_0)
	{
		int num = 3;
		int num2 = num;
		Swed swed = default(Swed);
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			case 7:
				return;
			case 8:
				return;
			default:
				swed.WriteBytes(moduleBase, 1861394, "41 89 5C 08 18");
				num2 = 5;
				break;
			case 3:
				swed = new Swed("WindowsEntryPoint.Windows_W10");
				num2 = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3c7f5a383944b7ea173a90ece22bb55 == 0)
				{
					num2 = 0;
				}
				break;
			case 2:
				moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 6;
				break;
			case 6:
				if (!P_0)
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_8596a93eab6740e786a1464400e33fc5 != 0)
					{
						num2 = 0;
					}
					break;
				}
				goto case 1;
			case 1:
				swed.Nop(moduleBase, 1861394, 5);
				num2 = 4;
				break;
			case 4:
				swed.Nop(moduleBase, 1881725, 4);
				num2 = 8;
				break;
			case 5:
				swed.WriteBytes(moduleBase, 1881725, "41 89 49 18");
				num2 = 7;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3d4ebb93078429c89f054f752090175 == 0)
				{
					num2 = 7;
				}
				break;
			}
		}
	}

	private void dunpVG0x8(bool P_0)
	{
		int num = 1;
		int num2 = num;
		Swed swed = default(Swed);
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			case 2:
				swed.WriteBytes(moduleBase, 10549440, "c3 90 90 90 90");
				num2 = 5;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1cb63ab1766a438cb916d398b5f1e1bd == 0)
				{
					num2 = 0;
				}
				break;
			case 6:
				return;
			default:
				moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 3;
				break;
			case 3:
				if (!P_0)
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6846c29f72da4b388ee7f4e7052bb871 == 0)
					{
						num2 = 4;
					}
					break;
				}
				goto case 2;
			case 1:
				swed = new Swed("WindowsEntryPoint.Windows_W10");
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_cdaf7ee276224ca1bd26c46c365855c7 == 0)
				{
					num2 = 0;
				}
				break;
			case 5:
				return;
			case 4:
				swed.WriteBytes(moduleBase, 10549440, "48 89 5C 24 20");
				num2 = 6;
				break;
			}
		}
	}

	private void LqcJdV5wO(bool P_0)
	{
		int num = 3;
		_003C_003Ec__DisplayClass187_0 _003C_003Ec__DisplayClass187_ = default(_003C_003Ec__DisplayClass187_0);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					return;
				case 2:
					_003C_003Ec__DisplayClass187_.yC6EndMeHb = P_0;
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bf529b501cd94060bab6d165b3cbe881 != 0)
					{
						num2 = 1;
					}
					break;
				case 3:
					_003C_003Ec__DisplayClass187_ = new _003C_003Ec__DisplayClass187_0();
					num2 = 2;
					break;
				case 0:
					return;
				case 1:
					if (_003C_003Ec__DisplayClass187_.yC6EndMeHb)
					{
						Task.Run((Action)_003C_003Ec__DisplayClass187_.qmbEwL7tFe);
						num = 4;
						goto end_IL_0012;
					}
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bff318e52c164b24ae797748346e72f1 == 0)
					{
						num2 = 0;
					}
					break;
				case 4:
					return;
				}
				continue;
				end_IL_0012:
				break;
			}
		}
	}

	private void prpNmKxon(string P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
			{
				_003C_003Ec__DisplayClass188_0 _003C_003Ec__DisplayClass188_ = new _003C_003Ec__DisplayClass188_0();
				_003C_003Ec__DisplayClass188_.uokErDsuAG = P_0;
				_003C_003Ec__DisplayClass188_.i01EcGhvdM = this;
				Task.Run(delegate
				{
					int num3 = 4;
					nint moduleBase = default(nint);
					Swed swed = default(Swed);
					Dictionary<string, uint> dictionary = default(Dictionary<string, uint>);
					uint num8 = default(uint);
					nint num6 = default(nint);
					int num7 = default(int);
					int[] array2 = default(int[]);
					int[] array = default(int[]);
					int num5 = default(int);
					while (true)
					{
						int num4 = num3;
						while (true)
						{
							switch (num4)
							{
							default:
								return;
							case 3:
								moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
								num4 = 13;
								continue;
							case 1:
							case 15:
								if (!_003C_003Ec__DisplayClass188_.i01EcGhvdM.SZIacl7IWp)
								{
									num4 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_13e4a1b2efd84d9d98d5c32091e0ef0b == 0)
									{
										num4 = 0;
									}
									continue;
								}
								goto case 2;
							case 0:
								return;
							case 18:
								dictionary = new Dictionary<string, uint>
								{
									{ "THEZAPPER", 2312114192u },
									{ "k-v4l", 2311061520u },
									{ "THEROASTER", 2308964368u },
									{ "L1N4-588", 2307919888u },
									{ "grinder", 3347325472u },
									{ "THEENFORCER", 2154893584u },
									{ "buckshot", 2165379088u },
									{ "LSN-2SB", 2164264960u },
									{ "bloodywhisperer", 3366199840u },
									{ "JADESTONEWHISPERER", 3331596832u },
									{ "vice", 2174816272u },
									{ "DREADEYE", 2173767696u },
									{ "r.c.f", 2212565264u },
									{ "OR-HE", 2211516432u },
									{ "VERRPOWER", 2220888064u },
									{ "v.l.c", 2230391056u },
									{ "THESTACKER", 2231439632u },
									{ "n.a.z", 2250248192u },
									{ "ruin", 2249195520u },
									{ "cas$poll", 2280718608u },
									{ "Hans&Gret", 2279604496u },
									{ "dbs", 3429924864u },
									{ "VRT-M", 2287997200u },
									{ "blom", 2289045776u }
								};
								num4 = 1;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_01e155062d964bc883ad24414b674327 == 0)
								{
									num4 = 1;
								}
								continue;
							case 2:
								if (dictionary.TryGetValue(_003C_003Ec__DisplayClass188_.uokErDsuAG, out num8))
								{
									num4 = 5;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_81ead0c9fefe4b378c75463484d6a532 == 0)
									{
										num4 = 3;
									}
									continue;
								}
								goto case 16;
							case 11:
								swed.WriteUInt(num6, num7, num8);
								num4 = 9;
								continue;
							case 5:
								array2 = array;
								num4 = 12;
								continue;
							case 16:
								Thread.Sleep(100);
								num4 = 15;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_381eb5a8c0ca41779c5115eb66299868 != 0)
								{
									num4 = 1;
								}
								continue;
							case 14:
								swed.Nop(moduleBase, 1861394, 5);
								num3 = 7;
								break;
							case 6:
							case 10:
								if (num5 >= array2.Length)
								{
									num4 = 14;
									continue;
								}
								goto case 17;
							case 4:
								swed = new Swed("WindowsEntryPoint.Windows_W10");
								num4 = 3;
								continue;
							case 8:
								array = new int[15]
								{
									24, 240, 456, 672, 888, 1104, 1320, 1536, 1752, 1968,
									2184, 2400, 2616, 2832, 3264
								};
								num4 = 18;
								continue;
							case 7:
								swed.Nop(moduleBase, 1881725, 4);
								num4 = 16;
								continue;
							case 12:
								num5 = 0;
								num4 = 10;
								continue;
							case 13:
								num6 = swed.ReadPointer(moduleBase, 30375272, 1384);
								num4 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6e73af95b89e468dac846fac10dfe0c2 == 0)
								{
									num4 = 8;
								}
								continue;
							case 9:
								num5++;
								num3 = 6;
								break;
							case 17:
								num7 = array2[num5];
								num4 = 11;
								continue;
							}
							break;
						}
					}
				});
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_a94e62e413214b79a92962e4c04ae572 != 0)
				{
					num2 = 0;
				}
				break;
			}
			case 0:
				return;
			}
		}
	}

	private void A6pF1wBtJ(bool P_0)
	{
		int num = 8;
		int num2 = num;
		List<byte> list = default(List<byte>);
		while (true)
		{
			switch (num2)
			{
			case 5:
				return;
			case 4:
				mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.radarOffset, EoItZlSSw1.originalradar, EoItZlSSw1.originalradar.Length);
				num2 = 5;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1cb63ab1766a438cb916d398b5f1e1bd == 0)
				{
					num2 = 3;
				}
				break;
			case 3:
				if (EoItZlSSw1.originalradar == null)
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_26e42faac40f40eda1b725d5f46641f2 == 0)
					{
						num2 = 0;
					}
					break;
				}
				goto case 6;
			case 1:
				mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.radarOffset, EoItZlSSw1.radarAllocatedMemory, 6, list.ToArray());
				num2 = 2;
				break;
			default:
				EoItZlSSw1.originalradar = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.radarOffset, 6);
				num2 = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9f77d0cdac924c71bb87e44605eac897 == 0)
				{
					num2 = 6;
				}
				break;
			case 6:
				list = new List<byte> { 233, 223, 134, 138, 0 };
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57df97b2c6684a98b942858080c6765d == 0)
				{
					num2 = 1;
				}
				break;
			case 2:
				return;
			case 7:
				if (EoItZlSSw1.originalradar == null)
				{
					return;
				}
				num2 = 4;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57df97b2c6684a98b942858080c6765d == 0)
				{
					num2 = 2;
				}
				break;
			case 8:
				if (!P_0)
				{
					num2 = 7;
					break;
				}
				goto case 3;
			}
		}
	}

	private void R9CkqDnHl(bool P_0)
	{
		int num = 6;
		List<byte> list = default(List<byte>);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					return;
				case 4:
					mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.wallhackOffset, EoItZlSSw1.originalwallhack, EoItZlSSw1.originalwallhack.Length);
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_087eb8881f03439693e3c8e38f24e8fb != 0)
					{
						num2 = 0;
					}
					continue;
				case 5:
					if (EoItZlSSw1.originalwallhack == null)
					{
						num2 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_af83f312b9054e0d833919d5501a2b93 == 0)
						{
							num2 = 2;
						}
						continue;
					}
					break;
				case 8:
					list.AddRange(new byte[4] { 131, 121, 12, 0 });
					num2 = 9;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1cb63ab1766a438cb916d398b5f1e1bd != 0)
					{
						num2 = 13;
					}
					continue;
				case 13:
					list.AddRange(new byte[6] { 15, 133, 12, 0, 0, 0 });
					num2 = 12;
					continue;
				case 7:
					return;
				case 3:
					mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.wallhackOffset, EoItZlSSw1.wallhackAllocatedMemory, 7, list.ToArray());
					num2 = 7;
					continue;
				case 10:
					list.AddRange(new byte[5] { 233, 0, 0, 0, 0 });
					num2 = 3;
					continue;
				case 12:
					list.AddRange(new byte[7] { 199, 65, 12, 0, 2, 0, 0 });
					num2 = 9;
					continue;
				case 9:
					list.AddRange(new byte[5] { 233, 0, 0, 0, 0 });
					num2 = 11;
					continue;
				case 2:
					EoItZlSSw1.originalwallhack = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.wallhackOffset, 7);
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_edd7d3cca84a471d9ea1bfea068080ab != 0)
					{
						num2 = 1;
					}
					continue;
				case 6:
					if (!P_0)
					{
						if (EoItZlSSw1.originalwallhack == null)
						{
							return;
						}
						num2 = 4;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_81ead0c9fefe4b378c75463484d6a532 == 0)
						{
							num2 = 1;
						}
					}
					else
					{
						num2 = 2;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3ede170b705e4be88b2c0c7537279d4c != 0)
						{
							num2 = 5;
						}
					}
					continue;
				case 1:
					break;
				case 0:
					return;
				case 11:
					list.AddRange(new byte[7] { 247, 65, 12, 0, 32, 0, 0 });
					num2 = 5;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3cc187b0df4a455fba6023e6d7379f05 == 0)
					{
						num2 = 10;
					}
					continue;
				}
				break;
			}
			list = new List<byte>();
			num = 8;
		}
	}

	private void FIfdigwyo(bool P_0)
	{
		int num = 2;
		List<byte> list = default(List<byte>);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					return;
				case 3:
					mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.speedOffset, EoItZlSSw1.originalspeed, EoItZlSSw1.originalspeed.Length);
					num = 5;
					break;
				case 4:
					list.AddRange(new byte[8] { 243, 15, 16, 135, 156, 7, 0, 0 });
					num2 = 9;
					continue;
				case 10:
					list = new List<byte> { 199, 135, 156, 7, 0, 0, 0, 0, 112, 65 };
					num = 4;
					break;
				case 8:
					EoItZlSSw1.originalspeed = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.speedOffset, 8);
					num2 = 10;
					continue;
				case 2:
					if (!P_0)
					{
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bb1f5d25e2e94368bb8e62432e707b1b == 0)
						{
							num2 = 0;
						}
						continue;
					}
					goto case 6;
				case 11:
					mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.speedOffset, EoItZlSSw1.speedAllocatedMemory, 8, list.ToArray());
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7eddfa1ec484494da162e2121238503e == 0)
					{
						num2 = 0;
					}
					continue;
				case 9:
					list.AddRange(new byte[8] { 243, 15, 17, 135, 156, 7, 0, 0 });
					num2 = 11;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e9b87a016e54415bef9e838e0cb1a41 == 0)
					{
						num2 = 5;
					}
					continue;
				case 6:
					if (EoItZlSSw1.originalspeed == null)
					{
						num2 = 3;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c886a5a353bc4e0ba9b37714fcb447e8 != 0)
						{
							num2 = 8;
						}
						continue;
					}
					goto case 10;
				case 5:
					return;
				case 7:
					return;
				case 0:
					return;
				case 1:
					if (EoItZlSSw1.originalspeed == null)
					{
						num2 = 7;
						continue;
					}
					goto case 3;
				}
				break;
			}
		}
	}

	private void sXNYWe7A1(bool P_0)
	{
		int num = 2;
		int num2 = num;
		Swed swed = default(Swed);
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 4:
				if (P_0)
				{
					num2 = 4;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_625b04957a034c1fb3622d432b91f847 != 0)
					{
						num2 = 5;
					}
					break;
				}
				swed.WriteBytes(moduleBase, 3855463, "74 13");
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b3f3f979b287425b9bda41d459d5a631 != 0)
				{
					num2 = 0;
				}
				break;
			case 3:
				return;
			case 1:
				moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 3;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_44043613aa264975a024a0108e975714 != 0)
				{
					num2 = 4;
				}
				break;
			case 0:
				return;
			case 2:
				swed = new Swed("WindowsEntryPoint.Windows_W10");
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67964ca2efc248ef84d7a9c4e2ea45d2 != 0)
				{
					num2 = 1;
				}
				break;
			case 5:
				swed.WriteBytes(moduleBase, 3855463, "EB 13");
				num2 = 3;
				break;
			}
		}
	}

	private void bUBU8FH6m(bool P_0)
	{
		int num = 6;
		int num2 = num;
		Swed swed = default(Swed);
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 2:
				swed.Nop(moduleBase, 11451750, 3);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f5d5028188504ced8fc939ed7a10793b != 0)
				{
					num2 = 0;
				}
				break;
			case 5:
				moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 3;
				break;
			case 4:
				return;
			case 3:
				if (!P_0)
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_135f8c702b584f8996ec4c33d3a7771a != 0)
					{
						num2 = 1;
					}
					break;
				}
				goto case 2;
			case 6:
				swed = new Swed("WindowsEntryPoint.Windows_W10");
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_26e42faac40f40eda1b725d5f46641f2 == 0)
				{
					num2 = 5;
				}
				break;
			case 0:
				return;
			case 1:
				swed.WriteBytes(moduleBase, 11451750, "83 F8 08");
				num2 = 4;
				break;
			}
		}
	}

	private void lF9zQhOwd(bool P_0)
	{
		int num = 1;
		List<byte> list = default(List<byte>);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 3:
					mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.headshootOffset, EoItZlSSw1.headshootAllocatedMemory, 6, list.ToArray());
					num2 = 5;
					continue;
				case 9:
					break;
				case 5:
					return;
				case 6:
					mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.headshootOffset, EoItZlSSw1.originalheadshoot, EoItZlSSw1.originalheadshoot.Length);
					num2 = 2;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_591663eb960647849705680e1167284d == 0)
					{
						num2 = 2;
					}
					continue;
				case 4:
					EoItZlSSw1.originalheadshoot = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.headshootOffset, 6);
					num2 = 5;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c8f8739884c44db9a565300ca2e41f9a == 0)
					{
						num2 = 7;
					}
					continue;
				default:
					if (EoItZlSSw1.originalheadshoot != null)
					{
						num2 = 8;
						continue;
					}
					goto case 4;
				case 1:
					if (!P_0)
					{
						if (EoItZlSSw1.originalheadshoot == null)
						{
							return;
						}
						num2 = 6;
					}
					else
					{
						num2 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_591663eb960647849705680e1167284d == 0)
						{
							num2 = 0;
						}
					}
					continue;
				case 2:
					return;
				case 7:
				case 8:
					list = new List<byte> { 199, 68, 131, 48, 154, 153, 25, 63 };
					num2 = 9;
					continue;
				}
				break;
			}
			list.AddRange(new byte[6] { 243, 15, 16, 68, 131, 48 });
			num = 3;
		}
	}

	private void CYSfsrl3I6(bool P_0)
	{
		int num = 5;
		List<byte> list = default(List<byte>);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					return;
				case 10:
					list.AddRange(new byte[6] { 139, 145, 156, 3, 0, 0 });
					num2 = 2;
					continue;
				case 1:
					return;
				case 6:
					return;
				case 5:
					if (P_0)
					{
						num2 = 4;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0de0760df32d463abd6bd6a251af08d2 == 0)
						{
							num2 = 2;
						}
						continue;
					}
					if (EoItZlSSw1.originaldisconnect == null)
					{
						num2 = 6;
						continue;
					}
					goto case 7;
				case 8:
					break;
				case 2:
					mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.disconnectOffset, EoItZlSSw1.disconnectAllocatedMemory, 6, list.ToArray());
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c886a5a353bc4e0ba9b37714fcb447e8 == 0)
					{
						num2 = 0;
					}
					continue;
				case 3:
				case 9:
					list = new List<byte> { 199, 129, 156, 3, 0, 0, 0, 0, 80, 175 };
					num2 = 10;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9f77d0cdac924c71bb87e44605eac897 != 0)
					{
						num2 = 7;
					}
					continue;
				case 4:
					if (EoItZlSSw1.originaldisconnect != null)
					{
						num2 = 3;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_14de74af21604d8eb10ae37092fdc6ad != 0)
						{
							num2 = 0;
						}
						continue;
					}
					break;
				case 7:
					mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.disconnectOffset, EoItZlSSw1.originaldisconnect, EoItZlSSw1.originaldisconnect.Length);
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_143c9682809f487eb0d6010dd058cfa7 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
					return;
				}
				break;
			}
			EoItZlSSw1.originaldisconnect = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.disconnectOffset, 6);
			num = 9;
		}
	}

	private void ycoffkjG1P(bool P_0)
	{
		int num = 1;
		int num2 = num;
		List<byte> list = default(List<byte>);
		while (true)
		{
			switch (num2)
			{
			case 2:
				list = new List<byte>();
				num2 = 4;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7eddfa1ec484494da162e2121238503e == 0)
				{
					num2 = 4;
				}
				break;
			case 5:
				return;
			case 8:
				return;
			case 9:
				return;
			default:
				if (EoItZlSSw1.originalskip == null)
				{
					num2 = 5;
					break;
				}
				goto case 6;
			case 6:
				mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.skipOffset, EoItZlSSw1.originalskip, EoItZlSSw1.originalskip.Length);
				num2 = 8;
				break;
			case 4:
				mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.skipOffset, EoItZlSSw1.skipAllocatedMemory, 6, list.ToArray());
				num2 = 3;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a2711e675754f18be52b2a28f14ddd2 == 0)
				{
					num2 = 9;
				}
				break;
			case 7:
				if (EoItZlSSw1.originalskip == null)
				{
					num2 = 3;
					break;
				}
				goto case 2;
			case 1:
				if (!P_0)
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b01146c1d1054c13a53225ec9e6f5f8a == 0)
					{
						num2 = 0;
					}
					break;
				}
				goto case 7;
			case 3:
				EoItZlSSw1.originalskip = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.skipOffset, 6);
				num2 = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_be6269c949cf468fa5c3b7df441a9f3e != 0)
				{
					num2 = 2;
				}
				break;
			}
		}
	}

	private void NjwftdUl6V(bool P_0)
	{
		int num = 4;
		int num2 = num;
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			case 2:
				return;
			case 5:
				c0Ftgtl3j1.WriteBytes(moduleBase, 8324930, "E8 D9 68 01 00");
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_dba8c9565d9546968f6de807a802b620 != 0)
				{
					num2 = 1;
				}
				break;
			case 3:
				if (!P_0)
				{
					num2 = 5;
					break;
				}
				goto default;
			default:
				c0Ftgtl3j1.WriteBytes(moduleBase, 8324930, "90 90 90 90 90");
				num2 = 2;
				break;
			case 4:
				moduleBase = c0Ftgtl3j1.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 3;
				break;
			case 1:
				return;
			}
		}
	}

	private void pL9fa6FPPv(bool P_0)
	{
		int num = 2;
		int num2 = num;
		List<byte> list = default(List<byte>);
		while (true)
		{
			switch (num2)
			{
			case 4:
				list.AddRange(new byte[5] { 72, 139, 76, 36, 32 });
				num2 = 8;
				break;
			case 6:
				return;
			case 8:
				mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.unlookOffset, EoItZlSSw1.unlookAllocatedMemory, 5, list.ToArray());
				num2 = 9;
				break;
			case 5:
				list = new List<byte> { 184, 1, 0, 0, 0 };
				num2 = 4;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1c4b1faa05084a6bbb8af95f0af3eede != 0)
				{
					num2 = 2;
				}
				break;
			case 2:
				if (!P_0)
				{
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1c4b1faa05084a6bbb8af95f0af3eede == 0)
					{
						num2 = 1;
					}
					break;
				}
				goto case 7;
			default:
				mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.unlookOffset, EoItZlSSw1.originalunlook, EoItZlSSw1.originalunlook.Length);
				num2 = 6;
				break;
			case 7:
				if (EoItZlSSw1.originalunlook == null)
				{
					num2 = 3;
					break;
				}
				goto case 5;
			case 3:
				EoItZlSSw1.originalunlook = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.unlookOffset, 5);
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6760a86784b1479896cd71db59f64fa8 != 0)
				{
					num2 = 5;
				}
				break;
			case 9:
				return;
			case 1:
				if (EoItZlSSw1.originalunlook == null)
				{
					return;
				}
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a853baae1c7484abd9948806b6d70cd != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	private void CsWfEgmvw1(bool P_0)
	{
		int num = 5;
		List<byte> list = default(List<byte>);
		List<byte> list2 = default(List<byte>);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 1:
					mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.amo1Offset, EoItZlSSw1.amo1AllocatedMemory, 10, list.ToArray());
					num2 = 7;
					continue;
				case 5:
					if (!P_0)
					{
						num2 = 4;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67964ca2efc248ef84d7a9c4e2ea45d2 == 0)
						{
							num2 = 1;
						}
						continue;
					}
					goto case 12;
				case 11:
					list = new List<byte> { 184, 84, 13, 40, 72 };
					num2 = 3;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a853baae1c7484abd9948806b6d70cd == 0)
					{
						num2 = 10;
					}
					continue;
				case 14:
					mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.amo1Offset, EoItZlSSw1.originalamo1, EoItZlSSw1.originalamo1.Length);
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_087eb8881f03439693e3c8e38f24e8fb == 0)
					{
						num2 = 0;
					}
					continue;
				case 10:
					list.AddRange(new byte[2] { 137, 1 });
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3c7f5a383944b7ea173a90ece22bb55 == 0)
					{
						num2 = 1;
					}
					continue;
				case 15:
					return;
				default:
					mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.amo2Offset, EoItZlSSw1.originalamo2, EoItZlSSw1.originalamo2.Length);
					num2 = 17;
					continue;
				case 8:
					mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.amo2Offset, EoItZlSSw1.amo2AllocatedMemory, 6, list2.ToArray());
					num2 = 13;
					continue;
				case 12:
					if (EoItZlSSw1.originalamo1 == null)
					{
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_135f8c702b584f8996ec4c33d3a7771a != 0)
						{
							num2 = 2;
						}
						continue;
					}
					goto case 11;
				case 7:
					list2 = new List<byte> { 199, 65, 104, 84, 254, 239, 42 };
					num2 = 9;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_15fe72c5fea948b488c94344a7d01f17 != 0)
					{
						num2 = 1;
					}
					continue;
				case 2:
					if (EoItZlSSw1.originalamo2 == null)
					{
						num2 = 6;
						continue;
					}
					goto case 11;
				case 17:
					return;
				case 16:
					if (EoItZlSSw1.originalamo2 == null)
					{
						return;
					}
					num2 = 14;
					continue;
				case 3:
					break;
				case 9:
					list2.AddRange(new byte[3] { 139, 65, 104 });
					num2 = 8;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_af83f312b9054e0d833919d5501a2b93 != 0)
					{
						num2 = 6;
					}
					continue;
				case 13:
					return;
				case 4:
					if (EoItZlSSw1.originalamo1 == null)
					{
						num2 = 15;
						continue;
					}
					goto case 16;
				case 6:
					EoItZlSSw1.originalamo1 = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.amo1Offset, 10);
					num2 = 3;
					continue;
				}
				break;
			}
			EoItZlSSw1.originalamo2 = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.amo2Offset, 6);
			num = 11;
		}
	}

	private void ETJfPwksLt(bool P_0)
	{
		int num = 5;
		int num2 = num;
		List<byte> list = default(List<byte>);
		while (true)
		{
			switch (num2)
			{
			case 8:
				return;
			case 10:
				return;
			case 3:
				list = new List<byte> { 199, 128, 200, 1, 0, 0, 15, 0, 0, 0 };
				num2 = 9;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b663a81713804952a6281ee599436bb0 == 0)
				{
					num2 = 3;
				}
				break;
			case 9:
				list.AddRange(new byte[6] { 139, 128, 200, 1, 0, 0 });
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_918836741b4b44229ad05976970c7945 == 0)
				{
					num2 = 1;
				}
				break;
			default:
				EoItZlSSw1.originalmoreamo = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.moreamoOffset, 6);
				num2 = 3;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_edd7d3cca84a471d9ea1bfea068080ab != 0)
				{
					num2 = 1;
				}
				break;
			case 1:
				mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.moreamoOffset, EoItZlSSw1.moreamoAllocatedMemory, 6, list.ToArray());
				num2 = 4;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_97d201b0242b43bb89607a8a625222ba == 0)
				{
					num2 = 7;
				}
				break;
			case 7:
				return;
			case 4:
				if (EoItZlSSw1.originalmoreamo == null)
				{
					num2 = 8;
					break;
				}
				goto case 2;
			case 6:
				if (EoItZlSSw1.originalmoreamo == null)
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7de0670816434470ab2b4aeb995ffaa1 != 0)
					{
						num2 = 0;
					}
					break;
				}
				goto case 3;
			case 2:
				mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.moreamoOffset, EoItZlSSw1.originalmoreamo, EoItZlSSw1.originalmoreamo.Length);
				num2 = 10;
				break;
			case 5:
				if (!P_0)
				{
					num2 = 4;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_135f8c702b584f8996ec4c33d3a7771a == 0)
					{
						num2 = 4;
					}
					break;
				}
				goto case 6;
			}
		}
	}

	private void WpWfqXedG7(bool P_0)
	{
		int num = 1;
		int num2 = num;
		_003C_003Ec__DisplayClass202_0 _003C_003Ec__DisplayClass202_ = default(_003C_003Ec__DisplayClass202_0);
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			case 7:
				return;
			case 6:
				Task.Run(_003C_003Ec__DisplayClass202_.kH5Ebjpjxo, _003C_003Ec__DisplayClass202_.lj1E7xXuV8);
				num2 = 7;
				break;
			case 5:
				_003C_003Ec__DisplayClass202_.lj1E7xXuV8 = P7CaovHBDr.Token;
				num2 = 8;
				break;
			case 3:
				P7CaovHBDr.Cancel();
				num2 = 9;
				break;
			case 4:
				_003C_003Ec__DisplayClass202_.PtREMMVE4S = _003C_003Ec__DisplayClass202_.d6XEiftYcs.ReadPointer(moduleBase, 30385848, 1792, 0, 1216, 8);
				num2 = 6;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_85732b8b868c44269fb0c9dc145c2669 == 0)
				{
					num2 = 6;
				}
				break;
			case 9:
				return;
			case 10:
				if (FbytN0HJwY)
				{
					P7CaovHBDr = new CancellationTokenSource();
					num2 = 5;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e9b87a016e54415bef9e838e0cb1a41 == 0)
					{
						num2 = 2;
					}
				}
				else
				{
					num2 = 3;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_69e3175474ef4938ac8cff7e673b5f65 == 0)
					{
						num2 = 2;
					}
				}
				break;
			case 8:
				_003C_003Ec__DisplayClass202_.d6XEiftYcs = new Swed("WindowsEntryPoint.Windows_W10");
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bb1f5d25e2e94368bb8e62432e707b1b != 0)
				{
					num2 = 2;
				}
				break;
			case 2:
				moduleBase = _003C_003Ec__DisplayClass202_.d6XEiftYcs.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 4;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bb1f5d25e2e94368bb8e62432e707b1b == 0)
				{
					num2 = 4;
				}
				break;
			default:
				_003C_003Ec__DisplayClass202_.EFYElFwP72 = this;
				num2 = 10;
				break;
			case 1:
				_003C_003Ec__DisplayClass202_ = new _003C_003Ec__DisplayClass202_0();
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6565c4ac9b56433ca46d113e407c860f != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	private void DHVfmvgTuM(bool P_0)
	{
		int num = 6;
		List<byte> list = default(List<byte>);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 7:
					mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.vipOffset, EoItZlSSw1.vip10AllocatedMemory, 11, list.ToArray());
					num2 = 9;
					continue;
				case 8:
					EoItZlSSw1.originalvip = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.vipOffset, 11);
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_591663eb960647849705680e1167284d == 0)
					{
						num2 = 1;
					}
					continue;
				default:
					list.AddRange(new byte[3] { 68, 1, 55 });
					num2 = 11;
					continue;
				case 6:
					if (!P_0)
					{
						num2 = 5;
						continue;
					}
					goto case 2;
				case 1:
					list = new List<byte> { 72, 255, 199 };
					num2 = 10;
					continue;
				case 10:
					list.AddRange(new byte[3] { 72, 137, 63 });
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2c698a80b9ce41a19c5bd918b473ff90 == 0)
					{
						num2 = 0;
					}
					continue;
				case 2:
					if (EoItZlSSw1.originalvip == null)
					{
						num2 = 8;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6bf2fa6966d6445cbe187722c8cc872b == 0)
						{
							num2 = 4;
						}
						continue;
					}
					goto case 1;
				case 9:
					return;
				case 5:
					if (EoItZlSSw1.originalvip != null)
					{
						num2 = 4;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9602097f8c35479d8f4dea4ed51e1c55 != 0)
						{
							num2 = 2;
						}
						continue;
					}
					return;
				case 11:
					break;
				case 3:
					return;
				case 4:
					mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.vipOffset, EoItZlSSw1.originalvip, EoItZlSSw1.originalvip.Length);
					num2 = 3;
					continue;
				}
				break;
			}
			list.AddRange(new byte[8] { 15, 182, 132, 36, 176, 0, 0, 0 });
			num = 7;
		}
	}

	private void fF0fBKHVdh(bool P_0)
	{
		int num = 1;
		int num2 = num;
		List<byte> list = default(List<byte>);
		while (true)
		{
			switch (num2)
			{
			case 9:
				mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.endmissionOffset, EoItZlSSw1.endmissionAllocatedMemory, 5, list.ToArray());
				num2 = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_14de74af21604d8eb10ae37092fdc6ad == 0)
				{
					num2 = 4;
				}
				continue;
			case 3:
				mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.endmissionOffset, EoItZlSSw1.originalendmission, EoItZlSSw1.originalendmission.Length);
				num2 = 6;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5f75f286e5d64f00a24416df386ab78e == 0)
				{
					num2 = 6;
				}
				continue;
			case 5:
				if (EoItZlSSw1.originalendmission != null)
				{
					num2 = 2;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2485be6d3bbf4f4cabb119e9092a7d56 != 0)
					{
						num2 = 2;
					}
					continue;
				}
				goto case 8;
			case 4:
				return;
			case 6:
				return;
			case 8:
				EoItZlSSw1.originalendmission = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.endmissionOffset, 5);
				num2 = 7;
				continue;
			case 2:
			case 7:
				list = new List<byte> { 199, 64, 40, 0, 0, 0, 0 };
				num2 = 9;
				continue;
			case 1:
				if (!P_0)
				{
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_105154cf179944479c7eea999dc17879 == 0)
					{
						num2 = 0;
					}
					continue;
				}
				goto case 5;
			}
			if (EoItZlSSw1.originalendmission != null)
			{
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_137976e1a71e403fa8dbd2cf144303bb == 0)
				{
					num2 = 3;
				}
				continue;
			}
			return;
		}
	}

	private void W0XfgWWjxi(bool P_0)
	{
		int num = 8;
		List<byte> list = default(List<byte>);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					return;
				case 5:
					mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.battalpassOffset, EoItZlSSw1.originalbattalpass, EoItZlSSw1.originalbattalpass.Length);
					num2 = 2;
					continue;
				case 3:
				case 9:
					break;
				case 1:
					EoItZlSSw1.originalbattalpass = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.battalpassOffset, 7);
					num2 = 9;
					continue;
				case 4:
					mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.battalpassOffset, EoItZlSSw1.battalpassAllocatedMemory, 7, list.ToArray());
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_dba8c9565d9546968f6de807a802b620 != 0)
					{
						num2 = 0;
					}
					continue;
				case 8:
					if (!P_0)
					{
						num2 = 7;
						continue;
					}
					goto case 6;
				case 6:
					if (EoItZlSSw1.originalbattalpass != null)
					{
						num2 = 3;
						continue;
					}
					goto case 1;
				case 2:
					return;
				case 0:
					return;
				case 7:
					if (EoItZlSSw1.originalbattalpass == null)
					{
						return;
					}
					num2 = 5;
					continue;
				}
				break;
			}
			list = new List<byte> { 199, 67, 52, 116, 20, 126, 0 };
			num = 4;
		}
	}

	private void RqAfZOcqhX(bool P_0)
	{
		int num = 9;
		List<byte> list = default(List<byte>);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.crditOffset, EoItZlSSw1.crditAllocatedMemory, 7, list.ToArray());
					num2 = 4;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3c7f5a383944b7ea173a90ece22bb55 == 0)
					{
						num2 = 2;
					}
					break;
				case 4:
					return;
				case 2:
					list.AddRange(new byte[2] { 139, 194 });
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2c698a80b9ce41a19c5bd918b473ff90 != 0)
					{
						num2 = 1;
					}
					break;
				case 9:
					if (P_0)
					{
						goto end_IL_0012;
					}
					if (EoItZlSSw1.originalcrdit == null)
					{
						num2 = 6;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_105154cf179944479c7eea999dc17879 != 0)
						{
							num2 = 0;
						}
						break;
					}
					goto case 7;
				case 3:
					list = new List<byte> { 186, 128, 150, 152, 0 };
					num2 = 2;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e7980496027c409c82bab99792284b7a != 0)
					{
						num2 = 2;
					}
					break;
				case 8:
					if (EoItZlSSw1.originalcrdit == null)
					{
						num2 = 10;
						break;
					}
					goto case 3;
				case 10:
					EoItZlSSw1.originalcrdit = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.crditOffset, 7);
					num2 = 3;
					break;
				case 7:
					mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.crditOffset, EoItZlSSw1.originalcrdit, EoItZlSSw1.originalcrdit.Length);
					num2 = 5;
					break;
				case 6:
					return;
				case 1:
					list.AddRange(new byte[5] { 72, 139, 76, 36, 32 });
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_935d6d0c6492448e8af00a5f54e3f7b8 != 0)
					{
						num2 = 0;
					}
					break;
				case 5:
					return;
				}
				continue;
				end_IL_0012:
				break;
			}
			num = 8;
		}
	}

	private void PHPfG32JyT(bool P_0)
	{
		int num = 11;
		_003C_003Ec__DisplayClass208_0 _003C_003Ec__DisplayClass208_ = default(_003C_003Ec__DisplayClass208_0);
		nint moduleBase = default(nint);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 10:
					if (!P_0)
					{
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5f75f286e5d64f00a24416df386ab78e == 0)
						{
							num2 = 5;
						}
						continue;
					}
					R4MaA3eDqZ = new CancellationTokenSource();
					num2 = 9;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_613befdaf16149769c28c79360f2cb6c == 0)
					{
						num2 = 0;
					}
					continue;
				case 4:
					R4MaA3eDqZ = null;
					num2 = 13;
					continue;
				case 2:
					_003C_003Ec__DisplayClass208_.ICpEuVNCHQ = new Swed("WindowsEntryPoint.Windows_W10");
					num2 = 8;
					continue;
				case 6:
					Task.Run(_003C_003Ec__DisplayClass208_.j9cE8yTbGb, _003C_003Ec__DisplayClass208_.mepEWqVJMd);
					num2 = 3;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e0e457142314fb9997905988dca85eb != 0)
					{
						num2 = 14;
					}
					continue;
				case 8:
					moduleBase = _003C_003Ec__DisplayClass208_.ICpEuVNCHQ.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b01146c1d1054c13a53225ec9e6f5f8a == 0)
					{
						num2 = 0;
					}
					continue;
				case 1:
					R4MaA3eDqZ.Dispose();
					num2 = 4;
					continue;
				case 13:
				{
					Swed swed = new Swed("WindowsEntryPoint.Windows_W10");
					nint moduleBase2 = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
					nint num3 = swed.ReadPointer(moduleBase2, 30357768, 80);
					swed.WriteUInt(num3, 616, 927416039u);
					num2 = 3;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_38e2700310094090b4161ded7a78219d != 0)
					{
						num2 = 1;
					}
					continue;
				}
				case 12:
					_003C_003Ec__DisplayClass208_.YtPE6wo5I2 = new uint[240]
					{
						0u, 744u, 3720u, 3968u, 9176u, 12896u, 13392u, 13888u, 19096u, 20584u,
						23312u, 29512u, 33480u, 35712u, 38192u, 39680u, 40176u, 41912u, 46872u, 50096u,
						52576u, 56792u, 61256u, 62248u, 64976u, 65968u, 66960u, 68696u, 69192u, 69440u,
						70680u, 70928u, 71424u, 73160u, 73904u, 81344u, 82336u, 83824u, 84816u, 86800u,
						88040u, 89280u, 90024u, 91016u, 92256u, 93000u, 96224u, 97960u, 100936u, 101432u,
						101680u, 102920u, 103664u, 104160u, 104904u, 105152u, 106144u, 109864u, 110112u, 117552u,
						122512u, 126480u, 128464u, 129208u, 138136u, 146568u, 148304u, 152768u, 154752u, 156736u,
						157976u, 159712u, 160456u, 161200u, 163432u, 164176u, 167648u, 167896u, 168144u, 168392u,
						168640u, 169880u, 172608u, 172856u, 174592u, 177072u, 177816u, 178312u, 181288u, 181784u,
						186496u, 187984u, 188480u, 194184u, 194928u, 195424u, 200384u, 201624u, 203112u, 206088u,
						208320u, 208816u, 210056u, 213032u, 216256u, 219480u, 220472u, 224192u, 224688u, 231880u,
						237336u, 237584u, 83328u, 163808u, 163928u, 10168u, 11904u, 14880u, 15128u, 16864u,
						20088u, 21080u, 28768u, 29760u, 31496u, 31992u, 34968u, 38440u, 38936u, 39184u,
						39432u, 42160u, 45384u, 47120u, 49352u, 51584u, 51832u, 52328u, 58280u, 62000u,
						63984u, 67272u, 67464u, 71896u, 73408u, 74152u, 74400u, 74648u, 76632u, 77872u,
						79112u, 82832u, 85312u, 88536u, 89784u, 91152u, 92032u, 92272u, 95808u, 99824u,
						100072u, 101560u, 110536u, 111864u, 113504u, 129008u, 127000u, 126008u, 116216u, 117208u,
						117952u, 121202u, 122176u, 129256u, 129504u, 130120u, 137792u, 139280u, 139408u, 144040u,
						146776u, 151264u, 153848u, 154344u, 155088u, 156080u, 157320u, 157568u, 158560u, 161536u,
						161800u, 162544u, 163280u, 165264u, 165760u, 166504u, 167248u, 170720u, 171712u, 172456u,
						173944u, 175568u, 176312u, 176560u, 176808u, 181072u, 182064u, 184384u, 184880u, 185376u,
						186864u, 187112u, 191064u, 191312u, 192440u, 192688u, 193184u, 196408u, 196656u, 202392u,
						203232u, 203728u, 205224u, 207944u, 208944u, 209672u, 210664u, 212136u, 213128u, 213624u,
						214368u, 215360u, 218360u, 220272u, 222176u, 224896u, 225392u, 229024u, 231488u, 233968u
					};
					num2 = 6;
					continue;
				default:
					_003C_003Ec__DisplayClass208_.MygEVB0UOy = _003C_003Ec__DisplayClass208_.ICpEuVNCHQ.ReadPointer(moduleBase, 30357768, 80);
					num2 = 12;
					continue;
				case 11:
					_003C_003Ec__DisplayClass208_ = new _003C_003Ec__DisplayClass208_0();
					num2 = 4;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_85732b8b868c44269fb0c9dc145c2669 == 0)
					{
						num2 = 10;
					}
					continue;
				case 14:
					return;
				case 9:
					break;
				case 3:
					return;
				case 7:
					R4MaA3eDqZ.Cancel();
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_105154cf179944479c7eea999dc17879 != 0)
					{
						num2 = 1;
					}
					continue;
				case 5:
					if (R4MaA3eDqZ != null)
					{
						num2 = 0;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e9b87a016e54415bef9e838e0cb1a41 != 0)
						{
							num2 = 7;
						}
						continue;
					}
					goto case 13;
				}
				break;
			}
			_003C_003Ec__DisplayClass208_.mepEWqVJMd = R4MaA3eDqZ.Token;
			num = 2;
		}
	}

	private void NESfXslLSK(bool P_0)
	{
		int num = 7;
		List<byte> list = default(List<byte>);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 7:
					if (!P_0)
					{
						num2 = 6;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0e9b87a016e54415bef9e838e0cb1a41 == 0)
						{
							num2 = 0;
						}
						break;
					}
					goto default;
				case 2:
					mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.TotalGrenadekillsOffset, EoItZlSSw1.originalTotalGrenadekills, EoItZlSSw1.originalTotalGrenadekills.Length);
					num2 = 9;
					break;
				case 1:
				case 10:
					list = new List<byte> { 199, 6, 255, 224, 245, 5 };
					num2 = 5;
					break;
				case 3:
					return;
				case 6:
					if (EoItZlSSw1.originalTotalGrenadekills == null)
					{
						return;
					}
					goto end_IL_0012;
				case 4:
					mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.TotalGrenadekillsOffset, EoItZlSSw1.TotalGrenadekillsAllocatedMemory, 5, list.ToArray());
					num2 = 2;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3fdb9e223e3547b3ae833afbe35dac63 != 0)
					{
						num2 = 3;
					}
					break;
				case 8:
					EoItZlSSw1.originalTotalGrenadekills = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.TotalGrenadekillsOffset, 5);
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_edd7d3cca84a471d9ea1bfea068080ab == 0)
					{
						num2 = 10;
					}
					break;
				case 5:
					list.AddRange(new byte[3] { 73, 139, 206 });
					num2 = 4;
					break;
				case 9:
					return;
				default:
					if (EoItZlSSw1.originalTotalGrenadekills != null)
					{
						num2 = 1;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_344c425bfc554ea388b617d7c3cde033 != 0)
						{
							num2 = 1;
						}
						break;
					}
					goto case 8;
				}
				continue;
				end_IL_0012:
				break;
			}
			num = 2;
		}
	}

	private void Lp8fhJ83Os(bool P_0)
	{
		int num = 6;
		int num2 = num;
		List<byte> list = default(List<byte>);
		while (true)
		{
			switch (num2)
			{
			case 6:
				if (P_0)
				{
					num2 = 5;
					break;
				}
				if (EoItZlSSw1.originalHeadshoots == null)
				{
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7de0670816434470ab2b4aeb995ffaa1 == 0)
					{
						num2 = 1;
					}
					break;
				}
				goto case 4;
			default:
				list.AddRange(new byte[3] { 73, 139, 206 });
				num2 = 2;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_69e3175474ef4938ac8cff7e673b5f65 == 0)
				{
					num2 = 2;
				}
				break;
			case 1:
				return;
			case 8:
				return;
			case 2:
				mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.HeadshootsOffset, EoItZlSSw1.HeadshootsAllocatedMemory, 5, list.ToArray());
				num2 = 3;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_087eb8881f03439693e3c8e38f24e8fb == 0)
				{
					num2 = 3;
				}
				break;
			case 3:
				return;
			case 5:
				if (EoItZlSSw1.originalHeadshoots == null)
				{
					num2 = 7;
					break;
				}
				goto case 9;
			case 9:
				list = new List<byte> { 199, 6, 255, 224, 245, 5 };
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57f90b24cbf34e718bd7370c78cef7a4 == 0)
				{
					num2 = 0;
				}
				break;
			case 4:
				mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.HeadshootsOffset, EoItZlSSw1.originalHeadshoots, EoItZlSSw1.originalHeadshoots.Length);
				num2 = 8;
				break;
			case 7:
				EoItZlSSw1.originalHeadshoots = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.HeadshootsOffset, 5);
				num2 = 9;
				break;
			}
		}
	}

	private void cAqfeV0n2U(bool P_0)
	{
		int num = 6;
		int num2 = num;
		nint moduleBase = default(nint);
		Swed swed = default(Swed);
		while (true)
		{
			switch (num2)
			{
			case 5:
				moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7f39313f72544f0990f36203cf301b6d == 0)
				{
					num2 = 0;
				}
				break;
			case 1:
				return;
			case 2:
				swed.WriteBytes(moduleBase, 5805288, "44 38 B0 44 01 00 00");
				num2 = 4;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5b25b3850c244a53aef57ffee988fed5 == 0)
				{
					num2 = 4;
				}
				break;
			case 3:
				swed.Nop(moduleBase, 5805288, 7);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b663a81713804952a6281ee599436bb0 != 0)
				{
					num2 = 1;
				}
				break;
			case 6:
				swed = new Swed("WindowsEntryPoint.Windows_W10");
				num2 = 5;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_14de74af21604d8eb10ae37092fdc6ad != 0)
				{
					num2 = 2;
				}
				break;
			default:
				if (!P_0)
				{
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9602097f8c35479d8f4dea4ed51e1c55 == 0)
					{
						num2 = 2;
					}
					break;
				}
				goto case 3;
			case 4:
				return;
			}
		}
	}

	private void L3bfxueRwm(bool P_0)
	{
		int num = 6;
		Swed swed = default(Swed);
		nint moduleBase = default(nint);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 1:
					return;
				case 3:
					swed.WriteBytes(moduleBase, 11585000, "0F 2F C1");
					num2 = 4;
					continue;
				case 2:
					swed.WriteBytes(moduleBase, 11585000, "90 90 90");
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bf529b501cd94060bab6d165b3cbe881 == 0)
					{
						num2 = 0;
					}
					continue;
				case 5:
					moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_14de74af21604d8eb10ae37092fdc6ad != 0)
					{
						num2 = 0;
					}
					continue;
				case 6:
					break;
				case 4:
					return;
				default:
					if (!P_0)
					{
						num2 = 3;
						continue;
					}
					goto case 2;
				}
				break;
			}
			swed = new Swed("WindowsEntryPoint.Windows_W10");
			num = 5;
		}
	}

	private void L0RfCIBHSh(bool P_0)
	{
		int num = 3;
		int num2 = num;
		Swed swed = default(Swed);
		nint moduleBase = default(nint);
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				if (P_0)
				{
					num2 = 4;
					break;
				}
				swed.WriteBytes(moduleBase, 3750649, "80 B9 D4 00 00 00 00");
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_dd51e8d1eebc46daae26b15388213ffc != 0)
				{
					num2 = 0;
				}
				break;
			case 5:
				return;
			case 3:
				swed = new Swed("WindowsEntryPoint.Windows_W10");
				num2 = 2;
				break;
			case 4:
				swed.WriteBytes(moduleBase, 3750649, "C6 81 D4 00 00 00 00");
				num2 = 5;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7e1daa14dabf4da0b485395e462a1ebd == 0)
				{
					num2 = 2;
				}
				break;
			case 2:
				moduleBase = swed.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9330357eb1a040ada361768dd00ca223 == 0)
				{
					num2 = 1;
				}
				break;
			}
		}
	}

	private void CRyf4AlURb(bool P_0)
	{
		int num = 7;
		_003C_003Ec__DisplayClass215_0 _003C_003Ec__DisplayClass215_ = default(_003C_003Ec__DisplayClass215_0);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 10:
					if (P_0)
					{
						num2 = 9;
						continue;
					}
					goto case 8;
				default:
					_003C_003Ec__DisplayClass215_.TqWEJO8adO = new Swed("WindowsEntryPoint.Windows_W10");
					num2 = 5;
					continue;
				case 2:
					Task.Run(_003C_003Ec__DisplayClass215_.krOEp7GnRg, _003C_003Ec__DisplayClass215_.R0qEkDCaEE);
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6bf2fa6966d6445cbe187722c8cc872b == 0)
					{
						num2 = 0;
					}
					continue;
				case 3:
					return;
				case 9:
					G1Lapgnlyo = new CancellationTokenSource();
					num2 = 4;
					continue;
				case 6:
					break;
				case 8:
					G1Lapgnlyo.Cancel();
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_918836741b4b44229ad05976970c7945 == 0)
					{
						num2 = 3;
					}
					continue;
				case 5:
					_003C_003Ec__DisplayClass215_.zZEENcRTM6 = _003C_003Ec__DisplayClass215_.TqWEJO8adO.GetModuleBase("WindowsEntryPoint.Windows_W10.exe");
					num2 = 2;
					continue;
				case 4:
					_003C_003Ec__DisplayClass215_.R0qEkDCaEE = G1Lapgnlyo.Token;
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_44043613aa264975a024a0108e975714 != 0)
					{
						num2 = 0;
					}
					continue;
				case 1:
					return;
				case 7:
					_003C_003Ec__DisplayClass215_ = new _003C_003Ec__DisplayClass215_0();
					num2 = 6;
					continue;
				}
				break;
			}
			_003C_003Ec__DisplayClass215_.GbAEF1txap = this;
			num = 10;
		}
	}

	private void fCCfypApnl(bool P_0)
	{
		int num = 3;
		_003C_003Ec__DisplayClass216_0 _003C_003Ec__DisplayClass216_ = default(_003C_003Ec__DisplayClass216_0);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					return;
				case 1:
					if (!_003C_003Ec__DisplayClass216_.KE6Par6e2c)
					{
						num2 = 5;
						continue;
					}
					Task.Run((Action)_003C_003Ec__DisplayClass216_.jJ1PfieTiV);
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_be6269c949cf468fa5c3b7df441a9f3e == 0)
					{
						num2 = 0;
					}
					continue;
				case 2:
					_003C_003Ec__DisplayClass216_.LDrPtXuwLp = this;
					num2 = 4;
					continue;
				case 0:
					return;
				case 5:
					return;
				case 3:
					break;
				case 4:
					_003C_003Ec__DisplayClass216_.KE6Par6e2c = P_0;
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2485be6d3bbf4f4cabb119e9092a7d56 == 0)
					{
						num2 = 1;
					}
					continue;
				}
				break;
			}
			_003C_003Ec__DisplayClass216_ = new _003C_003Ec__DisplayClass216_0();
			num = 2;
		}
	}

	private void YDjf0gPAPB(bool P_0)
	{
		int num = 10;
		int num2 = num;
		List<byte> list = default(List<byte>);
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 10:
				if (P_0)
				{
					num2 = 9;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d5e5ca4998b845e684de47988a4c0387 != 0)
					{
						num2 = 6;
					}
					continue;
				}
				if (EoItZlSSw1.originaltime != null)
				{
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7de0670816434470ab2b4aeb995ffaa1 != 0)
					{
						num2 = 1;
					}
					continue;
				}
				return;
			case 1:
				mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.timeOffset, EoItZlSSw1.originaltime, EoItZlSSw1.originaltime.Length);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3030868c1ad5437f9df20c13eee9d2ed == 0)
				{
					num2 = 0;
				}
				continue;
			case 5:
				return;
			case 3:
				list.AddRange(new byte[2] { 137, 3 });
				num2 = 6;
				continue;
			case 9:
				if (EoItZlSSw1.originaltime == null)
				{
					num2 = 8;
					continue;
				}
				break;
			case 0:
				return;
			case 4:
				list.AddRange(new byte[5] { 184, 153, 153, 0, 0 });
				num2 = 2;
				continue;
			case 2:
				list.AddRange(new byte[6] { 105, 192, 16, 14, 0, 0 });
				num2 = 3;
				continue;
			case 6:
				mem.CodeInjection64Bit(EoItZlSSw1.module_handle + EoItZlSSw1.timeOffset, EoItZlSSw1.timeAllocatedMemory, 6, list.ToArray());
				num2 = 5;
				continue;
			case 8:
				EoItZlSSw1.originaltime = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.timeOffset, 9);
				num2 = 7;
				continue;
			case 7:
				break;
			}
			list = new List<byte>();
			num2 = 3;
			if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0ad16ac7138447ffb00cde4c97f222c3 != 0)
			{
				num2 = 4;
			}
		}
	}

	private void m3qf2wbRhW(bool P_0)
	{
		int num = 6;
		int num2 = num;
		List<byte> list = default(List<byte>);
		while (true)
		{
			switch (num2)
			{
			case 10:
				list.AddRange(new byte[6] { 15, 132, 138, 156, 64, 0 });
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57df97b2c6684a98b942858080c6765d == 0)
				{
					num2 = 0;
				}
				break;
			default:
				list.AddRange(new byte[3] { 15, 76, 194 });
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6e73af95b89e468dac846fac10dfe0c2 == 0)
				{
					num2 = 1;
				}
				break;
			case 8:
				list = new List<byte> { 186, 127, 150, 152, 0 };
				num2 = 10;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67964ca2efc248ef84d7a9c4e2ea45d2 != 0)
				{
					num2 = 10;
				}
				break;
			case 5:
				if (EoItZlSSw1.originalclamp == null)
				{
					num2 = 3;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c886a5a353bc4e0ba9b37714fcb447e8 == 0)
					{
						num2 = 0;
					}
					break;
				}
				goto case 8;
			case 4:
				mem.WriteBytes(EoItZlSSw1.module_handle + EoItZlSSw1.clampOffset, EoItZlSSw1.originalclamp, EoItZlSSw1.originalclamp.Length);
				num2 = 2;
				break;
			case 1:
				mem.CodeInjection32Bit(EoItZlSSw1.module_handle + EoItZlSSw1.clampOffset, EoItZlSSw1.clampAllocatedMemory, 7, list.ToArray());
				num2 = 9;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_60056cef461249c29a551b037de997be == 0)
				{
					num2 = 8;
				}
				break;
			case 9:
				return;
			case 3:
				EoItZlSSw1.originalclamp = mem.ReadBytes(EoItZlSSw1.module_handle + EoItZlSSw1.clampOffset, 7);
				num2 = 8;
				break;
			case 6:
				if (!P_0)
				{
					if (EoItZlSSw1.originalclamp == null)
					{
						num2 = 7;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_141415a2b4704c33afee8193a47e79e0 == 0)
						{
							num2 = 2;
						}
						break;
					}
					goto case 4;
				}
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_edd7d3cca84a471d9ea1bfea068080ab == 0)
				{
					num2 = 5;
				}
				break;
			case 2:
				return;
			case 7:
				return;
			}
		}
	}

	public static void Main(string[] P_0)
	{
		int num = 10;
		bool flag = default(bool);
		Mutex mutex = default(Mutex);
		Program program = default(Program);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 19:
					try
					{
						return;
					}
					finally
					{
						if (mutex != null)
						{
							int num5 = 0;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_07245b7d3dfb4424a13ebc481abd10bb != 0)
							{
								num5 = 0;
							}
							while (true)
							{
								switch (num5)
								{
								default:
									((IDisposable)mutex).Dispose();
									num5 = 0;
									if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67308b15e1984c64aadfd54385e57c11 == 0)
									{
										num5 = 1;
									}
									continue;
								case 1:
									break;
								}
								break;
							}
						}
					}
				case 11:
				case 16:
					if (Process.GetProcessesByName("WindowsEntryPoint.Windows_W10").Length == 0)
					{
						num2 = 4;
						continue;
					}
					goto default;
				case 22:
					program.muZQKEDCf();
					num2 = 11;
					continue;
				case 10:
					JmaeFScwX(JGchO20X9(), 0);
					num2 = 8;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c6df5de9c1bd490596ea98330335fbfb != 0)
					{
						num2 = 9;
					}
					continue;
				case 1:
				case 5:
					if (program.IsGameRunning())
					{
						num2 = 4;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_cdaf7ee276224ca1bd26c46c365855c7 == 0)
						{
							num2 = 13;
						}
						continue;
					}
					goto case 15;
				case 7:
					num = 12;
					break;
				case 2:
					program.EoItZlSSw1 = new Offcets();
					num2 = 6;
					continue;
				case 15:
					Environment.Exit(0);
					num2 = 17;
					continue;
				case 12:
					if (!BMPybkAfq())
					{
						num2 = 9;
						if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3030868c1ad5437f9df20c13eee9d2ed == 0)
						{
							num2 = 18;
						}
						continue;
					}
					goto case 25;
				default:
					program.c0Ftgtl3j1 = new Swed("WindowsEntryPoint.Windows_W10");
					num2 = 2;
					continue;
				case 4:
				case 14:
					Thread.Sleep(500);
					num = 16;
					break;
				case 24:
				case 26:
					Console.Title = "tcd_trainer";
					num2 = 5;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_15fe72c5fea948b488c94344a7d01f17 == 0)
					{
						num2 = 7;
					}
					continue;
				case 8:
				case 23:
					goto case 12;
				case 13:
				case 17:
					Thread.Sleep(1000);
					num2 = 4;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_85732b8b868c44269fb0c9dc145c2669 == 0)
					{
						num2 = 5;
					}
					continue;
				case 18:
					return;
				case 25:
					program = new Program();
					num2 = 2;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_edd7d3cca84a471d9ea1bfea068080ab == 0)
					{
						num2 = 22;
					}
					continue;
				case 20:
					mutex = new Mutex(true, "TCD_Trainer_Mutex", out flag);
					num2 = 14;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_38e2700310094090b4161ded7a78219d == 0)
					{
						num2 = 19;
					}
					continue;
				case 6:
					program.Start();
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9c49d48d4ff04768aa90a68162401b0b == 0)
					{
						num2 = 0;
					}
					continue;
				case 21:
					return;
				case 9:
					if (P_0 == null)
					{
						num2 = 3;
						continue;
					}
					goto case 27;
				case 27:
					if (false)
					{
						goto case 20;
					}
					goto case 3;
				case 3:
					{
						num = 26;
						break;
					}
					IL_04c2:
					num = 25;
					break;
				}
				break;
			}
		}
	}

	public Program()
	{
		KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
		aHytmOOE66 = new string[24]
		{
			"THEZAPPER", "k-v4l", "THEROASTER", "L1N4-588", "grinder", "THEENFORCER", "buckshot", "LSN-2SB", "bloodywhisperer", "JADESTONEWHISPERER",
			"vice", "DREADEYE", "r.c.f", "OR-HE", "VERRPOWER", "v.l.c", "THESTACKER", "n.a.z", "ruin", "cas$poll",
			"Hans&Gret", "dbs", "blom", "VRT-M"
		};
		K55tBPgboX = new InputSimulator();
		dJ5tGBvoSx = new Vector4(0f, 1f, 1f, 1f);
		EDZtX4nKgQ = new Vector4(0f, 1f, 1f, 1f);
		dK0thNNFGr = new Vector4(1f, 1f, 0f, 1f);
		kpEteqL4VV = new Vector4(1f, 0f, 1f, 1f);
		hFftxRLTI3 = new Vector4(0f, 1f, 0f, 1f);
		BqLtC5NUxK = 1f;
		ksxt4a3qTB = 185f;
		XFKtyLsRwS = 100;
		hWdt0fAtGk = 1f;
		vHjt2xTJ1s = 100;
		EKrtRpSPHk = -1;
		F0htL8f1GD = -1;
		wkXtKwEvDO = Array.Empty<string>();
		fVZtI7hO4r = true;
		f7DtDogkSN = true;
		dwJtvm3umY = true;
		MwAt80k1Dm = true;
		LKjt66ydxC = 2;
		ROSaM4A9no = new int[5] { 648, 672, 696, 720, 744 };
		PeMalj8PMo = new int[5] { 3672, 3696, 3720, 3744, 3768 };
		nqga7GUO4J = new int[5] { 792, 816, 840, 864, 888 };
		vcOa9aoPU1 = new int[5] { 1512, 1536, 1560, 1584, 1608 };
		h0xaSjZy2N = new int[5] { 1400, 1424, 1448, 1472, 1496 };
		LNOaIOnZd9 = new int[5] { 160, 184, 208, 232, 256 };
		XRwaD6q7qe = new int[5] { 1776, 1800, 1824, 1848, 1872 };
		xqkavJPHgk = new int[5] { 3792, 3816, 3840, 3864, 3888 };
		LbHa8vXJ7g = new int[5] { 1032, 1056, 1080, 1104, 1128 };
		htCa6wRE3e = new int[5] { 2640, 2664, 2688, 2712, 2736 };
		ITlautnoS8 = new int[5] { 3552, 3576, 3600, 3624, 3648 };
		RErajLksFY = new CancellationTokenSource();
		gWCa5naYVp = new CancellationTokenSource();
		P7CaovHBDr = new CancellationTokenSource();
		G1Lapgnlyo = new CancellationTokenSource();
		
		int num = 0;
		if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e404cefef2b3437b8b9de9f5f1a821d2 == 0)
		{
			num = 0;
		}
		switch (num)
		{
		case 0:
			break;
		}
	}

	static Program()
	{
		KUxeH5BWX96DZw0qpRU.LrKXNIBNtA();
		TpBtPKb8fk = new string[4] { "Right Mouse", "Space", "Left Mouse", "Caps Lock" };
	}

	[CompilerGenerated]
	private void GT6fO14m7e(bool P_0)
	{
		int num = 2;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 2:
				if (P_0)
				{
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_613befdaf16149769c28c79360f2cb6c == 0)
					{
						num2 = 1;
					}
					break;
				}
				return;
			case 1:
				HWctTXQYeF = false;
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3fdb9e223e3547b3ae833afbe35dac63 == 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void eqffTrxanq(bool P_0)
	{
		int num = 2;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				Kc9tO9vBoc = false;
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c6df5de9c1bd490596ea98330335fbfb == 0)
				{
					num2 = 0;
				}
				break;
			case 2:
				if (P_0)
				{
					num2 = 1;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_1cb63ab1766a438cb916d398b5f1e1bd != 0)
					{
						num2 = 1;
					}
					break;
				}
				return;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void O8of1LAAxM(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				VQjuExnF7(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_591663eb960647849705680e1167284d == 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void ns3fQqOUQy(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				JYSV0FEJY(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_fbc575b43baf476aa071a8ce942aff9f == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void RpLfRXgiWI(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				HjEWv4s5p(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d688d1abc37a49558e324695bc8ee2c4 != 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void kXBfLw1Omt(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				xdP3Ouarp(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_0de0760df32d463abd6bd6a251af08d2 != 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void wmWfK4ADZb(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				f7qjaNDNp(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e7980496027c409c82bab99792284b7a != 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void TMHfwAlB9G(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				BjU5rvqmK(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3ede170b705e4be88b2c0c7537279d4c != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void HDXfnU6qZ8(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				ClOo3oE7B(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_935d6d0c6492448e8af00a5f54e3f7b8 == 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void jyQfHEAQgg(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				Task.Run([AsyncStateMachine(typeof(_003C_003CRender_003Eb__160_42_003Ed))] () =>
				{
					int num3 = 1;
					int num4 = num3;
					_003C_003CRender_003Eb__160_42_003Ed _003C_003CRender_003Eb__160_42_003Ed = default(_003C_003CRender_003Eb__160_42_003Ed);
					while (true)
					{
						switch (num4)
						{
						case 3:
							_003C_003CRender_003Eb__160_42_003Ed._003C_003Et__builder.Start(ref _003C_003CRender_003Eb__160_42_003Ed);
							num4 = 4;
							break;
						case 4:
							return _003C_003CRender_003Eb__160_42_003Ed._003C_003Et__builder.Task;
						case 1:
							_003C_003CRender_003Eb__160_42_003Ed._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
							num4 = 0;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_cdaf7ee276224ca1bd26c46c365855c7 == 0)
							{
								num4 = 0;
							}
							break;
						default:
							_003C_003CRender_003Eb__160_42_003Ed._003C_003E4__this = this;
							num4 = 0;
							if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_60056cef461249c29a551b037de997be != 0)
							{
								num4 = 2;
							}
							break;
						case 2:
							_003C_003CRender_003Eb__160_42_003Ed._003C_003E1__state = -1;
							num4 = 3;
							break;
						}
					}
				});
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_425e507dcd444819be583d05c6bfab03 != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[AsyncStateMachine(typeof(_003C_003CRender_003Eb__160_42_003Ed))]
	[CompilerGenerated]
	private Task? cTXfrdvjfC()
	{
		int num = 1;
		int num2 = num;
		_003C_003CRender_003Eb__160_42_003Ed _003C_003CRender_003Eb__160_42_003Ed = default(_003C_003CRender_003Eb__160_42_003Ed);
		while (true)
		{
			switch (num2)
			{
			case 3:
				_003C_003CRender_003Eb__160_42_003Ed._003C_003Et__builder.Start(ref _003C_003CRender_003Eb__160_42_003Ed);
				num2 = 4;
				break;
			case 4:
				return _003C_003CRender_003Eb__160_42_003Ed._003C_003Et__builder.Task;
			case 1:
				_003C_003CRender_003Eb__160_42_003Ed._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_cdaf7ee276224ca1bd26c46c365855c7 == 0)
				{
					num2 = 0;
				}
				break;
			default:
				_003C_003CRender_003Eb__160_42_003Ed._003C_003E4__this = this;
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_60056cef461249c29a551b037de997be != 0)
				{
					num2 = 2;
				}
				break;
			case 2:
				_003C_003CRender_003Eb__160_42_003Ed._003C_003E1__state = -1;
				num2 = 3;
				break;
			}
		}
	}

	[CompilerGenerated]
	private void ybjfcO1oNc(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				Task.Run([AsyncStateMachine(typeof(_003C_003CRender_003Eb__160_44_003Ed))] () =>
				{
					int num3 = 1;
					_003C_003CRender_003Eb__160_44_003Ed _003C_003CRender_003Eb__160_44_003Ed = default(_003C_003CRender_003Eb__160_44_003Ed);
					while (true)
					{
						int num4 = num3;
						while (true)
						{
							switch (num4)
							{
							case 4:
								_003C_003CRender_003Eb__160_44_003Ed._003C_003E1__state = -1;
								num4 = 3;
								continue;
							case 3:
								_003C_003CRender_003Eb__160_44_003Ed._003C_003Et__builder.Start(ref _003C_003CRender_003Eb__160_44_003Ed);
								num4 = 2;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3c7f5a383944b7ea173a90ece22bb55 == 0)
								{
									num4 = 1;
								}
								continue;
							case 2:
								return _003C_003CRender_003Eb__160_44_003Ed._003C_003Et__builder.Task;
							case 1:
								_003C_003CRender_003Eb__160_44_003Ed._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
								num4 = 0;
								if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bff318e52c164b24ae797748346e72f1 == 0)
								{
									num4 = 0;
								}
								continue;
							}
							break;
						}
						_003C_003CRender_003Eb__160_44_003Ed._003C_003E4__this = this;
						num3 = 4;
					}
				});
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_85732b8b868c44269fb0c9dc145c2669 == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[AsyncStateMachine(typeof(_003C_003CRender_003Eb__160_44_003Ed))]
	[CompilerGenerated]
	private Task? YsKfb5gAnd()
	{
		int num = 1;
		_003C_003CRender_003Eb__160_44_003Ed _003C_003CRender_003Eb__160_44_003Ed = default(_003C_003CRender_003Eb__160_44_003Ed);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 4:
					_003C_003CRender_003Eb__160_44_003Ed._003C_003E1__state = -1;
					num2 = 3;
					continue;
				case 3:
					_003C_003CRender_003Eb__160_44_003Ed._003C_003Et__builder.Start(ref _003C_003CRender_003Eb__160_44_003Ed);
					num2 = 2;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e3c7f5a383944b7ea173a90ece22bb55 == 0)
					{
						num2 = 1;
					}
					continue;
				case 2:
					return _003C_003CRender_003Eb__160_44_003Ed._003C_003Et__builder.Task;
				case 1:
					_003C_003CRender_003Eb__160_44_003Ed._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
					num2 = 0;
					if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bff318e52c164b24ae797748346e72f1 == 0)
					{
						num2 = 0;
					}
					continue;
				}
				break;
			}
			_003C_003CRender_003Eb__160_44_003Ed._003C_003E4__this = this;
			num = 4;
		}
	}

	[CompilerGenerated]
	private void tg3fiwcIEC(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				beEAedjt9(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_57df97b2c6684a98b942858080c6765d == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void tAMfMLqNwJ(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				dunpVG0x8(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_25323fbc22454f5e992edde16692fefa != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void S1OflDbWi6(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				LqcJdV5wO(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c8f8739884c44db9a565300ca2e41f9a == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void BPof7y7u6P(bool P_0)
	{
		int num = 2;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				prpNmKxon(aHytmOOE66[L4mtqp2KTY]);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_bf529b501cd94060bab6d165b3cbe881 != 0)
				{
					num2 = 0;
				}
				break;
			case 2:
				if (!SZIacl7IWp)
				{
					return;
				}
				num2 = 1;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_e404cefef2b3437b8b9de9f5f1a821d2 == 0)
				{
					num2 = 1;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void OpKf9x8wrg(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				A6pF1wBtJ(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_30e4803211064675a8b2e531a6b53fdc != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void iCEfSugEKb(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				R9CkqDnHl(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_67964ca2efc248ef84d7a9c4e2ea45d2 != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void O5WfIUvaJM(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				FIfdigwyo(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_135f8c702b584f8996ec4c33d3a7771a != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void CuofDfipR9(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				sXNYWe7A1(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_b01146c1d1054c13a53225ec9e6f5f8a == 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void rSufvg5mJY(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				bUBU8FH6m(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_7e1daa14dabf4da0b485395e462a1ebd != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void qMsf8d964S(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				lF9zQhOwd(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_be6269c949cf468fa5c3b7df441a9f3e == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void jkof6ePUUU(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				ycoffkjG1P(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_6565c4ac9b56433ca46d113e407c860f != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void ak8furfNGl(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				CYSfsrl3I6(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_3cc187b0df4a455fba6023e6d7379f05 != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void SnDfVBX9JS(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				NjwftdUl6V(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_2ed055dcf4e346918e77e74da9d569dd != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void JaxfWwBq2K(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				pL9fa6FPPv(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f5bee73e1d56447e9d034f2acdc9b285 == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void kJWf34VYBB(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				CsWfEgmvw1(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_c6df5de9c1bd490596ea98330335fbfb == 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void K6IfjxXife(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				ETJfPwksLt(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_81ead0c9fefe4b378c75463484d6a532 == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void EoRf5UOvjx(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				WpWfqXedG7(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_07245b7d3dfb4424a13ebc481abd10bb != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void lELfoQWuav(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				DHVfmvgTuM(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_97d201b0242b43bb89607a8a625222ba == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void YbcfAO42Zy(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				fF0fBKHVdh(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_d688d1abc37a49558e324695bc8ee2c4 != 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void NqffpdumxY(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				W0XfgWWjxi(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_01e155062d964bc883ad24414b674327 == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void bjlfJ68HH7(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				RqAfZOcqhX(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_25323fbc22454f5e992edde16692fefa == 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void EB5fNkhq3x(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				PHPfG32JyT(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_a94e62e413214b79a92962e4c04ae572 == 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void wT7fFP2lv5(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				NESfXslLSK(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_14de74af21604d8eb10ae37092fdc6ad != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void lbDfke9LoY(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				Lp8fhJ83Os(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_613befdaf16149769c28c79360f2cb6c != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void nWtfdv3XSM(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				cAqfeV0n2U(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_5baa3dc9f50d4922bf37d8a46de38e39 != 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void DqMfYLlgeY(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				L3bfxueRwm(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_fdf2cb0b4b2e47a495ae7ef3f0a89b41 == 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void l8YfUdL1A0(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				L0RfCIBHSh(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_9a853baae1c7484abd9948806b6d70cd == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void QOSfzjGxER(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				CRyf4AlURb(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_07245b7d3dfb4424a13ebc481abd10bb == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void fjbtsBhu68(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				fCCfypApnl(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_425e507dcd444819be583d05c6bfab03 != 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void lLutfQ8R7D(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				YDjf0gPAPB(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_935d6d0c6492448e8af00a5f54e3f7b8 == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void lDqtt5ZL1g(bool P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				m3qf2wbRhW(P_0);
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_69e155de2eef4058985cb1073ef679b5 == 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void dfptavBcQt(string P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 1:
				HestiE8pAf = P_0;
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_f3021a68ebeb4ddc82783929333bab3a != 0)
				{
					num2 = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	[CompilerGenerated]
	private void nqMtE2yJnP(string P_0)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				HestiE8pAf = P_0;
				num2 = 0;
				if (_003CModule_003E_007Ba59548ab_002D41ac_002D4699_002Db83e_002Dfc7206448a72_007D.m_6749bb49a7b047a79232a976fee0899b.m_af83f312b9054e0d833919d5501a2b93 == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	internal static bool p71ndIgecJ7M3xHVMAt()
	{
		return xeoP5gghL0t1wRhvgMY == null;
	}

	internal static Program eMuxg7gxGcdRbpmA2nm()
	{
		return xeoP5gghL0t1wRhvgMY;
	}
}
