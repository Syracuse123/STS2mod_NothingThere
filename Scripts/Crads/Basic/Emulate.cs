using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using Syra_NothingThere.Scripts.Cards;
using Syra_NothingThere.Scripts.patches;

namespace Syra_NothingHere.Scripts.Cards
{
    public class Emulate : NothingThereCard
    {
        public Emulate()
            : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
        {
        }

        public override IEnumerable<CardKeyword> CanonicalKeywords => [MyKeywords.Evolution];

        protected override IEnumerable<DynamicVar> CanonicalVars => [
            SecondaryResourceVars.For("Mimic", ModResources.MimicId, 2)
        ];

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            // 获得 2 点模仿
            await SecondaryResourceCmd.Gain(Owner, ModResources.MimicId, 2);
        }

        // 每回合抽牌前，无条件返回手牌（如果不在手牌中）
        public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
        {
            if (player != base.Owner) return;

            CardPile? pile = base.Pile;
            if (pile == null || pile.Type != PileType.Hand)
            {
                await CardPileCmd.Add(this, PileType.Hand);
            }
        }

        protected override void OnUpgrade()
        {
            // 升级后获得 3 点模仿
            DynamicVars["Mimic"].UpgradeValueBy(1m);
        }
    }
}