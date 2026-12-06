using Godot;

namespace PixelFantasy.Player;

public enum CharacterAction { Attack, Chop, Mine, Water, Plant, Fish, Harvest, Craft, Sit, Sleep, Interact, Dodge, Hit, Bow, Magic, MineCopper, WaterWand }

// Presentation only: physics retains ownership of movement and facing.
public partial class PlayerAnimation : AnimatedSprite2D
{
    private PixelFantasy.Systems.PreferenceSession _prefs;
    private Vector2 _anchor;
    private float _actionTime,_actionDuration;
    public CharacterAction CurrentAction {get;private set;}
    public bool ActionActive=>_actionTime>0||_combat?.Action.Active==true;
    private Sprite2D _held, _poseArt;
    private CharacterAction? _displayedPose;
    private int _displayedPhase=-1;
    private Texture2D _displayedSource;
    private PixelFantasy.Systems.CharacterAppearance _displayedAppearance;
    private int _displayedDirection=-1, _displayedGender=-1, _displayedWardrobe=-1;
    private PixelFantasy.Systems.CombatModel _combat;
    private int _lastHealth;
    private bool _authoritativeCombat;
    private float _hurtTime;
    private Vector2 _facing=Vector2.Down;
    private Vector2 _actionDirection;
    // Intern the sixteen animation names once, not on every physics tick.
    private static readonly StringName[] IdleNames = CreateNames("idle");
    private static readonly StringName[] WalkNames = CreateNames("walk");

    private static StringName[] CreateNames(string mode)
    {
        string[] directions = { "down", "left", "right", "up", "down_left", "down_right", "up_left", "up_right" };
        var names = new StringName[directions.Length];
        for (int i = 0; i < names.Length; i++) names[i] = new StringName(mode + "_" + directions[i]);
        return names;
    }
    public override void _Ready()
    {
        _anchor=Position;_prefs=GetNodeOrNull<PixelFantasy.Systems.PreferenceSession>("/root/PreferenceSession");
        _combat=GetNodeOrNull<PixelFantasy.Systems.CombatSession>("/root/CombatSession")?.State;
        _lastHealth=_combat?.Health??0;
        _held=new Sprite2D{Name="HeldGear",Visible=false,TextureFilter=TextureFilterEnum.Nearest,Scale=new Vector2(.5f,.5f)};AddChild(_held);
        _poseArt=new Sprite2D{Name="ActionPoseArt",Visible=false,TextureFilter=TextureFilterEnum.Nearest,Centered=Centered,Offset=Offset};AddChild(_poseArt);
        UpdatePose(Vector2.Down, false);
    }

    public void SetHeldGear(Texture2D texture)
    {
        if(_held==null)return;
        _held.Texture=texture;RefreshHeldGear();
        _held.Position=GearAnchor(_facing);_held.ZIndex=_facing.Y<-.4f?-1:1;
    }
    // Half scale at the fixed 2x world camera gives one logical screen pixel per icon texel.
    // Authored action cells already own their tools; dodge/hurt must not show a second tool.
    private void RefreshHeldGear()
    {
        if(_held!=null)_held.Visible=_held.Texture!=null&&!ActionActive&&_poseArt?.Visible!=true;
    }
    public static Vector2 GearAnchor(Vector2 facing)=>new((facing.X<-.4f?-1:1)*10, facing.Y<-.4f?-3:5);
    public void PlayAction(Vector2 direction, CharacterAction action=CharacterAction.Attack, float duration=.16f)
    {
        _actionTime=_actionDuration=Mathf.Max(.05f,duration);CurrentAction=action;
        Play(ResolveAnimation(direction,false));
        if(action!=CharacterAction.Attack){Pause();Frame=0;}
        if(_held!=null)_held.Hide();
        ShowPose(action,direction,0);
        _actionDirection=direction;
        Position=_anchor;
    }
    public override void _Process(double delta)
    {
        if(_combat!=null){if(_combat.Health<_lastHealth)_hurtTime=.22f;_lastHealth=_combat.Health;}
        if(_hurtTime>0){_hurtTime=Mathf.Max(0,_hurtTime-(float)delta);SelfModulate=_hurtTime>0&&_prefs?.Current.ReducedMotion!=true?new Color(1,.65f,.65f):Colors.White;}
        // CombatActionClock is the sole combat timing authority.
        if (_combat?.Action.Active == true)
        {
            var action = _combat.Action;
            CharacterAction pose = action.Style switch
            {
                PixelFantasy.Systems.AetherStyle.Bow => CharacterAction.Bow,
                PixelFantasy.Systems.AetherStyle.Staff => CharacterAction.Magic,
                _ => CharacterAction.Attack
            };

            if (!_authoritativeCombat || CurrentAction != pose ||
                _actionDirection != action.Direction)
            {
                Play(ResolveAnimation(action.Direction, false));
                Pause();
                Frame = 0;
            }

            _authoritativeCombat = true;
            _actionTime = 0;
            CurrentAction = pose;
            _actionDirection = action.Direction;

            if (_held != null) _held.Hide();

            Position = _anchor;

            ShowPose(
                pose,
                action.Direction,
                _prefs?.Current.ReducedMotion == true ? 0 : action.Frame
            );

            return;
        }

        if (_authoritativeCombat)
        {
            _authoritativeCombat = false;
            _actionTime = 0;
            Position = _anchor;
            HidePose();
            RefreshHeldGear();
        }

        if(_actionTime<=0)
        {
            if(GetParentOrNull<PlayerController>() is PlayerController player&&player.IsDodging)ShowPose(CharacterAction.Dodge,_facing,_prefs?.Current.ReducedMotion==true?0:Mathf.Min(3,(int)((1-player.DodgeRemaining/PixelFantasy.Systems.CombatModel.DodgeDuration)*4)));
            else if(_hurtTime>0)ShowPose(CharacterAction.Hit,_facing,_prefs?.Current.ReducedMotion==true?0:Mathf.Min(3,(int)((1-_hurtTime/.22f)*4)));
            else HidePose();
            return;
        }
        _actionTime=Mathf.Max(0,_actionTime-(float)delta);
        if(_actionTime<=0)HidePose();
        else ShowPose(CurrentAction,_actionDirection,_prefs?.Current.ReducedMotion==true?0:Mathf.Min(3,(int)((1-_actionTime/_actionDuration)*4)));
        // The authored cells already include the movement arc. Keep the shared foot pivot.
        Position=_anchor;
    }

