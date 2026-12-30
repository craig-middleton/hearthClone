using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using HearthstoneClone.UI;
using UnityEngine;
using Random = UnityEngine.Random;

// Play mode. Isolated boards and a temporary card until the joint Mage release.
public static class VerifyArcaneMissiles
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    // Script the index and its exclusive upper bound. Keep the expected victim
    // independent of board position, since a kill changes the next roll's slots.
    static (int, int, Minion, int, int) Hero(int pool, int hp, int armor = 0) => (pool, 0, null, hp, armor);
    static (int, int, Minion, int, int) Hit(int pool, int index, Minion body, int hp) => (pool, index, body, hp, 0);

    static void Cast(CardData spell, CardData coin, bool second, bool interrupt, int hp, int armor, Minion[] row,
        params (int pool, int index, Minion body, int health, int armor)[] expected)
    {
        var board = new Board(new Player("One"), new Player("Two"));
        var caster = second ? board.PlayerTwo : board.PlayerOne;
        var enemy = board.GetOpponent(caster);
        var turns = new TurnManager(board);
        turns.StartGame(caster);
        var ally = new Minion("Friendly", 2, 3, hasCharge: true);
        caster.BoardMinions.Add(ally);
        enemy.Health = hp;
        enemy.Armor = armor;
        enemy.BoardMinions.AddRange(row);
        var before = row.Select(m => m.CurrentHealth).ToArray();
        var hand = new PlayerHand(caster, new List<CardData>());
        hand.AddCardToHand(spell);
        hand.AddCardToHand(coin);
        var copy = hand.Hand[0];
        var nested = hand.Hand[1];
        string label = $"{caster.PlayerName}, enemy {hp}+{armor}, row [{string.Join(",", before)}]";

        int rolls = 0, stage = 0, failures = 0;
        var context = new GameContext(board, pool =>
        {
            Check(board.IsResolvingAction && caster.CurrentMana == 0 && hand.Hand.Single() == nested &&
                stage == 0 && rolls < expected.Length && pool == expected[rolls].pool, "Invalid roll " + rolls + " " + label);
            return expected[rolls++].index;
        });
        IReadOnlyList<MissileHit> history = null;
        bool valid = true;
        hand.CardResolved += (card, target) =>
        {
            valid &= board.IsResolvingAction && card == copy && target.TargetPlayer == caster &&
                rolls == expected.Length && stage++ == 0;
        };
        if (interrupt)
            hand.MissilesResolved += (_, _) =>
            {
                failures++;
                throw new InvalidOperationException("Injected MissilesResolved listener failure");
            };
        hand.MissilesResolved += (card, hits) =>
        {
            history = hits;
            valid &= board.IsResolvingAction && card == copy && stage++ == 1;
            valid &= !hand.PlayCard(nested, context) && !Combat.TryAttack(ally, new Target(enemy), board, out _);
            turns.EndTurn();
            board.RemoveDeadMinions();
            valid &= turns.CurrentPlayer == caster && enemy.BoardMinions.SequenceEqual(row) && !board.TryCommitResult();
        };
        hand.CardPlayed += (card, area) => valid &= board.IsResolvingAction && card == copy && area == null && stage++ == 2;

        caster.CurrentMana = 0;
        Check(!hand.HasLegalPlay(copy, context) && !hand.PlayCard(copy, context), "Underpaid cast " + label);
        caster.CurrentMana = 1;
        Check(hand.HasLegalPlay(copy, context) && !hand.PlayCard(copy, context, new Target(enemy)) &&
            !hand.PlayCard(copy, context, new Target(ally)) && caster.CurrentMana == 1 &&
            hand.Hand.SequenceEqual(new[] { copy, nested }) && rolls == 0 && stage == 0, "Rejected cast " + label);
        Check(hand.PlayCard(copy, context) && valid && stage == 3 && failures == (interrupt ? 1 : 0) &&
            history?.Count == expected.Length && hand.Hand.Single() == nested && caster.CurrentMana == 0 &&
            caster.Health == 30 && ally.CurrentHealth == 3 && ally.CanAttack && !board.IsResolvingAction,
            "Payment, event order or action guard " + label);

        for (int i = 0; i < expected.Length; i++)
        {
            var hit = history[i];
            var want = expected[i];
            Check(hit.Hero == (want.body == null ? enemy : null) && hit.Minion == want.body && hit.Damage == 1 &&
                hit.HealthAfter == want.health && hit.ArmorAfter == want.armor && hit.Lethal == (want.health <= 0),
                "Wrong impact " + i + " " + label);
        }
        int faceDamage = expected.Count(e => e.body == null);
        Check(enemy.Health == hp - Math.Max(0, faceDamage - armor) && enemy.Armor == Math.Max(0, armor - faceDamage) &&
            row.Select((m, i) => m.CurrentHealth == before[i] - expected.Count(e => e.body == m)).All(ok => ok),
            "Final damage " + label);
        board.RemoveDeadMinions();
        bool lethal = enemy.Health <= 0;
        Check(enemy.BoardMinions.SequenceEqual(row.Where(m => !m.IsDead)) && board.CanAct(caster) == !lethal &&
            board.TryCommitResult() == lethal && !board.TryCommitResult(), "Cleanup or result " + label);
    }

    static void CheckDefaultRandom(CardData spell)
    {
        var saved = Random.state;
        try
        {
            var caster = new Player("Caster");
            var enemy = new Player("Enemy");
            enemy.BoardMinions.Add(new Minion("Body", 2, 4));
            var board = new Board(caster, enemy);
            new TurnManager(board).StartGame();
            var hand = new PlayerHand(caster, new List<CardData>());
            hand.AddCardToHand(spell);
            Check(hand.PlayCard(hand.Hand.Single(), new GameContext(board)) && Random.state.Equals(saved) &&
                enemy.Health + enemy.BoardMinions.Single().CurrentHealth == 31,
                "Default missile rolls changed Unity random state or lost damage");
        }
        finally { Random.state = saved; }
    }

    static string[] Run(bool interrupt)
    {
        var game = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        Check(game.Database.BySourceId("EX1_277") == null && game.Database.ByDbfId(564) == null,
            "Arcane Missiles entered the catalogue early");
        var effect = ScriptableObject.CreateInstance<RandomMissileEffect>();
        var spell = ScriptableObject.CreateInstance<CardData>();
        try
        {
            spell.cardName = "Arcane Missiles";
            spell.cardType = CardType.Spell;
            spell.manaCost = 1;
            spell.spellSchool = SpellSchool.Arcane;
            spell.targetRequirement = TargetRequirement.Self;
            spell.onPlayEffect = effect;
            foreach (bool second in new[] { false, true })
            {
                var guard = new Minion("Guard", 1, 2, true);
                Cast(spell, game.coinCard, second, interrupt, 30, 0, new[] { guard },
                    Hit(2, 1, guard, 1), Hit(2, 1, guard, 0), Hero(1, 29));
                if (interrupt) continue;
                var stale = new Minion("Dead", 1, 0);
                var a = new Minion("Twin", 1, 1);
                var b = new Minion("Twin", 1, 1);
                Cast(spell, game.coinCard, second, false, 30, 0, new[] { stale, a, b },
                    Hit(3, 1, a, 0), Hit(2, 1, b, 0), Hero(1, 29));
                var full = Enumerable.Range(0, 7).Select(i => new Minion("Body " + i, 1, 4, i == 0)).ToArray();
                Cast(spell, game.coinCard, second, false, 30, 0, full,
                    Hit(8, 7, full[6], 3), Hero(8, 29), Hit(8, 7, full[6], 2));
                Cast(spell, game.coinCard, second, false, 30, 2, Array.Empty<Minion>(),
                    Hero(1, 30, 1), Hero(1, 30), Hero(1, 29));
                Cast(spell, game.coinCard, second, false, 1, 0, full, Hero(8, 0));
                Cast(spell, game.coinCard, second, false, 1, 1, full, Hero(8, 1), Hero(8, 0));
                Cast(spell, game.coinCard, second, false, 1, 2, full, Hero(8, 1, 1), Hero(8, 1), Hero(8, 0));
            }
            if (!interrupt) CheckDefaultRandom(spell);
            return new[] { interrupt ? "Both seats published the remaining notifications after a missile listener failed"
                : "Both seats passed scripted pools, ordered hits, repeat victims, armour, kills, lethal cutoffs and Unity RNG isolation" };
        }
        finally
        {
            UnityEngine.Object.Destroy(spell);
            UnityEngine.Object.Destroy(effect);
        }
    }

    public static string[] Main() => Run(false);

    // Run separately. Exactly two intentional exception logs, one per seat.
    public static string[] Interrupted() => Run(true);
}
