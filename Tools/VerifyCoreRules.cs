using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.AI;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;
using UnityEngine;

// A test observer inside Execute distinguishes insertion before the effect from
// insertion just before the resolution events. Created in memory only.
public sealed class VerifyPlacementEffect : CardEffect
{
    public Action<Player, Target> OnExecute;
    public override void Execute(GameContext context, Target target, Player caster) => OnExecute(caster, target);
}

// Isolated models only: does not replace the live match or mutate scene assets.
// Freeze primary reference: Blizzard's 1.0.0.4217 patch notes specify the next
// attack phase, rather than a fixed number of start-of-turn resets.
// https://hearthstone.blizzard.com/en-us/news/11868609
public static class VerifyCoreRules
{
    static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    sealed class Match
    {
        public readonly Player One = new Player("Rule test One");
        public readonly Player Two = new Player("Rule test Two");
        public readonly Board Board;
        public readonly TurnManager Turns;
        public Match()
        {
            Board = new Board(One, Two);
            Turns = new TurnManager(Board);
            Turns.StartGame();
        }
        public Minion Add(Player owner, string name = "Ready", bool ready = true, bool charge = false, int attack = 2)
        {
            var minion = new Minion(name, attack, 8, false, null, charge);
            if (ready) minion.ResetForNewTurn();
            owner.BoardMinions.Add(minion);
            return minion;
        }
    }

    static void RejectAttack(Minion attacker, Target target, Board board, string reason)
    {
        int? health = attacker?.CurrentHealth;
        bool? attacked = attacker?.HasAttackedThisTurn;
        int? targetHealth = target?.GetCurrentHealth();
        Check(!Combat.TryAttack(attacker, target, board, out _), "Combat accepted " + reason);
        Check(attacker?.CurrentHealth == health && attacker?.HasAttackedThisTurn == attacked &&
            target?.GetCurrentHealth() == targetHealth, "Rejected combat changed state: " + reason);
    }

    static void RejectCard(PlayerHand hand, CardInstance card, GameContext context, Target target, string reason,
        int? position = null)
    {
        int mana = hand.CorePlayer.CurrentMana;
        var before = new List<CardInstance>(hand.Hand);
        var row = hand.CorePlayer.BoardMinions.ToArray();
        int? targetHealth = target?.GetCurrentHealth();
        int events = 0;
        Action<CardInstance, Target> resolved = (c, t) => events++;
        Action<CardInstance, IReadOnlyList<Minion>> played = (c, affected) => events++;
        hand.CardResolved += resolved; hand.CardPlayed += played;
        try
        {
            Check(!hand.PlayCard(card, context, target, position), "Card play accepted " + reason);
            Check(hand.CorePlayer.CurrentMana == mana && hand.Hand.Count == before.Count && events == 0 &&
                hand.CorePlayer.BoardMinions.SequenceEqual(row) &&
                target?.GetCurrentHealth() == targetHealth, "Rejected card spent resources or resolved: " + reason);
            for (int i = 0; i < before.Count; i++)
                Check(hand.Hand[i] == before[i], "Rejected card changed hand identity: " + reason);
        }
        finally { hand.CardResolved -= resolved; hand.CardPlayed -= played; }
    }

    static CardData NewCard(List<UnityEngine.Object> created, string name, TargetRequirement requirement,
        CardEffect effect = null, CardType type = CardType.Spell)
    {
        var card = ScriptableObject.CreateInstance<CardData>(); created.Add(card);
        card.cardName = name; card.cardType = type; card.manaCost = 2;
        card.targetRequirement = requirement; card.onPlayEffect = effect; card.attack = 2; card.health = 3;
        return card;
    }

