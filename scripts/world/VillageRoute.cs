using System;
using System.Collections.Generic;
using Godot;

namespace PixelFantasy.World;

// Cardinal grid search with swept collider checks on every edge; never teleports.
public static class VillageRoute
{
    private static readonly Vector2I[] Directions={new(1,0),new(0,1),new(-1,0),new(0,-1)};
    public const float StationApproachRadius=20;

    // Prefer the exact station. If geometry has obstructed it, choose the nearest
    // reachable point inside the interaction radius, not a point across a wall.
    public static Queue<Vector2> Find(Vector2 start,Vector2 goal,Func<Vector2,Vector2,bool> clear,
        Rect2I? bounds=null,float approachRadius=0)
    {
        const int step=8;
        var area=bounds??new Rect2I(0,0,640,352);
        bool Inside(Vector2 p)=>p.X>=area.Position.X+8&&p.Y>=area.Position.Y+8&&
            p.X<=area.End.X-8&&p.Y<=area.End.Y-8;
        var origin=new Vector2I(Mathf.RoundToInt(start.X/step),Mathf.RoundToInt(start.Y/step));
        var queue=new Queue<Vector2I>();var parents=new Dictionary<Vector2I,Vector2I>();
        queue.Enqueue(origin);parents[origin]=origin;
        Vector2 Pos(Vector2I p)=>p==origin?start:new Vector2(p.X*step,p.Y*step);
        Queue<Vector2> Build(Vector2I here,Vector2 terminal)
        {
            var stack=new Stack<Vector2>();
            if(!Pos(here).IsEqualApprox(terminal))stack.Push(terminal);
            while(here!=origin){stack.Push(Pos(here));here=parents[here];}
            // A reachable approach may already be under the NPC's feet.
            if(stack.Count==0)stack.Push(terminal);
            return new Queue<Vector2>(stack);
        }
        Vector2I? nearest=null;float best=float.PositiveInfinity;
        while(queue.Count>0)
        {
            var here=queue.Dequeue();var pos=Pos(here);float distance=pos.DistanceTo(goal);
            if(distance<=12&&Inside(goal)&&clear(pos,goal))return Build(here,goal);
            if(approachRadius>0&&distance<=approachRadius&&distance<best&&Inside(pos)&&clear(pos,pos))
            {nearest=here;best=distance;}
            foreach(var dir in Directions)
            {
                var next=here+dir;
                if(parents.ContainsKey(next)||!Inside(Pos(next))||!clear(pos,Pos(next)))continue;
                parents[next]=here;queue.Enqueue(next);
            }
        }
        return nearest.HasValue?Build(nearest.Value,Pos(nearest.Value)):new Queue<Vector2>();
    }
}
