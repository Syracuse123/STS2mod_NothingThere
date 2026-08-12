using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Syra_NothingThere.Scripts.Relics
{
    // Inherit = true 让所有子类自动注册到 SharedRelicPool
    [RegisterRelic(typeof(SharedRelicPool), Inherit = true)]
    public abstract class NothingThereRelic : ModRelicTemplate
    {
        public override RelicAssetProfile AssetProfile => new(
            IconPath: $"res://Syra_NothingThere/images/relics/{GetType().Name}.png",
            IconOutlinePath: $"res://Syra_NothingThere/images/relics/{GetType().Name}.png",
            BigIconPath: $"res://Syra_NothingThere/images/relics/{GetType().Name}.png"
        );
    }
}