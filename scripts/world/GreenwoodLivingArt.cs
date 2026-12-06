using System.Collections.Generic;
using Godot;
using PixelFantasy.Systems;

namespace PixelFantasy.World;

// Uses authored forest sprites and existing Aether quest state. No gameplay mutation.
public partial class GreenwoodLivingArt : Node2D
{
    private readonly List<(Sprite2D Sprite, Vector2 Anchor, Color Tint)> _pines = new();
    private PreferenceSession _prefs;
    private FarmingModel _farm;
    private NpcModel _quest;
    private PointLight2D _light;
    private double _phase, _elapsed;
    public int PineCount => _pines.Count;
    public bool AetherLit => _light?.Enabled == true;
    public float AetherEnergy => _light?.Energy ?? 0;

    public void Configure(GreenwoodWorld world, Node2D channel)
    {
        _prefs = GetNode<PreferenceSession>("/root/PreferenceSession");
        _farm = GetNode<FarmingSession>("/root/FarmingSession").Farm;
        _quest = GetNode<NpcSession>("/root/NpcSession").State;
        var alternatePine = RuntimeTextureCache.Load("res://assets/sprites/world_overhaul/pine_moss.png");
        foreach (Node child in world.Entities.GetChildren())
            if (child.Name.ToString().StartsWith("Pine") && child.GetNodeOrNull<Sprite2D>("Sprite2D") is Sprite2D sprite)
            {
                if (_pines.Count % 3 == 1) sprite.Texture = alternatePine;
                _pines.Add((sprite, sprite.Position, sprite.Modulate));
            }
        foreach (string name in new[] { "WildMoonhare", "WildFernfinch" })
            if (world.Entities.GetNodeOrNull<Node2D>(name)?.GetNodeOrNull<Sprite2D>("Sprite2D") is Sprite2D animal)
            {
                var idle = new AnimalIdle { Name = "ForestIdle", DayOnly = true };
                animal.AddChild(idle);
                idle.Configure(animal, name == "WildMoonhare" ? 0 : 2);
            }
        var water = world.GetNode<TileMapLayer>("Water");
        var ecosystem = new SeasonalEcosystem { Name = "SeasonalEcosystem" };
        water.AddChild(ecosystem);
        ecosystem.Configure(world.GetNode<TileMapLayer>("Ground"), water);
        var terrain = new SeasonalTerrain { Name = "SeasonalTerrain" };
        AddChild(terrain);
        terrain.Configure(world.GetNode<TileMapLayer>("Ground"), water, true);
        var atmosphere = new WorldAtmosphere { Name = "WorldAtmosphere" };
        water.AddChild(atmosphere);
        atmosphere.Configure(world.GetNode<TileMapLayer>("Ground"), water, true);
        var habitat = new HabitatDetails { Name = "HabitatDetails", ZIndex = 1 };
        water.AddChild(habitat);
        habitat.Configure(world.Entities, water);
        _light = new PointLight2D { Name = "RestoredAetherGlow", Texture = AncientMineWorld.GlowTexture(),
            Position = new Vector2(6, -8), Color = new Color("a5d7cf"), TextureScale = 1.25f,
            ShadowEnabled = false };
        channel.AddChild(_light);
        Refresh();
    }
    public override void _Process(double delta)
    {
        _elapsed += delta;
        if (_elapsed < .1) return;
        _phase = (_phase + _elapsed) % 48;
        _elapsed = 0;
        Refresh();
    }
    private void Refresh()
    {
        bool motion = !_prefs.Current.ReducedMotion;
        float speed = _farm.Weather == WeatherKind.Rainy ? 3f : 1.25f;
        for (int i = 0; i < _pines.Count; i++)
        {
            var (sprite, anchor, tint) = _pines[i];
            float offset = motion ? Mathf.Round(Mathf.Sin((float)_phase * speed + i * .51f)) : 0;
            sprite.Position = anchor + new Vector2(offset, 0);
            sprite.Modulate = tint * (_farm.SeasonIndex == 3 ? new Color("c0d9e5") : Colors.White);
        }
        _light.Enabled = _quest.IsFlowRestored;
        _light.Energy = !_light.Enabled ? 0 : .68f + (motion ? .12f * Mathf.Sin((float)_phase * 2) : 0);
    }
}
