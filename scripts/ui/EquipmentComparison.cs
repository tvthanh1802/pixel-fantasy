using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;
public static class EquipmentComparison
{
    public static string Effect(string id) => id switch
    {
        GatheringModel.AxeId => "Wood gathering: base x3 while carried",
        GatheringModel.PickaxeId => "Minerals: base x3 while carried",
        GatheringModel.CopperPickaxeId => "Minerals: base x4 while carried",
        CraftingModel.WandId => "Water adjacent plots while carried",
        "aether_lantern" => "Lights the village display when owned",
        "garden_charm" => "Friendship keepsake; no stat bonus",
        _ => null
    };
    public static string Compare(string id,InventoryModel bag)
    {
        int current=bag.Count(GatheringModel.CopperPickaxeId)>0?4:bag.Count(GatheringModel.PickaxeId)>0?3:1;
        int candidate=id switch {GatheringModel.PickaxeId=>3,GatheringModel.CopperPickaxeId=>4,_=>0};
        if(id==GatheringModel.AxeId){current=bag.Count(id)>0?3:1;candidate=3;}
        return candidate==0?null:L.F("Base yield: {0} → {1}",current,System.Math.Max(current,candidate));
    }
}
