using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;

namespace PixelFantasy.World;

public partial class GreenhavenWorld : World
{
    public const float InteractionRange = 24.0f;
    private GameManager _game;
    private SessionInventory _session;
    private PlayerController _player;
    private Node2D _chest;
    private InventoryHud _hud;

    public override void _Ready()
    {
        base._Ready();
        _game = GetNode<GameManager>("/root/GameManager");
        _session = GetNode<SessionInventory>("/root/SessionInventory");
        _player = Entities.GetNodeOrNull<PlayerController>("Player");
        _chest = Entities.GetNode<Node2D>("StorageChest");
        foreach (Node node in Entities.GetChildren())
            if (node is ResourcePickup pickup && !pickup.IsAvailable(_session))
            {
                pickup.Hide();
                pickup.QueueFree();
            }
        _hud = new InventoryHud { Name = "InventoryHud" };
        AddChild(_hud);
        _hud.Configure(_session);
    }

    public override void _Process(double delta)
    {
        if (_player is null || _hud is null) return;
        Node2D nearest = FindNearest(_player.GlobalPosition);
        _hud.SetPrompt(nearest is ResourcePickup pickup ? "E  Pick up " + pickup.Item.DisplayName
            : nearest == _chest ? "E  Open storage chest" : "");
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (_player is null || _hud is null || !_game.IsPlaying || GetTree().Paused) return;
        if (input.IsActionPressed(InputActions.Inventory) ||
            (_hud.IsOpen && input is InputEventKey escape && escape.Pressed && !escape.Echo && escape.Keycode == Key.Escape))
        {
            if (_hud.IsOpen) CloseInventory();
            else OpenInventory(false);
        }
        else if (!_hud.IsOpen && input.IsActionPressed(InputActions.Interact))
        {
            TryInteract();
        }
        else if (input is InputEventKey key && key.Pressed && !key.Echo &&
            (long)key.PhysicalKeycode >= 49 && (long)key.PhysicalKeycode <= 56)
        {
            _hud.Select((int)key.PhysicalKeycode - 49);
        }
        else return;
        GetViewport().SetInputAsHandled();
    }

    public Node2D FindNearest(Vector2 position)
    {
        Node2D selected = null;
        float best = InteractionRange * InteractionRange;
        foreach (Node child in Entities.GetChildren())
        {
            if (child is not Node2D candidate || candidate.IsQueuedForDeletion()) continue;
            if (candidate != _chest && (candidate is not ResourcePickup pickup || !pickup.IsAvailable(_session))) continue;
            float distance = position.DistanceSquaredTo(candidate.GlobalPosition);
            if (distance > best || (selected is not null && distance == best)) continue;
            selected = candidate;
            best = distance;
        }
        return selected;
    }

    public bool TryInteract()
    {
        if (_player is null || _hud.IsOpen || !_game.IsPlaying || GetTree().Paused) return false;
        Node2D nearest = FindNearest(_player.GlobalPosition);
        if (nearest is ResourcePickup pickup)
        {
            string name = pickup.Item.DisplayName;
            int quantity = pickup.Quantity;
            if (!pickup.TryCollect(_session))
            {
                _hud.Notify("Backpack is full");
                return false;
            }
            _hud.Notify("+" + quantity + " " + name);
            return true;
        }
        if (nearest == _chest)
        {
            OpenInventory(true);
            return true;
        }
        return false;
    }

    public void OpenInventory(bool chest)
    {
        _hud.Open(chest);
        _player.InputLocked = true;
    }

    public void CloseInventory()
    {
        _hud.Close();
        _player.InputLocked = false;
    }
}