    private void ShowPose(CharacterAction action,Vector2 direction,int phase)
    {
        if(_poseArt==null||SpriteFrames==null)return;
        var source=SpriteFrames.GetFrameTexture(ResolveAnimation(direction,false),0);
        int facing=ActionPoseArt.Direction(direction);
        var profile=GetNodeOrNull<PixelFantasy.Systems.ProfileSession>("/root/ProfileSession");
        int gender=profile?.Gender=="female"?1:0, wardrobe=profile?.Appearance.Wardrobe??0;
        var appearance=profile?.Appearance??default;
        if(wardrobe==0)wardrobe=profile?.Outfit switch {"azure"=>3,"ember"=>1,"violet"=>7,"sunset"=>5,_=>0};
        if(_displayedPose!=action||_displayedPhase!=phase||_displayedSource!=source||_displayedDirection!=facing||_displayedGender!=gender||_displayedWardrobe!=wardrobe||_displayedAppearance!=appearance)
        {
            _poseArt.Texture=ActionPoseArt.Frame(source,action,phase,facing,gender,wardrobe,appearance);
            _displayedPose=action;_displayedPhase=phase;_displayedSource=source;_displayedDirection=facing;_displayedGender=gender;_displayedWardrobe=wardrobe;_displayedAppearance=appearance;
        }
        _poseArt.Visible=true;RefreshHeldGear();SelfModulate=new Color(1,1,1,0);
        _poseArt.SelfModulate=_hurtTime>0&&_prefs?.Current.ReducedMotion!=true?new Color(1,.65f,.65f):Colors.White;
    }
    private void HidePose()
    {
        if(_poseArt==null||!_poseArt.Visible)return;
        _poseArt.Hide();SelfModulate=Colors.White;RefreshHeldGear();
    }
    public static StringName ResolveAnimation(Vector2 facing, bool moving)
    {
        float x=Mathf.Abs(facing.X), y=Mathf.Abs(facing.Y);
        int direction;
        if (x > 0.001f && y > 0.001f && Mathf.Min(x,y) >= Mathf.Max(x,y)*0.41421356f)
            direction = (facing.Y < 0 ? 6 : 4) + (facing.X < 0 ? 0 : 1);
        else
            direction = x > y ? (facing.X < 0 ? 1 : 2) : (facing.Y < 0 ? 3 : 0);
        return (moving ? WalkNames : IdleNames)[direction];
    }

    public void UpdatePose(Vector2 facing, bool moving)
    {
        _facing=facing;
        if(_held!=null){_held.Position=GearAnchor(facing);_held.ZIndex=facing.Y<-.4f?-1:1;}
        SpeedScale=GetParentOrNull<PlayerController>()?.IsDodging==true?1.7f:1f;
        if(ActionActive)return;
        StringName next = ResolveAnimation(facing, moving);
        if (Animation != next || !IsPlaying())
        {
            Play(next);
        }
    }
}
