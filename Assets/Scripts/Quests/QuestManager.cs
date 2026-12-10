using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Project.Character.Combat;
using Project.Character.Movement;
using Project.Combat;
using Project.Items;
using Project.Persistence;

namespace Project.Quests
{
    /// <summary>
    /// Owns every quest the player has accepted or completed. Creates one
    /// <see cref="IQuestRequirementTracker"/> per requirement on accept —
    /// via <see cref="QuestRequirement.CreateTracker"/>, so this class never
    /// needs to know how any particular objective type is satisfied — and
    /// disposes them on completion. Grants <see cref="QuestDefinition"/>'s
    /// reward on completion and persists progress via
    /// <see cref="ISaveParticipant"/>, mirroring <see cref="PlayerInventory"/>.
    /// </summary>
    public class QuestManager : MonoBehaviour, ISaveParticipant
    {
        [SerializeField] private QuestDatabase questDatabase;
        [SerializeField] private PlayerInventory playerInventory;
        [SerializeField] private PlayerNpcInteractionController npcInteractionController;
        [SerializeField] private PlayerExperience playerExperience;
        [SerializeField] private PlayerJobProgress playerJobProgress;

        private readonly List<ActiveQuest> activeQuests = new List<ActiveQuest>();
        private readonly List<QuestDefinition> completedQuests = new List<QuestDefinition>();
        private readonly Dictionary<ActiveQuest, IQuestRequirementTracker[]> trackersByQuest = new Dictionary<ActiveQuest, IQuestRequirementTracker[]>();

        /// <summary>Raised whenever a quest is accepted, its progress changes, or it completes.</summary>
        public event Action QuestsChanged;

        /// <summary>
        /// Raised when a quest's objectives are all met, carrying the quest.
        /// Raised for every quest, including those with no turn-in NPC, which
        /// are turned in immediately afterwards.
        /// </summary>
        public event Action<QuestDefinition> QuestReadyToTurnIn;

        /// <summary>Raised after a quest is turned in and its reward is granted, carrying the completed quest.</summary>
        public event Action<QuestDefinition> QuestCompleted;

        /// <summary>Gets every quest currently accepted and in progress.</summary>
        public IReadOnlyList<ActiveQuest> ActiveQuests => activeQuests;

        /// <summary>Gets every quest already completed.</summary>
        public IReadOnlyList<QuestDefinition> CompletedQuests => completedQuests;

        /// <summary>Gets whether the given quest is currently active.</summary>
        /// <param name="quest">The quest to check.</param>
        public bool IsActive(QuestDefinition quest) => activeQuests.Any(active => active.Definition == quest);

        /// <summary>Gets whether the given quest has already been completed.</summary>
        /// <param name="quest">The quest to check.</param>
        public bool IsCompleted(QuestDefinition quest) => completedQuests.Contains(quest);

        /// <summary>
        /// Gets whether a quest can be accepted with the player's current progress.
        /// The level check is skipped when no <see cref="PlayerExperience"/> is assigned.
        /// </summary>
        /// <param name="quest">The quest to check.</param>
        /// <returns>The availability, with the reason when the quest is locked.</returns>
        public QuestAvailability GetAvailability(QuestDefinition quest)
        {
            var prerequisite = quest.PrerequisiteQuest;
            var level = playerExperience != null ? playerExperience.CurrentLevel : quest.MinimumBaseLevel;

            return QuestAvailabilityRules.Evaluate(prerequisite == null || IsCompleted(prerequisite), quest.MinimumBaseLevel, level);
        }

        /// <summary>
        /// Accepts a quest, starting progress tracking for each of its
        /// requirements. Does nothing if <paramref name="quest"/> is null or
        /// already accepted or completed, and refuses it while its prerequisite
        /// quest or minimum base level is not met. If the quest grants an item on
        /// accept (see <see cref="QuestDefinition.GrantItemOnAccept"/>) and
        /// the player's inventory has no room for it, the quest is refused
        /// instead — the player can talk to the NPC again once they've made
        /// space.
        /// </summary>
        /// <param name="quest">The quest to accept.</param>
        public void AcceptQuest(QuestDefinition quest)
        {
            if (quest == null || IsActive(quest) || IsCompleted(quest))
            {
                return;
            }

            var availability = GetAvailability(quest);

            if (availability != QuestAvailability.Available)
            {
                PlayerFeedbackChannel.Publish(availability == QuestAvailability.PrerequisiteMissing
                    ? $"Complete \"{quest.PrerequisiteQuest.Title}\" first."
                    : $"Requires base level {quest.MinimumBaseLevel}.");
                return;
            }

            var grantItem = quest.GrantItemOnAccept;

            if (grantItem != null && playerInventory.Items.GetAddableQuantity(grantItem, quest.GrantItemOnAcceptQuantity) < quest.GrantItemOnAcceptQuantity)
            {
                PlayerFeedbackChannel.Publish($"Not enough room to carry {grantItem.ItemName}. Make space and talk again.");
                return;
            }

            if (AcceptQuest(quest, null))
            {
                PlayerFeedbackChannel.Publish($"Quest accepted: {quest.Title}");
            }
        }

