using STS2RitsuLib.Scaffolding.Content;

namespace Syra_NothingThere.Scripts;

public class NothingTherePotionPool : TypeListPotionPoolModel
{
    // 描述中使用的能量图标。大小为24x24。
    public override string? TextEnergyIconPath => "res://Syra_NothingThere/images/energy_NothingThere.png";
    // tooltip和卡牌左上角的能量图标。大小为74x74。
    public override string? BigEnergyIconPath => "res://Syra_NothingThere/images/energy_NothingThere_big.png";

    public override string EnergyColorName => "NothingThere";
}