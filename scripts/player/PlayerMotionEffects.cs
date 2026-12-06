using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.Player;

// One fixed-size dust pool; position is world-space and movement/collision stay in PlayerController.
public partial class PlayerMotionEffects : Node2D
{
    private const int Capacity=8;
    private readonly Vector2[] _locations=new Vector2[Capacity];
    private readonly float[] _ages=new float[Capacity];
    private readonly int[] _styles = new int[Capacity];
    private int _next;
    private float _stepTime;
    private PlayerController _player;
    private PreferenceSession _prefs;
    private FarmingModel _farm;
    private bool _outdoors;
    public int ActiveCount { get; private set; }

    public override void _Ready()
    {
        _player=GetParent<PlayerController>();
        _prefs=GetNode<PreferenceSession>("/root/PreferenceSession");
        _farm=GetNode<FarmingSession>("/root/FarmingSession").Farm;
        Node world = _player.GetParent()?.GetParent();
        _outdoors = world is PixelFantasy.World.GreenhavenWorld or PixelFantasy.World.GreenwoodWorld
            or PixelFantasy.World.FarmIslandWorld or PixelFantasy.World.MistwoodWorld;
        TopLevel=true;GlobalPosition=Vector2.Zero;
        ZIndex=1;
    }

    public override void _Process(double delta)
    {
        if(_prefs.Current.ReducedMotion){if(ActiveCount>0){System.Array.Clear(_ages);ActiveCount=0;QueueRedraw();}_stepTime=0;return;}
        bool changed=ActiveCount>0;
        ActiveCount=0;
        for(int i=0;i<Capacity;i++)
        {
            _ages[i]=Mathf.Max(0,_ages[i]-(float)delta);
            if(_ages[i]>0)ActiveCount++;
        }
        if(!_player.InputLocked&&_player.GetRealVelocity().LengthSquared()>4)
        {
            _stepTime+=(float)delta;
            if(_stepTime>=.16f)
            {
                _stepTime=0;
                if(_ages[_next]<=0)ActiveCount++;
                _locations[_next]=(_player.GlobalPosition-_player.FacingDirection*4).Round();
                _styles[_next]=!_outdoors ? 0 : _farm.Weather==WeatherKind.Rainy ? 1 : _farm.SeasonIndex==3 ? 2 : 0;
                _ages[_next]=.32f;
                _next=(_next+1)%Capacity;
                changed=true;
            }
        }
        else _stepTime=0;
        if(changed)QueueRedraw();
    }

    public override void _Draw()
    {
        for(int i=0;i<Capacity;i++)
        {
            if(_ages[i]<=0)continue;
            float t=1-_ages[i]/.32f;
            Vector2 p=_locations[i]+new Vector2(Mathf.Round(t*3),Mathf.Round(-t*2));
            if(_styles[i]==1)
            {
                // Low pixel splashes; no physics or additional scene nodes.
                DrawRect(new Rect2(p+new Vector2(-2,0),new Vector2(5,1)),new Color(.63f,.84f,.87f,(1-t)*.65f));
                DrawRect(new Rect2(p+new Vector2(-3,-2),Vector2.One),new Color(.75f,.91f,.93f,(1-t)*.6f));
                continue;
            }
            if(_styles[i]==2)
            {
                DrawRect(new Rect2(p,new Vector2(3,2)),new Color(.87f,.95f,.98f,(1-t)*.7f));
                continue;
            }
            DrawRect(new Rect2(p,new Vector2(2,1)),new Color(.78f,.69f,.48f,(1-t)*.55f));
            DrawRect(new Rect2(p-new Vector2(3,1),new Vector2(1,1)),new Color(.96f,.83f,.58f,(1-t)*.4f));
        }
    }
}
