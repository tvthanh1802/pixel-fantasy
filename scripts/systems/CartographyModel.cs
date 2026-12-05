using System;
using Godot;

namespace PixelFantasy.Systems;

[Flags]
public enum SurveySite { None=0, Greenwood=1, AncientMine=2 }
public readonly record struct CartographyProgress(bool Calibrated,SurveySite Surveyed,bool Charted);

public sealed class CartographyModel
{
    public const SurveySite All=SurveySite.Greenwood|SurveySite.AncientMine;
    private CartographyProgress _state;
    public event Action Changed;
    public CartographyProgress Capture()=>_state;
    public bool Calibrated=>_state.Calibrated;
    public bool Charted=>_state.Charted;
    public bool Surveyed(SurveySite site)=>Known(site)&&(_state.Surveyed&site)!=0;
    private static bool Known(SurveySite site)=>site is SurveySite.Greenwood or SurveySite.AncientMine;
    public bool CanCalibrate(MemoryJournal memory)=>!Calibrated&&memory?.ReviewedCount==MemoryJournal.Count;
    public bool Calibrate(MemoryJournal memory)
    {
        if(!CanCalibrate(memory))return false;
        _state=_state with{Calibrated=true};Changed?.Invoke();return true;
    }
    public bool Survey(SurveySite site)
    {
        if(!Calibrated||!Known(site)||Surveyed(site))return false;
        _state=_state with{Surveyed=_state.Surveyed|site};Changed?.Invoke();return true;
    }
    public bool CanChart=>Calibrated&&!Charted&&_state.Surveyed==All;
    public bool Chart()
    {
        if(!CanChart)return false;
        _state=_state with{Charted=true};Changed?.Invoke();return true;
    }
    public static bool Valid(CartographyProgress p,MemoryProgress memory)=>
        (p.Surveyed&~All)==0&&(!p.Calibrated?p==default:memory.Interpreted==(MemoryClue.ForestInscription|MemoryClue.MineRecord))&&(!p.Charted||p.Surveyed==All);
    public static string Direction(Vector2 delta)
    {
        if(delta.LengthSquared()<16*16)return "Nearby";
        int sector=(int)MathF.Round(delta.Angle()/(MathF.PI/4));
        return new[]{"East","Southeast","South","Southwest","West","Northwest","North","Northeast"}[(sector+8)%8];
    }
    internal void Restore(CartographyProgress state){_state=state;Changed?.Invoke();}
}
