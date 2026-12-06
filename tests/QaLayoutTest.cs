using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class QaLayoutTest : Node
{
    private int _failures;
    public override void _Ready() => CallDeferred(MethodName.Run);

    private void Check(string id, bool pass)
    {
        GD.Print($"TC-QA-{id}: {(pass ? "PASS" : "FAIL")}");
        if (!pass) _failures++;
    }

    private async void Run()
    {
        SceneTree tree = GetTree();
        try
        {
            if (tree.CurrentScene == this) tree.CurrentScene = null;
            var save = tree.Root.GetNode<SaveSession>("SaveSession");
            var prefs = tree.Root.GetNode<PreferenceSession>("PreferenceSession");
            save.NewGame();
            tree.Root.GetNode<GameManager>("GameManager").StartGame();
            var scenes = tree.Root.GetNode<SceneManager>("SceneManager");
            if (scenes.ChangeScene(GreenwoodWorld.VillagePath) != Error.Ok) throw new InvalidOperationException("Village transition failed");
            for (int i = 0; i < 240 && tree.CurrentScene?.SceneFilePath != GreenwoodWorld.VillagePath; i++)
                await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            var world = (GreenhavenWorld)tree.CurrentScene;
            var hud = world.GetNode<InventoryHud>("InventoryHud");
            var root = hud.GetNode<Control>("HUD");
            var player = world.Entities.GetNode<PlayerController>("Player");
            var pad = root.GetNode<MovementPad>("MovementPad");
            Check("clock", root.GetNode<Label>("ClockTime").Text == tree.Root.GetNode<FarmingSession>("FarmingSession").Farm.ClockText);
            Check("mouse", root.MouseFilter == Control.MouseFilterEnum.Ignore &&
                root.GetNode<Button>("QuickBag").MouseFilter == Control.MouseFilterEnum.Stop);
            Check("gamepad-mappings", new[]{InputActions.MoveUp,InputActions.MoveDown,InputActions.MoveLeft,InputActions.MoveRight,InputActions.Interact,InputActions.Attack,InputActions.Inventory}.All(a=>InputMap.ActionGetEvents(a).Any(e=>e is InputEventJoypadButton || e is InputEventJoypadMotion)));
            Check("keys", InputMap.ActionGetEvents(InputActions.MoveUp).Any(e => e is InputEventKey));
            Check("rmb", InputMap.ActionGetEvents(InputActions.Interact).Any(e => e is InputEventMouseButton b && b.ButtonIndex == MouseButton.Right));
            foreach (int scale in new[]{2,3,4,6})
            {
                var screen = new Vector2(640*scale,360*scale);
                bool contained = true;
                foreach (string name in new[]{"HeaderBackground","TimeFrame","HotbarFrame","VitalsFrame","QuickBag"})
                {
                    var control = root.GetNode<Control>(name);
                    var rect = new Rect2(control.Position*scale,control.Size*scale);
                    contained &= new Rect2(Vector2.Zero,screen).Encloses(rect);
                }
                Check("layout-"+(360*scale),contained);
                var hotbar = root.GetNode<Control>("HotbarFrame");
                var vitals = root.GetNode<Control>("VitalsFrame");
                Check("hud-overlap-"+scale, !hotbar.GetRect().Intersects(vitals.GetRect()));
            }
            foreach (bool touch in new[]{false,true})
            {
                float left=touch?114:8;
                foreach (Vector2 at in new[]{Vector2.Zero,new Vector2(640,360)})
                {
                    Vector2 position=InventoryHud.PromptPosition(at,350,touch);
                    Check("prompt-"+touch+"-"+at.X,position.X>=left && position.X+350<=490 && position.Y>=105 && position.Y<=278);
                }
            }
            Check("touch-enable",prefs.TryCommit(prefs.Current with { TouchControls=true }));
            await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            hud._Process(0);
            Check("pad-visible",pad.Visible);
            pad.Steer(pad.Size/2+new Vector2(34,0));
            Check("pad-steer",player.TouchDirection.IsEqualApprox(Vector2.Right));
            pad.Release();
            Check("pad-release",player.TouchDirection.IsZeroApprox());
            hud.Open(false);
            hud._Process(0);
            Check("modal-pad",!pad.Visible);
            var bag=tree.Root.GetNode<SessionInventory>("SessionInventory").Bag;
            var wood=GD.Load<ItemDefinition>("res://resources/items/wood.tres");
            bag.TryAdd(wood,1);
            int source=Enumerable.Range(0,bag.Capacity).First(i=>bag.GetSlot(i)?.Item.Id=="wood");
            int target=Enumerable.Range(16,Math.Max(0,bag.Capacity-16)).FirstOrDefault(i=>bag.GetSlot(i)==null);
            if(target>=16)
            {
                bag.Swap(source,target);
                var search=root.GetNode<LineEdit>("InventoryPanel/ItemSearch");
                search.Text="wood";search.EmitSignal(LineEdit.SignalName.TextChanged,search.Text);
                Check("search-all-pages",hud.BagPage==target/16);
                Check("search-stable-slot",bag.GetSlot(target)?.Item.Id=="wood");
            }
            var panel=root.GetNode<Panel>("InventoryPanel");
            var searchBox=panel.GetNode<LineEdit>("ItemSearch");
            searchBox.Text="wood";searchBox.EmitSignal(LineEdit.SignalName.TextChanged,"wood");
            hud.Close();hud.Open(false);
            Check("search-retained",searchBox.Text=="wood");
            var first=panel.GetNode<TextureButton>("BagSlot0");
            Check("focus-grid",first.GetNodeOrNull<TextureButton>(first.FocusNeighborRight)==panel.GetNode<TextureButton>("BagSlot1"));
            hud.Close();
            Check("fade-logical-close",!hud.IsOpen);
            hud.Open(false);
            foreach(int scale in new[]{2,3,4,6})
            {
                var bounds=new Rect2(Vector2.Zero,new Vector2(640,360)*scale);
                Check("inventory-bounds-"+scale,bounds.Encloses(new Rect2(panel.Position*scale,panel.Size*scale)));
            }
            hud.Close();
            var font = root.GetNode<Label>("RegionTitle").GetThemeFont("font");
            Check("birthday-wrap",FieldCatalog.DaysUntil(0,1,3,14)==1);
            Check("birthday-today",FieldCatalog.DaysUntil(0,6,0,6)==0);
            Check("catalog-seasons",FieldCatalog.CropSeasons(CropCatalog.Get(CropKind.Moonroot)).Split('/').Length==4);
            Check("font", "Tiếng Việt – Đường về Greenhaven ăâêôơưđ ĂÂÊÔƠƯĐ ệ ố ữ ắ ộ".All(c => font.HasChar(c)));
            Check("animation-cache",ReferenceEquals(PlayerAnimation.ResolveAnimation(Vector2.Down,true),PlayerAnimation.ResolveAnimation(Vector2.Down,true)));
            Check("animation-diagonal",PlayerAnimation.ResolveAnimation(Vector2.One,true)=="walk_down_right");
        }
        catch (Exception ex) { _failures++; GD.PushError(ex.ToString()); }
        finally { tree.Quit(_failures == 0 ? 0 : 1); }
    }
}
