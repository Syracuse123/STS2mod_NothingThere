using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using Syra_NothingHere.Scripts.Cards;

namespace Syra_NothingThere.Scripts.Relics
{
    // 注册为角色起始遗物（自动在开局时获得）
    [RegisterCharacterStarterRelic(typeof(NothingThereCharacter))]
    // 如果需要也可放入共享遗物池供其他角色发现（可选）
    [RegisterRelic(typeof(SharedRelicPool))]
    public class Amorphous : NothingThereRelic
    {
        public override RelicRarity Rarity => RelicRarity.Starter;

        // 战斗开始时，将进化卡加入手牌
        public override async Task BeforeCombatStart()
        {
            var player = Owner;
            if (player.Character is not NothingThereCharacter) return;

            // 获取进化卡的标准模型，克隆为可变实例
            var card = ModelDb.Card<Emulate>().ToMutable();
            card.Owner = player;

            // 直接加入手牌（战斗尚未完全开始，但手牌已初始化）
            await CardPileCmd.Add(card, PileType.Hand);
        }
    }
}