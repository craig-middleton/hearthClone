using System;
using UnityEngine;

namespace HearthstoneClone.UI
{
    // Safe evaluation of MulliganManager.DealStartingCards' ordinary desktop
    // channels. Owns no cards, rendering, input or rules; the opening coordinator
    // supplies its current CardInstances to a renderer. See Opening-deal-source.md.
    public sealed class NativeMulliganOpeningDeal : MonoBehaviour
    {
        public const float InitialWait = 1f;
        public const float DealSeconds = 1.5f;
        public const float BaseRotationDelay = DealSeconds / 16f;
        public const float BonusRotationDelay = DealSeconds / 8f;
        public const float SpreadSeconds = .9333333f;
        public const float CoinFlipAge = InitialWait + .37f + 1.1f;
        public const float BonusDealAge = CoinFlipAge + 2f;

        public NativeMulliganPresentation layout;
        public bool IsRunning { get; private set; }
        public bool FriendlyFirst { get; private set; }
        public float Age => IsRunning ? Mathf.Max(0, Time.time - started) : 0;
        public float SpreadAge => BonusDealAge + (FriendlyFirst ? 0 : .04f) + 1.75f;
        public float SelectionAge => SpreadAge + .6f;
        public float VisualCompletionAge => FriendlyFirst ? SpreadAge + SpreadSeconds : SelectionAge;
        public bool Ready => IsRunning && Age >= SelectionAge;
        public bool VisualComplete => IsRunning && Age >= VisualCompletionAge;

        float started;
        static readonly Vector3 InitialEuler = new Vector3(275, 270, 0);
        static readonly Vector3 SourceScale = new Vector3(1.1f, .28f, 1.1f);
        static readonly Vector3 DefaultZone = new Vector3(-7.740872f, .0023448467f, -4.451679f);

        // Age includes the source coroutine's initial scaled one-second wait.
        // Hero-intro and game-mode hook durations are external, not guessed here.
        public void Begin(bool first)
        {
            FriendlyFirst = first;
            started = Time.time;
            IsRunning = true;
        }

        public void Cancel() => IsRunning = false;
        void OnDisable() => Cancel();

        public float LaunchAge(int index)
        {
            if (index < 0 || index > (FriendlyFirst ? 2 : 3))
                throw new ArgumentOutOfRangeException(nameof(index));
            // Each base launch yields .04, then .05 + timingBonus (.1 once).
            // WaitForSeconds is frame-quantized; these are nominal source times.
            return index == 3 ? BonusDealAge : InitialWait + (index == 0 ? 0 : .19f + (index - 1) * .09f);
        }

        public bool SourcePose(int index, int count, out Vector3 position,
            out Quaternion rotation, out Vector3 scale)
            => Evaluate(Age, index, count, out position, out rotation, out scale);

        // Returns whether this card has reached its launch, allowing the caller
        // to keep future cards hidden without changing their model identities.
        public bool Evaluate(float age, int index, int count, out Vector3 position,
            out Quaternion rotation, out Vector3 scale)
        {
            int expected = FriendlyFirst ? 3 : 4;
            if (count != expected || index < 0 || index >= count)
                throw new ArgumentOutOfRangeException(nameof(count), "Ordinary opening is three or four regular cards, excluding Coin.");

            float elapsed = age - LaunchAge(index);
            var deck = NativeCardMotionMath.FriendlyDeckTop(30 - count);
            var zone = layout != null ? layout.sourceZoneCenter : DefaultZone;
            float width = layout != null ? layout.sourceZoneSize.x : 10f;
            float height = layout != null ? layout.sourceHandHeight : 2.87161303f;
            float spacing = width / (FriendlyFirst ? count + 1 : count);
            var target = new Vector3(zone.x - width * .5f + spacing * (.5f + index), height, zone.z - .3f);
            var nodes = new[] { deck, deck + Vector3.up * 3.6f, target };

            float pathT = Mathf.Clamp01(elapsed / DealSeconds);
            // Source ease33 is OutExpo for positive t with start=0; preserve its
            // small endpoint residual. Path application has no transform snap.
            position = NativeCardMotionMath.Spline(nodes, pathT <= 0 ? 0 : NativeCardMotionMath.OutExpo(pathT));
            float rotationDelay = index == 3 ? BonusRotationDelay : BaseRotationDelay;
            float rt = Channel(elapsed - rotationDelay, DealSeconds);
            rotation = NativeCardMotionMath.Euler(InitialEuler, Vector3.zero, rt);
            scale = Vector3.LerpUnclamped(Vector3.one * .88f, SourceScale, Channel(elapsed, DealSeconds));

            if (FriendlyFirst && age >= SpreadAge)
            {
                var settled = new Vector3(zone.x - width * .5f + width / count * (.5f + index), height, zone.z - .3f);
                float t = Mathf.Clamp01((age - SpreadAge) / SpreadSeconds);
                position = Vector3.LerpUnclamped(position, settled, NativeCardMotionMath.InOutPower(t, 3));
            }
            return IsRunning && elapsed >= 0;
        }

        static float Channel(float elapsed, float duration)
            => elapsed <= 0 ? 0 : elapsed >= duration ? 1 : NativeCardMotionMath.OutExpo(elapsed / duration);
    }
}
