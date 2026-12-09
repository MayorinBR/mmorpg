using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace Project.Skills.Tests
{
    /// <summary>
    /// Guards the authored skill assets against missing icons, which happen
    /// silently when a referenced sprite is deleted or its sheet is re-sliced.
    /// </summary>
    public class SkillIconTests
    {
        /// <summary>Checks that every skill asset in the project references an existing icon sprite.</summary>
        [Test]
        public void AllSkillDefinitions_HaveAnIcon()
        {
            var missing = AssetDatabase.FindAssets("t:SkillDefinition")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => AssetDatabase.LoadAssetAtPath<SkillDefinition>(path).Icon == null)
                .OrderBy(path => path)
                .ToArray();

            Assert.IsEmpty(missing, $"{missing.Length} skill(s) without icon:\n{string.Join("\n", missing)}");
        }
    }
}
