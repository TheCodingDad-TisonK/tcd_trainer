namespace btc2;

internal sealed class AppSettings
{
	public static AppSettings Load() => new AppSettings();
}

internal sealed class HardwareProfile { }

internal static class HardwareDetector
{
	public static HardwareProfile Detect() => new HardwareProfile();
}

internal static class AutoStartManager
{
	public static void EnsureAutoStartOnFirstRun() { }
}

internal static class MinerLocator { }

internal sealed class MiningManager
{
	public void StartAdaptiveMining(AppSettings settings, HardwareProfile profile) { }
}
