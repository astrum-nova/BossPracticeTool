using System;
using HutongGames.PlayMaker;

namespace BossPracticeTool.bossHandlers;

[Handler]
public class BellBeast
{
    private const string BOSS_FSM_NAME = "Bone Beast";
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
                control.SetState("Emerge Antic C");
                break;
            case PracticeState.TWO:
                control.SetState("Emerge Antic L");
                break;
            case PracticeState.THREE:
                control.SetState("Burst Pos");
                break;
            case PracticeState.FOUR:
                control.SetState("Rage Pos");
                break;
        } else if (__instance.name == "Bell Burst?") control.SetState("Choose Dir");
    }

    private static void UpdateTextGuide()
    {
        switch (BossPracticeToolPlugin.GetPracticeState())
        {
            case PracticeState.ONE:
                BossPracticeToolPlugin.SetOverlayText("Bell Beast\n0: Normal\n[1]: Charge\n2: Leap\n3: Burst\n4: Rage");
                break;
            case PracticeState.TWO:
                BossPracticeToolPlugin.SetOverlayText("Bell Beast\n0: Normal\n1: Charge\n[2]: Leap\n3: Burst\n4: Rage");
                break;
            case PracticeState.THREE:
                BossPracticeToolPlugin.SetOverlayText("Bell Beast\n0: Normal\n1: Charge\n2: Leap\n[3]: Burst\n4: Rage");
                break;
            case PracticeState.FOUR:
                BossPracticeToolPlugin.SetOverlayText("Bell Beast\n0: Normal\n1: Charge\n2: Leap\n3: Burst\n[4]: Rage");
                break;
            default:
                BossPracticeToolPlugin.SetOverlayText("Bell Beast\n[0]: Normal\n1: Charge\n2: Leap\n3: Burst\n4: Rage");
                break;
        }
    }
}