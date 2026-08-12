// NothingThere/Scripts/Powers/NothingThereLv3MimicPower.cs
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Syra_NothingThere.Scripts.Powers
{
    [RegisterPower]
    public class NothingThereLv3Power : ModPowerTemplate
    {
        public override PowerType Type => PowerType.Buff;
        public override PowerStackType StackType => PowerStackType.Single;

        public override PowerAssetProfile AssetProfile => new(
            IconPath: "res://NothingThere/images/powers/lv3.png",
            BigIconPath: "res://NothingThere/images/powers/lv3.png"
        );

        // 标志：当前打出的卡牌是否已消耗模仿
        private bool _mimicConsumedForCurrentCard = false;

        // 卡牌打出前：如果是攻击牌且有模仿，则消耗 1 点并标记
        public override async Task BeforeCardPlayed(CardPlay cardPlay)
        {
            if (cardPlay.Card.Owner.Creature != Owner) return;
            if (cardPlay.Card.Type != CardType.Attack) return;      // 只处理攻击牌

            var player = Owner.Player;
            if (player == null) return;

            int currentMimic = SecondaryResourceCmd.Get(player, ModResources.MimicId);
            if (currentMimic >= 1)
            {
                // 消耗 1 点模仿
                await SecondaryResourceCmd.Spend(player, ModResources.MimicId, 1);
                _mimicConsumedForCurrentCard = true;
            }
        }

        // 伤害倍率修正：如果本张卡已消耗模仿，所有伤害 +50%
        public override decimal ModifyDamageMultiplicative(
            Creature? target, decimal amount, ValueProp props,
            Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
        {
            if (dealer == Owner && _mimicConsumedForCurrentCard && cardPlay != null)
                return 1.5m;
            return 1m;
        }

        // 卡牌打出后：重置标志
        public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            if (cardPlay.Card.Owner.Creature != Owner) return;
            _mimicConsumedForCurrentCard = false;
        }
    }
}