using UnityEngine;
using HearthstoneClone.Core;
using HearthstoneClone.Effects;

namespace HearthstoneClone.Cards
{
    public enum CardType
    {
        Minion,
        Spell
    }

    // Controls how a dropped card resolves in CardDragResolver.ResolveCardDrag: None/Self play
    // immediately on any recognized drop zone, with the caster as the effect's Target (see
    // CardTargeting below). Any requires dropping on a MinionView/FaceView.
    // AnyMinion requires dropping on a MinionView specifically (either side) - a FaceView drop
    // is invalid, for effects (e.g. GrowthEffect) with no sensible behavior when cast on a face.
    // Friendly requires a friendly-side MinionView or the caster's own FaceView - an enemy
    // minion or the opponent's face is an invalid drop. PlayerHand also applies these rules
    // through CardTargeting before spending a card, including callers that bypass the UI.
    public enum TargetRequirement
    {
        None,
        Self,
        Any,
        AnyMinion,
        Friendly
    }

    // The single source of truth for "which Target does an effect get when the player never
    // chooses one" - shared by CardDragResolver (human) and AIController (AI) so the two paths
    // can't drift apart again. Before this existed, a None card got a null Target from the
    // resolver (PlayCard then spent the card and skipped the effect) but Target(opponent) from
    // the AI.
    //
    // The default is the caster: an effect that acts on someone else (e.g. FreezeAllEffect)
    // derives that from the caster itself via context.Board.GetOpponent(caster), and an effect
    // that ignores its Target (draw a card, most battlecries) is unaffected either way. Applies
    // to minion onPlayEffects too, whose requirement is None unless an asset says otherwise.
    public static class CardTargeting
    {
        // Any/AnyMinion/Friendly need a target the player (or AI) picks - there is no sensible
        // default for them, so DefaultTarget returns null and the caller must supply one.
        public static bool RequiresChosenTarget(CardData card)
        {
            return card.targetRequirement == TargetRequirement.Any
                || card.targetRequirement == TargetRequirement.AnyMinion
                || card.targetRequirement == TargetRequirement.Friendly;
        }

        public static Target DefaultTarget(CardData card, Player caster)
        {
            return RequiresChosenTarget(card) ? null : new Target(caster);
        }

        public static bool TryResolveTarget(CardData card, Player caster, Board board,
            Target suppliedTarget, out Target resolvedTarget)
        {
            resolvedTarget = suppliedTarget;
            if (card == null || caster == null || board == null ||
                (caster != board.PlayerOne && caster != board.PlayerTwo)) return false;

            if (resolvedTarget == null) resolvedTarget = DefaultTarget(card, caster);
            if (resolvedTarget == null) return false;

            var player = resolvedTarget.TargetPlayer;
            var minion = resolvedTarget.TargetMinion;
            // Public Target fields can be empty or simultaneously populated. Neither
            // shape names one legal character, regardless of the card's requirement.
            if ((player == null) == (minion == null)) return false;

            Player owner;
            if (player != null)
            {
                if ((player != board.PlayerOne && player != board.PlayerTwo) || player.Health <= 0)
                    return false;
                owner = player;
            }
            else
            {
                if (minion.IsDead) return false;
                owner = board.GetOwnerOf(minion);
                if (owner == null) return false;
            }

            return Accepts(card.targetRequirement, caster, owner, minion != null);
        }

        // Called only for a live turn. Test the same legal characters as a
        // concrete cast without allocating Target objects on every UI frame.
        internal static bool HasLegalTarget(CardData card, Player caster, Board board)
        {
            var requirement = card.targetRequirement;
            return HasTargetOnSide(requirement, caster, caster) ||
                HasTargetOnSide(requirement, caster, board.GetOpponent(caster));
        }

        static bool HasTargetOnSide(TargetRequirement requirement, Player caster, Player owner)
        {
            if (Accepts(requirement, caster, owner, false)) return true;
            if (!Accepts(requirement, caster, owner, true)) return false;
            foreach (var minion in owner.BoardMinions)
                if (minion != null && !minion.IsDead) return true;
            return false;
        }

        static bool Accepts(TargetRequirement requirement, Player caster, Player owner, bool isMinion)
        {
            switch (requirement)
            {
                case TargetRequirement.None:
                case TargetRequirement.Self:
                    return !isMinion && owner == caster;
                case TargetRequirement.Any:
                    return true;
                case TargetRequirement.AnyMinion:
                    return isMinion;
                case TargetRequirement.Friendly:
                    return owner == caster;
                default:
                    return false;
            }
        }
    }

    // Which spell-VFX burst SpellAnimationSequencer plays on impact (SpellBurstFactory).
    // Property of the card's flavor/theme, not of its CardEffect - two different damage
    // spells can share DealDamageEffect and differ only in spellSchool. None covers non-spell
    // cards and spells with no visual school (e.g. GainManaEffect-based ones).
    public enum SpellSchool
    {
        None,
        Fire,
        Frost,
        Arcane,
        Nature
    }

    // Which animation shape CardDragResolver.TriggerSpellAnimation dispatches to.
    // SingleTarget is the existing point-travel + point-burst path (PlayTravelAndReaction) -
    // every card before Blizzard uses this, and it's the default so no existing asset needs
    // re-serializing (Constraint 12). BoardSweep is for effects with no single target to
    // travel to (e.g. FreezeAllEffect) - dispatches to PlayBoardSweep against the caster's
    // opponent's board region instead. A CardData field rather than checking the effect's
    // type, matching the existing targetRequirement/spellSchool precedent of keying UI
    // behavior off declarative data instead of the Effects-layer class.
    public enum SpellVisualShape
    {
        SingleTarget,
        BoardSweep
    }

    [CreateAssetMenu(fileName = "NewCard", menuName = "Cards/Card Data")]
    public class CardData : ScriptableObject
    {
        // Seed each permanent deck ID once from its asset GUID and keep the v1 asset name.
        // Renames, display text changes and source ID corrections must preserve both values.
        [SerializeField, HideInInspector] string deckId;
        [SerializeField, HideInInspector] string legacyDeckName;
        public string DeckId => deckId;
        public string LegacyDeckName => legacyDeckName;

        [Header("Identity")]
        public string cardName;
        // Custom designs keep their deck keys and leave both source fields empty.
        // Older assets default to false, including unmapped prototypes.
        public bool isCustom;
        // Original stable CardID, independent of translated names or local asset filenames.
        public string sourceCardId;
        public CardPrint sourcePrint;
        [TextArea] public string description;
        public Sprite artwork;

        [Header("Stats")]
        public int manaCost;
        public CardType cardType;

        [Header("Minion Stats (ignored for Spells)")]
        public int attack;
        public int health;
        public bool hasTaunt;
        public bool hasCharge;

        [Header("Behavior")]
        public CardEffect onPlayEffect;
        public TargetRequirement targetRequirement;

        [Header("Spell Visuals")]
        public SpellSchool spellSchool;
        public SpellVisualShape visualShape;
    }
}
