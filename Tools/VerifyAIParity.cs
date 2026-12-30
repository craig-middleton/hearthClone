using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.AI;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using UnityEngine;

// Isolated model scenarios. Published spells are read-only and never enter the disposable list.
// Checks outcome/retained resources, not the implementation's scoring formula.
public static class VerifyAIParity
{
    static void Check(bool value, string message) { if (!value) throw new Exception(message); }
    sealed class Match
    {
        public readonly Player Human = new Player("AI test opponent");
        public readonly Player Bot = new Player("AI test bot") { CurrentMana = 10, MaxMana = 10 };
        public readonly Board Board;
        public readonly PlayerHand Hand;
        public readonly AIController AI;
        public Match(Func<int, int> chooseIndex = null)
        {
            Board = new Board(Human, Bot);
            new TurnManager(Board).StartGame(Bot);
            Hand = new PlayerHand(Bot, new List<CardData>());
            var context = chooseIndex == null ? new GameContext(Board) : new GameContext(Board, chooseIndex);
            AI = new AIController(Hand, context, Board);
        }
        public Minion Add(Player owner, string name, int attack, int health, bool taunt = false, bool ready = false)
        {
            var minion = new Minion(name, attack, health, taunt);
            if (ready) minion.ResetForNewTurn();
            owner.BoardMinions.Add(minion); return minion;
        }
    }
    static T Effect<T>(List<UnityEngine.Object> created) where T : CardEffect
    {
        var effect = ScriptableObject.CreateInstance<T>(); created.Add(effect); return effect;
    }
    static CardData Card(List<UnityEngine.Object> created, string name, CardEffect effect,
        TargetRequirement target, int cost = 1, CardType type = CardType.Spell)
    {
        var card = ScriptableObject.CreateInstance<CardData>(); created.Add(card);
        card.cardName = name; card.onPlayEffect = effect; card.targetRequirement = target;
        card.manaCost = cost; card.cardType = type; card.attack = 2; card.health = 3;
        return card;
    }
    static void SpellLethal(List<UnityEngine.Object> created, List<string> results)
    {
        var m = new Match(); m.Human.Health = 3; m.Human.Armor = 2;
        var decoy = m.Add(m.Human, "Killable decoy", 1, 1);
        var body = Card(created, "Earlier expensive body", null, TargetRequirement.None, 10, CardType.Minion);
        var damage = Effect<DealDamageEffect>(created); damage.damageAmount = 5;
        var lethal = Card(created, "Armored hero lethal", damage, TargetRequirement.Any, 2);
        m.Hand.AddCardToHand(body); m.Hand.AddCardToHand(lethal);
        m.AI.TakeTurn();
        Check(m.Human.Health == 0 && m.Human.Armor == 0 && decoy.CurrentHealth == 1,
            "AI missed immediate hero lethal through Armor for a minion kill");
        Check(m.Hand.Hand.Count == 1 && m.Hand.Hand[0].Data == body && m.Bot.CurrentMana == 8 && m.Bot.BoardMinions.Count == 0,
            "AI spent an earlier hand entry before winning or continued playing after lethal");
        results.Add("Immediate spell lethal through Armor precedes hand-order spending and killable decoys; no actions after the win");
    }
    static CardData PublishedSpell(string name)
    {
        var card = UnityEditor.AssetDatabase.LoadAssetAtPath<CardData>(
            "Assets/_Project/ScriptableObjects/MageSpells/" + name + ".asset");
        Check(card != null && card.cardType == CardType.Spell, "Missing spell " + name);
        return card;
    }

