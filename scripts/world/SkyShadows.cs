using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Low-cost drifting cloud shadows above terrain, below actors; no gameplay effects.
public partial class SkyShadows : Node2D
{
    public Rect2I Bounds {get;set;}
    private FarmingModel _farm;
    private PreferenceSession _prefs;
    private double _elapsed,_phase;
    private WeatherKind? _last;
    private bool _reduced;
    private int _lastMinute=-1,_lastSeason=-1;
    private readonly System.Collections.Generic.List<Vector2> _treeAnchors=new();
    public int TreeAnchorCount=>_treeAnchors.Count;
    public int RedrawCount {get;private set;}
    public override void _Ready()
    {
        _farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        Node ancestor=GetParent();
        while(ancestor!=null && ancestor is not World)ancestor=ancestor.GetParent();
        if(ancestor is World world && world.Entities!=null)
        {
            foreach(Node child in world.Entities.GetChildren())
            {
                if(_treeAnchors.Count>=24)break;
                if(child is not Node2D tree || tree.GetNodeOrNull<Sprite2D>("Sprite2D") is not Sprite2D sprite)continue;
                string path=(sprite.Texture?.ResourcePath??"").ToLowerInvariant();
                if(path.Contains("/oak")||path.Contains("/pine")||path.Contains("/ancient_oak")||path.Contains("/fir"))
                    _treeAnchors.Add(ToLocal(tree.GlobalPosition).Round());
            }
        }
        Refresh(0);
    }
    public override void _Process(double delta)=>Refresh(delta);
    private void Refresh(double delta)
    {
        bool reduced=_prefs.Current.ReducedMotion;
        var weather=_farm.Weather;
        int minute=(int)_farm.MinuteOfDay/30;
        if(_last!=weather||_reduced!=reduced||_lastMinute!=minute||_lastSeason!=_farm.SeasonIndex)
        {
            _last=weather;_reduced=reduced;_lastMinute=minute;_lastSeason=_farm.SeasonIndex;_elapsed=0;if(reduced)_phase=0;
            Visible=weather!=WeatherKind.Rainy;
            RedrawCount++;QueueRedraw();return;
        }
        if(!Visible||reduced)return;
        _elapsed+=delta;
        if(_elapsed<.1)return;
        _phase=(_phase+_elapsed*RainStreaks.WindFor(_farm.SeasonIndex)*.32)%Mathf.Max(1,Bounds.Size.X+160);
        _elapsed=0;RedrawCount++;QueueRedraw();
    }
    public static float ShadowOpacity(double minute,WeatherKind weather)=>weather==WeatherKind.Rainy?0:Mathf.Clamp(1-Mathf.Abs((float)(minute-780))/540f,0,1)*(weather==WeatherKind.Cloudy?.13f:.075f);
    public static int TreeShadowLength(double minute) => minute>=1140 ? 0 : 10 + (int)(Mathf.Clamp(Mathf.Abs((float)(minute-720))/420,0,1)*18);
    public override void _Draw()
    {
        if(Bounds.Size.X<=0||Bounds.Size.Y<=0||!Visible)return;
        var color=new Color(.14f,.22f,.25f,ShadowOpacity(_farm.MinuteOfDay,_last??WeatherKind.Sunny));
        var clip = new Rect2(Bounds.Position, Bounds.Size);
        void DrawBounded(Rect2 shape, Color tint) { var visible = shape.Intersection(clip); if (visible.HasArea()) DrawRect(visible, tint); }
        int length=TreeShadowLength(_farm.MinuteOfDay);
        if(length>0)
        {
            Color shade=new Color("344D32");shade.A=(_last==WeatherKind.Cloudy?.11f:.20f);
            foreach(Vector2 anchor in _treeAnchors)
            {
                DrawBounded(new Rect2(anchor+new Vector2(-6,1),new Vector2(length,6)),shade);
                DrawBounded(new Rect2(anchor+new Vector2(length/2,7),new Vector2(length/2+4,4)),shade);
            }
        }
        for(int i=0;i<5;i++)
        {
            float x=Bounds.Position.X+Mathf.Floor((float)((i*173+_phase)%(Bounds.Size.X+160))-80);
            float y=Bounds.Position.Y+((i*113+57)%Bounds.Size.Y);
            DrawBounded(new Rect2(x,y,66,13),color);
            DrawBounded(new Rect2(x+9,y-6,46,6),color);
            DrawBounded(new Rect2(x+12,y+13,38,6),color);
        }
    }
}
