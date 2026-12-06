using System;
using System.IO;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Godot;
using PixelFantasy.Core;
using PixelFantasy.Player;
using PixelFantasy.Systems;
using PixelFantasy.UI;
using PixelFantasy.World;

namespace PixelFantasy.Tests;

public partial class Week09OnboardingTest : Node
{
    private int _failures;
    private string _path="user://week09_test_"+Guid.NewGuid().ToString("N")+".json";
    public override void _Ready(){ProcessMode=ProcessModeEnum.Always;CallDeferred(MethodName.Run);}
    private async void Run()
    {
        SceneTree tree=GetTree();
        try{if(tree.CurrentScene==this)tree.CurrentScene=null;await Cases(tree);}
        catch(Exception ex){_failures++;GD.PushError(ex.ToString());}
        finally{File.Delete(ProjectSettings.GlobalizePath(_path));tree.Quit(_failures==0?0:1);}
    }
    private async Task Cases(SceneTree tree)
    {
        var save=tree.Root.GetNode<SaveSession>("SaveSession");save.ActivePath=_path;
        var profile=tree.Root.GetNode<ProfileSession>("ProfileSession");
        var farm=tree.Root.GetNode<FarmingSession>("FarmingSession");
        var inv=tree.Root.GetNode<SessionInventory>("SessionInventory");
        var scenes=tree.Root.GetNode<SceneManager>("SceneManager");
        Check("TC-337", ProfileSession.ValidName("Ánh Dương") && ProfileSession.ValidName("A-B") && !ProfileSession.ValidName(" ") && !ProfileSession.ValidName("a\nb") && !ProfileSession.ValidName(new string('a',21)));
        Check("TC-338", ProfileSession.ValidOutfit("azure") && !ProfileSession.ValidOutfit("unknown") && !ProfileSession.ValidFlags((GuideFlags)32));
        foreach(string outfit in new[]{"classic","azure","ember"})
        {
            var frames=ProfileSession.Frames(outfit);
            bool valid=frames.GetAnimationNames().Length==16;
            foreach(var name in frames.GetAnimationNames())valid &= frames.GetFrameCount(name)==4 && frames.GetFrameTexture(name,0).GetSize()==new Vector2(32,32);
            Check("TC-339-"+outfit,valid);
        }
        foreach(string outfit in ProfileSession.Outfits) { var frames=ProfileSession.Frames(outfit,"female"); Check("V33-female-"+outfit,frames.GetAnimationNames().Length==16 && frames.GetFrameTexture("idle_down",0).GetSize()==new Vector2(32,32)); }
        save.NewGame();profile.Restore("Old", "ember",GuideFlags.Water,true);farm.Farm.AdvanceDay();
        Check("TC-340",save.TrySave("greenhaven",out _,_path));
        string local=ProjectSettings.GlobalizePath(_path);string original=File.ReadAllText(local);var oldJson=JsonNode.Parse(original).AsObject();oldJson.Remove("Gender");oldJson.Remove("Appearance");original=oldJson.ToJsonString();File.WriteAllText(local,original);
        tree.ChangeSceneToFile(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        var menu=(TitleMenu)tree.CurrentScene;Check("V32-confirm-new",!menu.StartNew()&&menu.StartNew());await Wait(tree,scenes,CharacterCreation.Path);
        var create=(CharacterCreation)tree.CurrentScene;
        var form=create.GetNode<Control>("Form");
        var preview=form.GetNode<TextureRect>("Preview");
        Check("TC-V33-creation-preview",preview.Size==new Vector2(192,192)&&preview.TextureFilter==CanvasItem.TextureFilterEnum.Nearest);
        var controls=new[]{"NameInput","Male","Female","classic","azure","ember","violet","sunset","RandomOutfit","HairColor","EyeColor","SkinColor","WalkPreview","Cancel","Confirm","RotatePrevious","Rotate","Wardrobe","Season0","Season1","Season2","Season3","Swatch0_0","Swatch0_1","Swatch0_2","Swatch0_3","Swatch1_0","Swatch1_1","Swatch1_2","Swatch1_3","Swatch2_0","Swatch2_1","Swatch2_2","Swatch2_3"};
        bool layout=true;
        for(int i=0;i<controls.Length;i++)
        {
            var bounds=form.GetNode<Control>(controls[i]).GetRect();
            layout &= new Rect2(0,0,640,360).Encloses(bounds) && !bounds.Intersects(preview.GetRect());
            for(int j=0;j<i;j++)layout &= !bounds.Intersects(form.GetNode<Control>(controls[j]).GetRect());
        }
        Check("TC-V33-creation-layout",layout);
        Check("TC-V6-CREATOR-ART",form.GetNode<TextureRect>("CreatorBackplate").Texture?.GetSize()==new Vector2(640,360)&&form.GetNode<TextureRect>("WalkFrame3").Texture!=null);
        form.GetNode<Button>("Swatch0_2").EmitSignal(BaseButton.SignalName.Pressed);
        form.GetNode<Button>("Season2").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-V6-CREATOR-SWATCH",form.GetNode<Button>("Swatch0_2").ThemeTypeVariation==AetherButtonSkin.Selected&&form.GetNode<Button>("Season2").ThemeTypeVariation==AetherButtonSkin.Selected);
        form.GetNode<Button>("Swatch0_0").EmitSignal(BaseButton.SignalName.Pressed);create.CycleAppearance(3);create.CycleAppearance(3);
        form.GetNode<Button>("RotatePrevious").EmitSignal(BaseButton.SignalName.Pressed);
        var rotated=(AtlasTexture)preview.Texture;
        form.GetNode<Button>("Rotate").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-V33-creation-rotation",rotated.Region!=((AtlasTexture)preview.Texture).Region);

        Check("TC-341",create.GetNode<TextureRect>("TravellingSeason").Texture.GetSize()==new Vector2(640,360) && create.GetNode<TextureRect>("TravellingSeason").Texture.ResourcePath.EndsWith("travelling_season_v58.png"));
        Check("TC-342",profile.PlayerName=="Old" && farm.Farm.Day==2);
        create.GetNode<LineEdit>("Form/NameInput").Text=" ";Check("TC-343",!create.ConfirmProfile());
        create.GetNode<LineEdit>("Form/NameInput").Text="Neri";create.SelectOutfit(1);
        Check("TC-344",((AtlasTexture)create.GetNode<TextureRect>("Form/Preview").Texture).Atlas.ResourcePath.EndsWith("wanderer_azure.png"));
        create.SelectGender("female");Check("V33-preview-female",((AtlasTexture)create.GetNode<TextureRect>("Form/Preview").Texture).Atlas.ResourcePath.EndsWith("wanderer_female_azure.png"));create.SelectGender("male");
        var originalAtlas=((AtlasTexture)preview.Texture).Atlas.GetImage().GetData();
        create.CycleAppearance(0);create.CycleAppearance(1);create.CycleAppearance(2);
        Check("TC-V41-preview-colors",!System.Linq.Enumerable.SequenceEqual(originalAtlas,((AtlasTexture)preview.Texture).Atlas.GetImage().GetData()));
        Check("TC-V41-preview-cached",ReferenceEquals(ProfileSession.Frames("azure","male",new CharacterAppearance(1,1,1)),ProfileSession.Frames("azure","male",new CharacterAppearance(1,1,1))));
        Check("TC-345",create.ConfirmProfile()&&create.GetNode<Control>("Prologue").Visible&&create.AdvanceStory());
        create.Back();create.Back();Check("TC-346",create.GetNode<Control>("Form").Visible);
        create.Cancel();await Wait(tree,scenes,SaveSession.MenuPath);
        Check("TC-347",profile.PlayerName=="Old"&&farm.Farm.Day==2&&File.ReadAllText(local)==original);
        menu=(TitleMenu)tree.CurrentScene;Check("V32-confirm-retry",!menu.StartNew()&&menu.StartNew());await Wait(tree,scenes,CharacterCreation.Path);
        create=(CharacterCreation)tree.CurrentScene;create.GetNode<LineEdit>("Form/NameInput").Text="  Neri  ";create.SelectOutfit(1);create.SelectGender("female");
        Check("TC-348",create.ConfirmProfile()&&create.AdvanceStory()&&create.AdvanceStory()&&create.AdvanceStory());
        await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        var village=(GreenhavenWorld)tree.CurrentScene;
        var player=village.GetNode<PlayerController>("Entities/Player");
        Check("TC-349",profile.PlayerName=="Neri"&&profile.Gender=="female"&&profile.Outfit=="azure"&&profile.Completed==GuideFlags.None&&farm.Farm.Day==1&&File.ReadAllText(local)==original);
        Check("TC-350",player.GetNode<PlayerAnimation>("AnimatedSprite2D").SpriteFrames.ResourcePath.EndsWith("wanderer_female_azure_frames.tres"));
        var guide=village.GetNode<GuideHud>("GuideHud");
        var customized=new CharacterAppearance(2,3,2);
        Check("TC-V41-customize",profile.TrySetAppearance(customized)&&!profile.TrySetAppearance(new CharacterAppearance(4,0,0))&&profile.Appearance==customized);
        Check("TC-V41-world-appearance",ReferenceEquals(player.GetNode<PlayerAnimation>("AnimatedSprite2D").SpriteFrames,ProfileSession.Frames("azure","female",customized)));
        Check("TC-351",guide.GetNode<Label>("Root/Hint").Text.Contains(LocaleText.T("E: Open the storage chest; click seeds to take them."))&&guide.GetNode<AudioStreamPlayer>("MilestoneChime").Stream!=null&&village.HasNode("AmbientMotes"));
        player.GlobalPosition=village.GetNode<Node2D>("Entities/StorageChest").GlobalPosition;
        Check("TC-352",village.TryInteract()&&profile.Completed.HasFlag(GuideFlags.Chest));
        inv.Chest.TryTransferTo(0,inv.Bag,1);village.CloseInventory();
        FarmPlot plot=null;foreach(Node n in village.Entities.GetChildren())if(n is FarmPlot f){plot=f;break;}
        player.GlobalPosition=plot.GlobalPosition;
        Check("TC-353",village.TryInteract()&&profile.Completed.HasFlag(GuideFlags.Plant));
        Check("TC-354",village.TryInteract()&&profile.Completed.HasFlag(GuideFlags.Water));
        Check("TC-355",!village.TryInteract());
        player.GlobalPosition=new Vector2(171,240);
        Check("TC-356",village.TryInteract()&&profile.Completed.HasFlag(GuideFlags.Rest));
        player.GlobalPosition=village.GetNode<Elara>("Entities/Elara").GlobalPosition+new Vector2(0,20);
        Check("TC-357",village.TryInteract()&&profile.Completed==GuideFlags.Complete);
        village.GetNode<ElaraHud>("ElaraHud").Close();
        guide.GetNode<Button>("Root/Toggle").EmitSignal(BaseButton.SignalName.Pressed);
        Check("TC-358",profile.GuideHidden&&!guide.GetNode<Label>("Root/Hint").Visible);
        Check("TC-359",save.TrySave("greenhaven",out _,_path)&&save.TryRead(out SaveData snapshot,out _,_path)&&snapshot.Schema==3&&snapshot.PlayerName=="Neri"&&snapshot.Outfit=="azure"&&snapshot.Gender=="female"&&snapshot.Appearance==customized&&snapshot.GuideCompleted==GuideFlags.Complete&&snapshot.GuideHidden);
        Check("V33-restore-female",save.TryRead(out var femaleSave,out _,_path)&&save.TryRestore(femaleSave)&&profile.Gender=="female"&&profile.Appearance==customized);
        var json=JsonNode.Parse(File.ReadAllText(local)).AsObject();
        json["Gender"]="invalid";File.WriteAllText(local,json.ToJsonString());Check("V33-invalid-gender",!save.TryRead(out _,out _,_path));json["Gender"]="female";
        json["Appearance"]=new JsonObject{{"Hair",999},{"Eyes",0},{"Skin",0}};File.WriteAllText(local,json.ToJsonString());Check("TC-V41-invalid-color",!save.TryRead(out _,out _,_path));json.Remove("Appearance");
        json["Outfit"]="bad";File.WriteAllText(local,json.ToJsonString());Check("TC-360",!save.TryRead(out _,out _,_path)&&profile.Outfit=="azure");
        json["Schema"]=1; foreach(string key in new[]{"PlayerName","Outfit","Gender","GuideCompleted","GuideHidden"})json.Remove(key);
        File.WriteAllText(local,json.ToJsonString());
        Check("TC-361",save.TryRead(out SaveData legacy,out _,_path)&&save.TryRestore(legacy)&&profile.PlayerName=="Wanderer"&&profile.Outfit=="classic"&&profile.GuideHidden&&farm.Farm.Day==2);
        profile.Observe(GuideFlags.Elara);profile.Observe(GuideFlags.Chest);
        Check("TC-362",profile.Completed==(GuideFlags.Elara|GuideFlags.Chest)&&profile.Hint.Contains("Plant"));
        File.WriteAllText(local,original);scenes.ChangeScene(SaveSession.MenuPath);await Wait(tree,scenes,SaveSession.MenuPath);
        Check("TC-363",((TitleMenu)tree.CurrentScene).ContinueGame());await Wait(tree,scenes,GreenwoodWorld.VillagePath);
        village=(GreenhavenWorld)tree.CurrentScene;player=village.GetNode<PlayerController>("Entities/Player");
        Check("TC-364",profile.PlayerName=="Old"&&profile.Gender=="male"&&profile.Appearance==default&&profile.GuideHidden&&player.GetNode<PlayerAnimation>("AnimatedSprite2D").SpriteFrames.ResourcePath.EndsWith("wanderer_ember_frames.tres"));
        player.GlobalPosition=village.GetNode<Node2D>("Entities/ForestGate").GlobalPosition;village.TryInteract();await Wait(tree,scenes,GreenwoodWorld.Path);
        Check("TC-365",tree.CurrentScene.GetNode<PlayerAnimation>("Entities/Player/AnimatedSprite2D").SpriteFrames.ResourcePath.EndsWith("wanderer_ember_frames.tres")&&tree.CurrentScene.HasNode("AmbientMotes"));
    }
    private static async Task Wait(SceneTree tree,SceneManager scenes,string path)
    {
        for(int i=0;i<240;i++){if(!scenes.IsTransitioning&&tree.CurrentScene?.SceneFilePath==path)return;await tree.ToSignal(tree,SceneTree.SignalName.ProcessFrame);}
        throw new TimeoutException(path);
    }
    private void Check(string id,bool ok){GD.Print(id+(ok?": PASS":": FAIL"));if(!ok)_failures++;}
}
