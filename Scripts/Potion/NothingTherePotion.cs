using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Models.PotionPools;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Syra_NothingThere.Scripts.Potions
{
    // Inherit = true 让所有子类自动注册到 SharedPotionPool
    [RegisterPotion(typeof(SharedPotionPool), Inherit = true)]
    public abstract class NothingTherePotion : ModPotionTemplate
    {
        public override PotionAssetProfile AssetProfile => new(
            ImagePath: $"res://Syra_NothingThere/images/potions/{GetType().Name}.png",
            OutlinePath: $"res://Syra_NothingThere/images/potions/{GetType().Name}_outline.png"
        );
    }
}