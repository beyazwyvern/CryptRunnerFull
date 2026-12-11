using NUnit.Framework;
using RogueMini.Core;

namespace RogueMini.Tests
{
    // Integration TESTS (combat, health, loot, inventory, enemy AI)
    // Window / General / Test Runner

    public class IntegrationTests
    {
        // G01 (INT): Kill chain: 3 hits kill a 30 HP enemy, died fires then drop roll 0.6 gives a coin
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_G01_KillChainGivesLoot()
        {
            var enemy = new Health(30);
            var inv = new Inventory();
            int died = 0;
            int hits = 0;
            enemy.Died += () => died++;
            while (!enemy.IsDead) { enemy.TakeDamage(CombatSystem.CalculateDamage(10, false)); hits++; }
            if (died == 1) inv.Collect(LootTable.Roll(0.6));
            Assert.AreEqual(3, hits);
            Assert.AreEqual(1, died);
            Assert.AreEqual(1, inv.Coins);
        }

        // G02 (INT): A critical hit shortens the fight, crit + normal hit kill a 30 HP enemy
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_G02_CritShortensTheFight()
        {
            var enemy = new Health(30);
            int hits = 0;
            enemy.TakeDamage(CombatSystem.CalculateDamage(10, true));
            hits++;
            enemy.TakeDamage(CombatSystem.CalculateDamage(10, false));
            hits++;
            Assert.AreEqual(2, hits);
            Assert.IsTrue(enemy.IsDead);
        }

        // G03 (INT): A killed enemy stops acting
        [Test, Category("Verification"), Category("Safety"), Category("Visibility"), Category("Partition")]
        public void TC_G03_KilledEnemyStopsActing()
        {
            var hp = new Health(30);
            var brain = new EnemyBrain(6f);
            brain.Update(1f, !hp.IsDead);
            hp.TakeDamage(30);
            EnemyAction a = brain.Update(1f, !hp.IsDead);
            Assert.AreEqual(EnemyState.Dead, brain.State);
            Assert.AreEqual(EnemyAction.None, a);
        }

        // G04 (INT): Potion use after touch hits restores HP
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_G04_PotionAfterFight()
        {
            var player = new Health(100);
            var inv = new Inventory();
            for (int i = 0; i < 3; i++) player.TakeDamage(CombatSystem.CalculateDamage(10, false));
            Assert.AreEqual(70, player.Current);
            inv.Collect(LootType.HealthPotion);
            Assert.IsTrue(inv.UsePotion(player));
            Assert.AreEqual(95, player.Current);
            Assert.AreEqual(0, inv.Potions);
        }

        // G05 (INT): Touch hits are spaced by the hit cooldown (Cooldown+Combat+Health)
        [Test, Category("Verification"), Category("Correctness"), Category("Restriction"), Category("Visibility")]
        public void TC_G05_TouchHitsAreSpacedByCooldown()
        {
            var player = new Health(100);
            var hitCooldown = new AttackCooldown(1f);
            for (int step = 0; step < 5; step++)
            {
                if (hitCooldown.TryAttack()) player.TakeDamage(CombatSystem.CalculateDamage(10, false));
                hitCooldown.Tick(0.5f);
            }
            Assert.AreEqual(70, player.Current);
        }
    }
}
