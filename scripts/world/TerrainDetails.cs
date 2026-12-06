using System.Collections.Generic;
using Godot;

namespace PixelFantasy.World;

// Static decorative ground marks, derived from actual tile centers. No collision changes.
public partial class TerrainDetails : Node2D
{
    private readonly List<(Vector2 Point,int Kind)> _marks=new();
    public int MarkCount=>_marks.Count;
    public void Configure(TileMapLayer ground,TileMapLayer excluded,bool mine)
    {
        if(ground==null)return;
        foreach(Vector2I cell in ground.GetUsedCells())
        {
            if(!mine&&excluded!=null&&excluded.GetCellSourceId(cell)<0&&
                (excluded.GetCellSourceId(cell+Vector2I.Up)>=0||excluded.GetCellSourceId(cell+Vector2I.Down)>=0||excluded.GetCellSourceId(cell+Vector2I.Left)>=0||excluded.GetCellSourceId(cell+Vector2I.Right)>=0))
            {
                int edgeHash=unchecked(cell.X*73856093^cell.Y*19349663)&int.MaxValue;
                if(edgeHash%3==0)_marks.Add((ToLocal(ground.ToGlobal(ground.MapToLocal(cell))).Round(),3));
            }
            if(!mine&&ground.GetCellAtlasCoords(cell).Y!=0)continue;
            if(excluded!=null&&excluded.GetCellSourceId(cell)>=0)continue;
            int hash=unchecked(cell.X*73856093^cell.Y*19349663)&int.MaxValue;
            if(hash%11!=0)continue;
            Vector2 p=ToLocal(ground.ToGlobal(ground.MapToLocal(cell))).Round();
            _marks.Add((p+new Vector2(hash%7-3,(hash/7)%7-3),mine?2:hash%3==0?1:0));
        }
        QueueRedraw();
    }
    public override void _Draw()
    {
        foreach(var mark in _marks)
        {
            Vector2 p=mark.Point;
            if(mark.Kind==3)
            {
                DrawRect(new Rect2(p+new Vector2(-2,0),new Vector2(4,2)),new Color("b6b39a"));
                DrawRect(new Rect2(p+new Vector2(2,-2),new Vector2(1,3)),new Color("6c9a6f"));
            }
            else if(mark.Kind==2)
            {
                DrawRect(new Rect2(p,new Vector2(3,1)),new Color("4a5269"));
                DrawRect(new Rect2(p+Vector2.Down,new Vector2(2,1)),new Color("9199a9"));
            }
            else if(mark.Kind==1)
            {
                DrawRect(new Rect2(p,new Vector2(2,1)),new Color("e4d18a"));
                DrawRect(new Rect2(p+Vector2.Down,new Vector2(1,2)),new Color("658d53"));
            }
            else
            {
                DrawRect(new Rect2(p,new Vector2(1,2)),new Color("537b46"));
                DrawRect(new Rect2(p+new Vector2(2,1),new Vector2(1,1)),new Color("a5bc72"));
            }
        }
    }
}
