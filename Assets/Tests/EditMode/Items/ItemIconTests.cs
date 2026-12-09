using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace Project.Items.Tests
{
    /// <summary>
    /// Guards the authored item assets against missing icons, which happen
    /// silently when a referenced sprite is deleted or its sheet is re-sliced.
    /// </summary>
    public class ItemIconTests
    {
        /// <summary>Checks that every item asset in the project references an existing icon sprite.</summary>
        [Test]
        public void AllItemDefinitions_HaveAnIcon()
        {
            var missing = AssetDatabase.FindAssets("t:ItemDefinition")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => AssetDatabase.LoadAssetAtPath<ItemDefinition>(path).Icon == null)
                .OrderBy(path => path)
                .ToArray();

            Assert.IsEmpty(missing, $"{missing.Length} item(s) without icon:\n{string.Join("\n", missing)}");
        }
    }
}
