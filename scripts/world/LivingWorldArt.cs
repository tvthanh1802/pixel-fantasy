using Godot;
using PixelFantasy.Systems;
using System.Collections.Generic;

namespace PixelFantasy.World;

// Presentation only. Anchors and collisions remain owned by the existing world.
public partial class LivingWorldArt : Node2D
{
    private const string Art = "res://assets/sprites/environment/living_world/";
    private readonly List<(Sprite2D Sprite, Vector2 Anchor)> _foliage = new();
    private readonly List<(Sprite2D Sprite, Vector2 Origin, float Phase)> _smoke = new();
    private readonly List<PointLight2D> _windows = new();
    private PreferenceSession _preferences;
    private FarmingModel _farm;
    private double _phase;
    private double _elapsed;
    private int _lastSeason = -1;

    public int SmokeCount => _smoke.Count;
    public int FoliageCount => _foliage.Count;
    public int DetailCount { get; private set; }
    public int WindowCount => _windows.Count;

    public void Configure(GreenhavenWorld world)
    {
        _preferences = GetNode<PreferenceSession>("/root/PreferenceSession");
        _farm = GetNode<FarmingSession>("/root/FarmingSession").Farm;
        TileMapLayer ground = world.GetNode<TileMapLayer>("Environment/Ground");
        TileMapLayer water = world.GetNode<TileMapLayer>("Environment/Water");
        Texture2D grass = RuntimeTextureCache.Load(Art + "grass_tuft.png");
        Texture2D flower = RuntimeTextureCache.Load(Art + "meadow_bloom.png");
        Texture2D gravel = RuntimeTextureCache.Load(Art + "path_gravel.png");
        var details = new Node2D { Name = "MeadowDetails" };
        ground.AddChild(details);
        foreach (Vector2I cell in ground.GetUsedCells())
        {
            if (water.GetCellSourceId(cell) >= 0) continue;
            int hash = unchecked(cell.X * 73856093 ^ cell.Y * 19349663) & int.MaxValue;
            int row = ground.GetCellAtlasCoords(cell).Y;
            if (hash % 7 != 0 || (row != 0 && row != 1)) continue;
            Texture2D texture = row == 1 ? gravel : hash % 3 == 0 ? flower : grass;
            var sprite = new Sprite2D { Texture = texture,
                Position = ground.MapToLocal(cell) + new Vector2(hash % 5 - 2, hash % 7 - 3) };
            details.AddChild(sprite);
            DetailCount++;
        }

        // A separate paved plaza overlay: only existing dry grass/path cells.
        var plaza = new TileMapLayer { Name = "WellPlaza", CollisionEnabled = false, NavigationEnabled = false,
            TileSet = ground.TileSet, ZIndex = 1 };
        ground.AddChild(plaza);
        Vector2I center = ground.LocalToMap(ground.ToLocal(world.Entities.GetNode<Node2D>("VillageWell").GlobalPosition));
        for (int y = -2; y <= 2; y++)
            for (int x = -3; x <= 3; x++)
            {
                Vector2I cell = center + new Vector2I(x, y);
                if (Mathf.Abs(x) + Mathf.Abs(y) > 4 || water.GetCellSourceId(cell) >= 0 ||
                    ground.GetCellSourceId(cell) != 0 || ground.GetCellAtlasCoords(cell).Y > 1) continue;
                plaza.SetCell(cell, 0, new Vector2I((x + y + 8) % 4, 1));
            }

        foreach (Node child in world.Entities.GetChildren())
        {
            string name = child.Name.ToString();
            if (!(name.StartsWith("Oak") || name.StartsWith("Sapling") ||
                  name.StartsWith("Bush") || name.StartsWith("Flowers"))) continue;
            if (child.GetNodeOrNull<Sprite2D>("Sprite2D") is Sprite2D sprite)
                _foliage.Add((sprite, sprite.Position));
        }

        // Fence trim attached to the cottage facade, never blocks a path or door.
        Node2D cottage = world.Entities.GetNode<Node2D>("Cottage");
        Node2D forge = world.Entities.GetNode<Node2D>("Forge");
        Texture2D fence = RuntimeTextureCache.Load(Art + "fence.png");
        cottage.AddChild(new Sprite2D { Name = "GardenFence", Texture = fence,
            Position = new Vector2(-29, -4) });
        AddChimney(cottage, new Vector2(-23, -70), true);
        AddChimney(forge, new Vector2(10, -43), false);
        AddWindow(cottage, new Vector2(-17, -26));
        AddWindow(forge, new Vector2(-1, -18));
        var ecosystem = new SeasonalEcosystem { Name = "SeasonalEcosystem" };
        water.AddChild(ecosystem);
        ecosystem.Configure(ground, water);
        var terrain = new SeasonalTerrain { Name = "SeasonalTerrain" };
        AddChild(terrain);
        terrain.Configure(ground, water, false);
        var atmosphere = new WorldAtmosphere { Name = "WorldAtmosphere" };
        water.AddChild(atmosphere);
        atmosphere.Configure(ground, water, false);
        var habitat = new HabitatDetails { Name = "HabitatDetails", ZIndex = 1 };
        water.AddChild(habitat);
        habitat.Configure(world.Entities, water);
        Refresh();
    }