    static void TurnBoundaries(List<string> results, List<UnityEngine.Object> created)
    {
        var summon = NewCard(created, "Turn test", TargetRequirement.None, type: CardType.Minion);
        foreach (bool second in new[] { false, true })
        foreach (var (health, opposingHealth) in new[] { (30, 30), (30, 0), (0, 30), (0, 0) })
        {
            var actor = new Player(second ? "Two" : "One", hero: second ? HeroKind.Garrosh : HeroKind.Jaina)
                { CurrentMana = 5, MaxMana = 5 };
            var opponent = new Player(second ? "One" : "Two");
            var board = second ? new Board(opponent, actor) : new Board(actor, opponent);
            var context = new GameContext(board);
            var hand = new PlayerHand(actor, new List<CardData>());
            hand.AddCardToHand(summon); hand.AddCardToHand(summon);
            var card = hand.Hand[0]; var otherCopy = hand.Hand[1];
            int resolved = 0, played = 0;
            hand.CardResolved += (_, _) => resolved++;
            hand.CardPlayed += (_, _) => played++;
            var attacker = new Minion("Attacker", 2, 8);
            var reserve = new Minion("Reserve", 1, 8);
            var defender = new Minion("Defender", 2, 8);
            attacker.ResetForNewTurn();
            actor.BoardMinions.Add(attacker); actor.BoardMinions.Add(reserve);
            opponent.BoardMinions.Add(defender);
            var target = new Target(defender);
            var power = second ? HeroPowerKind.ArmorUp : HeroPowerKind.Fireblast;
            var powerTarget = second ? new Target(actor) : target;

            void RejectAll(string reason)
            {
                int mana = actor.CurrentMana, hp = actor.Health, enemyHp = opponent.Health;
                RejectCard(hand, card, context, null, reason);
                RejectAttack(attacker, target, board, reason);
                Check(!HeroPower.TryUse(actor, power, powerTarget, board), "Power accepted " + reason);
                Check(actor.Health == hp && opponent.Health == enemyHp && actor.CurrentMana == mana &&
                    actor.Armor == 0 && opponent.Armor == 0 && !actor.HasUsedHeroPowerThisTurn &&
                    actor.BoardMinions.Count == 2 && actor.BoardMinions[0] == attacker && actor.BoardMinions[1] == reserve &&
                    opponent.BoardMinions.Count == 1 && opponent.BoardMinions[0] == defender &&
                    attacker.CanAttack && attacker.CurrentHealth == 8 && defender.CurrentHealth == 8 &&
                    hand.Hand.Count == 2 && hand.Hand[0] == card && hand.Hand[1] == otherCopy &&
                    resolved == 0 && played == 0, "Rejected action changed state or emitted events " + reason);
            }

            bool live = health > 0 && opposingHealth > 0;
            if (live) RejectAll("without a turn manager");
            var turns = new TurnManager(board);
            if (live) RejectAll("before StartGame");
            turns.StartGame(opponent);
            if (live) RejectAll("on the opponent's turn");
            turns.EndTurn();
            Check(turns.CurrentPlayer == actor, "Turn did not pass to " + actor.PlayerName);
            actor.Health = health; opponent.Health = opposingHealth;
            if (!live)
            {
                // Target a living minion so target validity cannot mask a finished game.
                RejectAll($"for {actor.PlayerName} at hero health {health}/{opposingHealth}");
                continue;
            }

            Check(hand.PlayCard(card, context, null, 1) && resolved == 1 && played == 1 &&
                hand.Hand.Count == 1 && hand.Hand[0] == otherCopy && actor.CurrentMana == 4 &&
                actor.BoardMinions.Count == 3 && actor.BoardMinions[0] == attacker && actor.BoardMinions[2] == reserve,
                "Turn change failed to enable exactly one summon");
            Check(Combat.TryAttack(attacker, target, board, out _) && attacker.HasAttackedThisTurn &&
                attacker.CurrentHealth == 6 && defender.CurrentHealth == 6, "Turn change failed to enable combat");
            RejectAttack(attacker, target, board, "a second attack");
            Check(HeroPower.TryUse(actor, power, powerTarget, board) && !HeroPower.TryUse(actor, power, powerTarget, board) &&
                actor.HasUsedHeroPowerThisTurn && actor.CurrentMana == 2 && actor.Armor == (second ? 2 : 0) &&
                defender.CurrentHealth == (second ? 6 : 5), "Power did not resolve exactly once after turn change");
        }
        results.Add("Both seats reject cards, combat and powers before start, off turn and after win, loss or draw. Legal actions resolve once after turn change.");
    }

    static void HeroOwnership(List<string> results)
    {
        foreach (var hero in new[] { HeroKind.Jaina, HeroKind.Garrosh })
        foreach (bool second in new[] { false, true })
        {
            var one = new Player("One", hero: hero);
            var two = new Player("Two", hero: hero);
            var board = new Board(one, two);
            var turns = new TurnManager(board);
            var actor = second ? two : one;
            var enemy = board.GetOpponent(actor);
            turns.StartGame(actor);
            var self = new Target(actor);
            var wrong = hero == HeroKind.Jaina ? HeroPowerKind.ArmorUp : HeroPowerKind.Fireblast;
            Check(!HeroPower.TryUse(actor, self, board), "Power accepted one mana");
            actor.CurrentMana = 4;
            var dead = new Minion("Dead", 1, 0);
            enemy.BoardMinions.Add(dead);
            Check(!HeroPower.TryUse(actor, wrong, self, board) &&
                !HeroPower.TryUse(actor, new Target(new Player("Old match")), board) &&
                !HeroPower.TryUse(actor, new Target(dead), board) &&
                !HeroPower.TryUse(actor, new Target(new Minion("Detached", 1, 1)), board) &&
                !HeroPower.TryUse(actor, new Target(actor) { TargetMinion = dead }, board) &&
                !HeroPower.TryUse(actor, null, board) && actor.CurrentMana == 4 &&
                !actor.HasUsedHeroPowerThisTurn && actor.Armor == 0 && actor.Health == 30,
                "Forged kind, stale or malformed power target was accepted");
            board.RemoveDeadMinions();
            if (hero == HeroKind.Garrosh)
                Check(!HeroPower.TryUse(actor, new Target(enemy), board), "Armor Up accepted another hero");
            Check(HeroPower.TryUse(actor, self, board) && actor.CurrentMana == 2 &&
                !HeroPower.TryUse(actor, self, board) && actor.HasUsedHeroPowerThisTurn &&
                actor.Health == (hero == HeroKind.Jaina ? 29 : 30) && actor.Armor == (hero == HeroKind.Garrosh ? 2 : 0) &&
                enemy.Health == 30 && enemy.Armor == 0 && !enemy.HasUsedHeroPowerThisTurn,
                "Mirror match shared or repeated a power");
            turns.EndTurn();
            turns.EndTurn();
            Check(HeroPower.CanUse(actor, board), "Power did not reset on the owner's turn");
        }
        results.Add("Either seat can own either hero. Mirror matches reject wrong powers and stale targets without spending.");
    }

