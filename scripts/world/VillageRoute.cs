using System.Collections.Generic;
using Godot;

namespace PixelFantasy.World;

// Cardinal grid search with swept collider checks on every edge; never teleports.
public static class VillageRoute
{
    private static readonly Vector2I[] Directions={new(1,0),new(0,1),new(-1,0),new(0,-1)};
    public static Queue<Vector2> Find(Vector2 start,Vector2 goal,System.Func<Vector2,Vector2,bool> clear)
    {
        const int step=8;
        var result=new Queue<Vector2>();
        var origin=new Vector2I(Mathf.RoundToInt(start.X/step),Mathf.RoundToInt(start.Y/step));
        var queue=new Queue<Vector2I>();var parents=new Dictionary<Vector2I,Vector2I>();
        queue.Enqueue(origin);parents[origin]=origin;
        Vector2 Pos(Vector2I p)=>p==origin?start:new Vector2(p.X*step,p.Y*step);
        while(queue.Count>0&&parents.Count<5000)
        {
            var here=queue.Dequeue();var pos=Pos(here);
            if(pos.DistanceTo(goal)<=12&&clear(pos,goal))
            {
                var stack=new Stack<Vector2>();stack.Push(goal);
                while(here!=origin){stack.Push(Pos(here));here=parents[here];}
                foreach(var point in stack)result.Enqueue(point);
                return result;
            }
            foreach(var dir in Directions)
            {
                var next=here+dir;
                if(next.X<2||next.Y<2||next.X>77||next.Y>42||parents.ContainsKey(next)||!clear(pos,Pos(next)))continue;
                parents[next]=here;queue.Enqueue(next);
            }
        }
        return result;
    }
}
