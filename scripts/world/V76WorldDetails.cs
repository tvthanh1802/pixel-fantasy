using Godot;

namespace PixelFantasy.World;

// Independent ground decals, not a baked map. Never changes navigation or quest state.
public static class V76WorldDetails
{
    public static void Add(TileMapLayer ground,TileMapLayer water,string asset,Vector2I[] cells)
    {
        var layer=new Node2D{Name="V76"+asset,ZIndex=1};ground.AddChild(layer);
        var texture=RuntimeTextureCache.Load("res://assets/sprites/environment/v76/"+asset+".png");
        foreach(var cell in cells)
        {
            if(ground.GetCellSourceId(cell)<0 || water!=null&&water.GetCellSourceId(cell)>=0)continue;
            layer.AddChild(new Sprite2D{Texture=texture,Position=ground.MapToLocal(cell)});
        }
    }
    // TileMapLayer for small gravel marks: separate from collision-bearing ground/water.
    public static void AddTrail(TileMapLayer ground,TileMapLayer water,Vector2I[] cells)
    {
        var atlas=new TileSetAtlasSource{Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/v76/path_gravel.png"),TextureRegionSize=new Vector2I(16,16)};
        atlas.CreateTile(Vector2I.Zero);
        var set=new TileSet{TileSize=new Vector2I(16,16)};set.AddSource(atlas,0);
        var layer=new TileMapLayer{Name="V76GravelTrail",TileSet=set,CollisionEnabled=false,ZIndex=1};ground.AddChild(layer);
        foreach(var cell in cells)if(ground.GetCellSourceId(cell)>=0&&(water==null||water.GetCellSourceId(cell)<0))layer.SetCell(cell,0,Vector2I.Zero);
    }

    public static Node2D Nook(World world,string name,Vector2I preferred,string art)
    {
        var ground=world.GetNodeOrNull<TileMapLayer>("Ground")??world.GetNode<TileMapLayer>("Environment/Ground");
        var walls=world.GetNodeOrNull<TileMapLayer>("Walls")??world.GetNodeOrNull<TileMapLayer>("Water")??world.GetNodeOrNull<TileMapLayer>("Environment/Water");
        // Select a walkable tile near the planned site, not an existing interaction or water edge.
        Vector2I? chosen=null;int best=int.MaxValue;
        foreach(var cell in ground.GetUsedCells())
        {
            int dx=cell.X-preferred.X,dy=cell.Y-preferred.Y,score=dx*dx+dy*dy;
            if(score>=best||score>36)continue;
            bool safe=true;
            foreach(var offset in new[]{Vector2I.Zero,Vector2I.Up,Vector2I.Down,Vector2I.Left,Vector2I.Right})
                if(ground.GetCellSourceId(cell+offset)<0||walls!=null&&walls.GetCellSourceId(cell+offset)>=0){safe=false;break;}
            if(!safe)continue;
            Vector2 point=ground.ToGlobal(ground.MapToLocal(cell));
            foreach(Node child in world.Entities.GetChildren())if(child is Node2D entity&&entity.GlobalPosition.DistanceSquaredTo(point)<30*30){safe=false;break;}
            if(!safe)continue;
            chosen=cell;best=score;
        }
        if(!chosen.HasValue)return null;
        var nook=new Node2D{Name=name};world.Entities.AddChild(nook);nook.GlobalPosition=ground.ToGlobal(ground.MapToLocal(chosen.Value));
        nook.AddChild(new Sprite2D{Name="Marker",Texture=RuntimeTextureCache.Load("res://assets/sprites/environment/v76/"+art+".png"),Position=new Vector2(0,-12)});
        return nook;
    }
}
