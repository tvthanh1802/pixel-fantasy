using Godot;
using System.Collections.Generic;
using PixelFantasy.Systems;

namespace PixelFantasy.UI;

// One registration per control. Cosmetic effects never resize the clickable region.
public partial class ButtonFeedback : Node
{
    private PreferenceSession _prefs;
    private AudioStreamPlayer _click;
    private sealed record Tint(BaseButton Button,Color Start,Color Target)
    {
        public double Elapsed;
    }
    private readonly List<Tint> _active=new();
    public int ActiveTintCount=>_active.Count;
    private void Cancel(BaseButton button)
    {
        for(int i=_active.Count-1;i>=0;i--)if(ReferenceEquals(_active[i].Button,button))_active.RemoveAt(i);
        if(_active.Count==0)SetProcess(false);
    }
    private void Animate(BaseButton button,Color color)
    {
        Cancel(button);
        if(!button.IsVisibleInTree()||_prefs?.Current.ReducedMotion==true||button.SelfModulate==color)
        {
            button.SelfModulate=color;return;
        }
        _active.Add(new Tint(button,button.SelfModulate,color));SetProcess(true);
    }
    public override void _Process(double delta)
    {
        for(int i=_active.Count-1;i>=0;i--)
        {
            var entry=_active[i];
            if(!GodotObject.IsInstanceValid(entry.Button)||!entry.Button.IsInsideTree()){_active.RemoveAt(i);continue;}
            if(entry.Button.Disabled){entry.Button.SelfModulate=Colors.White;_active.RemoveAt(i);continue;}
            entry.Elapsed+=delta;
            float t=_prefs?.Current.ReducedMotion==true?1:Mathf.Clamp((float)(entry.Elapsed/.085),0,1);
            // Fast ease-out complements the raised/recessed pixel-art button states.
            float eased=1-(1-t)*(1-t);
            entry.Button.SelfModulate=entry.Start.Lerp(entry.Target,eased);
            if(t>=1)_active.RemoveAt(i);
        }
        if(_active.Count==0)SetProcess(false);
    }
    public override void _Ready()
    {
        ProcessMode=ProcessModeEnum.Always;SetProcess(false);
        _prefs = GetNodeOrNull<PreferenceSession>("/root/PreferenceSession");
        _click = new AudioStreamPlayer { Name = "UiClick", VolumeDb = -15 };
        AddChild(_click);
        GetTree().NodeAdded += OnNode;
    }

    public override void _ExitTree(){GetTree().NodeAdded-=OnNode;_active.Clear();}

    private void Click()
    {
        if (DisplayServer.GetName() == "headless") return;
        _click.Stream ??= GD.Load<AudioStream>("res://assets/audio/ui_click.wav");
        if (AudioServer.GetBusIndex("SFX") >= 0) _click.Bus = "SFX";
        _click.Play();
    }

    private void OnNode(Node node)
    {
        if (node is not BaseButton button || button.HasMeta("aether_feedback_registered")) return;
        button.SetMeta("aether_feedback_registered", true);
        button.MouseDefaultCursorShape = Control.CursorShape.PointingHand;
        if (button is Button textButton) AetherButtonSkin.Apply(textButton);
        bool hovered = false, held = false;
        void Refresh()
        {
            if (!GodotObject.IsInstanceValid(button) || !button.IsInsideTree()) return;
            Color color = button.Disabled ? Colors.White : held ? new Color(.90f, .88f, .82f)
                : hovered ? new Color(1.06f, 1.04f, 1.02f) : Colors.White;
            _prefs??=GetNodeOrNull<PreferenceSession>("/root/PreferenceSession");
            Animate(button,color);
        }
        button.TreeExiting+=()=>Cancel(button);
        button.MouseEntered += () => { hovered = true; Refresh(); };
        button.MouseExited += () => { hovered = false; held = false; Refresh(); };
        button.ButtonDown += () => { held = true; Refresh(); };
        button.ButtonUp += () => { held = false; Refresh(); };
        button.VisibilityChanged += () => { if (!button.IsVisibleInTree()) { held = hovered = false; Refresh(); } };
        button.Pressed += () => { if (!button.Disabled) Click(); };
    }
}
