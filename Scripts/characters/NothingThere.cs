using Godot;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Data.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Characters;
using STS2RitsuLib.Scaffolding.Godot;
using STS2RitsuLib.Scaffolding.Visuals;
using STS2RitsuLib.Scaffolding.Visuals.StateMachine;
using STS2RitsuLib.Scaffolding.Characters.Visuals.Definition;
using Syra_NothingThere.Scripts.Powers;

namespace Syra_NothingThere.Scripts;

[RegisterCharacter]
public class NothingThereCharacter : ModCharacterTemplate<NothingThereCardPool, NothingThereRelicPool, NothingTherePotionPool>
{
	// 角色名称颜色
	public override Color NameColor => new(177f / 255f, 10f / 255f, 20f / 255f);
	// 能量图标轮廓颜色
	public override Color EnergyLabelOutlineColor => new(177f / 255f, 10f / 255f, 20f / 255f);
	// 地图绘制颜色
	public override Color MapDrawingColor => new(177f / 255f, 10f / 255f, 20f / 255f);

	// 人物性别（男女中立）
	public override CharacterGender Gender => CharacterGender.Masculine;

	// 初始血量和金币
	public override int StartingHp => 80;
	public override int StartingGold => 99;

	public override CharacterAssetProfile AssetProfile => CharacterAssetProfiles.Merge(
		CharacterAssetProfiles.Ironclad(),
		new(
			Scenes: new(
                // 人物模型tscn路径。
                VisualsPath: "res://Syra_NothingThere/scenes/nothing_character.tscn",
                // 能量表盘tscn路径。
                EnergyCounterPath: "res://Syra_NothingThere/scenes/nothing_energy_counter.tscn",
                // 商店人物场景。
                MerchantAnimPath: "res://Syra_NothingThere/scenes/nothing_character_merchant.tscn",
                // 篝火休息场景。
                RestSiteAnimPath: "res://Syra_NothingThere/scenes/nothing_character_rest_site.tscn"
            ),
			VisualCues: ModVisualCues.CueSet()
                // lv1
                .Single("lv1_idle", "res://Syra_NothingThere/images/character/lv1_idle.png")
                .Single("lv1_hit", "res://Syra_NothingThere/images/character/lv1_hit.png", 0.5f)
                .Single("lv1_cast", "res://Syra_NothingThere/images/character/lv1_cast.png", 0.5f)
                .Single("lv1_attack", "res://Syra_NothingThere/images/character/lv1_attack.png", 0.2f)
                .Single("lv1_relaxed", "res://Syra_NothingThere/images/character/lv1_idle.png")
                .Single("lv1_dead", "res://Syra_NothingThere/images/character/lv1_dead.png")
                // lv2
                .Single("lv2_idle", "res://Syra_NothingThere/images/character/lv2_idle.png")
                .Single("lv2_hit", "res://Syra_NothingThere/images/character/lv2_hit.png", 0.5f)
                .Single("lv2_cast", "res://Syra_NothingThere/images/character/lv2_cast.png", 0.5f)
                .Single("lv2_attack", "res://Syra_NothingThere/images/character/lv2_attack.png", 0.2f)
                .Single("lv2_relaxed", "res://Syra_NothingThere/images/character/lv2_idle.png")
                .Single("lv2_dead", "res://Syra_NothingThere/images/character/lv2_dead.png")
                // lv3
                .Single("lv3_idle", "res://Syra_NothingThere/images/character/lv3_idle.png")
                .Single("lv3_hit", "res://Syra_NothingThere/images/character/lv3_hit.png", 0.5f)
                .Single("lv3_cast", "res://Syra_NothingThere/images/character/lv3_cast.png", 0.5f)
                .Single("lv3_attack_01", "res://Syra_NothingThere/images/character/lv3_attack_01.png", 0.2f)
                .Single("lv3_attack_02", "res://Syra_NothingThere/images/character/lv3_attack_02.png", 0.2f)
                .Single("lv3_attack_03", "res://Syra_NothingThere/images/character/lv3_attack_03.png", 0.2f)
                .Single("lv3_attack_04", "res://Syra_NothingThere/images/character/lv3_attack_04.png", 0.2f)
                .Single("lv3_attack_05", "res://Syra_NothingThere/images/character/lv3_attack_05.png", 0.2f)
                .Single("lv3_relaxed", "res://Syra_NothingThere/images/character/lv3_idle.png")
                .Single("lv3_dead", "res://Syra_NothingThere/images/character/lv3_dead.png")
                .Build(),//最后需要调用一次Build


            Ui: new(
				// 对于图片，只要是godot支持的格式都可以，例如png,jpg,svg等等，之后不再说明
				// 人物头像路径。自适应大小。
				IconTexturePath: "res://Syra_NothingThere/images/icon.png",
                // 游戏左上角头像、角色统计页头像、每日挑战角色头像。这个是场景而不是图片。参考下方附赠资源搭建。
                IconPath: "res://Syra_NothingThere/scenes/nothing_icon.tscn",
                // 人物选择背景。
                CharacterSelectBgPath: "res://Syra_NothingThere/scenes/nothing_bg.tscn",
                // 人物选择图标。
                CharacterSelectIconPath: "res://Syra_NothingThere/images/char_select_NothingThere.png",
				// 人物选择图标-锁定状态。
				CharacterSelectLockedIconPath: "res://Syra_NothingThere/images/char_select_NothingThere_locked.png",
				// 人物选择过渡动画。
				//CharacterSelectTransitionPath: "res://materials/transitions/ironclad_transition_mat.tres",
                // 地图上的角色标记图标、表情轮盘上的角色头像。
                MapMarkerPath: "res://Syra_NothingThere/images/icon.png"
            ),
			Vfx: new(
			// 卡牌拖尾场景。
			//TrailPath: "res://scenes/vfx/card_trail_ironclad.tscn"
			),
			Audio: new(
			// 攻击音效
			// AttackSfx: null,
			// 施法音效
			// CastSfx: null,
			// 死亡音效
			// DeathSfx: null,
			// 角色选择音效
			// CharacterSelectSfx: null,
			// 过渡音效
			// CharacterTransitionSfx: "event:/sfx/ui/wipe_ironclad"
			),
			Multiplayer: new(
			// 多人模式-手指。
			// ArmPointingTexturePath: null,
			// 多人模式剪刀石头布-石头。
			// ArmRockTexturePath: null,
			// 多人模式剪刀石头布-布。
			// ArmPaperTexturePath: null,
			// 多人模式剪刀石头布-剪刀。
			// ArmScissorsTexturePath: null
			)
		// 其余如果有需要自行取消注释使用
		// Spine: null,
		// VisualCues: null, // 帧动画静态图人物使用，查看角色动画一章
		// WorldProceduralVisuals: null,
		// 以下为让遗物根据你的人物展现不同的图像资源，在列表里添加即可
		// VanillaCardVisualOverrides: [],
		// VanillaRelicVisualOverrides: [
		//     new (CharacterOwnedVanillaRelicModelId.YummyCookie, new("res://icon.svg")) // 美味饼干覆盖
		// ],
		// VanillaPotionVisualOverrides: []
		));

