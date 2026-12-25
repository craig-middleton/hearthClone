using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Isolated rules plus a disposable instance of the real shared card prefab.
// Does not alter the current match, source assets, saved decks or scene state.
public static class VerifyCurrentCardParity
{
    static void Check(bool value, string message) { if (!value) throw new Exception(message); }
    sealed class Match
    {
        public readonly Player One = new Player("Parity one"), Two = new Player("Parity two");
        public readonly Board Board;
        public readonly GameContext Context;
        public Match(bool second)
        {
            Board = new Board(One, Two);
            new TurnManager(Board).StartGame(Owner(second));
            Context = new GameContext(Board);
        }
        public Player Owner(bool second) => second ? Two : One;
        public Player Enemy(bool second) => second ? One : Two;
        public void Cast(CardData card, Player caster, Target target, int mana = 10, int crystals = 10)
        {
            caster.CurrentMana = mana; caster.MaxMana = crystals;
            var hand = new PlayerHand(caster, new List<CardData>()); hand.AddCardToHand(card);
            int resolved = 0; hand.CardResolved += (_, __) => resolved++;
            Check(hand.PlayCard(hand.Hand[0], Context, target), "Rejected valid " + card.cardName);
            Check(caster.CurrentMana == mana - card.manaCost && hand.Hand.Count == 0 && resolved == 1,
                "Card resolution spent incorrect resources: " + card.cardName);
        }
    }
    static void Models(Func<string, CardData> card)
    {
        foreach (bool second in new[] { false, true })
        {
            var m = new Match(second); var owner = m.Owner(second); var enemy = m.Enemy(second);
            m.Cast(card("Fireball"), owner, new Target(enemy));
            Check(enemy.Health == 24, "Fireball did not deal exactly six for both owners");
            m = new Match(second); owner = m.Owner(second); enemy = m.Enemy(second);
            m.Cast(card("Frostbolt"), owner, new Target(enemy));
            Check(enemy.Health == 27 && enemy.IsFrozen, "Frostbolt failed hero damage/Freeze");
            var friendly = new Minion("Friendly frost target", 1, 8); owner.BoardMinions.Add(friendly);
            m.Cast(card("Frostbolt"), owner, new Target(friendly));
            Check(friendly.CurrentHealth == 5 && friendly.IsFrozen, "Frostbolt failed friendly minion target");
            m = new Match(second); owner = m.Owner(second); enemy = m.Enemy(second);
            var living = new Minion("Living enemy", 3, 5); var lethal = new Minion("Lethal enemy", 1, 2);
            var friend = new Minion("Unaffected friend", 2, 6); var dead = new Minion("Already dead", 1, 0);
            enemy.BoardMinions.AddRange(new[] { living, lethal, dead }); owner.BoardMinions.Add(friend);
            var area = (IAreaDamageEffect)card("Blizzard").onPlayEffect;
            var preview = area.GetAffectedMinions(m.Context, new Target(owner), owner);
            Check(preview.Count == 2 && preview.Contains(living) && preview.Contains(lethal), "Blizzard preview lost owner/death boundary");
            m.Cast(card("Blizzard"), owner, new Target(owner));
            Check(living.CurrentHealth == 3 && living.IsFrozen && lethal.IsDead && lethal.IsFrozen &&
                friend.CurrentHealth == 6 && !friend.IsFrozen && !dead.IsFrozen && owner.Health == 30 && enemy.Health == 30,
                "Blizzard damage wave/Freeze/ownership mismatch");
            m = new Match(second); owner = m.Owner(second); enemy = m.Enemy(second);
            var victim = new Minion("Flamestrike target", 1, 8); enemy.BoardMinions.Add(victim);
            m.Cast(card("Flamestrike"), owner, new Target(owner));
            Check(victim.CurrentHealth == 3, "Current Flamestrike is not five damage");
            foreach (int crystals in new[] { 7, 8, 10 })
            {
                m = new Match(second); owner = m.Owner(second); enemy = m.Enemy(second);
                int available = crystals == 7 ? 8 : 1; // Temporary mana must not trigger Manathirst.
                owner.MaxMana = crystals; owner.CurrentMana = available;
                int damage = crystals >= 8 ? 3 : 2;
                Check(CardDamage.GetAmount(card("Arcane Bolt").onPlayEffect, owner) == damage,
                    "Caster-aware Arcane Bolt damage preview disagrees with Manathirst");
                m.Cast(card("Arcane Bolt"), owner, new Target(enemy), available, crystals);
                Check(enemy.Health == 30 - damage && owner.CurrentMana == available - 1,
                    "Arcane Bolt changed with spent/temporary mana instead of maximum crystals");
            }
        }
        var ready = new Player("Ready frozen hero"); ready.Freeze(); ready.EndTurn();
        Check(!ready.IsFrozen, "Unspent frozen hero did not thaw at owner end");
        var spent = new Player("Spent frozen hero") { HasAttackedThisTurn = true };
        spent.Freeze(); spent.EndTurn(); Check(spent.IsFrozen, "Spent hero thawed one attack phase too early");
        spent.ResetForNewTurn(); Check(spent.IsFrozen && !spent.HasAttackedThisTurn, "Owner start cleared hero Freeze prematurely");
        spent.EndTurn(); Check(!spent.IsFrozen, "Spent frozen hero failed to thaw after missed phase");
    }
    public static string Main()
    {
        var match = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        CardData Card(string name) => match.cardPool.Single(c => c.cardName == name);
        foreach (var pair in new[] {
            ("Fireball", "CS2_029", 4), ("Frostbolt", "CS2_024", 2), ("Blizzard", "CS2_028", 6),
            ("Arcane Bolt", "RLK_843", 1), ("Flamestrike", "CS2_032", 7) })
            Check(Card(pair.Item1).sourceCardId == pair.Item2 && Card(pair.Item1).manaCost == pair.Item3,
                "Current card identity/cost mismatch: " + pair.Item1);
        Check(Card("Fireball").onPlayEffect != Card("Arcane Bolt").onPlayEffect,
            "Fireball and Arcane Bolt still share mutable damage data");
        Models(Card);
        Check(Card("Cone of Cold").sourceCardId=="EX1_275"&&Card("Cone of Cold").manaCost==3,
            "Current Cone of Cold cost/identity mismatch");
        Check(Card("Wisp").sourceCardId=="CS2_231"&&Card("Wisp").manaCost==0&&Card("Wisp").attack==1&&Card("Wisp").health==1,
            "Current Wisp cost/stats/identity mismatch");
        Check(Card("Shieldbearer").sourceCardId=="EX1_405"&&Card("Shieldbearer").manaCost==1&&Card("Shieldbearer").attack==0&&Card("Shieldbearer").health==4&&Card("Shieldbearer").hasTaunt,
            "Current Shieldbearer cost/stats/Taunt mismatch");
        if (EditorApplication.isPlaying)
        {
            var root = new GameObject("Disposable current card labels", typeof(RectTransform), typeof(Canvas));
            try
            {
                root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/HearthstoneTable/TableCard.prefab");
                var view = UnityEngine.Object.Instantiate(prefab, root.transform).GetComponent<CardView>();
                foreach (string name in new[] { "Fireball", "Frostbolt", "Blizzard", "Arcane Bolt", "Flamestrike" })
                {
                    var data = Card(name); view.SetCard(new CardInstance(data));
                    Check(view.costText.text == data.manaCost.ToString() && view.descriptionText.text == data.description,
                        "Legacy data adapter retained old cost/description: " + name);
                    foreach (var label in view.nativeFace.labels.Where(l => l.text.gameObject.activeInHierarchy))
                    {
                        if (label.role == NativeCardRole.Description)
                            Check(label.text.text == data.description && label.text.richText, "Native rich description stale: " + name);
                        if (label.role == NativeCardRole.Cost)
                            Check(label.text.text == data.manaCost.ToString(), "Native cost stale: " + name);
                    }
                }
            }
            finally { UnityEngine.Object.Destroy(root); }
        }
        return "Current spell IDs/costs; separate damage ownership; six-damage Fireball; three-damage hero/friendly-minion Frostbolt Freeze; two-damage enemy-only Blizzard wave; five-damage Flamestrike; Arcane Bolt Manathirst both owners/spent/temporary mana; hero Freeze phase semantics passed. Play mode additionally checks live shared-prefab native rich descriptions/costs.";
    }
}