        /// <summary>
        /// Clears every active and completed quest, disposing all
        /// requirement trackers first. For debug/testing use via
        /// <c>Project.EditorTools.QuestDebugMenu</c>, mirroring
        /// <see cref="PlayerStatsController.ResetStats"/>'s role for player
        /// stats. Does not touch the player's inventory — any item already
        /// granted on accept (see <see cref="QuestDefinition.GrantItemOnAccept"/>)
        /// stays where it is.
        /// </summary>
        /// <returns>The number of quests cleared (active plus completed).</returns>
        public int ResetQuests()
        {
            var count = activeQuests.Count + completedQuests.Count;

            foreach (var active in activeQuests.ToArray())
            {
                StopTracking(active);
            }

            activeQuests.Clear();
            completedQuests.Clear();

            QuestsChanged?.Invoke();
            return count;
        }

        /// <summary>
        /// Abandons an active quest and discards all of its progress, so
        /// accepting it again starts from zero. Does nothing for a quest that is
        /// not active. Items granted on accept stay with the player.
        /// </summary>
        /// <param name="quest">The quest to abandon.</param>
        /// <returns>True if the quest was active and has been abandoned.</returns>
        public bool AbandonQuest(QuestDefinition quest)
        {
            var active = activeQuests.FirstOrDefault(candidate => candidate.Definition == quest);

            if (active == null)
            {
                return false;
            }

            StopTracking(active);
            activeQuests.Remove(active);

            PlayerFeedbackChannel.Publish($"Quest abandoned: {quest.Title}");
            QuestsChanged?.Invoke();
            return true;
        }

        private bool AcceptQuest(QuestDefinition quest, int[] initialProgress)
        {
            if (quest == null || IsActive(quest) || IsCompleted(quest))
            {
                return false;
            }

            // Only a fresh accept (not a save restore, which passes a
            // non-null array) grants the item - a restored quest's item is
            // already sitting in the inventory being restored alongside it.
            if (initialProgress == null && quest.GrantItemOnAccept != null)
            {
                playerInventory?.Items.TryAddItem(quest.GrantItemOnAccept, quest.GrantItemOnAcceptQuantity);
            }

            var active = new ActiveQuest(quest, initialProgress);
            var context = new QuestRequirementContext(playerInventory, npcInteractionController);
            var requirements = quest.Requirements;
            var trackers = new IQuestRequirementTracker[requirements.Count];

            for (var i = 0; i < requirements.Count; i++)
            {
                var requirementIndex = i;
                var tracker = requirements[i].CreateTracker(context, active.GetProgress(i));
                tracker.ProgressChanged += progress => HandleProgress(active, requirementIndex, progress);
                trackers[i] = tracker;

                // Primes progress derived from live state (e.g. items already
                // held) instead of only reacting to the next change.
                active.SetProgress(requirementIndex, tracker.CurrentProgress);
            }

            trackersByQuest[active] = trackers;
            activeQuests.Add(active);

            if (active.IsComplete)
            {
                // A restored quest was already announced in an earlier session.
                MarkObjectivesMet(active, initialProgress == null);
            }

            QuestsChanged?.Invoke();
            return true;
        }

        private void HandleProgress(ActiveQuest active, int requirementIndex, int progress)
        {
            active.SetProgress(requirementIndex, progress);
            QuestsChanged?.Invoke();

            if (active.IsComplete)
            {
                MarkObjectivesMet(active, true);
            }
            else
            {
                var requirement = active.Definition.Requirements[requirementIndex];
                PlayerFeedbackChannel.Publish(requirement.GetProgressText(progress));
            }
        }

        /// <summary>
        /// Called once every objective is met. Keeps the quest in the active
        /// list, flagged as waiting to be turned in, so it stays in the quest
        /// log until the player reports to the turn-in NPC. A quest with no
        /// turn-in NPC is turned in right away.
        /// </summary>
        /// <param name="active">The quest whose objectives are all met.</param>
        /// <param name="announce">Whether to tell the player; false when restoring a save.</param>
        private void MarkObjectivesMet(ActiveQuest active, bool announce)
        {
            StopTracking(active);
            active.MarkReadyToTurnIn();

            var definition = active.Definition;

            if (announce)
            {
                PlayerFeedbackChannel.Publish($"Objective complete: {definition.Title}");
            }

            QuestReadyToTurnIn?.Invoke(definition);

            if (definition.TurnInDialogue == null)
            {
                TurnIn(active);
                return;
            }

            QuestsChanged?.Invoke();
        }

