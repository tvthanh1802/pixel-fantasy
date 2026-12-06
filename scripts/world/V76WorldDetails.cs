using Godot;

namespace PixelFantasy.World;

// Independent ground decals, not a baked map. Never changes navigation or quest state.
public static class V76WorldDetails
{
    public static void Add(TileMapLayer ground,TileMapLayer water,string asset,Vector2I[] cells)
    {
        var layer=new Node2D{Name="V76"+asset,ZIndex=1};ground.AddChild(layer);
        var texture=GD.Load<Texture2D>("res://assets/sprites/environment/v76/"+asset+".png");
        foreach(var cell in cells)
        {
            if(ground.GetCellSourceId(cell)<0 || water!=null&&water.GetCellSourceId(cell)>=0)continue;
            layer.AddChild(new Sprite2D{Texture=texture,Position=ground.MapToLocal(cell)});
        }
    }
}
