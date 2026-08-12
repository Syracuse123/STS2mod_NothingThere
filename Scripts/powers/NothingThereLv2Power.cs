using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Syra_NothingThere.Scripts.Powers
{
    [RegisterPower]
    public class NothingThereLv2Power : ModPowerTemplate
    {
        public override PowerType Type => PowerType.Buff;
        public override PowerStackType StackType => PowerStackType.Single;

        public override PowerAssetProfile AssetProfile => new(
            IconPath: "res://NothingThere/images/powers/lv2.png",
            BigIconPath: "res://NothingThere/images/powers/lv2.png"
        );

        public override decimal ModifyDamageMultiplicative(
        Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
        {
            if (target == Owner)
                return 0.75m; // 75% 伤害
            if (dealer == Owner)
                return 0.75m; 
            return 1m;
        }
    }
}