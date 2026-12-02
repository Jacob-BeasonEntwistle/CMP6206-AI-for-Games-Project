// Creates an interface that can be added to each AI agent to help display stats in the UI

public interface IAIStatsProvider
{
    BasicAIStats GetBasicAIStats();
    SpecialAIStat[] GetSpecialAIStats();
}
