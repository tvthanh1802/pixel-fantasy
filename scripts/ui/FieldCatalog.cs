using System;
using System.Linq;
using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;

// Read-only reference: crop facts from the catalog and creature observations from the actual save.
public static class FieldCatalog
{
    public static readonly string[] Seasons={"Spring","Summer","Autumn","Winter"};
    public static string CropSeasons(CropSpec crop)=>string.Join(" / ",Seasons.Where((_,i)=>crop.Suitable(i)).Select(L.T));
    // Proposed village calendar dates, presentation only; no gifting or story changes.
    public static readonly (string Name,int Season,int Day)[] Birthdays={
        ("Elara",0,6),("Garrick",1,9),("Lyra",2,4),("Alden",3,11)
    };
    public static int DaysUntil(int season,int day,int currentSeason,int currentDay)
    {
        int year=FarmingModel.DaysPerSeason*Seasons.Length;
        return ((season-currentSeason)*FarmingModel.DaysPerSeason+day-currentDay+year)%year;
    }
}
