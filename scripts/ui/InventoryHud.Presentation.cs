using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;
public partial class InventoryHud
{
    private void UpdateSeasonSeal(double delta)
    {
        if(_seasonSeal==null||_hubFarm==null)return;
        int season=_hubFarm.SeasonIndex;
        if(_lastSeason!=season)
        {
            _lastSeason=season;
            _lastSeasonFrame=-1;
            _seasonElapsed=0;
            _seasonAccent.Color=SeasonalUi.Accent(season);
        }
        int frame=SeasonalUi.FrameAt(_seasonElapsed,_prefs.Current.ReducedMotion);
        if(_lastSeasonFrame!=frame)
        {
            _seasonSeal.Texture=SeasonalUi.Seal(season,frame);
            _lastSeasonFrame=frame;
        }
        _seasonElapsed=System.Math.Min(1,_seasonElapsed+delta);
    }

    private void UpdatePresentation(double delta)
    {
        bool canPlay=!IsOpen&&_player?.InputLocked!=true&&!GetTree().Paused;
        var held=SelectedItem;
        bool isGear=held?.Id is "field_axe" or "field_pickaxe" or "copper_pickaxe" or "watering_can" or "watering_wand" or "aether_lantern";
        _player?.GetNodeOrNull<PixelFantasy.Player.PlayerAnimation>("AnimatedSprite2D")?.SetHeldGear(canPlay&&isGear?held.Icon:null);
        _root.Visible=!CinematicActive;
        bool dragging=GetViewport().GuiIsDragging();
        if(_dragWasActive&&!dragging)_dragToken=0;
        _dragWasActive=dragging;
        _hotbarIdle+=delta;
        Vector2 mouse=_root.GetLocalMousePosition();
        bool hover=new Rect2(176,296,288,64).HasPoint(mouse);
        if(hover||IsOpen||_prefs.Current.TouchControls||dragging)_hotbarIdle=0;
        bool showBar=Mode!=GameplayHudMode.Minimal||_hotbarIdle<4||GetViewport().GuiIsDragging();
        foreach(Control visual in _hotbarVisuals)visual.Visible=showBar;
        // Preserve readability while revealing the player behind the hotbar.
        bool coversPlayer=_player!=null&&new Rect2(144,285,340,75).HasPoint(_root.GetGlobalTransformWithCanvas().AffineInverse()*_player.GetGlobalTransformWithCanvas().Origin);
        float alpha=canPlay&&!hover&&!dragging&&!_prefs.Current.TouchControls&&coversPlayer ? .45f : 1f;
        foreach(Control visual in _hotbarVisuals)visual.Modulate=new Color(1,1,1,alpha);
        _heldName.Visible=canPlay&&showBar&&_hotbarIdle<3&&!_promptFrame.Visible;
        _heldName.Text=(SelectedItem==null?L.T("Empty slot"):L.T(SelectedItem.DisplayName))+(_hotbarLocked?" ["+L.T("Locked")+"]":"");
        if(_quest.Quest!=_lastQuestStage)
        {
            if(_quest.Quest==FirstFlowStage.RewardClaimed)
            {
                _questToast.Text=L.Language=="vi"?"✓ Hoàn thành nhiệm vụ · First Flow":"✓ Quest complete · First Flow";
                _questToastTime=4;
            }
            _lastQuestStage=_quest.Quest;
        }
        _questToastTime=System.Math.Max(0,_questToastTime-delta);
        _questToast.Visible=canPlay&&_questToastTime>0;
        _arrivalTime-=delta;_arrival.Visible=canPlay&&_arrivalTime>0&&!_questToast.Visible;
        var now=_mastery.Capture();
        int gain=(now.Farming+now.Gathering+now.Adventure)-(_lastMastery.Farming+_lastMastery.Gathering+_lastMastery.Adventure);
        if(gain>0)
        {
            bool levelUp=now.Farming/MasteryModel.Step>_lastMastery.Farming/MasteryModel.Step||
                now.Gathering/MasteryModel.Step>_lastMastery.Gathering/MasteryModel.Step||
                now.Adventure/MasteryModel.Step>_lastMastery.Adventure/MasteryModel.Step;
            _xpToast.Text=(levelUp?L.T("Level up!")+" · ":"")+$"+{gain} XP";
            _xpToast.Modulate=levelUp?new Color("fbe3a6"):Colors.White;
            _xpTime=levelUp?4:2.5;
        }
        _lastMastery=now;_xpTime-=delta;_xpToast.Visible=canPlay&&_xpTime>0;
        _itemTime-=delta;
        if(_itemTime<=0)_receiptGains.Clear();
        _itemToast.Visible=canPlay&&_itemTime>0;
        if(_itemToast.Visible&&_player!=null)
        {
            Vector2 pos=_root.GetGlobalTransformWithCanvas().AffineInverse()*_player.GetGlobalTransformWithCanvas().Origin;
            float rise=_prefs.Current.ReducedMotion?0:Mathf.Clamp((float)(3-_itemTime)*8,0,20);
            Vector2 candidate=ClampHud(new Vector2(pos.X-140,pos.Y-78-rise),_itemToast.Size,104,88);
            // Keep the pickup readable when a nearby interaction or XP label occupies the same space.
            var rect=new Rect2(candidate,_itemToast.Size);
            if((_promptFrame.Visible&&rect.Intersects(_promptFrame.GetRect()))||
                (_xpToast.Visible&&rect.Intersects(_xpToast.GetRect()))||
                (_arrival.Visible&&rect.Intersects(_arrival.GetRect()))||
                (_questToast.Visible&&rect.Intersects(_questToast.GetRect())))
                candidate=ClampHud(new Vector2(180,150),_itemToast.Size,104,88);
            _itemToast.Position=candidate;
        }
        string cd(double remaining)=>remaining>0?System.Math.Ceiling(remaining).ToString():"✓";
        _skillStatus.Text=$"Q {(_quest.IsFlowRestored?cd(_combat.PulseCooldown):"–")}  R {(_quest.IsFlowRestored?cd(_combat.WardCooldown):"–")}  ⇧ {cd(_combat.DodgeCooldown)}";
        _skillStatus.Visible=canPlay&&_combatRegion&&!_prefs.Current.TouchControls;
        _chargeFrame.Visible=canPlay&&_combatRegion&&_combat.Charging&&!_promptFrame.Visible;
        if(_chargeFrame.Visible)
        {
            float fraction=(float)System.Math.Clamp(_combat.ChargeTime/_combat.RequiredCharge,0,1);
            _chargeFill.Size=new Vector2(Mathf.Round(116*fraction),6);
            _chargeFill.Color=new Color(fraction>=1?"DDF5EA":"75B7B7");
            _heldName.Hide();
        }
        bool showVitals=Mode!=GameplayHudMode.Minimal||_combatRegion||_combat.Health<CombatModel.MaxHealth;
        _vitals.Visible=showVitals;_root.GetNode<Panel>("VitalsFrame").Visible=showVitals;
    }

}
