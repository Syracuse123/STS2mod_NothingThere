using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Models;
using Syra_NothingThere.Scripts.patches;

namespace Syra_NothingThere.Scripts
{
    [RegisterSingleton]
    public class EvolutionKeywordTrigger : HookedSingletonModel
    {
        public EvolutionKeywordTrigger() : base(HookType.Combat) { }

        public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            // 1. 检查打出的卡是否带有“进化”关键词
            if (!cardPlay.Card.Keywords.Contains(MyKeywords.Evolution))
                return;

            // 2. 获取卡牌所属的生物（确保是玩家角色）
            var ownerCreature = cardPlay.Card.Owner?.Creature;
            if (ownerCreature == null || ownerCreature.Player?.Character is not NothingThereCharacter)
                return;

            // 3. 调用管理类执行形态循环
            await NothingThereLvManager.CycleForm(choiceContext, ownerCreature);
        }
    }
}