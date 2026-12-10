namespace Project.Quests
{
    /// <summary>
    /// Whether a quest can be accepted right now, and if not, why.
    /// </summary>
    public enum QuestAvailability
    {
        Available,
        PrerequisiteMissing,
        LevelTooLow
    }

    /// <summary>
    /// Pure rules deciding a quest's <see cref="QuestAvailability"/>, kept apart from
    /// <see cref="QuestManager"/> so they can be tested without a running player.
    /// </summary>
    public static class QuestAvailabilityRules
    {
        /// <summary>
        /// Evaluates the prerequisite quest and the minimum base level of a quest.
        /// </summary>
        /// <param name="prerequisiteCompleted">True when the quest has no prerequisite or it is already completed.</param>
        /// <param name="minimumBaseLevel">The base level the quest requires.</param>
        /// <param name="playerBaseLevel">The player's current base level.</param>
        /// <returns>The availability, checking the prerequisite first.</returns>
        public static QuestAvailability Evaluate(bool prerequisiteCompleted, int minimumBaseLevel, int playerBaseLevel)
        {
            if (!prerequisiteCompleted)
            {
                return QuestAvailability.PrerequisiteMissing;
            }

            return playerBaseLevel < minimumBaseLevel ? QuestAvailability.LevelTooLow : QuestAvailability.Available;
        }
    }
}
