namespace Content.Shared._MACRO.StrangeMoods;

/// <summary>
///     System that handles 'moods', which are a randomly generated, mutable selection
///     of roleplay prompts that a player can engage with. Basically a more freeform
///     version of silicon laws.
/// </summary>
public abstract class SharedStrangeMoodsSystem : EntitySystem
{

    #region Mood-copying helper functions

    // Engine doesn't like casting StrangeMoodPrototype to StrangeMood and so on, so we copy the required data over manually
    public static StrangeMood CopyMood(StrangeMood mood)
    {
        return new StrangeMood
        {
            Conflicts = mood.Conflicts,
            MoodDesc = mood.MoodDesc,
            MoodName = mood.MoodName,
            MoodVars = mood.MoodVars,
            ProtoId = mood.ProtoId
        };
    }
    public static StrangeMoodDefinition CopyMood(StrangeMoodDefinition mood)
    {
        return new StrangeMoodDefinition
        {
            ActionViewMoods = mood.ActionViewMoods,
            Datasets = mood.Datasets,
            Moods = mood.Moods,
            MoodsChangedColor = mood.MoodsChangedColor,
            MoodsChangedMessage = mood.MoodsChangedMessage,
            MoodsChangedSound = mood.MoodsChangedSound,
            SharedMoodPrototype = mood.SharedMoodPrototype
        };
    }
    public static SharedMood CopyMood(SharedMood mood)
    {
        return new SharedMood
        {
            Moods = mood.Moods,
            Count = mood.Count,
            Dataset = mood.Dataset,
            UniqueId = mood.UniqueId
        };
    }
    #endregion
}
