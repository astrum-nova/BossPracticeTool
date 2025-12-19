using HutongGames.PlayMaker;

namespace BossPracticeTool.bossHandlers;

[Handler]
public class SecondSentinel
{
    private const string BOSS_FSM_NAME = "SecondSentinel";
    public static void Setup()
    {
        BossPracticeToolPlugin.AddHandler(BOSS_FSM_NAME, Handler);
        BossPracticeToolPlugin.log($"{BOSS_FSM_NAME} handler initialized");
    }
    private static void Handler(FsmState __instance)
    {
        
    }
}