using NUnit.Framework;
using RogueMini.Core;

namespace RogueMini.Tests
{
    // Integration TESTS (combat, health, loot, inventory, enemy AI)
    // Window / General / Test Runner

    public class IntegrationTests
    {
        // ---- Chains of modules, tested bottom-up after the single classes (report 3.2.8) ----

        // G01 (INT): Kill chain: 3 hits kill a 30 HP enemy, Died fires, drop roll 0.6 gives a coin.
        //   Input: dmg 10 x3, Roll(0.6)  ->  Expected: Died 1x; Coins=1
        //   Fault it targets: Interface fault: Combat-Health-Loot-Inventory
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

        // G02 (INT): A critical hit shortens the fight: crit + normal hit kill a 30 HP enemy.
        //   Input: damage 20 (crit), then 10  ->  Expected: Dead after exactly 2 hits
        //   Fault it targets: Interface fault: crit flag not reaching the damage rule
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_G02_CritShortensTheFight()
        {
            var enemy = new Health(30);
            int hits = 0;
            enemy.TakeDamage(CombatSystem.CalculateDamage(10, true));    // critical: 20 damage
            hits++;
            enemy.TakeDamage(CombatSystem.CalculateDamage(10, false));   // normal: 10 damage
            hits++;
            Assert.AreEqual(2, hits);
            Assert.IsTrue(enemy.IsDead);
        }

        // G03 (INT): A killed enemy stops acting (Health -> Brain).
        //   Input: Health 0, Brain.Update(alive=false)  ->  Expected: Dead / None
        //   Fault it targets: Interface fault: death not reaching AI
        [Test, Category("Verification"), Category("Safety"), Category("Visibility"), Category("Partition")]
        public void TC_G03_KilledEnemyStopsActing()
        {
            var hp = new Health(30);
            var brain = new EnemyBrain(6f);
            brain.Update(1f, !hp.IsDead);                             // Idle -> Chase
            hp.TakeDamage(30);
            EnemyAction a = brain.Update(1f, !hp.IsDead);
            Assert.AreEqual(EnemyState.Dead, brain.State);
            Assert.AreEqual(EnemyAction.None, a);
        }

        // G04 (INT): Potion use after touch hits restores HP (Combat+Health+Inventory).
        //   Input: enemy touches 10x3 then UsePotion  ->  Expected: HP 100-30=70 -> 95; potion consumed
        //   Fault it targets: Interface fault: Inventory-Health
        [Test, Category("Verification"), Category("Correctness"), Category("Partition")]
        public void TC_G04_PotionAfterFight()
        {
            var player = new Health(100);
            var inv = new Inventory();
            for (int i = 0; i < 3; i++) player.TakeDamage(CombatSystem.CalculateDamage(10, false));   // three touches
            Assert.AreEqual(70, player.Current);
            inv.Collect(LootType.HealthPotion);
            Assert.IsTrue(inv.UsePotion(player));
            Assert.AreEqual(95, player.Current);
            Assert.AreEqual(0, inv.Potions);
        }

        // G05 (INT): Touch hits are spaced by the hit cooldown (Cooldown+Combat+Health).
        //   Input: 5 steps of 0.5 s, 10 damage whenever a touch is allowed  ->  Expected: HP 70 (hits at 0 s, 1 s, 2
        //     s)
        //   Fault it targets: Interface fault: hit cooldown not applied -> damage every frame
        [Test, Category("Verification"), Category("Correctness"), Category("Restriction"), Category("Visibility")]
        public void TC_G05_TouchHitsAreSpacedByCooldown()
        {
            var player = new Health(100);
            var hitCooldown = new AttackCooldown(1f);
            for (int step = 0; step < 5; step++)          // an enemy touches the player for 2.5 s (0.5 s per step)
            {
                if (hitCooldown.TryAttack()) player.TakeDamage(CombatSystem.CalculateDamage(10, false));
                hitCooldown.Tick(0.5f);
            }
            Assert.AreEqual(70, player.Current);          // hits at 0 s, 1 s and 2 s
        }
    }
}
