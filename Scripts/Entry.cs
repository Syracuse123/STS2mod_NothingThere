using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using STS2RitsuLib;
using STS2RitsuLib.Interop;
using STS2RitsuLib.Patching.Models;
using System.Reflection;

namespace Syra_NothingThere.Scripts;

[ModInitializer(nameof(Init))]
public class Entry
{
    // 你的modid
    public const string ModId = "Syra_NothingThere";
    public static readonly Logger Logger = RitsuLibFramework.CreateLogger(ModId);

    public static void Init()
    {
        // harmony可用，但是最好用ritsu的封装patch，见补丁系统一章
        // var harmony = new Harmony("com.example.testmod");
        // harmony.PatchAll();
        var assembly = Assembly.GetExecutingAssembly();
        RitsuLibFramework.EnsureGodotScriptsRegistered(assembly, Logger);
        // 自动注册内容
        ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly);
        ModResources.Register();
        //RitsuLibFramework.RegisterArchaicToothTranscendenceMapping<TestCard, Shiv>();//古老牙齿可以把一张初始卡变成先古升级。第一个参数写初始卡，第二个参数写远古卡。
        //RitsuLibFramework.RegisterTouchOfOrobasRefinementMapping<TestRelic, Akabeko>();//欧洛巴斯之触可以把初始遗物升级。第一个参数写初始遗物，第二个参数写远古遗物。

    }
}