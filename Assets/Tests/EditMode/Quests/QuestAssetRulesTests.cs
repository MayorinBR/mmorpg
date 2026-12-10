using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace Project.Quests.Tests
{
    /// <summary>
    /// Authoring rules every quest asset in the project must follow.
    /// </summary>
    public class QuestAssetRulesTests
    {
        /// <summary>
        /// A quest that pays an item must be turned in at an NPC, because only the NPC turn-in
        /// can refuse the reward when the inventory is full.
        /// </summary>
        [Test]
        public void QuestsWithAnItemReward_HaveATurnInNpc()
        {
            var offenders = AssetDatabase.FindAssets("t:QuestDefinition")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<QuestDefinition>)
                .Where(quest => quest.RewardItem != null && quest.TurnInDialogue == null)
                .Select(quest => quest.name)
                .ToArray();

            Assert.IsEmpty(offenders, "Quests with an item reward and no turn-in NPC: " + string.Join(", ", offenders));
        }
    }
}
