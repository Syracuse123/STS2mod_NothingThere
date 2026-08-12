using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Syra_NothingThere.Scripts.Powers; // 你的 Power 命名空间

namespace Syra_NothingThere.Scripts
{
    public static class NothingThereLvManager
    {
        // 当前形态
        public static string CurrentForm { get; private set; } = "lv1";

        // 切换形态并同步 Power
        public static async Task SetForm(PlayerChoiceContext choiceContext, Creature creature, string form)
        {
            if (CurrentForm == form) return;

            // 移除旧形态 Power
            await PowerCmd.Remove<NothingThereLv1Power>(creature);
            await PowerCmd.Remove<NothingThereLv2Power>(creature);
            await PowerCmd.Remove<NothingThereLv3Power>(creature);

            CurrentForm = form;

            // 添加新形态 Power
            if (form == "lv1")
                await PowerCmd.Apply<NothingThereLv1Power>(choiceContext, creature, 1, creature, null);
            else if (form == "lv2")
                await PowerCmd.Apply<NothingThereLv2Power>(choiceContext, creature, 1, creature, null);
            else if (form == "lv3")
                await PowerCmd.Apply<NothingThereLv3Power>(choiceContext, creature, 1, creature, null);

        }

        // 循环切换
        public static async Task CycleForm(PlayerChoiceContext choiceContext, Creature creature)
        {
            string next = CurrentForm switch
            {
                "lv1" => "lv2",
                "lv2" => "lv3",
                "lv3" => "lv1",
                _ => "lv1"
            };
            await SetForm(choiceContext, creature, next);
        }
    }
}