    static void NestedPlays(List<string> results, List<UnityEngine.Object> created)
    {
        var effect = ScriptableObject.CreateInstance<VerifyPlacementEffect>(); created.Add(effect);
        var spell = NewCard(created, "First", TargetRequirement.AnyMinion, effect);
        var body = NewCard(created, "Next", TargetRequirement.None, type: CardType.Minion);
        foreach (bool second in new[] { false, true })
        {
            var match = new Match();
            if (second) match.Turns.EndTurn();
            var actor = match.Turns.CurrentPlayer;
            var enemy = match.Board.GetOpponent(actor);
            var taunt = new Minion("Last Taunt", 1, 1, true);
            enemy.BoardMinions.Add(taunt);
            actor.CurrentMana = 6;
            var context = new GameContext(match.Board);
            var hand = new PlayerHand(actor, new List<CardData>());
            hand.AddCardToHand(spell);
            hand.AddCardToHand(body);
            var first = hand.Hand[0];
            var next = hand.Hand[1];
            var alternate = new PlayerHand(actor, new List<CardData>());
            alternate.AddCardToHand(body);

            // Listener exceptions are isolated. Check the completed trace outside the callbacks.
            string trace = "";
            void Attempt(PlayerHand source, GameContext game, string stage)
            {
                var copy = source.Hand.Single();
                Check(taunt.IsDead && match.Board.GetOwnerOf(taunt) == enemy &&
                    !source.HasLegalPlay(copy, game) && !source.HasLegalPlay(copy, game, 0),
                    "Nested preview or early sweep during " + stage);
                RejectCard(source, copy, game, null, stage, 0);
                trace += stage;
            }
            effect.OnExecute = (_, target) =>
            {
                target.TakeDamage(1);
                Attempt(hand, context, "E");
                match.Turns.EndTurn();
                Check(match.Turns.CurrentPlayer == actor && !HeroPower.CanUse(actor, match.Board),
                    "Another action could interrupt the effect");
                var other = new Match();
                other.One.CurrentMana = 2;
                var independent = new PlayerHand(other.One, new List<CardData>());
                independent.AddCardToHand(body);
                Check(independent.PlayCard(independent.Hand.Single(), new GameContext(other.Board)),
                    "Card resolution blocked a different match");
            };
            hand.CardResolved += (card, _) =>
            {
                if (card == first) Attempt(hand, new GameContext(match.Board), "R");
                else trace += "r";
            };
            hand.CardPlayed += (card, _) =>
            {
                if (card == first) Attempt(alternate, new GameContext(match.Board), "P");
                else trace += "p";
            };

            Check(hand.PlayCard(first, context, new Target(taunt)) && trace == "ERP" &&
                hand.Hand.Single() == next && actor.CurrentMana == 4 && actor.BoardMinions.Count == 0,
                "Nested play changed the outer action");
            match.Board.RemoveDeadMinions();
            Check(match.Board.GetOwnerOf(taunt) == null && HeroPower.CanUse(actor, match.Board) &&
                hand.HasLegalPlay(next, context, 0) &&
                hand.PlayCard(next, context, boardPosition: 0) && trace == "ERPrp" &&
                actor.CurrentMana == 2 && actor.BoardMinions.Count == 1 && hand.Hand.Count == 0,
                "Legal follow-up was blocked, queued or repeated");
        }
        results.Add("Both seats reject nested effects and listeners across hands and contexts, then allow the next play");

        var failure = new InvalidOperationException("Test effect failure");
        effect.OnExecute = (_, _) => throw failure;
        var test = new Match();
        test.One.CurrentMana = 4;
        var cards = new PlayerHand(test.One, new List<CardData>());
        cards.AddCardToHand(spell);
        cards.AddCardToHand(body);
        var failureContext = new GameContext(test.Board);
        bool propagated = false;
        try { cards.PlayCard(cards.Hand[0], failureContext, new Target(test.Add(test.Two))); }
        catch (InvalidOperationException error) when (error == failure) { propagated = true; }
        Check(propagated && test.One.CurrentMana == 2 && cards.PlayCard(cards.Hand.Single(), failureContext),
            "Effect exception was hidden or left card resolution locked");
        results.Add("Effect failures propagate and release the match for a later play");
    }

