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
        BossPracticeToolPlugin.log(__instance.name);
    }
}