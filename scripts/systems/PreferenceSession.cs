using System;
using System.IO;
using System.Text.Json;
using Godot;

namespace PixelFantasy.Systems;

public sealed record PlayerPreferences(int MasterVolume, bool ReducedMotion, bool LargeDialogue, bool HighContrastMap, int SfxVolume=70, int AmbienceVolume=45, string Language="en", int DisplayScale=3, bool TouchControls=false, bool Fullscreen=false, bool Vsync=true, int MusicVolume=55, int UiVolume=70, int DialogueSpeed=48)
{
    public static PlayerPreferences Defaults => new(80, false, false, false);
    public bool IsValid => DialogueSpeed is >= 0 and <= 96 && MusicVolume is >= 0 and <= 100 && UiVolume is >= 0 and <= 100 && MasterVolume is >= 0 and <= 100 && SfxVolume is >= 0 and <= 100 && AmbienceVolume is >= 0 and <= 100 && LocaleText.ValidLanguage(Language) && DisplayScale is >= 1 and <= 6;
}

public partial class PreferenceSession : Node
{
    public const string Path = "user://preferences_v1.json";
    internal string ActivePath { get; set; } = Path;
    public PlayerPreferences Current { get; private set; } = PlayerPreferences.Defaults;
    public event Action Changed;

    public override void _Ready()
    {
        EnsureBus("SFX");EnsureBus("Ambience");EnsureBus("Music");EnsureBus("UI");
        Load();
    }

    public bool Load()
    {
        PlayerPreferences next = PlayerPreferences.Defaults;
        bool loaded = false;
        try
        {
            string local = ProjectSettings.GlobalizePath(ActivePath);
            if (File.Exists(local) && new FileInfo(local).Length < 4096)
            {
                using JsonDocument document = JsonDocument.Parse(File.ReadAllText(local));
                var root = document.RootElement;
                int schema=root.GetProperty("Schema").GetInt32();
                if (schema is 1 or 2 or 3 or 4 or 5 or 6 or 7 or 8)
                {
                    var candidate = new PlayerPreferences(root.GetProperty("MasterVolume").GetInt32(),
                        root.GetProperty("ReducedMotion").GetBoolean(), root.GetProperty("LargeDialogue").GetBoolean(),
                        root.GetProperty("HighContrastMap").GetBoolean(),
                        schema>=2?root.GetProperty("SfxVolume").GetInt32():70,
                        schema>=2?root.GetProperty("AmbienceVolume").GetInt32():45,
                        schema>=3?root.GetProperty("Language").GetString():"en",
                        schema>=4?root.GetProperty("DisplayScale").GetInt32():3,
                        schema>=5&&root.GetProperty("TouchControls").GetBoolean(),
                        schema>=6&&root.GetProperty("Fullscreen").GetBoolean(),
                        schema<6||root.GetProperty("Vsync").GetBoolean(),
                        schema>=7?root.GetProperty("MusicVolume").GetInt32():55,
                        schema>=7?root.GetProperty("UiVolume").GetInt32():70,
                        schema>=8?root.GetProperty("DialogueSpeed").GetInt32():48);
                    if (candidate.IsValid) { next = candidate; loaded = true; }
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or FormatException or System.Collections.Generic.KeyNotFoundException) { }
        Apply(next);
        return loaded;
    }

    public bool TryCommit(PlayerPreferences value)
    {
        if (value is null || !value.IsValid) return false;
        string file = ProjectSettings.GlobalizePath(ActivePath), temp = file + ".tmp";
        try
        {
            string json = JsonSerializer.Serialize(new {Schema=8, value.MasterVolume, value.ReducedMotion, value.LargeDialogue, value.HighContrastMap,value.SfxVolume,value.AmbienceVolume,value.Language,value.DisplayScale,value.TouchControls,value.Fullscreen,value.Vsync,value.MusicVolume,value.UiVolume,value.DialogueSpeed});
            using (var stream = new FileStream(temp, FileMode.Create, System.IO.FileAccess.Write, FileShare.None))
            {
                stream.Write(System.Text.Encoding.UTF8.GetBytes(json));
                stream.Flush(true);
            }
            File.Move(temp, file, true);
            Apply(value);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException) { return false; }
        finally
        {
            try { if (File.Exists(temp)) File.Delete(temp); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static void EnsureBus(string name)
    {
        if(AudioServer.GetBusIndex(name)>=0)return;
        AudioServer.AddBus();int index=AudioServer.BusCount-1;AudioServer.SetBusName(index,name);AudioServer.SetBusSend(index,"Master");
    }
    private static void SetBus(string name,int value)
    {
        int index=AudioServer.GetBusIndex(name);
        AudioServer.SetBusMute(index,value==0);AudioServer.SetBusVolumeDb(index,Mathf.LinearToDb(Mathf.Max(0.001f,value/100f)));
    }
    private void Apply(PlayerPreferences value)
    {
        Current = value;
        LocaleText.SetLanguage(value.Language);
        SetBus("Music",value.MusicVolume);SetBus("UI",value.UiVolume);SetBus("Master",value.MasterVolume);SetBus("SFX",value.SfxVolume);SetBus("Ambience",value.AmbienceVolume);
        if(DisplayServer.GetName()!="headless")
        {
            var screen=DisplayServer.ScreenGetUsableRect();
            int fit=Math.Max(1,Math.Min(screen.Size.X/640,screen.Size.Y/360));
            int scale=Math.Min(value.DisplayScale,fit);
            var window=GetWindow();
            window.Mode=value.Fullscreen?Window.ModeEnum.Fullscreen:Window.ModeEnum.Windowed;
            DisplayServer.WindowSetVsyncMode(value.Vsync?DisplayServer.VSyncMode.Enabled:DisplayServer.VSyncMode.Disabled);
            if(window.Mode==Window.ModeEnum.Windowed)
            {
                window.Size=new Vector2I(640*scale,360*scale);
                window.Position=screen.Position+(screen.Size-window.Size)/2;
            }
        }
        Changed?.Invoke();
    }
}
