using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Syra_NothingThere.Scripts.Powers
{
    // Inherit = true 让所有子类自动注册
    [RegisterPower(Inherit = true)]
    public abstract class NothingTherePower : ModPowerTemplate
    {
        public override PowerAssetProfile AssetProfile => new(
            IconPath: $"res://Syra_NothingThere/images/powers/{GetType().Name}.png",
            BigIconPath: $"res://Syra_NothingThere/images/powers/{GetType().Name}.png"
        );
    }
}