    static void Missiles(List<UnityEngine.Object> created, List<string> results)
    {
        var spell = PublishedSpell("ArcaneMissiles");
        var body = Card(created, "Earlier body", null, TargetRequirement.None, 1, CardType.Minion);
        var coin = Card(created, "The Coin", Effect<GainManaEffect>(created), TargetRequirement.Self, 0);
        var bounds = new List<int>();
        Match Setup(int mana, params CardData[] cards)
        {
            bounds.Clear();
            var m = new Match(limit => { bounds.Add(limit); return limit - 1; });
            m.Bot.CurrentMana = mana;
            m.Human.Health = 2; m.Human.Armor = 1;
            foreach (var card in cards) m.Hand.AddCardToHand(card);
            return m;
        }

        var win = Setup(2, body, spell);
        win.Add(win.Human, "Dead", 2, 0);
        var spare = win.Add(win.Bot, "Ready", 2, 2, ready: true);
        win.AI.TakeTurn();
        Check(win.Human.Health == 0 && win.Human.Armor == 0 && win.Hand.Hand.Single().Data == body &&
            win.Bot.CurrentMana == 1 && !spare.HasAttackedThisTurn && bounds.SequenceEqual(new[] { 1, 1, 1 }),
            "AI missed certain missile lethal, sampled extra hits or continued after the win");

        foreach (bool protectedByArmor in new[] { false, true })
        {
            var m = Setup(1, body, spell);
            if (protectedByArmor) m.Human.Armor++;
            else m.Add(m.Human, "Another possible target", 2, 4);
            m.AI.TakeTurn();
            Check(m.Hand.Hand.Single().Data == spell && m.Bot.BoardMinions.Single().MinionName == body.cardName &&
                bounds.Count == 0, "AI predicted random hits or ignored armour when planning lethal");
        }

        var enabled = Setup(0, spell, coin);
        enabled.AI.TakeTurn();
        Check(enabled.Hand.Hand.Count == 0 && enabled.Bot.CurrentMana == 0 && enabled.Human.Health == 0 &&
            bounds.Count == 3, "AI missed a Coin-enabled volley or rolled during Coin planning");

        var follow = Setup(2, spell, body, spell);
        follow.Human.Health = 4;
        var victim = follow.Add(follow.Human, "Cleared Taunt", 1, 1, taunt: true);
        var rows = new List<int>();
        follow.Hand.CardResolved += (_, _) => rows.Add(follow.Human.BoardMinions.Count);
        follow.AI.TakeTurn();
        Check(rows.SequenceEqual(new[] { 1, 0 }) && bounds.SequenceEqual(new[] { 2, 1, 1, 1, 1, 1 }) &&
            victim.IsDead && follow.Hand.Hand.Single().Data == body && follow.Human.Health == 0,
            "AI failed to clear the first victim before reprioritising a second lethal volley");
        results.Add("Missiles prioritise certain hero lethal through armour, avoid speculative rolls and recheck after cleanup");
    }
    static void ConditionalDamage(List<UnityEngine.Object> created, List<string> results)
    {
        var effect = Effect<ManathirstDamageEffect>(created);
        effect.damageAmount = 2; effect.upgradedDamageAmount = 3; effect.manaThreshold = 8;
        var card = Card(created, "Conditional damage", effect, TargetRequirement.Any);
        var m = new Match(); m.Bot.MaxMana = 8; m.Human.Health = 2; m.Human.Armor = 1;
        var decoy = m.Add(m.Human, "Conditional decoy", 1, 2);
        m.Hand.AddCardToHand(card); m.AI.TakeTurn();
        Check(m.Human.Health == 0 && decoy.CurrentHealth == 2, "AI lethal ignored current caster-dependent damage");
        m = new Match(); m.Bot.MaxMana = 7; m.Human.Health = 2; m.Human.Armor = 1;
        decoy = m.Add(m.Human, "Below threshold decoy", 1, 2);
        m.Hand.AddCardToHand(card); m.AI.TakeTurn();
        Check(m.Human.Health == 2 && m.Human.Armor == 1 && decoy.IsDead,
            "AI assumed upgraded damage below the Manathirst threshold");
        results.Add("Conditional damage uses current MaxMana for both armored hero lethal and below-threshold minion selection");
    }
    static void Healing(List<UnityEngine.Object> created, List<string> results)
    {
        var heal = Effect<HealEffect>(created); heal.healAmount = 6;
        var card = Card(created, "Useful heal", heal, TargetRequirement.Friendly, 3);
        var m = new Match(); m.Bot.Health = 20;
        var full = m.Add(m.Bot, "Healthy decoy", 2, 10);
        m.Hand.AddCardToHand(card); m.AI.TakeTurn();
        Check(m.Bot.Health == 26 && full.CurrentHealth == 10 && m.Hand.Hand.Count == 0,
            "AI healed an undamaged minion instead of its injured hero");
        m = new Match(); m.Bot.Health = 29;
        var wounded = m.Add(m.Bot, "Wounded body", 2, 10); wounded.CurrentHealth = 1;
        m.Hand.AddCardToHand(card); m.AI.TakeTurn();
        Check(m.Bot.Health == 29 && wounded.CurrentHealth == 7, "AI ignored the larger useful healing target");
        m = new Match(); m.Add(m.Bot, "All healthy", 2, 10);
        m.Hand.AddCardToHand(card); m.AI.TakeTurn();
        Check(m.Hand.Hand.Count == 1 && m.Bot.CurrentMana == 10, "AI wasted healing with no injured friendly character");
        results.Add("Healing restores injured hero/minion health and retains the card/mana when every friendly character is healthy");
    }
    static void Freeze(List<string> results)
    {
        var card = PublishedSpell("FrostNova");
        var m = new Match(); m.Hand.AddCardToHand(card); m.AI.TakeTurn();
        Check(m.Hand.Hand.Count == 1 && m.Bot.CurrentMana == 10, "AI froze an empty board");
        var frozen = m.Add(m.Human, "Already frozen", 2, 3); frozen.Freeze();
        m.AI.TakeTurn();
        Check(m.Hand.Hand.Count == 1 && m.Bot.CurrentMana == 10, "AI spent a redundant all-frozen effect");
        var fresh = m.Add(m.Human, "New freeze target", 2, 3);
        m.AI.TakeTurn();
        Check(fresh.IsFrozen && m.Hand.Hand.Count == 0 && m.Bot.CurrentMana == 7, "AI retained freeze despite an unfrozen enemy");
        results.Add("Freeze-only cards are retained on empty/already-frozen boards and used on a fresh enemy");
    }
    static void Mana(List<UnityEngine.Object> created, List<string> results)
    {
        var gain = Effect<GainManaEffect>(created); gain.manaAmount = 1;
        var coin = Card(created, "Temporary mana", gain, TargetRequirement.Self, 0);
        var body = Card(created, "Four mana body", null, TargetRequirement.None, 4, CardType.Minion);
        var m = new Match(); m.Hand.AddCardToHand(coin); m.AI.TakeTurn();
        Check(m.Hand.Hand.Count == 1 && m.Bot.CurrentMana == 10, "AI wasted capped temporary mana");
        m = new Match(); m.Bot.CurrentMana = m.Bot.MaxMana = 3;
        m.Hand.AddCardToHand(coin); m.AI.TakeTurn();
        Check(m.Hand.Hand.Count == 1 && m.Bot.CurrentMana == 3, "AI wasted temporary mana without a usable follow-up");
        m = new Match(); m.Bot.CurrentMana = m.Bot.MaxMana = 3;
        m.Hand.AddCardToHand(body); m.Hand.AddCardToHand(coin); m.AI.TakeTurn();
        Check(m.Hand.Hand.Count == 0 && m.Bot.BoardMinions.Count == 1 && m.Bot.CurrentMana == 0,
            "AI did not use temporary mana to enable a legal body");
        m = new Match(); m.Bot.CurrentMana = m.Bot.MaxMana = 3;
        for (int i = 0; i < 7; i++) m.Add(m.Bot, "Full slot " + i, 1, 2);
        m.Hand.AddCardToHand(body); m.Hand.AddCardToHand(coin); m.AI.TakeTurn();
        Check(m.Hand.Hand.Count == 2 && m.Bot.CurrentMana == 3, "AI used mana for a summon blocked by the board cap");
        m = new Match(); m.Bot.CurrentMana = m.Bot.MaxMana = 1;
        m.Hand.AddCardToHand(coin); m.AI.TakeTurn();
        Check(m.Hand.Hand.Count == 0 && m.Bot.CurrentMana == 2, "AI retained temporary mana that enables its unused hero power");
        results.Add("Temporary mana is retained at cap/without a legal follow-up, enables a valid card/power, and respects the full board");
    }
    static void Draw(List<UnityEngine.Object> created, List<string> results)
    {
        var spell = PublishedSpell("ArcaneIntellect");
        var coin = Card(created, "The Coin", Effect<GainManaEffect>(created), TargetRequirement.Self, 0);
        var pupil = Card(created, "Mage Pupil", Effect<GainManaEffect>(created), TargetRequirement.None, 2, CardType.Minion);
        pupil.health = 2;
        var filler = Card(created, "Expensive body", null, TargetRequirement.None, 8, CardType.Minion);

        Match Setup(int mana, int handSize, int deckSize, CardData first = null)
        {
            var m = new Match();
            m.Bot.CurrentMana = m.Bot.MaxMana = mana;
            if (first != null) m.Hand.AddCardToHand(first);
            m.Hand.AddCardToHand(spell);
            for (int i = m.Hand.Hand.Count; i < handSize; i++) m.Hand.AddCardToHand(filler);
            for (int i = 0; i < deckSize; i++) m.Hand.Deck.Add(new CardInstance(filler));
            return m;
        }

        foreach (var m in new[] { Setup(3, 10, 2), Setup(3, 1, 0), Setup(3, 1, 1), Setup(2, 2, 1, coin) })
        {
            var held = m.Hand.Hand.ToArray();
            var deck = m.Hand.Deck.ToArray();
            m.AI.TakeTurn();
            Check(m.Hand.Hand.SequenceEqual(held) && m.Hand.Deck.SequenceEqual(deck) &&
                m.Bot.CurrentMana == m.Bot.MaxMana && m.Bot.FatigueDamage == 0,
                "AI risked a burn or fatigue, or wasted the Coin on an unsafe draw");
        }

        foreach (var m in new[] { Setup(3, 9, 2), Setup(2, 10, 2, coin), Setup(4, 10, 2, pupil) })
        {
            var draws = m.Hand.Deck.ToArray();
            m.AI.TakeTurn();
            Check(m.Hand.Hand.Count == 10 && m.Hand.Hand.Skip(8).SequenceEqual(draws) &&
                m.Hand.Deck.Count == 0 && m.Bot.CurrentMana == 0 && m.Bot.FatigueDamage == 0,
                "AI missed a safe draw after paying for the spell, Coin or Mage Pupil");
        }

        var followUp = Setup(4, 1, 1);
        var body = Card(created, "Fresh body", null, TargetRequirement.None, 1, CardType.Minion);
        followUp.Hand.Deck.Add(new CardInstance(body));
        followUp.AI.TakeTurn();
        Check(followUp.Hand.Hand.Single().Data == filler && followUp.Bot.CurrentMana == 0 &&
            followUp.Bot.BoardMinions.Single().MinionName == body.cardName, "AI missed a newly drawn play");
        results.Add("AI avoids burn and fatigue, counts slots freed by the Coin or Mage Pupil and plays a fresh draw");
    }
    static void TargetedMinion(List<UnityEngine.Object> created, List<string> results)
    {
        var damage = Effect<DealDamageEffect>(created); damage.damageAmount = 1;
        var body = Card(created, "Targeted body", damage, TargetRequirement.AnyMinion, 2, CardType.Minion);
        var m = new Match();
        m.Hand.AddCardToHand(body);
        var copy = m.Hand.Hand.Single();
        var targets = new List<Minion>();
        m.Hand.CardResolved += (_, target) => targets.Add(target.TargetMinion);
        m.AI.TakeTurn();
        Check(m.Bot.BoardMinions.Count == 0 && m.Hand.Hand.Single() == copy && m.Bot.CurrentMana == 10,
            "AI summoned a mandatory-target minion on empty boards");
        var ally = m.Add(m.Bot, "Only ally", 0, 3);
        m.AI.TakeTurn();
        Check(m.Hand.Hand.Single() == copy && m.Bot.CurrentMana == 10 && ally.CurrentHealth == 3,
            "AI spent its damage minion with only a friendly target");
        var enemy = m.Add(m.Human, "Enemy", 0, 1);
        m.AI.TakeTurn();
        Check(targets.Single() == enemy && enemy.IsDead && m.Human.BoardMinions.Count == 0 &&
            m.Hand.Hand.Count == 0 && m.Bot.CurrentMana == 8 && m.Bot.BoardMinions.Count == 2 &&
            m.Bot.BoardMinions[0] == ally && m.Bot.BoardMinions[1].MinionName == body.cardName,
            "AI failed to append its minion, hit the enemy once and clear the dead target");
        results.Add("AI retains a targeted damage minion until an enemy appears, then appends and resolves once");
    }
    static void TauntLethal(List<string> results)
    {
        var m = new Match(); m.Human.Health = 3;
        var taunt = m.Add(m.Human, "Last Taunt", 1, 1, true);
        var decoy = m.Add(m.Human, "Favorable-trade decoy", 1, 1);
        m.Add(m.Bot, "Taunt clearer", 2, 3, ready: true);
        m.Add(m.Bot, "Hero finisher", 3, 4, ready: true);
        var spare = m.Add(m.Bot, "Must not attack after win", 1, 3, ready: true);
        var targets = new List<Target>(); m.AI.AttackResolved += (_, target) => targets.Add(target);
        m.AI.TakeTurn();
        Check(taunt.IsDead && m.Human.Health == 0 && !decoy.IsDead && targets.Count == 2 &&
            targets[0].TargetMinion == taunt && targets[1].TargetPlayer == m.Human && !spare.HasAttackedThisTurn,
            "AI failed to recompute lethal after clearing Taunt or continued attacking after the win");
        results.Add("Removing the last Taunt exposes immediate hero lethal for remaining attackers; favourable decoys and later attacks are skipped");
    }
    static void NestedTurn(List<UnityEngine.Object> created, List<string> results)
    {
        var m = new Match();
        var taunt = m.Add(m.Human, "Last Taunt", 1, 1, taunt: true);
        m.Add(m.Bot, "Ready", 2, 2, ready: true);
        var sweep = Card(created, "Sweep", Effect<EnemyBoardDamageEffect>(created), TargetRequirement.None, 2);
        var body = Card(created, "Next", null, TargetRequirement.None, 2, CardType.Minion);
        m.Hand.AddCardToHand(sweep);
        m.Hand.AddCardToHand(body);
        string trace = "";
        m.Hand.CardResolved += (card, _) =>
        {
            if (card.Data != sweep) return;
            m.AI.TakeTurn();
            if (taunt.IsDead && m.Board.GetOwnerOf(taunt) == m.Human &&
                m.Hand.Hand.Single().Data == body && m.Bot.CurrentMana == 8) trace += "R";
        };
        m.Hand.CardPlayed += (card, hits) =>
        {
            if (card.Data == sweep && hits.Single() == taunt && m.Board.GetOwnerOf(taunt) == m.Human) trace += "P";
            if (card.Data == body && m.Board.GetOwnerOf(taunt) == null) trace += "B";
        };
        m.AI.AttackResolved += (_, _) => trace += "A";
        m.AI.TakeTurn();
        Check(trace == "RPBA" && m.Hand.Hand.Count == 0 && m.Bot.CurrentMana == 6 && m.Human.Health == 28,
            "Nested AI turn interrupted lethal capture, cleanup, the next play or the attack");
        results.Add("Reentering AI during a sweep cannot play, remove the Taunt or attack ahead of cleanup");
    }