        /// <summary>Gets whether the given quest has all its objectives met and is waiting to be turned in.</summary>
        /// <param name="quest">The quest to check.</param>
        public bool IsReadyToTurnIn(QuestDefinition quest) =>
            activeQuests.Any(active => active.Definition == quest && active.IsReadyToTurnIn);

        /// <summary>
        /// Turns in a quest whose objectives are met, granting its reward and
        /// moving it to the completed list. Called when the player picks the
        /// turn-in option in the NPC's dialogue. The turn-in is all or nothing:
        /// if the reward item does not fit in the inventory, nothing is paid and
        /// the quest stays ready, so the player can make space and try again.
        /// </summary>
        /// <param name="quest">The quest to turn in.</param>
        /// <returns>True if the quest was ready and has been turned in.</returns>
        public bool TurnInQuest(QuestDefinition quest)
        {
            var active = activeQuests.FirstOrDefault(candidate => candidate.Definition == quest && candidate.IsReadyToTurnIn);

            if (active == null)
            {
                return false;
            }

            if (!CanFitRewardItem(quest))
            {
                PlayerFeedbackChannel.Publish($"Not enough room to carry {quest.RewardItem.ItemName}. Make space and turn in again.");
                return false;
            }

            TurnIn(active);
            return true;
        }

        /// <summary>Gets whether the quest's reward item, if it has one, fits in the player's inventory.</summary>
        /// <param name="quest">The quest being turned in.</param>
        private bool CanFitRewardItem(QuestDefinition quest)
        {
            var item = quest.RewardItem;

            return item == null
                || playerInventory == null
                || playerInventory.Items.GetAddableQuantity(item, quest.RewardItemQuantity) >= quest.RewardItemQuantity;
        }

        /// <summary>Grants the reward of a quest whose objectives are met and moves it to the completed list.</summary>
        /// <param name="active">The quest being turned in.</param>
        private void TurnIn(ActiveQuest active)
        {
            activeQuests.Remove(active);
            completedQuests.Add(active.Definition);

            var definition = active.Definition;
            playerExperience?.AddExperience(definition.RewardExperience);
            playerJobProgress?.AddExperience(definition.RewardJobExperience);

            if (definition.RewardItem != null)
            {
                playerInventory?.Items.TryAddItem(definition.RewardItem, definition.RewardItemQuantity);
            }

            PlayerFeedbackChannel.Publish($"Quest completed: {definition.Title}");
            QuestsChanged?.Invoke();
            QuestCompleted?.Invoke(definition);
        }

        private void StopTracking(ActiveQuest active)
        {
            if (!trackersByQuest.TryGetValue(active, out var trackers))
            {
                return;
            }

            foreach (var tracker in trackers)
            {
                tracker.Dispose();
            }

            trackersByQuest.Remove(active);
        }

        private void OnDestroy()
        {
            foreach (var active in activeQuests.ToArray())
            {
                StopTracking(active);
            }
        }

        /// <inheritdoc />
        public void CaptureState(PlayerSaveData data)
        {
            data.activeQuestIds.Clear();
            data.activeQuestProgress.Clear();

            foreach (var active in activeQuests)
            {
                data.activeQuestIds.Add(questDatabase.GetId(active.Definition));
                data.activeQuestProgress.Add(string.Join(",", active.CopyProgress()));
            }

            data.completedQuestIds.Clear();

            foreach (var quest in completedQuests)
            {
                data.completedQuestIds.Add(questDatabase.GetId(quest));
            }
        }

        /// <inheritdoc />
        public void RestoreState(PlayerSaveData data)
        {
            completedQuests.Clear();

            foreach (var id in data.completedQuestIds)
            {
                var quest = questDatabase.FindById(id);

                if (quest != null)
                {
                    completedQuests.Add(quest);
                }
            }

            for (var i = 0; i < data.activeQuestIds.Count; i++)
            {
                var quest = questDatabase.FindById(data.activeQuestIds[i]);

                if (quest == null)
                {
                    continue;
                }

                var progressText = i < data.activeQuestProgress.Count ? data.activeQuestProgress[i] : string.Empty;
                AcceptQuest(quest, ParseProgress(progressText));
            }

            QuestsChanged?.Invoke();
        }

        private static int[] ParseProgress(string progressText)
        {
            if (string.IsNullOrEmpty(progressText))
            {
                return Array.Empty<int>();
            }

            var parts = progressText.Split(',');
            var result = new int[parts.Length];

            for (var i = 0; i < parts.Length; i++)
            {
                int.TryParse(parts[i], out result[i]);
            }

            return result;
        }
    }
}