    static void LegalPlayHints(List<string> results, List<UnityEngine.Object> created)
    {
        var match = new Match();
        var owner = match.One;
        var context = new GameContext(match.Board);
        var hand = new PlayerHand(owner, new List<CardData>());
        var spell = NewCard(created, "Hint", TargetRequirement.AnyMinion);
        hand.AddCardToHand(spell);
        var card = hand.Hand[0];
        int events = 0;
        hand.CardPlayed += (_, _) => events++;
        hand.CardResolved += (_, _) => events++;
        owner.CurrentMana = spell.manaCost;
        bool Ready() => hand.HasLegalPlay(card, context);

        foreach (TargetRequirement requirement in Enum.GetValues(typeof(TargetRequirement)))
        {
            spell.targetRequirement = requirement;
            Check(Ready() == (requirement != TargetRequirement.AnyMinion), "Empty board hint for " + requirement);
        }
        spell.targetRequirement = TargetRequirement.AnyMinion;
        var target = match.Add(match.Two);
        Check(Ready() && !hand.HasLegalPlay(new CardInstance(spell), context), "Wrong hand copy or missed enemy");
        Check(!hand.HasLegalPlay(card, context, 0), "Spell offered a minion slot");
        RejectCard(hand, card, context, new Target(target), "a spell with a slot", 0);
        target.CurrentHealth = 0;
        Check(!Ready(), "Dead minion counted as a target");
        var friendly = match.Add(owner);
        Check(Ready(), "Missed friendly minion");
        owner.CurrentMana--;
        Check(!Ready(), "Unaffordable spell counted");
        owner.CurrentMana++;
        Check(Ready() && events == 0 && hand.Hand.Count == 1 && hand.Hand[0] == card &&
            owner.CurrentMana == 2 && owner.BoardMinions[0] == friendly && match.Two.BoardMinions[0] == target,
            "Hints spent resources, cleaned up the board or raised events");
        Check(hand.PlayCard(card, context, new Target(friendly)) && events == 2 && !Ready(),
            "Legal card did not resolve once or remained available");
        hand.AddCardToHand(spell);
        card = hand.Hand[0];
        owner.CurrentMana = 2;
        match.Turns.EndTurn();
        Check(!Ready(), "Hint survived a turn change");
        match.Turns.EndTurn();
        Check(Ready(), "Returning owner lost a legal hint");
        match.Two.Health = 0;
        Check(!Ready(), "Hint survived lethal damage");
        results.Add("Read-only legal play covers every target requirement, exact hand copies, living targets, mana, turns and lethal");
    }

    static void AreaPlacement(CardData data, bool second, bool friendly, int count, int gap, int targetIndex)
    {
        var match = new Match();
        if (second) match.Turns.EndTurn();
        var caster = match.Turns.CurrentPlayer;
        var enemy = match.Board.GetOpponent(caster);
        caster.CurrentMana = 10;
        var hand = new PlayerHand(caster, new List<CardData>());
        hand.AddCardToHand(data);
        var chosen = hand.Hand.Single();
        var context = new GameContext(match.Board);
        var row = (friendly ? caster : enemy).BoardMinions;
        for (int i = 0; i < count; i++)
        {
            caster.BoardMinions.Add(new Minion("Ally", 1, 3));
            enemy.BoardMinions.Add(new Minion("Enemy", 1, 3));
        }
        var target = row[targetIndex];
        var before = caster.BoardMinions.ToArray();
        string label = $"second={second} friendly={friendly} count={count} gap={gap} target={targetIndex}";
        int stage = 0;
        IReadOnlyList<Minion> hits = null;
        hand.CardResolved += (card, selected) =>
        {
            Check(stage == 0 && card == chosen && selected.TargetMinion == target &&
                target.CurrentHealth == 2 && target.IsFrozen, "Area resolution " + label);
            stage++;
        };
        hand.CardPlayed += (card, affected) =>
        {
            Check(stage == 1 && card == chosen, "Area event order " + label);
            hits = affected;
            stage++;
        };
        Check(hand.PlayCard(chosen, context, new Target(target), gap) && stage == 2 &&
            hand.Hand.Count == 0 && caster.CurrentMana == 10 - data.manaCost && caster.BoardMinions.Count == count + 1 &&
            caster.BoardMinions.Where((_, i) => i != gap).SequenceEqual(before), "Area placement " + label);
        var incoming = caster.BoardMinions[gap];
        int centre = row.IndexOf(target);
        var expected = row.Where((_, i) => Math.Abs(i - centre) <= 1).ToArray();
        Check(hits != null && hits.SequenceEqual(expected), "Wrong area hits " + label);
        foreach (var body in caster.BoardMinions.Concat(enemy.BoardMinions))
        {
            bool hit = expected.Contains(body);
            Check(body.CurrentHealth == body.MaxHealth - (hit ? 1 : 0) && body.IsFrozen == hit,
                "Wrong damage or Freeze " + label);
        }
        match.Board.RemoveDeadMinions();
        Check(hits.SequenceEqual(expected) && caster.BoardMinions.Contains(incoming) == !expected.Contains(incoming),
            "Cleanup changed the hit list or kept a lethal summon " + label);
    }

