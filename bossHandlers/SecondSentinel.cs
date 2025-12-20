using HutongGames.PlayMaker;

namespace BossPracticeTool.bossHandlers;

[Handler]
public class SecondSentinel
{
    private const string BOSS_FSM_NAME = "Song Knight";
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
                control.SetState("Set DiveSlash");
                break;
            case PracticeState.TWO:
                control.SetState("Set Dash Attack");
                break;
            case PracticeState.THREE:
                control.SetState("Set Wind Slash");
                break;
            case PracticeState.FOUR:
                control.SetState("Set CrossSlash");
                break;
            case PracticeState.FIVE:
                control.SetState("Set Rising Slash");
                break;
        }
    }

    private static void UpdateTextGuide()
    {
        switch (BossPracticeToolPlugin.GetPracticeState())
        {
            case PracticeState.ONE:
                BossPracticeToolPlugin.SetOverlayText("Second Sentinel\n0: Normal\n[1]: Dive Slash\n2: Dash Attack\n3: Wind Slash\n4: Cross Slash\n5: Rising Slash");
                break;
            case PracticeState.TWO:
                BossPracticeToolPlugin.SetOverlayText("Second Sentinel\n0: Normal\n1: Dive Slash\n[2]: Dash Attack\n3: Wind Slash\n4: Cross Slash\n5: Rising Slash");
                break;
            case PracticeState.THREE:
                BossPracticeToolPlugin.SetOverlayText("Second Sentinel\n0: Normal\n1: Dive Slash\n2: Dash Attack\n[3]: Wind Slash\n4: Cross Slash\n5: Rising Slash");
                break;
            case PracticeState.FOUR:
                BossPracticeToolPlugin.SetOverlayText("Second Sentinel\n0: Normal\n1: Dive Slash\n2: Dash Attack\n3: Wind Slash\n[4]: Cross Slash\n5: Rising Slash");
                break;
            case PracticeState.FIVE:
                BossPracticeToolPlugin.SetOverlayText("Second Sentinel\n0: Normal\n1: Dive Slash\n2: Dash Attack\n3: Wind Slash\n4: Cross Slash\n[5]: Rising Slash");
                break;
            default:
                BossPracticeToolPlugin.SetOverlayText("Second Sentinel\n[0]: Normal\n1: Dive Slash\n2: Dash Attack\n3: Wind Slash\n4: Cross Slash\n5: Rising Slash");
                break;
        }
    }
}