    static void Cone(List<UnityEngine.Object> created, List<string> results, CardType type)
    {
        var effect = Effect<ConeOfColdEffect>(created); effect.damageAmount = 1;
        var card = Card(created, "Area target scoring", effect, TargetRequirement.AnyMinion, 4, type);
        var m = new Match();
        var a = m.Add(m.Human, "Left edge", 0, 10);
        var b = m.Add(m.Human, "Left kill", 1, 1);
        var c = m.Add(m.Human, "Middle kill", 1, 1);
        var d = m.Add(m.Human, "Right kill", 1, 1);
        var e = m.Add(m.Human, "Right edge", 0, 10);
        IReadOnlyList<Minion> hits = null;
        m.Hand.CardPlayed += (_, affected) => hits = affected;
        Target selected = null; m.Hand.CardResolved += (_, target) => selected = target;
        m.Hand.AddCardToHand(card); m.AI.TakeTurn();
        Check(selected?.TargetMinion == c && b.IsDead && c.IsDead && d.IsDead && a.CurrentHealth == 10 && e.CurrentHealth == 10 &&
            m.Human.BoardMinions.SequenceEqual(new[] { a, e }) && m.Bot.CurrentMana == 6 &&
            hits != null && hits.SequenceEqual(new[] { b, c, d }) && m.Bot.BoardMinions.Count == (type == CardType.Minion ? 1 : 0),
            "AI aimed Cone at the first kill instead of the three-minion group");
        results.Add(type + " Cone selects the middle target and reports all three removed minions in order");
    }
    public static string[] Main()
    {
        var created = new List<UnityEngine.Object>(); var results = new List<string>();
        try
        {
            SpellLethal(created, results); Missiles(created, results); ConditionalDamage(created, results); Healing(created, results);
            Freeze(results); Mana(created, results); Draw(created, results); TauntLethal(results);
            Cone(created, results, CardType.Spell); Cone(created, results, CardType.Minion);
            TargetedMinion(created, results);
            NestedTurn(created, results);
            return results.ToArray();
        }
        finally { foreach (var item in created) UnityEngine.Object.DestroyImmediate(item); }
    }
}
