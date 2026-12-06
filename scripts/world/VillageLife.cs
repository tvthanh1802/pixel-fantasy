using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Scene-owned decorative animation, never moves NPC bodies or target anchors.
public partial class VillageLife : Node2D
{
    private Node2D _garrick,_lyra;
    private PreferenceSession _prefs;
    private FarmingModel _farm;
    private double _phase,_elapsed;
    private bool _shown;
    public int RedrawCount{get;private set;}
    public void Configure(Node2D garrick,Node2D lyra)
    {
        _garrick=garrick;_lyra=lyra;_prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        _farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
    }
    public override void _Process(double delta)
    {
        if(_prefs==null)return;
        bool show=!_prefs.Current.ReducedMotion&&_farm.Part!=Daypart.Night&&_farm.Weather!=WeatherKind.Rainy;
        if(_shown!=show){_shown=show;Visible=show;RedrawCount++;QueueRedraw();}
        if(!show)return;
        _phase=(_phase+delta)%12;_elapsed+=delta;
        if(_elapsed<.1)return;_elapsed%=.1;RedrawCount++;QueueRedraw();
    }
    public override void _Draw()
    {
        if(!_shown)return;
        // Two small walking birds near the village garden, no collision or prompts.
        for(int i=0;i<2;i++)
        {
            float t=(float)_phase*0.75f+i*2.6f;
            Vector2 p=new Vector2(342+i*30+Mathf.Round(Mathf.Sin(t)*10),150+Mathf.Round(Mathf.Cos(t)*5));
            DrawRect(new Rect2(p,new Vector2(5,3)),new Color("d3b890"));
            DrawRect(new Rect2(p+new Vector2(4,-2),new Vector2(3,3)),new Color("e8d4b4"));
            DrawRect(new Rect2(p+new Vector2(7,-1),new Vector2(2,1)),new Color("c88c53"));
            DrawRect(new Rect2(p+new Vector2(2,3),new Vector2(1,1)),new Color("8e684b"));
        }
        if(_phase<1.6&&GodotObject.IsInstanceValid(_garrick))
        {
            Vector2 p=ToLocal(_garrick.GlobalPosition)+new Vector2(10,-29-Mathf.Round((float)_phase*3));
            DrawRect(new Rect2(p,new Vector2(2,3)),new Color("f8cc79"));DrawRect(new Rect2(p+new Vector2(4,3),Vector2.One),new Color("f8cc79"));
        }
        if(_phase>5&&_phase<6.8&&GodotObject.IsInstanceValid(_lyra))
        {
            Vector2 p=ToLocal(_lyra.GlobalPosition)+new Vector2(9,-31);
            DrawRect(new Rect2(p,new Vector2(8,6)),new Color("c2a37a"));DrawRect(new Rect2(p+Vector2.One,new Vector2(6,4)),new Color("e8dcc0"));DrawRect(new Rect2(p+new Vector2(4,1),new Vector2(1,4)),new Color("8d7c63"));
        }
    }
}
