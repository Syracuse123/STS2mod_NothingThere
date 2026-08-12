using MegaCrit.Sts2.Core.Entities.Cards;
using Syra_NothingThere.Scripts;
using STS2RitsuLib.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace Syra_NothingThere.Scripts.patches
{
    [RegisterOwnedCardKeyword(nameof(Evolution),
        //IconPath = "res://NothingThere/images/keywords/evolution.png",
        CardDescriptionPlacement = ModKeywordCardDescriptionPlacement.BeforeCardDescription)]
    public class MyKeywords
    {
        public static readonly CardKeyword Evolution =
            ModContentRegistry.GetQualifiedKeywordId(Entry.ModId, nameof(Evolution)).GetModCardKeyword();
    }
}