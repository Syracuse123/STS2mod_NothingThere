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
    public class NothingThereLv1Power : ModPowerTemplate
    {
        public override PowerType Type => PowerType.Buff;
        public override PowerStackType StackType => PowerStackType.Single;

        public override PowerAssetProfile AssetProfile => new(
            IconPath: "res://NothingThere/images/powers/lv1.png",
            BigIconPath: "res://NothingThere/images/powers/lv1.png"
        );

    }
}