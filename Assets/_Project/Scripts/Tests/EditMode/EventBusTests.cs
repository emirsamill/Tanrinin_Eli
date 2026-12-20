using NUnit.Framework;
using TanrininEli.Core.Events;
using TanrininEli.Core.Identifiers;
using UnityEngine;

namespace TanrininEli.Tests.EditMode
{
    public sealed class EventBusTests
    {
        [Test]
        public void Publish_DeliversEventToSubscriber_AndDisposeUnsubscribes()
        {
            var bus = new EventBus();
            string receivedEnemyId = null;
            int callCount = 0;

            using (bus.Subscribe<EnemyKilledEvent>(evt =>
            {
                callCount++;
                receivedEnemyId = evt.EnemyId;
            }))
            {
                bus.Publish(new EnemyKilledEvent(EntityId.FromULong(42), "enemy_steppe_wolf", Vector2.one));
            }

            bus.Publish(new EnemyKilledEvent(EntityId.FromULong(43), "enemy_steppe_raider", Vector2.zero));

            Assert.AreEqual(1, callCount);
            Assert.AreEqual("enemy_steppe_wolf", receivedEnemyId);
            Assert.AreEqual(0, bus.GetSubscriberCount<EnemyKilledEvent>());
        }

        [Test]
        public void Publish_IsSafeWhenSubscriberUnsubscribesDuringDispatch()
        {
            var bus = new EventBus();
            int secondCalls = 0;
            EventSubscription sub1 = default;

            sub1 = bus.Subscribe<LocationReachedEvent>(_ => sub1.Dispose());
            bus.Subscribe<LocationReachedEvent>(_ => secondCalls++);

            Assert.DoesNotThrow(() => bus.Publish(new LocationReachedEvent("zone_ch1_ancient_altar")));
            Assert.AreEqual(1, secondCalls);
            Assert.AreEqual(1, bus.GetSubscriberCount<LocationReachedEvent>());
        }

        [Test]
        public void CanonicalIdValidator_ValidatesFormatAndPrefix()
        {
            Assert.IsTrue(CanonicalIdValidator.IsValid("item_mat_wolf_pelt", "item_"));
            Assert.IsTrue(CanonicalIdValidator.IsValid("quest_ch1_clear_wolves", "quest_"));
            Assert.IsFalse(CanonicalIdValidator.IsValid("Item_Wolf_Pelt", "item_"));
            Assert.IsFalse(CanonicalIdValidator.IsValid("enemy_wolf", "item_"));
            Assert.AreEqual("item_wolf_pelt", CanonicalIdValidator.Normalize("  Item-Wolf Pelt  "));
        }
    }
}
