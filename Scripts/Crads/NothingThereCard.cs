using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Syra_NothingThere.Scripts.Cards
{
    // Inherit = true 让所有子类自动注册到 NothingThereCardPool
    [RegisterCard(typeof(NothingThereCardPool), Inherit = true)]
    public abstract class NothingThereCard : ModCardTemplate
    {
        protected NothingThereCard(int energyCost, CardType type, CardRarity rarity,
            TargetType targetType, bool shouldShowInCardLibrary = true)
            : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
        {
        }

        // 自动生成卡图路径（基于类名和卡牌类型）
        public override CardAssetProfile AssetProfile => new(
            PortraitPath: $"res://Syra_NothingThere/images/cards/{GetType().Name}.png",
            FramePath: Type switch
            {
                //CardType.Attack => "res://Syra_NothingThere/images/card_frame_attack.png",
                //CardType.Skill => "res://Syra_NothingThere/images/card_frame_skill.png",
                //CardType.Power => "res://Syra_NothingThere/images/card_frame_power.png",
                _ => ""
            }
        );

        // ===== 通用的形态相关逻辑 =====

        public sealed override Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
        {
            // 留空，形态管理由 Power/单例负责
            return Task.CompletedTask;
        }

        protected override void AddExtraArgsToDescription(LocString description)
        {
            base.AddExtraArgsToDescription(description);

            if (Owner?.Character is NothingThereCharacter character)
            {
                if (Type == CardType.Attack && character.CurrentForm == "lv3")
                {
                    description.Add("MimicCost", "消耗1点模仿");
                }
            }
        }
    }
}