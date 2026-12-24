using System;
using System.Collections.Generic;
using Barotrauma;
using Barotrauma.LuaCs;
using Barotrauma.LuaCs.Data;
using Microsoft.Xna.Framework.Input;

public partial class QuickCalloutsPlugin : IAssemblyPlugin
{
    const int Slots = 12;
    const string HookName = "QuickCallouts.think";

    public IConfigService ConfigService { get; set; }
    public IPluginManagementService PluginService { get; set; }
    public ILoggerService LoggerService { get; set; }

    readonly List<(ISettingBase<string> Text, ISettingBase<string> Key)> slots = new();

    public void Initialize() { }
    public void PreInitPatching() { }

    public void OnLoadCompleted()
    {
        if (!PluginService.TryGetPackageForPlugin<QuickCalloutsPlugin>(out var pkg)) return;

        for (int i = 1; i <= Slots; i++)
        {
            if (ConfigService.TryGetConfig(pkg, $"Slot{i}Text", out ISettingBase<string> text) &&
                ConfigService.TryGetConfig(pkg, $"Slot{i}Key", out ISettingBase<string> key))
                slots.Add((text, key));
            else LoggerService.LogError($"QuickCallouts: slot {i} config missing");
        }

        LuaCsSetup.Instance.Hook.Add("think", HookName, _ => { Think(); return null; });
        LoggerService.Log($"QuickCallouts loaded, {slots.Count} slots");
    }

    void Think()
    {
        if (GameMain.Client == null || GUI.KeyboardDispatcher.Subscriber != null) return;

        foreach (var (text, key) in slots)
        {
            if (string.IsNullOrWhiteSpace(text.Value)) continue;
            if (Enum.TryParse(key.Value?.Trim(), true, out Keys k) && k != Keys.None && PlayerInput.KeyHit(k))
                GameMain.Client.SendChatMessage(text.Value);
        }
    }

    public void Dispose() => LuaCsSetup.Instance?.Hook.Remove("think", HookName);
}
