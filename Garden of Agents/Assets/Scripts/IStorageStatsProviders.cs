// Creates an interface that can be added to each AI agent to help display stats in the UI

public interface IStorageStatsProvider
{
    BasicStorageStats GetBasicStorageStats();
    SpecialStorageStat[] GetSpecialStorageStats();
}
