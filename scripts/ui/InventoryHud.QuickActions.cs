using Godot;
using PixelFantasy.Systems;
using L=PixelFantasy.Systems.LocaleText;
namespace PixelFantasy.UI;
public partial class InventoryHud
{
    private void UpdateQuickActions()
    {
        if(_quickEat==null)return;
        bool available=!IsOpen&&(_player==null||!_player.InputLocked)&&!GetTree().Paused;
        bool canAct=available&&!_hubExpanded;
        if(_movePad!=null)
        {
            _movePad.SetAvailable(available);
            if(_wateringCan.Visible==_prefs.Current.TouchControls)_wateringCan.Visible=!_prefs.Current.TouchControls;

        }
        var food=CookingModel.Food(SelectedItem?.Id);
        _interact.Visible=canAct&&(_promptFrame.Visible||_prefs.Current.TouchControls);
        _pack.Visible=available||IsOpen;
        if(!canAct)_promptFrame.Hide();
        _quickEat.Visible=canAct&&food.HasValue;
        _quickAttack.Visible=canAct&&_combatRegion&&_prefs.Current.TouchControls;
        _quickEat.Disabled=!food.HasValue||_combat.Health>=CombatModel.MaxHealth||_combat.NeedsRetreat;
        _quickAttack.Disabled=_combat.NeedsRetreat||_combat.AttackCooldown>0||_combat.DodgeRemaining>0;
        if(_quickPulse!=null)
        {
            bool unlocked=_quest.IsFlowRestored;
            _quickPulse.Visible=canAct&&_combatRegion&&_prefs.Current.TouchControls;
            _quickPulse.Disabled=!unlocked||!_combat.CanPulse;
            int seconds=(int)System.Math.Ceiling(_combat.PulseCooldown);
            if(L.Language!=_pulseLanguage||unlocked!=_pulseUnlocked||seconds!=_pulseSeconds)
            {
                _pulseLanguage=L.Language;_pulseUnlocked=unlocked;_pulseSeconds=seconds;_quickPulse.Text=unlocked?(seconds>0?L.F("Pulse (Q) · {0}s",seconds):L.T("Aether Pulse (Q)")):L.T("Pulse locked");
                _quickPulse.TooltipText=L.T(unlocked?"Face a nearby enemy to cast.":"Restore the ancient channel first.");
            }
        }
        if(_quickDodge!=null)
        {
            _quickDodge.Visible=_quickWard.Visible=canAct&&_combatRegion&&_prefs.Current.TouchControls;
            _quickDodge.Disabled=!_combat.CanDodge;_quickWard.Disabled=!_quest.IsFlowRestored||!_combat.CanWard;
            int ds=(int)System.Math.Ceiling(_combat.DodgeCooldown),ws=(int)System.Math.Ceiling(_combat.WardCooldown);
            if(_defenseLanguage!=L.Language||ds!=_dodgeSeconds||ws!=_wardSeconds||_wardUnlocked!=_quest.IsFlowRestored)
            {
                _defenseLanguage=L.Language;_dodgeSeconds=ds;_wardSeconds=ws;_wardUnlocked=_quest.IsFlowRestored;
                SetDefenseText(_quickDodge,L.T("Dodge (Shift)"),_combat.DodgeCooldown);
                SetDefenseText(_quickWard,L.T(_wardUnlocked?"Aether Ward (R)":"Ward locked"),_combat.WardCooldown);
            }
        }
        string state=(food?.Healing.ToString()??"-")+L.Language;
        if(_quickState!=state)
        {
            _quickState=state;
            _quickEat.Text=food.HasValue?L.F("Eat (F) +{0} HP",food.Value.Healing):L.T("Eat (F)");
            _quickEat.TooltipText=food.HasValue?L.T("Use selected food"):L.T("Select a cooked meal first.");
            _quickAttack.Text=L.T("Attack (LMB)");
        }
    }

    private static void SetDefenseText(Button button,string title,double cooldown)
    {
        string next=cooldown>0?L.F("{0} · {1}s",title,(int)System.Math.Ceiling(cooldown)):title;
        if(button.Text!=next)button.Text=next;
    }

}