    // Run separately to keep the 448 simulated games out of routine smoke checks.
    public static string AreaPlacementMatrix()
    {
        var created = new List<UnityEngine.Object>();
        try
        {
            var cone = ScriptableObject.CreateInstance<ConeOfColdEffect>(); created.Add(cone);
            var data = NewCard(created, "Area minion", TargetRequirement.AnyMinion, cone, CardType.Minion);
            data.manaCost = 1; data.health = 1;
            int plays = 0;
            foreach (bool second in new[] { false, true })
            foreach (bool friendly in new[] { false, true })
            for (int count = 1; count <= 6; count++)
            for (int gap = 0; gap <= count; gap++)
            for (int target = 0; target < count; target++)
            {
                AreaPlacement(data, second, friendly, count, gap, target);
                plays++;
            }
            return plays + " area placements passed across both seats and target rows";
        }
        finally { foreach (var item in created) UnityEngine.Object.DestroyImmediate(item); }
    }

    static void TargetedPlacement(List<string> results, List<UnityEngine.Object> created)
    {
        var effect = ScriptableObject.CreateInstance<VerifyPlacementEffect>(); created.Add(effect);
        var data = NewCard(created, "Chosen minion", TargetRequirement.Any, effect, CardType.Minion);
        foreach (bool second in new[] { false, true })
        {
            var match = new Match();
            if (second) match.Turns.EndTurn();
            var actor = match.Turns.CurrentPlayer;
            var enemy = match.Board.GetOpponent(actor);
            actor.CurrentMana = 5; enemy.Health = 1;
            var context = new GameContext(match.Board);
            var hand = new PlayerHand(actor, new List<CardData>());
            hand.AddCardToHand(data); hand.AddCardToHand(data);
            var twin = hand.Hand[0]; var chosen = hand.Hand[1];
            var row = actor.BoardMinions;
            for (int i = 0; i < 6; i++) match.Add(actor, "Ally " + i);
            var before = row.ToArray();
            var target = new Target(enemy);
            int stage = 0;
            effect.OnExecute = (caster, hit) =>
            {
                Check(stage == 0 && caster == actor && hit.TargetPlayer == enemy &&
                    actor.CurrentMana == 3 && hand.Hand.Single() == twin && row.Count == 7 &&
                    row[3].MinionName == data.cardName && row.Where((_, i) => i != 3).SequenceEqual(before),
                    "Effect ran before spending the exact copy and inserting in the chosen gap");
                hit.TakeDamage(1);
                stage++;
            };
            hand.CardResolved += (card, hit) =>
            {
                Check(stage == 1 && card == chosen && hit.TargetPlayer == enemy && match.Board.GameOver,
                    "CardResolved missed the chosen copy, target or lethal effect");
                stage++;
            };
            hand.CardPlayed += (card, affected) =>
            {
                Check(stage == 2 && card == chosen && affected == null, "Non-area CardPlayed payload or order");
                stage++;
            };

            var stale = new CardInstance(data);
            Check(!hand.HasLegalPlay(stale, context, 3), "Preview accepted an unheld copy");
            RejectCard(hand, stale, context, target, "a different copy", 3);
            RejectCard(hand, chosen, context, null, "a missing minion effect target", 3);
            RejectCard(hand, chosen, context, new Target(new Minion("Detached", 1, 1)), "a detached target", 3);
            foreach (int slot in new[] { -1, 7 })
            {
                Check(!hand.HasLegalPlay(chosen, context, slot), "Preview offered invalid slot " + slot);
                RejectCard(hand, chosen, context, target, "invalid slot " + slot, slot);
            }
            var extra = match.Add(actor);
            Check(!hand.HasLegalPlay(chosen, context, 3), "Preview offered a full board");
            RejectCard(hand, chosen, context, target, "an eighth minion", 3);
            row.Remove(extra);
            Check(hand.HasLegalPlay(chosen, context, 3) && stage == 0 && hand.PlayCard(chosen, context, target, 3) &&
                stage == 3 && enemy.Health == 0 && row.Count == 7, "Seventh minion failed to resolve once");
        }
        results.Add("Both seats validate the exact copy, target and slot. The seventh minion enters before lethal damage and both events fire once.");
    }

