using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Project.Character.Stats;
using Project.Combat;
using Project.Items;
using Project.NPC;

namespace Project.Quests.Tests
{
    /// <summary>
    /// Tests for the quest lifecycle: accept, progress, turn in and the reward being paid once.
    /// </summary>
    public class QuestTurnInTests
    {
        private GameObject host;
        private QuestManager manager;
        private CharacterStatsDefinition species;
        private KillCreatureRequirement requirement;
        private NpcDialogueDefinition turnInDialogue;
        private QuestDefinition quest;
        private ItemDefinition rewardItem;

        /// <summary>Creates a manager and a quest that needs one kill and is turned in at an NPC.</summary>
        [SetUp]
        public void SetUp()
        {
            host = new GameObject("QuestTurnInTest");
            manager = host.AddComponent<QuestManager>();

            species = ScriptableObject.CreateInstance<CharacterStatsDefinition>();
            requirement = ScriptableObject.CreateInstance<KillCreatureRequirement>();
            SetField(requirement, "targetSpecies", species);
            SetField(requirement, "requiredCount", 1);

            turnInDialogue = ScriptableObject.CreateInstance<NpcDialogueDefinition>();

            quest = ScriptableObject.CreateInstance<QuestDefinition>();
            SetField(quest, "requirements", new QuestRequirement[] { requirement });
            SetField(quest, "turnInDialogue", turnInDialogue);
        }

        /// <summary>Releases everything created for the test.</summary>
        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            Object.DestroyImmediate(quest);
            Object.DestroyImmediate(turnInDialogue);
            Object.DestroyImmediate(requirement);
            Object.DestroyImmediate(species);
            Object.DestroyImmediate(rewardItem);
        }

        [Test]
        public void AcceptQuest_MarksTheQuestActiveAndNotReady()
        {
            manager.AcceptQuest(quest);

            Assert.IsTrue(manager.IsActive(quest));
            Assert.IsFalse(manager.IsReadyToTurnIn(quest));
            Assert.IsFalse(manager.IsCompleted(quest));
        }

        [Test]
        public void MeetingTheObjectives_WithATurnInNpc_LeavesTheQuestWaitingForTurnIn()
        {
            manager.AcceptQuest(quest);
            EnemyDeathEvents.RaiseEnemyKilled(species);

            Assert.IsTrue(manager.IsActive(quest));
            Assert.IsTrue(manager.IsReadyToTurnIn(quest));
            Assert.IsFalse(manager.IsCompleted(quest));
        }

        [Test]
        public void TurnInQuest_BeforeTheObjectivesAreMet_IsRejected()
        {
            manager.AcceptQuest(quest);

            Assert.IsFalse(manager.TurnInQuest(quest));
            Assert.IsFalse(manager.IsCompleted(quest));
        }

        [Test]
        public void TurnInQuest_WhenReady_CompletesTheQuestOnce()
        {
            var completedCount = 0;
            manager.QuestCompleted += _ => completedCount++;
            manager.AcceptQuest(quest);
            EnemyDeathEvents.RaiseEnemyKilled(species);

            Assert.IsTrue(manager.TurnInQuest(quest));
            Assert.IsFalse(manager.TurnInQuest(quest));

            Assert.AreEqual(1, completedCount);
            Assert.IsTrue(manager.IsCompleted(quest));
            Assert.IsFalse(manager.IsActive(quest));
        }

        [Test]
        public void AcceptQuest_AfterItWasCompleted_DoesNotStartItAgain()
        {
            manager.AcceptQuest(quest);
            EnemyDeathEvents.RaiseEnemyKilled(species);
            manager.TurnInQuest(quest);

            manager.AcceptQuest(quest);

            Assert.IsFalse(manager.IsActive(quest));
            Assert.AreEqual(1, manager.CompletedQuests.Count);
        }

        [Test]
        public void MeetingTheObjectives_WithoutATurnInNpc_CompletesImmediately()
        {
            SetField(quest, "turnInDialogue", null);
            manager.AcceptQuest(quest);

            EnemyDeathEvents.RaiseEnemyKilled(species);

            Assert.IsTrue(manager.IsCompleted(quest));
            Assert.IsFalse(manager.IsActive(quest));
        }

        [Test]
        public void TurnInQuest_WhenTheRewardItemDoesNotFit_IsRejectedAndKeepsTheQuestReady()
        {
            ConfigureRewardItem(maxCarryWeight: 1f, itemWeight: 5f);
            manager.AcceptQuest(quest);
            EnemyDeathEvents.RaiseEnemyKilled(species);

            Assert.IsFalse(manager.TurnInQuest(quest));

            Assert.IsTrue(manager.IsReadyToTurnIn(quest));
            Assert.IsFalse(manager.IsCompleted(quest));
        }

        [Test]
        public void TurnInQuest_WhenTheRewardItemFits_CompletesTheQuest()
        {
            ConfigureRewardItem(maxCarryWeight: 50f, itemWeight: 5f);
            manager.AcceptQuest(quest);
            EnemyDeathEvents.RaiseEnemyKilled(species);

            Assert.IsTrue(manager.TurnInQuest(quest));

            Assert.IsTrue(manager.IsCompleted(quest));
        }

        /// <summary>Gives the quest a reward item and the manager an inventory with the given capacity.</summary>
        /// <param name="maxCarryWeight">The inventory's weight limit.</param>
        /// <param name="itemWeight">The weight of the single reward item.</param>
        private void ConfigureRewardItem(float maxCarryWeight, float itemWeight)
        {
            rewardItem = ScriptableObject.CreateInstance<ItemDefinition>();
            SetField(rewardItem, "itemName", "RewardItem");
            SetField(rewardItem, "weight", itemWeight);

            var inventory = host.AddComponent<PlayerInventory>();
            SetField(inventory, "maxCarryWeight", maxCarryWeight);
            typeof(PlayerInventory).GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(inventory, null);

            SetField(manager, "playerInventory", inventory);
            SetField(quest, "rewardItem", rewardItem);
            SetField(quest, "rewardItemQuantity", 1);
        }

        private static void SetField(object target, string name, object value)
        {
            var field = target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(field, name);
            field.SetValue(target, value);
        }
    }
}
