using System;
using HearthstoneClone.Cards;
using UnityEngine;

namespace HearthstoneClone.UI
{
    // Shared card surfaces and the original per-print title overrides.
    [CreateAssetMenu(menuName="HearthClone/Native card study")]
    public sealed class NativeCardStudy : ScriptableObject
    {
        [Serializable] public sealed class Entry
        {
            public CardData card;
            public NativeCardLibrary library;
            public string tribe;
            public Vector2 tribePosition, tribeSize;
            public bool useOriginalSchoolAnchor;
            public Vector2 schoolPosition;
        }
        public NativeCardLibrary surfaces, rarity;
        public Material expertMark, lichKingMark, statInk, rulesInk;
        public Vector2 schoolPosition, tribePosition, tribeSize;
        public Material baselinePaint;
        public Vector2 baselineSchoolPosition;
        public Entry[] entries = Array.Empty<Entry>();
        public Entry Find(CardData card) => Array.Find(entries, e => e.card == card);
    }
}
