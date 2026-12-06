using System;
using Godot;
using PixelFantasy.Systems;
using PixelFantasy.UI;
namespace PixelFantasy.Tests;
public partial class UiPolishTest : Node
{
    public override async void _Ready()
    {
        try
        {
            var item = new ItemDefinition { Id = "wood", DisplayName = "Wood", MaxStack = 99 };
            var stack = new ItemStack(item, 3);
            if (ItemPresentation.UnitSellValue("wood") != NpcModel.SellPrice("wood") ||
                !ItemPresentation.ValueLine(stack).Contains((3 * NpcModel.SellPrice("wood")).ToString()))
                throw new Exception("Shop value mismatch");
            LocaleText.SetLanguage("vi");
            if (ItemPresentation.ValueLine(stack) == "Sell value: " + NpcModel.SellPrice("wood") + "c each / " + (3 * NpcModel.SellPrice("wood")) + "c stack")
                throw new Exception("Vietnamese value missing");
            var card = ItemPresentation.TooltipCard(stack);
            AddChild(card);
            if (ItemPresentation.Icon(item) == null || HubSkin.Frame("wood").Texture == null) throw new Exception("Missing UI art");
            GetTree().Paused = true;
            PFMotion.Reveal(card);
            await ToSignal(GetTree().CreateTimer(.4, true), SceneTreeTimer.SignalName.Timeout);
            if (card.Modulate.A < .99f) throw new Exception("Paused modal animation stuck");
            PFMotion.Dismiss(card);
            if (card.Visible) throw new Exception("Dismiss failed");
            GetTree().Paused = false;
            LocaleText.SetLanguage("en");
            GD.Print("TC-UI-POLISH PASS");
            GetTree().Quit();
        }
        catch (Exception e) { GetTree().Paused = false; GD.PushError(e.ToString()); GetTree().Quit(1); }
    }
}
