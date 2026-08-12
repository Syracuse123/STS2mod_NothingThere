using Godot;
using MegaCrit.Sts2.Core.Models.Characters;
using STS2RitsuLib;
using STS2RitsuLib.Combat.SecondaryResources;
using Syra_NothingThere.Scripts;

public static class ModResources
{
    public static SecondaryResourceDefinition MimicDefinition { get; private set; } = null!;
    public static string MimicId { get; private set; } = string.Empty;

    public static void Register()
    {
        var registry = RitsuLibFramework.GetSecondaryResourceRegistry(Entry.ModId);

        MimicDefinition = registry.Register("mimic", new SecondaryResourceDefinition(
            defaultAmount: 0,
            baseMaxAmount: null,
            turnStartPolicy: SecondaryResourceTurnStartPolicy.None,
            persistencePolicy: SecondaryResourcePersistencePolicy.Combat,
            smallIconPath: "res://NothingThere/images/resources/mimic_small.png",
            largeIconPath: "res://NothingThere/images/resources/mimic_large.png"
        ));
        MimicId = MimicDefinition.Id;

        // 注册战斗UI（显示模仿计数器）
        registry.RegisterCombatUi(
            "mimic_combat_counter",
            parent =>
            {
                var row = NSecondaryResourceCounter.Create(MimicDefinition, new SecondaryResourceCounterStyle
                {
                    FontSize = 32,
                    PositiveColor = Colors.Purple, // 紫色，契合模仿主题
                    FormatAmount = (amount, max) => amount.ToString(),
                    IconStyle = SecondaryResourceIconStyle.Default with
                    {
                        Size = new Vector2(64, 64),
                        HoverTip = SecondaryResourceHoverTipStyle.Default,
                    },
                });
                var energyCounter = parent.GetNode<Control>("%EnergyCounterContainer");
                row.Position = energyCounter.Position + new Vector2(100, -100); // 自行调整位置
                return row;
            },
            ctx => ctx.Node.Bind(ctx.Player)
        );
        registry.AlwaysShowInCombatUiForCharacter<NothingThereCharacter>(MimicDefinition.LocalId);

        // 注册卡牌上的资源费用图标
        registry.RegisterCardUi(
            "mimic_card_ui",
            parent =>
            {
                var ui = NSecondaryResourceCardCostUi.Create(MimicId, new SecondaryResourceCardCostUiStyle
                {
                    IconSize = new Vector2(48, 48),
                    FontSize = 24,
                });
                var energyIcon = parent.GetNode<TextureRect>("%EnergyIcon");
                ui.Position = energyIcon.Position + new Vector2(0, 80);
                return ui;
            },
            ctx => ctx.Node.Refresh(ctx)
        );
    }
}