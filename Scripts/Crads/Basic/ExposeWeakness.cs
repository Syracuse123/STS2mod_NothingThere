using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using Syra_NothingThere.Scripts;

namespace Syra_NothingThere.Scripts.Cards.Basic
{
    [RegisterCharacterStarterCard(typeof(NothingThereCharacter), 1)] // 初始牌组1张
    public class ExposeWeakness : NothingThereCard
    {
        public ExposeWeakness()
            : base(1, CardType.Skill, CardRarity.Basic, TargetType.AnyEnemy)
        {
        }

        public override IEnumerable<CardKeyword> CanonicalKeywords =>
           IsUpgraded
               ? [CardKeyword.Retain]
               : [];
        // 易伤层数动态变量
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            ModCardVars.Int("VulnerableAmount", 2) // 2层易伤
        ];

        // AssetProfile 由基类自动生成，无需重写

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        {
            ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");

            // 施加易伤
            await PowerCmd.Apply<VulnerablePower>(
                choiceContext,
                play.Target,
                DynamicVars["VulnerableAmount"].IntValue,
                Owner.Creature, // 来源是自己
                null            // 无卡牌来源
            );
        }

        protected override void OnUpgrade()
        {
        }
    }
}