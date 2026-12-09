using NUnit.Framework;
using UnityEngine;

namespace Project.Items.Tests
{
    /// <summary>
    /// Verifies the all-or-nothing contract of <see cref="ItemPickup.TryCollect"/>.
    /// Only the rejection path is covered because a successful collect calls
    /// <c>Destroy</c>, which is not allowed in Edit Mode.
    /// </summary>
    public class ItemPickupTests
    {
        private GameObject pickupObject;
        private GameObject inventoryObject;

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(pickupObject);
            Object.DestroyImmediate(inventoryObject);
        }

        [Test]
        public void TryCollect_WhenOnlyPartOfQuantityFits_RejectsAndLeavesInventoryUntouched()
        {
            var inventory = CreateInventory(maxCarryWeight: 10f);
            var pickup = CreatePickup(ItemTestFactory.CreateItem(weight: 2f), quantity: 10);

            var collected = pickup.TryCollect(inventory);

            Assert.IsFalse(collected);
            Assert.IsFalse(pickup.IsCollected);
            Assert.IsTrue(inventory.Items.GetSlot(0).IsEmpty);
            Assert.AreEqual(0f, inventory.Items.CurrentWeight);
        }

        [Test]
        public void TryCollect_WhenInventoryIsFull_RejectsAndKeepsPickupAvailable()
        {
            var inventory = CreateInventory(maxCarryWeight: 4f);
            var item = ItemTestFactory.CreateItem(weight: 2f);
            inventory.Items.TryAddItem(item, 2);
            var pickup = CreatePickup(item, quantity: 1);

            var collected = pickup.TryCollect(inventory);

            Assert.IsFalse(collected);
            Assert.IsFalse(pickup.IsCollected);
            Assert.AreEqual(2, inventory.Items.GetSlot(0).Quantity);
        }

        private PlayerInventory CreateInventory(float maxCarryWeight)
        {
            inventoryObject = new GameObject("TestInventory");
            var inventory = inventoryObject.AddComponent<PlayerInventory>();
            ItemTestFactory.SetField(inventory, "maxCarryWeight", maxCarryWeight);
            ItemTestFactory.InvokePrivateMethod(inventory, "Awake");
            return inventory;
        }

        private ItemPickup CreatePickup(ItemDefinition item, int quantity)
        {
            pickupObject = new GameObject("TestPickup");
            var pickup = pickupObject.AddComponent<ItemPickup>();
            pickup.Initialize(item, quantity);
            return pickup;
        }
    }
}
