using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BossPracticeTool;

[BepInAutoPlugin(id: "io.github.astrum-nova.bosspracticetool")]
[BepInDependency("org.silksong-modding.fsmutil")]
public partial class BossPracticeToolPlugin : BaseUnityPlugin
{
    private static BossPracticeToolPlugin Instance { get; set; } = null!;
    private static readonly Dictionary<string, Action<FsmState>> HANDLERS = new();
    private static PracticeState PRACTICE_STATE = PracticeState.ZERO;
    public static void AddHandler(string bossFsmName, Action<FsmState> handler)
    {
        if (HANDLERS.ContainsKey(bossFsmName)) log($"{bossFsmName} has a handler already, updating it to {handler.Method.DeclaringType.Name}.{handler.Method.Name}");;
        HANDLERS[bossFsmName] = handler;
    }
    public static PracticeState GetPracticeState() => PRACTICE_STATE;
    private void Awake()
    {
        Instance = this;
        Harmony.CreateAndPatchAll(typeof(BossPracticeToolPlugin));
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
        SceneManager.sceneLoaded += sceneLoadSetup;
        
        var handlerTypes = Assembly.GetExecutingAssembly().GetTypes().Where(t => t.GetCustomAttribute<HandlerAttribute>() != null && !t.IsAbstract);
        foreach (var type in handlerTypes)
        {
            var setupMethod = type.GetMethod("Setup", BindingFlags.Public | BindingFlags.Static);
            if (setupMethod != null) setupMethod.Invoke(null, null); else log($"No Setup method found in the {type.Name} class! Make sure to include this:\npublic static void Setup()\n{{\n\tBossPracticeToolPlugin.AddHandler(BOSS_FSM_NAME, Handler);\n\tBossPracticeToolPlugin.log($\"{{BOSS_FSM_NAME}} handler initialized\");\n}}");
        }
        SetOverlayText("NO BOSS HANDLER LOADED");
    }
    private static void sceneLoadSetup(Scene scene, LoadSceneMode mode)
    {
        log(scene.name);
    }
    [HarmonyPostfix]
    [HarmonyPatch(typeof(FsmState), "OnEnter")]
    private static void OnFsmStateEntered(FsmState __instance)
    {
        //! DEBUG
        log($"[{__instance.Fsm.FsmComponent.name}]");
        //! DEBUG
        
        if (HANDLERS.TryGetValue(__instance.Fsm.FsmComponent.name, out var handler)) handler(__instance);
    }
    //! DEBUG
    private static readonly ManualLogSource logger = BepInEx.Logging.Logger.CreateLogSource("Boss Practice Tool");
    public static void log(string msg) => logger.LogInfo(msg);
    //! DEBUG
    private static Text? overlayText;
    private static GameObject? overlayCanvas;
    private static void CreateOverlay()
    {
        if (overlayCanvas != null) return;

        overlayCanvas = new GameObject("BossPracticeToolCanvas");
        GameObject.DontDestroyOnLoad(overlayCanvas);

        var canvas = overlayCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        overlayCanvas.AddComponent<CanvasScaler>();
        var canvasGroup = overlayCanvas.AddComponent<CanvasGroup>();
        canvasGroup.interactable = false;   // Prevents the UI from being "interactable"
        canvasGroup.blocksRaycasts = false; // This is the magic line that lets clicks pass through
        var textObj = new GameObject("PracticeText");
        textObj.transform.SetParent(overlayCanvas.transform, false);

        overlayText = textObj.AddComponent<Text>();
        overlayText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        overlayText.fontSize = 24;
        overlayText.color = Color.white;
        overlayText.alignment = TextAnchor.UpperLeft;
        var outline = overlayText.gameObject.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(1f, -1f);
        overlayText.horizontalOverflow = HorizontalWrapMode.Wrap;
        overlayText.verticalOverflow   = VerticalWrapMode.Overflow;
        var rect = overlayText.rectTransform;
        rect.anchorMin = new Vector2(0.045f, 0f);
        rect.anchorMax = new Vector2(0f, 0.8f);
        rect.pivot = new Vector2(0f, 0f);
        rect.offsetMin = new Vector2(10f, 10f);
        rect.offsetMax = new Vector2(610f, -10f);
        overlayText.raycastTarget = false;
    }
    public static void SetOverlayText(string text)
    {
        if (overlayText == null) CreateOverlay();
        overlayText!.text = $"Boss Practice Tool\n" + text;
    }
    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.Alpha0)) PRACTICE_STATE = PracticeState.ZERO;
        if (Input.GetKeyUp(KeyCode.Alpha1)) PRACTICE_STATE = PracticeState.ONE;
        if (Input.GetKeyUp(KeyCode.Alpha2)) PRACTICE_STATE = PracticeState.TWO;
        if (Input.GetKeyUp(KeyCode.Alpha3)) PRACTICE_STATE = PracticeState.THREE;
        if (Input.GetKeyUp(KeyCode.Alpha4)) PRACTICE_STATE = PracticeState.FOUR;
        if (Input.GetKeyUp(KeyCode.Alpha5)) PRACTICE_STATE = PracticeState.FIVE;
        if (Input.GetKeyUp(KeyCode.Alpha6)) PRACTICE_STATE = PracticeState.SIX;
        if (Input.GetKeyUp(KeyCode.Alpha7)) PRACTICE_STATE = PracticeState.SEVEN;
        if (Input.GetKeyUp(KeyCode.Alpha8)) PRACTICE_STATE = PracticeState.EIGHT;
        if (Input.GetKeyUp(KeyCode.Alpha9)) PRACTICE_STATE = PracticeState.NINE;
    }
}

[AttributeUsage(AttributeTargets.Class)]
public class HandlerAttribute : Attribute;

public enum PracticeState
{
    ZERO = 0, // ZERO IS USED TO SET BOSS FSM BACK TO UNMODIFIED BEHAVIOUR
    ONE = 1,
    TWO = 2,
    THREE = 3,
    FOUR = 4,
    FIVE = 5,
    SIX = 6,
    SEVEN = 7,
    EIGHT = 8,
    NINE = 9,
    TEN = 10,
}