    public static Color FoliagePalette(int season) => season switch
    {
        1 => new Color("f2ffdc"),
        2 => new Color("ffc18b"),
        3 => new Color("c0d9e5"),
        _ => Colors.White
    };

    private void AddChimney(Node2D building, Vector2 origin, bool cottage)
    {
        Texture2D texture = RuntimeTextureCache.Load(Art + "chimney_smoke.png");
        for (int i = 0; i < 3; i++)
        {
            var sprite = new Sprite2D { Name = "Smoke" + i, Texture = texture, ZIndex = 1 };
            building.AddChild(sprite);
            _smoke.Add((sprite, origin, i / 3f + (cottage ? 0 : .15f)));
        }
    }

    private void AddWindow(Node2D building, Vector2 position)
    {
        var light = new PointLight2D { Name = "WarmWindow", Position = position,
            Texture = AncientMineWorld.GlowTexture(), TextureScale = .65f,
            Color = new Color("ffc176"), ShadowEnabled = false };
        building.AddChild(light);
        _windows.Add(light);
    }

    public override void _Process(double delta)
    {
        _elapsed += delta;
        if (_elapsed < .1) return;
        _phase = (_phase + _elapsed) % 24;
        _elapsed = 0;
        Refresh();
    }

    private void Refresh()
    {
        bool motion = !_preferences.Current.ReducedMotion;
        bool rain = _farm.Weather == WeatherKind.Rainy;
        bool seasonChanged = _lastSeason != _farm.SeasonIndex;
        _lastSeason = _farm.SeasonIndex;
        for (int i = 0; i < _foliage.Count; i++)
        {
            var (sprite, anchor) = _foliage[i];
            float sway = motion ? Mathf.Round(Mathf.Sin((float)_phase * (rain ? 3f : 1.5f) + i * .73f)) : 0;
            sprite.Position = anchor + new Vector2(sway, 0);
            if (seasonChanged) sprite.Modulate = FoliagePalette(_lastSeason);
        }
        foreach (var (sprite, origin, phase) in _smoke)
        {
            // The upgraded cottage chimney is on the opposite side of its roof.
            Vector2 chimney = sprite.GetParent().Name == "Cottage" && _farm.Tier != LandTier.Homestead
                ? new Vector2(23, origin.Y) : origin;
            float progress = ((float)_phase / 3f + phase) % 1f;
            sprite.Visible = motion && !rain;
            sprite.Position = chimney + new Vector2(Mathf.Round(progress * 9), -Mathf.Round(progress * 21));
            sprite.Modulate = new Color(1, 1, 1, (1 - progress) * .65f);
        }
        float energy = DayNightCycle.AmbientLanternEnergy(_farm.MinuteOfDay);
        foreach (PointLight2D light in _windows)
        {
            light.Enabled = energy > .001f;
            light.Energy = energy * .65f;
        }
    }
}
