using HutongGames.PlayMaker;

namespace BossPracticeTool.bossHandlers;

[Handler]
public class LaceOne
{
    private const string BOSS_FSM_NAME = "Lace Boss1";
    private static string lastState = "";
    public static void Setup()
    {
        BossPracticeToolPlugin.AddHandler(BOSS_FSM_NAME, Handler);
        BossPracticeToolPlugin.log($"{BOSS_FSM_NAME} handler initialized");
    }
    private static void Handler(FsmState __instance)
    {
        UpdateTextGuide();
        var control = __instance.Fsm.FsmComponent;
        if (__instance.name == "CrossSlash?") control.SetState("Distance Check");
        if (__instance.name == "Far") switch (BossPracticeToolPlugin.GetPracticeState())
        {
            case PracticeState.ONE:
                control.SetState("Hop To Charge");
                break;
            case PracticeState.TWO:
                control.SetState("Hop To J Slash");
                break;
            case PracticeState.THREE:
                control.SetState("Hop To Combo");
                break;
            case PracticeState.FOUR:
                control.SetState("Counter Antic");
                break;
            case PracticeState.NINE:
                control.SetState("CrossSlash Aim");
                break;
        }
        if (__instance.name == "Close") switch (BossPracticeToolPlugin.GetPracticeState())
        {
            case PracticeState.ONE:
                control.SetState("Charge Antic");
                break;
            case PracticeState.TWO:
                control.SetState("J Slash Antic");
                break;
            case PracticeState.THREE:
                control.SetState("ComboSlash 1");
                break;
            case PracticeState.FOUR:
                control.SetState("Counter Antic");
                break;
            case PracticeState.FIVE:
            case PracticeState.SIX:
            case PracticeState.SEVEN:
            case PracticeState.EIGHT:
                control.SetState("Evade");
                break;
            case PracticeState.NINE:
                control.SetState("CrossSlash Aim");
                break;
        }
        if (__instance.name == "Evade Move") switch (BossPracticeToolPlugin.GetPracticeState())
        {
            case PracticeState.FIVE:
                control.SetState("J Slash Antic");
                break;
            case PracticeState.SIX:
                control.SetState("Charge Antic");
                break;
            case PracticeState.SEVEN:
                control.SetState("Hop To Combo");
                break;
            case PracticeState.EIGHT:
                control.SetState("CrossSlash Aim");
                break;
        }

        if (__instance.name is "Will Counter?" or "Slash Slam" && lastState == "Downstab Land") control.SetState("Idle");
        lastState = __instance.name;
    }

    private static void UpdateTextGuide()
    {
        switch (BossPracticeToolPlugin.GetPracticeState())
        {
            case PracticeState.ONE:
                BossPracticeToolPlugin.SetOverlayText("Lace (one)\n0: Normal\n[1]: Charge\n2: J Slash\n3: Combo Slash\n4: Counter\n5: Evade > J Slash\n6: Evade > Charge\n7: Evade > Combo\n8: Evade > Cross Slash\n9: Cross Slash");
                break;
            case PracticeState.TWO:
                BossPracticeToolPlugin.SetOverlayText("Lace (one)\n0: Normal\n1: Charge\n[2]: J Slash\n3: Combo Slash\n4: Counter\n5: Evade > J Slash\n6: Evade > Charge\n7: Evade > Combo\n8: Evade > Cross Slash\n9: Cross Slash");
                break;
            case PracticeState.THREE:
                BossPracticeToolPlugin.SetOverlayText("Lace (one)\n0: Normal\n1: Charge\n2: J Slash\n[3]: Combo Slash\n4: Counter\n5: Evade > J Slash\n6: Evade > Charge\n7: Evade > Combo\n8: Evade > Cross Slash\n9: Cross Slash");
                break;
            case PracticeState.FOUR:
                BossPracticeToolPlugin.SetOverlayText("Lace (one)\n0: Normal\n1: Charge\n2: J Slash\n3: Combo Slash\n[4]: Counter\n5: Evade > J Slash\n6: Evade > Charge\n7: Evade > Combo\n8: Evade > Cross Slash\n9: Cross Slash");
                break;
            case PracticeState.FIVE:
                BossPracticeToolPlugin.SetOverlayText("Lace (one)\n0: Normal\n1: Charge\n2: J Slash\n3: Combo Slash\n4: Counter\n[5]: Evade > J Slash\n6: Evade > Charge\n7: Evade > Combo\n8: Evade > Cross Slash\n9: Cross Slash");
                break;
            case PracticeState.SIX:
                BossPracticeToolPlugin.SetOverlayText("Lace (one)\n0: Normal\n1: Charge\n2: J Slash\n3: Combo Slash\n4: Counter\n5: Evade > J Slash\n[6]: Evade > Charge\n7: Evade > Combo\n8: Evade > Cross Slash\n9: Cross Slash");
                break;
            case PracticeState.SEVEN:
                BossPracticeToolPlugin.SetOverlayText("Lace (one)\n0: Normal\n1: Charge\n2: J Slash\n3: Combo Slash\n4: Counter\n5: Evade > J Slash\n6: Evade > Charge\n[7]: Evade > Combo\n8: Evade > Cross Slash\n9: Cross Slash");
                break;
            case PracticeState.EIGHT:
                BossPracticeToolPlugin.SetOverlayText("Lace (one)\n0: Normal\n1: Charge\n2: J Slash\n3: Combo Slash\n4: Counter\n5: Evade > J Slash\n6: Evade > Charge\n7: Evade > Combo\n[8]: Evade > Cross Slash\n9: Cross Slash");
                break;
            case PracticeState.NINE:
                BossPracticeToolPlugin.SetOverlayText("Lace (one)\n0: Normal\n1: Charge\n2: J Slash\n3: Combo Slash\n4: Counter\n5: Evade > J Slash\n6: Evade > Charge\n7: Evade > Combo\n8: Evade > Cross Slash\n[9]: Cross Slash");
                break;
            default:
                BossPracticeToolPlugin.SetOverlayText("Lace (one)\n[0]: Normal\n1: Charge\n2: J Slash\n3: Combo Slash\n4: Counter\n5: Evade > J Slash\n6: Evade > Charge\n7: Evade > Combo\n8: Evade > Cross Slash\n9: Cross Slash");
                break;
        }
    }
}