    static void TargetBoundaries(List<string> results, List<UnityEngine.Object> created)
    {
        var match = new Match(); var attacker = match.Add(match.One, "Attacker");
        var friendly = match.Add(match.One, "Friendly"); var enemy = match.Add(match.Two, "Enemy");
        var outsider = new Player("Outside match"); var detached = new Minion("Detached", 2, 8); detached.ResetForNewTurn();
        var dead = new Minion("Dead", 2, 0); match.Two.BoardMinions.Add(dead);
        var dual = new Target(match.Two) { TargetMinion = enemy };
        foreach (var target in new Target[] { null, new Target((Player)null), dual, new Target(outsider),
            new Target(detached), new Target(dead), new Target(match.One), new Target(friendly) })
            RejectAttack(attacker, target, match.Board, "invalid/off-board/friendly target");
        RejectAttack(null, new Target(enemy), match.Board, "a null attacker");
        RejectAttack(attacker, new Target(enemy), null, "a null board");
        RejectAttack(detached, new Target(match.Two), match.Board, "an off-board attacker");
        Check(Combat.TryAttack(attacker, new Target(enemy), match.Board, out _) && enemy.CurrentHealth == 6 && attacker.CurrentHealth == 6,
            "Valid in-board minion combat was rejected or lost retaliation");
        attacker = match.Add(match.One, "Hero attacker");
        Check(Combat.TryAttack(attacker, new Target(match.Two), match.Board, out _) && match.Two.Health == 28,
            "Valid enemy hero attack was rejected");
        attacker = match.Add(match.One, "Late attacker"); match.Two.Health = 0;
        RejectAttack(attacker, new Target(enemy), match.Board, "combat after a defending hero died");
        match.Two.Health = 30; match.One.Health = 0;
        RejectAttack(attacker, new Target(enemy), match.Board, "combat after an attacking hero died");
        results.Add("Combat rejects null, empty, dual, outside-match, off-board, friendly and post-lethal attacks without damage or exhaustion; valid combat still retaliates");

        var damage = ScriptableObject.CreateInstance<DealDamageEffect>(); created.Add(damage); damage.damageAmount = 3;
        var any = NewCard(created, "Any target", TargetRequirement.Any, damage);
        match = new Match(); friendly = match.Add(match.One); enemy = match.Add(match.Two);
        match.Two.BoardMinions.Add(dead); match.One.CurrentMana = 10;
        var context = new GameContext(match.Board); var hand = new PlayerHand(match.One, new List<CardData>());
        hand.AddCardToHand(any); var cardInHand = hand.Hand[0];
        dual = new Target(match.Two) { TargetMinion = enemy };
        foreach (var target in new Target[] { null, new Target((Player)null), dual, new Target(outsider), new Target(detached), new Target(dead) })
            RejectCard(hand, cardInHand, context, target, "missing/malformed/outside-match chosen target");
        RejectCard(hand, null, context, new Target(enemy), "a null card");
        RejectCard(hand, new CardInstance(null), context, new Target(enemy), "missing card data");
        RejectCard(hand, cardInHand, null, new Target(enemy), "a null context");
        RejectCard(hand, cardInHand, new GameContext(new Board(new Player("Other One"), new Player("Other Two"))),
            new Target(enemy), "a caster outside this board");
        Check(hand.PlayCard(cardInHand, context, new Target(match.Two)) && match.Two.Health == 27 && hand.Hand.Count == 0 && match.One.CurrentMana == 8,
            "Valid chosen enemy hero target failed");
        hand.AddCardToHand(any);
        Check(hand.PlayCard(hand.Hand[0], context, new Target(match.One)) && match.One.Health == 27,
            "Any incorrectly rejected a friendly hero");
        hand.AddCardToHand(any);
        Check(hand.PlayCard(hand.Hand[0], context, new Target(enemy)) && enemy.CurrentHealth == 5,
            "Any incorrectly rejected a living board minion");
        hand.AddCardToHand(any); match.Two.Health = 0;
        RejectCard(hand, hand.Hand[0], context, new Target(enemy), "a cast after a hero died");
        results.Add("Chosen spells reject malformed/missing/dead/off-board targets and invalid context before mana, hand or events change; legal hero and minion targets work");

        var growth = ScriptableObject.CreateInstance<GrowthEffect>(); created.Add(growth);
        var minionOnly = NewCard(created, "Minion only", TargetRequirement.AnyMinion, growth);
        match = new Match(); friendly = match.Add(match.One); enemy = match.Add(match.Two); match.One.CurrentMana = 10;
        context = new GameContext(match.Board); hand = new PlayerHand(match.One, new List<CardData>()); hand.AddCardToHand(minionOnly);
        RejectCard(hand, hand.Hand[0], context, new Target(match.One), "AnyMinion on a hero");
        Check(hand.PlayCard(hand.Hand[0], context, new Target(friendly)) && friendly.CurrentAttack == 5 && friendly.CurrentHealth == 11,
            "AnyMinion incorrectly rejected a friendly minion");
        hand.AddCardToHand(minionOnly);
        Check(hand.PlayCard(hand.Hand[0], context, new Target(enemy)) && enemy.CurrentAttack == 5,
            "AnyMinion incorrectly rejected an enemy minion");
        var heal = ScriptableObject.CreateInstance<HealEffect>(); created.Add(heal);
        var friendlyOnly = NewCard(created, "Friendly only", TargetRequirement.Friendly, heal);
        hand.AddCardToHand(friendlyOnly);
        RejectCard(hand, hand.Hand[0], context, new Target(match.Two), "Friendly on an enemy hero");
        RejectCard(hand, hand.Hand[0], context, new Target(enemy), "Friendly on an enemy minion");
        friendly.CurrentHealth = 4;
        Check(hand.PlayCard(hand.Hand[0], context, new Target(friendly)) && friendly.CurrentHealth == 10,
            "Friendly minion healing failed");
        hand.AddCardToHand(friendlyOnly); match.One.Health = 24;
        Check(hand.PlayCard(hand.Hand[0], context, new Target(match.One)) && match.One.Health == 30,
            "Friendly hero healing failed");
        results.Add("AnyMinion rejects heroes while accepting either board; Friendly rejects enemies and accepts friendly minions/heroes");

        var mana = ScriptableObject.CreateInstance<GainManaEffect>(); created.Add(mana);
        foreach (var requirement in new[] { TargetRequirement.None, TargetRequirement.Self })
        {
            var self = NewCard(created, "Default caster", requirement, mana);
            match = new Match(); match.One.CurrentMana = 8; context = new GameContext(match.Board);
            hand = new PlayerHand(match.One, new List<CardData>()); hand.AddCardToHand(self);
            RejectCard(hand, hand.Hand[0], context, new Target(match.Two), "None/Self on the opponent");
            Target resolved = null; hand.CardResolved += (c, t) => resolved = t;
            Check(hand.PlayCard(hand.Hand[0], context) && match.One.CurrentMana == 7 && resolved?.TargetPlayer == match.One,
                "Omitted None/Self did not resolve its effect and event against the caster");
        }
        var area = ScriptableObject.CreateInstance<EnemyBoardDamageEffect>(); created.Add(area);
        var sweep = NewCard(created, "Untargeted area", TargetRequirement.Self, area);
        match = new Match(); friendly = match.Add(match.One); enemy = match.Add(match.Two); match.One.CurrentMana = 10;
        context = new GameContext(match.Board); hand = new PlayerHand(match.One, new List<CardData>()); hand.AddCardToHand(sweep);
        Check(hand.PlayCard(hand.Hand[0], context) && enemy.CurrentHealth == 7 && friendly.CurrentHealth == 8,
            "Untargeted enemy area effect changed ownership or required a chosen target");
        match.Two.BoardMinions.Clear(); hand.AddCardToHand(sweep);
        Check(hand.PlayCard(hand.Hand[0], context) && match.One.CurrentMana == 6, "Empty-board untargeted area play was rejected");
        var summon = NewCard(created, "Ordinary minion", TargetRequirement.None, type: CardType.Minion);
        hand.AddCardToHand(summon);
        Check(hand.PlayCard(hand.Hand[0], context) && match.One.BoardMinions.Count == 2 && match.One.CurrentMana == 4,
            "Ordinary minion summon was rejected without an effect target");
        var untargetedMinion = NewCard(created, "Untargeted minion effect", TargetRequirement.None, mana, CardType.Minion);
        hand.AddCardToHand(untargetedMinion);
        Check(hand.PlayCard(hand.Hand[0], context) && match.One.BoardMinions.Count == 3 && match.One.CurrentMana == 3,
            "Untargeted minion effect did not summon and resolve against the default caster");
        results.Add("None/Self default to the caster; untargeted and empty-board area casts, ordinary summons and untargeted minion effects remain legal");
    }

