using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using HutongGames.PlayMaker;

namespace BossPracticeTool;

[BepInAutoPlugin(id: "io.github.astrum-nova.bosspracticetool")]
[BepInDependency("org.silksong-modding.fsmutil")]
public partial class BossPracticeToolPlugin : BaseUnityPlugin
{
    private static BossPracticeToolPlugin Instance { get; set; } = null!;
    private static readonly Dictionary<string, Action<FsmState>> HANDLERS = new();
    public static void AddHandler(string bossFsmName, Action<FsmState> handler)
    {
        if (HANDLERS.ContainsKey(bossFsmName)) log($"{bossFsmName} has a handler already, updating it to {handler.Method.DeclaringType.Name}.{handler.Method.Name}");;
        HANDLERS[bossFsmName] = handler;
    }
    private void Awake()
    {
        Instance = this;
        Harmony.CreateAndPatchAll(typeof(BossPracticeToolPlugin));
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
        
        var handlerTypes = Assembly.GetExecutingAssembly().GetTypes().Where(t => t.GetCustomAttribute<HandlerAttribute>() != null && !t.IsAbstract);
        foreach (var type in handlerTypes)
        {
            var setupMethod = type.GetMethod("Setup", BindingFlags.Public | BindingFlags.Static);
            if (setupMethod != null) setupMethod.Invoke(null, null); else log($"No Setup method found in the {type.Name} class! Make sure to include this:\npublic static void Setup()\n{{\n\tBossPracticeToolPlugin.AddHandler(BOSS_FSM_NAME, Handler);\n\tBossPracticeToolPlugin.log($\"{{BOSS_FSM_NAME}} handler initialized\");\n}}");
        }
    }
    [HarmonyPostfix]
    [HarmonyPatch(typeof(FsmState), "OnEnter")]
    private static void OnFsmStateEntered(FsmState __instance)
    {
        //! DEBUG
        //! log(__instance.Fsm.FsmComponent.name);
        //! DEBUG
        
        if (HANDLERS.TryGetValue(__instance.Fsm.FsmComponent.name, out var handler)) handler(__instance);
    }
    //! DEBUG
    private static readonly ManualLogSource logger = BepInEx.Logging.Logger.CreateLogSource("Boss Practice Tool");
    public static void log(string msg) => logger.LogInfo(msg);
    //! DEBUG
}

[AttributeUsage(AttributeTargets.Class)]
public class HandlerAttribute : Attribute;