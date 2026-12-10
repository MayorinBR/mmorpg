using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Project.Character.Stats;
using Project.Combat;

namespace Project.Quests.Tests
{
    /// <summary>
    /// Tests for the prerequisite quest and minimum base level of a quest.
    /// </summary>
    public class QuestAvailabilityTests
    {
        private GameObject host;
        private QuestManager manager;
        private CharacterStatsDefinition species;
        private KillCreatureRequirement requirement;
        private QuestDefinition firstQuest;
        private QuestDefinition secondQuest;

        /// <summary>Creates a manager and two quests, the second requiring the first.</summary>
        [SetUp]
        public void SetUp()
        {
            host = new GameObject("QuestAvailabilityTest");
            manager = host.AddComponent<QuestManager>();

            species = ScriptableObject.CreateInstance<CharacterStatsDefinition>();
            requirement = ScriptableObject.CreateInstance<KillCreatureRequirement>();
            SetField(requirement, "targetSpecies", species);
            SetField(requirement, "requiredCount", 1);

            firstQuest = ScriptableObject.CreateInstance<QuestDefinition>();
            SetField(firstQuest, "requirements", new QuestRequirement[] { requirement });

            secondQuest = ScriptableObject.CreateInstance<QuestDefinition>();
            SetField(secondQuest, "requirements", new QuestRequirement[] { requirement });
            SetField(secondQuest, "prerequisiteQuest", firstQuest);
        }

        /// <summary>Releases everything created for the test.</summary>
        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            Object.DestroyImmediate(firstQuest);
            Object.DestroyImmediate(secondQuest);
            Object.DestroyImmediate(requirement);
            Object.DestroyImmediate(species);
        }

        [Test]
        public void Evaluate_WithAMissingPrerequisite_ReportsItBeforeTheLevel()
        {
            Assert.AreEqual(QuestAvailability.PrerequisiteMissing, QuestAvailabilityRules.Evaluate(false, 10, 1));
        }

        [Test]
        public void Evaluate_BelowTheMinimumLevel_IsLevelTooLow()
        {
            Assert.AreEqual(QuestAvailability.LevelTooLow, QuestAvailabilityRules.Evaluate(true, 10, 9));
        }

        [Test]
        public void Evaluate_AtTheMinimumLevel_IsAvailable()
        {
            Assert.AreEqual(QuestAvailability.Available, QuestAvailabilityRules.Evaluate(true, 10, 10));
        }

        [Test]
        public void AcceptQuest_WhilePrerequisiteIsNotCompleted_IsRefused()
        {
            manager.AcceptQuest(secondQuest);

            Assert.IsFalse(manager.IsActive(secondQuest));
            Assert.AreEqual(QuestAvailability.PrerequisiteMissing, manager.GetAvailability(secondQuest));
        }

        [Test]
        public void AcceptQuest_AfterCompletingThePrerequisite_Starts()
        {
            manager.AcceptQuest(firstQuest);
            EnemyDeathEvents.RaiseEnemyKilled(species);

            manager.AcceptQuest(secondQuest);

            Assert.IsTrue(manager.IsActive(secondQuest));
        }

        private static void SetField(object target, string name, object value)
        {
            var field = target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(field, name);
            field.SetValue(target, value);
        }
    }
}
