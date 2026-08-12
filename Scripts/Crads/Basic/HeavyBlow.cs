using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using Syra_NothingThere.Scripts;

namespace Syra_NothingThere.Scripts.Cards.Basic
{
    [RegisterCharacterStarterCard(typeof(NothingThereCharacter), 1)] // 初始牌组1张
    public class HeavyBlow : NothingThereCard
    {
        public HeavyBlow()
            : base(2, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
        {
        }

        // 保留
        public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

        // 伤害动态变量
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new DamageVar(15m, ValueProp.Move)
        ];

        // AssetProfile 由基类自动生成，无需重写

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
        {
            ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");

            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, play)
                .Targeting(play.Target)
                .WithHitFx("vfx/vfx_attack_blunt") // 可换为合适的特效
                .Execute(choiceContext);                                    
        }

        protected override void OnUpgrade()
        {
            DynamicVars.Damage.UpgradeValueBy(5m); // 15 -> 18
        }
    }
}