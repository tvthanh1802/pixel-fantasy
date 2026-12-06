namespace PixelFantasy.Systems;
// Local grove ritual: awaken root, then canopy, then seed. Wrong order resets only the ritual.
public sealed class WoodLeylinePuzzle
{
    public int Step {get;private set;}
    public bool Solved=>Step==3;
    public static readonly int[] Order={1,0,2};
    public bool Touch(int stone)
    {
        if(Solved||stone<0||stone>2)return false;
        if(stone!=Order[Step]){Step=stone==Order[0]?1:0;return false;}
        Step++;return true;
    }
    public void Reset()=>Step=0;
}