    public static string[] Main()
    {
        var results = new List<string>();
        var match = new Match();
        var minion = match.Add(match.One, attack: 0);
        Check(!minion.CanAttack && !Combat.TryAttack(minion, new Target(match.Two), match.Board, out _),
            "Zero attack was eligible for combat");
        Check(!minion.HasAttackedThisTurn && match.Two.Health == 30, "Rejected zero attack changed state");
        minion.CurrentAttack = 1;
        Check(minion.CanAttack && Combat.TryAttack(minion, new Target(match.Two), match.Board, out _),
            "Gaining positive attack did not allow the otherwise-ready minion to attack");
        Check(!minion.CanAttack && match.Two.Health == 29, "Positive attack bypassed once-per-turn limit");
        results.Add("Zero attack is ineligible; a positive buff enables the unused attack without granting extra attacks");

        match = new Match(); minion = match.Add(match.One); minion.Freeze();
        Check(!minion.CanAttack, "Freeze did not immediately block an unused attack");
        match.Turns.EndTurn();
        Check(!minion.IsFrozen, "Friendly ready freeze did not thaw at this owner turn end");
        match.Turns.EndTurn(); Check(minion.CanAttack, "Friendly ready freeze incorrectly lost the following turn");
        results.Add("Freezing a friendly ready minion consumes the current attack opportunity and thaws at owner turn end");

        match = new Match(); minion = match.Add(match.One);
        Check(Combat.TryAttack(minion, new Target(match.Two), match.Board, out _), "Post-attack fixture could not attack");
        minion.Freeze(); match.Turns.EndTurn();
        Check(minion.IsFrozen, "Already-used attack consumed Freeze too early");
        match.Turns.EndTurn(); Check(minion.IsFrozen && !minion.CanAttack, "Post-attack freeze did not block the next owner turn");
        match.Turns.EndTurn(); Check(!minion.IsFrozen, "Post-attack freeze did not thaw after losing its next attack opportunity");
        results.Add("Freezing after attacking persists through the next owner attack phase, then thaws");

        match = new Match(); minion = match.Add(match.One, ready: false); minion.Freeze();
        match.Turns.EndTurn(); Check(minion.IsFrozen, "Summoning sickness incorrectly consumed Freeze");
        match.Turns.EndTurn(); Check(!minion.HasSummoningSickness && minion.IsFrozen && !minion.CanAttack,
            "Newly summoned frozen minion did not lose its first eligible attack phase");
        match.Turns.EndTurn(); Check(!minion.IsFrozen, "Summoned minion did not thaw at its next owner end");
        match = new Match(); minion = match.Add(match.One, ready: false, charge: true); minion.Freeze();
        match.Turns.EndTurn(); Check(!minion.IsFrozen, "An unused Charge attack did not consume Freeze this turn");
        results.Add("Summoning sickness retains Freeze; unused Charge consumes it on the summon turn");

        match = new Match(); minion = match.Add(match.Two); minion.Freeze();
        match.Turns.EndTurn(); Check(minion.IsFrozen && !minion.CanAttack, "Enemy-turn Freeze disappeared before owner's attack phase");
        minion.Freeze(); match.Turns.EndTurn();
        Check(!minion.IsFrozen, "Re-freezing an already-frozen minion extended its Freeze");
        minion = match.Add(match.One, attack: 0); minion.Freeze();
        match.Turns.EndTurn(); Check(!minion.IsFrozen, "Zero attack incorrectly retained Freeze");
        results.Add("Enemy-turn Freeze expires at that minion's next owner end; repeated Freeze and zero attack do not extend it");

        var created = new List<UnityEngine.Object>();
        try
        {
            TurnBoundaries(results, created);
            HeroOwnership(results);
            NestedPlays(results, created);
            LegalPlayHints(results, created);
            TargetedPlacement(results, created);
            TargetBoundaries(results, created);
            var cone = ScriptableObject.CreateInstance<ConeOfColdEffect>(); created.Add(cone);
            var areaMinion = NewCard(created, "Area minion", TargetRequirement.AnyMinion, cone, CardType.Minion);
            areaMinion.health = 1;
            AreaPlacement(areaMinion, false, true, 3, 1, 1);
            AreaPlacement(areaMinion, true, true, 3, 2, 1);
            results.Add("Area hits include the lethal incoming neighbour on either side of a friendly target");
            match = new Match(); var left = match.Add(match.One, "Left");
            var center = match.Add(match.One, "Center"); var right = match.Add(match.One, "Right");
            Check(Combat.TryAttack(center, new Target(match.Two), match.Board, out _), "Cone fixture attack failed");
            cone.Execute(new GameContext(match.Board), new Target(center), match.One);
            Check(left.IsFrozen && center.IsFrozen && right.IsFrozen, "Cone failed to freeze friendly neighbours");
            match.Turns.EndTurn();
            Check(!left.IsFrozen && center.IsFrozen && !right.IsFrozen, "Cone did not respect each minion's unused/spent attack");
            results.Add("Real Cone effect: ready friendly neighbours thaw now while the center that already attacked stays frozen");

            var damage = ScriptableObject.CreateInstance<DealDamageEffect>(); created.Add(damage); damage.damageAmount = 3;
            var spell = ScriptableObject.CreateInstance<CardData>(); created.Add(spell);
            spell.cardName = "Lethal test spell"; spell.cardType = CardType.Spell; spell.manaCost = 4;
            spell.targetRequirement = TargetRequirement.Any; spell.onPlayEffect = damage;
            var summon = ScriptableObject.CreateInstance<CardData>(); created.Add(summon);
            summon.cardName = "Must remain in hand"; summon.cardType = CardType.Minion; summon.manaCost = 1; summon.attack = 1; summon.health = 1;
            match = new Match(); match.One.Health = 3; match.Two.MaxMana = 9;
            var hand = new PlayerHand(match.Two, new List<CardData>());
            hand.AddCardToHand(spell); hand.AddCardToHand(summon); hand.AddCardToHand(spell);
            int resolved = 0; hand.CardResolved += (card, target) => resolved++;
            var ai = new AIController(hand, new GameContext(match.Board), match.Board);
            var unswept = new Minion("Pending cleanup", 1, 0);
            match.One.BoardMinions.Add(unswept);
            match.Two.CurrentMana = 9;
            ai.TakeTurn();
            Check(hand.Hand.Count == 3 && match.One.Health == 3 && match.Two.CurrentMana == 9 && resolved == 0 &&
                match.One.BoardMinions.Contains(unswept),
                "AI acted on the opponent's turn");
            match.Turns.EndTurn();
            ai.TakeTurn();
            Check(match.One.Health == 0 && match.Two.CurrentMana == 6 && hand.Hand.Count == 2 && resolved == 1 && match.Two.BoardMinions.Count == 0,
                "AI played more cards after lethal");
            ai.TakeTurn();
            Check(hand.Hand.Count == 2 && resolved == 1, "AI began a turn after the game had ended");
            results.Add("AI stops immediately after a lethal spell, retains later cards/mana and rejects a turn with a dead hero");
        }
        finally
        {
            foreach (var item in created) UnityEngine.Object.DestroyImmediate(item);
        }
        return results.ToArray();
    }
}