	// 攻击和施法动画延迟，以对齐动画
	public override float AttackAnimDelay => 0f;
	public override float CastAnimDelay => 0f;

	// 如果你的人物不需要时间线小故事，加上这句。
	public override bool RequiresEpochAndTimeline => false;

	// 自动转换人物场景，让你不需要手动挂脚本。复制即可。
	protected override NCreatureVisuals? TryCreateCreatureVisuals() => RitsuGodotNodeFactories.CreateFromScenePath<NCreatureVisuals>(AssetProfile.Scenes!.VisualsPath!);

	// 初始卡组，或者在卡牌类上用RegisterCharacterStarterCard就不用写这个
	// protected override IEnumerable<StartingDeckEntry> StartingDeckEntries => [
	//     new(typeof(TestCard), 5)
	// ];

	// 初始遗物，或者在遗物类上用RegisterCharacterStarterRelic就不用写这个
	// protected override IEnumerable<Type> StartingRelicTypes => [
	//     typeof(Akabeko)
	// ];

	// 攻击建筑师的攻击特效列表
	public override List<string> GetArchitectAttackVfx() => [
		"vfx/vfx_attack_blunt",
		"vfx/vfx_heavy_blunt",
		"vfx/vfx_attack_slash",
		"vfx/vfx_bloody_impact",
		"vfx/vfx_rock_shatter"
	];

    // ========== 形态管理 ==========
    private string currentLevel = "lv1";
    private static readonly Random rng = new();

    /// <summary> 供后端和管理类读取当前形态 </summary>
    public string CurrentForm => currentLevel;

    /// <summary> 直接设置形态（由管理类调用） </summary>
    public void SetForm(string form)
    {
        if (form is "lv1" or "lv2" or "lv3")
            currentLevel = form;
    }

    /// <summary> 获取 lv3 随机攻击动画名（供后端 Map 方法使用） </summary>
    public string GetRandomLv3AttackAnim()
    {
        string[] variants =
        {
            "lv3_attack_01", "lv3_attack_02", "lv3_attack_03",
            "lv3_attack_04", "lv3_attack_05"
        };
        return variants[rng.Next(variants.Length)];
    }

    // ========== 形态切换（配合管理类，同步 Power 与动画） ==========
    public async Task SwitchForm(PlayerChoiceContext context, Creature creature, string newForm)
    {
        await NothingThereLvManager.SetForm(context, creature, newForm);
        currentLevel = newForm;
        await CreatureCmd.TriggerAnim(creature, $"Idle_{currentLevel}", 0f);
    }

    public async Task CycleForm(PlayerChoiceContext context, Creature creature)
    {
        string next = currentLevel switch
        {
            "lv1" => "lv2",
            "lv2" => "lv3",
            "lv3" => "lv1",
            _ => "lv1"
        };
        await SwitchForm(context, creature, next);
    }
    // ========== 动画状态机（形态感知后端） ==========
    protected override ModAnimStateMachine? SetupCustomCombatAnimationStateMachine(
        Node visualsRoot, CharacterModel character)
    {
        // 1. 创建真实后端
        var realBackend = CompositeBackendFactory.Build(visualsRoot, character, AssetProfile.VisualCues);

        // 2. 包装成形态感知后端
        var formBackend = new FormAwareAnimationBackend(realBackend, this);

        // 3. 构建通用状态机（不需要任何 AddAnyState 映射）
        var builder = ModAnimStateMachineBuilder.Create();
        builder.AddState("Idle", loop: true).AsInitial().Done();
        builder.AddState("Attack").WithNext("Idle").Done();
        builder.AddState("Hit").WithNext("Idle").Done();
        builder.AddState("Cast").WithNext("Idle").Done();
        builder.AddState("Dead").Done();
        builder.AddState("Relaxed", loop: true).Done();

        // 4. 使用包装后端构建并启动
        return builder.Build(formBackend);
    }
}
