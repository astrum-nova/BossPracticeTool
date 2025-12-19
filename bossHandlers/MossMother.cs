using System;
using HutongGames.PlayMaker;

namespace BossPracticeTool.bossHandlers;

[Handler]
public class MossMother
{
    private const string BOSS_FSM_NAME = "Mossbone Mother";
    public static void Setup()
    {
        BossPracticeToolPlugin.AddHandler(BOSS_FSM_NAME, Handler);
        BossPracticeToolPlugin.log($"{BOSS_FSM_NAME} handler initialized");
    }
    private static void Handler(FsmState __instance)
    {
        UpdateTextGuide();
        var control = __instance.Fsm.FsmComponent;
        if (__instance.name == "Move Choice") switch (BossPracticeToolPlugin.GetPracticeState())
        {
            case PracticeState.ONE:
                control.SetState("Slam Antic");
                break;
            case PracticeState.TWO:
                control.SetState("Swoop Antic");
                break;
        }
    }

    private static void UpdateTextGuide()
    {
        switch (BossPracticeToolPlugin.GetPracticeState())
        {
            case PracticeState.ONE:
                BossPracticeToolPlugin.SetOverlayText("Moss Mother\n0: Normal\n[1]: Slam\n2: Swoop");
                break;
            case PracticeState.TWO:
                BossPracticeToolPlugin.SetOverlayText("Moss Mother\n0: Normal\n1: Slam\n[2]: Swoop");
                break;
            default:
                BossPracticeToolPlugin.SetOverlayText("Moss Mother\n[0]: Normal\n1: Slam\n2: Swoop");
                break;
        }
    }
}