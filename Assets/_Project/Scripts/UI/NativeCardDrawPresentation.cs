using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.Cards;
using UnityEngine;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    // Source motion is evaluated in original coordinates. An isolated world-space
    // Canvas pass retains perspective and composites cards above ambient UI.
    // See Docs/Recovery/ORIGINAL_CARD_MOTION.md for provenance and retargeting limits.
    public class NativeCardDrawPresentation : MonoBehaviour
    {
        public Camera boardCamera;
        public bool opponent;
        public event Action Completed;
        public bool IsOpeningBusy => openingCompleted != null;
        public bool IsBusy => IsOpeningBusy || pending.Count != 0 || flights.Count != 0;
        Action openingCompleted;
        Action slotsChanged;
        float openingStarted;
        public int ActiveCount => flights.Count;
        public NativeMovingCardStage Stage {get;private set;}
        const float Units = 180f / 2.17f;
        static readonly Quaternion Plane = Quaternion.Euler(90, 0, 0);
        static readonly Vector3 Center = new Vector3(-.055f, 0, .041f);
        static readonly Vector3 FriendlyReveal = new Vector3(-4.3f, 8, -5.303798f);
        static readonly Vector3 OpponentReveal = new Vector3(-3.598883f, 2.072181f, -2.346226f);
        static readonly Vector3 InitialEuler = new Vector3(270, 270, 0);
        readonly List<Flight> pending = new List<Flight>();
        readonly Dictionary<CardInstance, Flight> flights = new Dictionary<CardInstance, Flight>();

        sealed class Flight
        {
            public CardInstance card;
            public int remaining;
            public CardView target;
            public CanvasGroup hidden;
            public float alpha;
            public bool blocks, interactable;
            public GameObject root, front, back;
            public Vector3[] nodes;
            public float started;
            public Vector3 reflowStart;
            public bool reflow, opening;
            public Vector3 openingPosition;
            public Quaternion openingRotation;
            public float openingScale;
        }

        // Called only by PlayerHand.DrawCard after a successful, non-burned draw. Generated
        // cards and initial/mulligan hands must not masquerade as deck draws.
        public void Queue(CardInstance card, int remaining)
        {
            if (card == null || boardCamera == null || !isActiveAndEnabled ||
                flights.ContainsKey(card) || pending.Exists(f => f.card == card)) return;
            pending.Add(new Flight { card = card, remaining = remaining });
        }

        // A hidden copy still belongs to the model and has a live view.
        // It only occupies space when its own hand movement begins.
        internal bool WaitingForSlot(CardInstance card)
        {
            if (flights.TryGetValue(card, out var flight))
                return !opponent && !flight.opening && !flight.reflow;
            foreach (var waiting in pending)
                if (waiting.card == card) return true;
            return false;
        }

        public void Bind(IReadOnlyList<CardView> views, bool faceDown, Action onSlotsChanged = null)
        {
            if (!IsBusy) return;
            slotsChanged = onSlotsChanged;
            var present = views.ToDictionary(view => view.Card);
            // Bind and hide every destination now, including cards still waiting
            // their turn. The AI may already have played a draw before refresh.
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                var f = pending[i];
                // Manual opponent control retains its immediate, revealed hand.
                if ((opponent && !faceDown) || !present.TryGetValue(f.card, out var view))
                {
                    Restore(f);
                    pending.RemoveAt(i);
                }
                else Hide(f, view);
            }
            foreach (var f in flights.Values.ToArray())
            {
                if ((!opponent || faceDown) && present.TryGetValue(f.card, out var view)) Hide(f, view);
                else Finish(f.card);
            }
            StartNextDraw();
            if (!IsBusy) slotsChanged = null;
        }

        // Rules finish synchronously. Only the presentation waits for the
        // preceding draw on this side, using the original motion for each copy.
        bool StartNextDraw()
        {
            if (IsOpeningBusy || flights.Count != 0) return false;
            while (pending.Count > 0)
            {
                var f = pending[0];
                if (ReferenceEquals(f.target, null)) break; // Awaiting the first hand refresh.
                pending.RemoveAt(0);
                if (f.target == null) continue; // Unity destroyed the bound view.
                Create(f, f.target, f.remaining);
                flights.Add(f.card, f);
                Sample(f, 0);
                return true;
            }
            // Keep the same camera, overlay and render texture across two
            // consecutive draws. Release them as soon as no card is flying.
            Stage?.Dispose();
            Stage = null;
            return false;
        }

        // A kept starting card is reflowed by source ZoneHand.FocusCard(NORMAL),
        // not drawn from the deck. Actual UI poses retarget only the two endpoints.
        public bool BeginKeptOpening(IReadOnlyList<CardView> origins, IReadOnlyList<CardView> targets,
            NativeMulliganPresentation layout, Action completed)
        {
            if(opponent || boardCamera==null || IsBusy || completed==null || origins.Count==0)return false;
            if(origins.Any(v=>v==null||!targets.Any(t=>t.Card==v.Card)))return false;
            try
            {
                for(int i=0;i<origins.Count;i++)
                {
                    var origin=origins[i];var target=targets.Single(t=>t.Card==origin.Card);
                    var f = new Flight { card = target.Card, opening = true };
                    Create(f, target, 0);
                    f.started = Time.time;
                    float depth=boardCamera.WorldToScreenPoint(layout.SourceCardPosition(i,origins.Count)).z;
                    PoseForRect((RectTransform)origin.transform,depth,out f.openingPosition,out f.openingRotation,out f.openingScale);
                    flights.Add(target.Card,f);Hide(f,target);Sample(f,0);
                }
                openingStarted=Time.time;openingCompleted=completed;return true;
            }
            catch
            {
                ResetDraws();throw;
            }
        }

        void Create(Flight f, CardView view, int remaining)
        {
            var root = new GameObject("Original card draw — " + (opponent ? "opponent" : view.Card.Data.cardName), typeof(RectTransform), typeof(Canvas));
            var rect = (RectTransform)root.transform; rect.sizeDelta = new Vector2(180, 270);
            f.root = root;
            f.started = Time.unscaledTime;
            f.front = Snapshot(view, root.transform, false);
            f.back = Snapshot(view, root.transform, true);
            f.back.transform.localRotation = Quaternion.Euler(0, 180, 0);
            if(Stage==null)Stage=new NativeMovingCardStage(view.transform.parent.parent,boardCamera,opponent?1:0);
            Stage.Attach(root);
            Vector3 deck = opponent ? NativeCardMotionMath.OpponentDeckTop(remaining + 1) : NativeCardMotionMath.FriendlyDeckTop(remaining + 1);
            f.nodes = opponent ? new[] { deck, deck + new Vector3(-.3f, 3.6f, 0), OpponentReveal, Vector3.zero } :
                new[] { deck, deck + new Vector3(-.3f, 3.6f, 0), FriendlyReveal };
            if (!opponent && !f.opening)
                f.reflowStart = NativeCardMotionMath.Spline(f.nodes, NativeCardMotionMath.OutExpo(1));
        }

        GameObject Snapshot(CardView original, Transform parent, bool back)
        {
            var clone = Instantiate(original.gameObject, parent, false);
            clone.name = back ? "Original card back" : "Native layered card front";
            var rect = (RectTransform)clone.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
            rect.sizeDelta = new Vector2(180, 270);
            rect.localPosition = new Vector3(Center.x * Units, Center.z * Units, 0);
            rect.localRotation = Quaternion.identity; rect.localScale = Vector3.one;
            clone.GetComponent<CardView>().SetCard(original.Card, faceDown: back);
            foreach (var behaviour in clone.GetComponents<Behaviour>())
                if (behaviour is CardView || behaviour is CardHoverFan || behaviour is Selectable) behaviour.enabled = false;
            foreach (var graphic in clone.GetComponentsInChildren<Graphic>(true)) graphic.raycastTarget = false;
            var group = clone.GetComponent<CanvasGroup>(); if (group == null) group = clone.AddComponent<CanvasGroup>();
            group.alpha = 1; group.interactable = false; group.blocksRaycasts = false;
            return clone;
        }

        static void Restore(Flight f)
        {
            if (f.hidden == null) return;
            f.hidden.alpha = f.alpha; f.hidden.blocksRaycasts = f.blocks; f.hidden.interactable = f.interactable;
            f.hidden = null;
        }
        static void Hide(Flight f, CardView view)
        {
            if (f.target == view && f.hidden != null) return;
            Restore(f); f.target = view;
            var group = view.GetComponent<CanvasGroup>(); if (group == null) group = view.gameObject.AddComponent<CanvasGroup>();
            f.hidden = group; f.alpha = group.alpha; f.blocks = group.blocksRaycasts; f.interactable = group.interactable;
            group.alpha = 0; group.blocksRaycasts = false; group.interactable = false;
        }

        void LateUpdate()
        {
            if (boardCamera == null) { ResetDraws(); return; }
            if(Stage!=null)Stage.Sync(boardCamera);
            bool wasBusy = IsBusy;
            foreach (var pair in flights.ToArray())
            {
                var f = pair.Value;
                if (f.target == null) { Finish(pair.Key); continue; }
                float elapsed = (f.opening?Time.time:Time.unscaledTime) - f.started;
                if (!f.opening && !opponent && !f.reflow && elapsed >= 1.5f)
                {
                    f.reflow = true;
                    slotsChanged?.Invoke();
                }
                Sample(f, elapsed);
                if (elapsed >= (f.opening ? .5f : opponent ? 1.75f : 2f)) Finish(pair.Key);
            }
            // This callback completes only the recovered .5s kept-card phase.
            // The separate opening coordinator runs Coin/board choreography
            // concurrently; this callback must not complete those phases early.
            if(openingCompleted!=null && Time.time-openingStarted>=.5f)
            {
                var done=openingCompleted;openingCompleted=null;done();
            }
            // Bind is followed by layout, but a subsequent concealed draw
            // starts here without another model refresh.
            if (StartNextDraw() && opponent) slotsChanged?.Invoke();
            if (wasBusy && !IsBusy)
            {
                slotsChanged = null;
                Completed?.Invoke();
            }
        }

        // The final slot is retargeted to the existing UI fan. Native draw bones, paths,
        // Euler interpolation, easing, and source durations are otherwise unchanged.
        void TargetPose(Flight f, out Vector3 position, out Quaternion rotation, out float scale)
        {
            float depth = boardCamera.WorldToScreenPoint(opponent ? new Vector3(-7.75350189f, .60495643f, 1.261893f) : new Vector3(-8.1490879f, 2.87161303f, -9.713717f)).z;
            PoseForRect((RectTransform)f.target.transform,depth,out position,out rotation,out scale,opponent);
        }

        void PoseForRect(RectTransform rect,float depth,out Vector3 position,out Quaternion rotation,out float scale,bool concealed=false)
        {
            var screen=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));
            var center=boardCamera.ScreenToWorldPoint(new Vector3(screen.x,screen.y,depth));
            rotation=boardCamera.transform.rotation*rect.rotation;
            if(concealed)rotation*=Quaternion.Euler(0,180,0);
            rotation*=Quaternion.Inverse(Plane);
            float worldHeight=2*depth*Mathf.Tan(boardCamera.fieldOfView*.5f*Mathf.Deg2Rad);
            float pixelHeight=Mathf.Min(rect.rect.height,rect.rect.width*1.5f)*rect.lossyScale.y;
            scale=pixelHeight/Screen.height*worldHeight/(270f/Units);
            position=center-rotation*(Center*scale);
        }

        void Sample(Flight f, float elapsed)
        {
            TargetPose(f, out var target, out var targetRotation, out var targetScale);
            if(f.opening)
            {
                float move=elapsed>=.5f?1:NativeCardMotionMath.OutExpo(Mathf.Clamp01(elapsed/.5f));
                float pose=elapsed>=.25f?1:NativeCardMotionMath.OutExpo(Mathf.Clamp01(elapsed/.25f));
                var position=Vector3.LerpUnclamped(f.openingPosition,target,move);
                var rotation=NativeCardMotionMath.Euler(f.openingRotation.eulerAngles,targetRotation.eulerAngles,pose);
                float scale=Mathf.LerpUnclamped(f.openingScale,targetScale,pose);
                f.root.transform.SetLocalPositionAndRotation(position,rotation*Plane);
                f.root.transform.localScale=Vector3.one*(scale/Units);
                f.front.SetActive(true);f.back.SetActive(false);return;
            }
            float duration = opponent ? 1.75f : 1.5f;
            Vector3 p; Quaternion q; float s;
            if (opponent)
            {
                f.nodes[3] = target;
                p = NativeCardMotionMath.Spline(f.nodes, NativeCardMotionMath.InOutPower(Mathf.Clamp01(elapsed / duration), 4));
                float r = elapsed < .8f ? 0 : NativeCardMotionMath.InOutPower(Mathf.Clamp01((elapsed - .8f) / .7f), 3);
                q = NativeCardMotionMath.Euler(InitialEuler, targetRotation.eulerAngles, r);
                s = Mathf.LerpUnclamped(.88f, targetScale, elapsed < .8f ? 0 : NativeCardMotionMath.InOutPower(Mathf.Clamp01((elapsed - .8f) / .7f), 5));
            }
            else if (elapsed <= duration)
            {
                float t = Mathf.Clamp01(elapsed / duration);
                p = NativeCardMotionMath.Spline(f.nodes, t <= 0 ? 0 : NativeCardMotionMath.OutExpo(t));
                float r = elapsed < .15f ? 0 : elapsed >= 1.5f ? 1 : NativeCardMotionMath.OutExpo((elapsed - .15f) / 1.35f);
                q = NativeCardMotionMath.Euler(InitialEuler, new Vector3(0, 0, 357), r);
                float sc = elapsed < .15f ? 0 : elapsed >= .9f ? 1 : NativeCardMotionMath.OutExpo((elapsed - .15f) / .75f);
                s = Mathf.LerpUnclamped(.88f, 1, sc);
            }
            else
            {
                float t = elapsed >= 2 ? 1 : NativeCardMotionMath.InExpo(Mathf.Clamp01((elapsed - 1.5f) / .5f));
                p = Vector3.LerpUnclamped(f.reflowStart, target, t);
                q = NativeCardMotionMath.Euler(new Vector3(0, 0, 357), targetRotation.eulerAngles, t);
                s = Mathf.LerpUnclamped(1, targetScale, t);
            }
            f.root.transform.SetLocalPositionAndRotation(p, q * Plane);
            f.root.transform.localScale = Vector3.one * (s / Units);
            bool front = !opponent && Vector3.Dot(q * Vector3.up, boardCamera.transform.position - p) >= 0;
            f.front.SetActive(front); f.back.SetActive(!front);
        }

        void Finish(CardInstance card)
        {
            if (!flights.TryGetValue(card, out var f)) return;
            Restore(f); f.root.SetActive(false); Destroy(f.root); flights.Remove(card);
        }
        public void ResetDraws()
        {
            openingCompleted=null;
            foreach (var f in pending) Restore(f);
            pending.Clear();
            foreach (var f in flights.Values) { Restore(f); if (f.root != null) { f.root.SetActive(false); Destroy(f.root); } }
            flights.Clear();Stage?.Dispose();Stage=null;
            var refresh = slotsChanged;
            slotsChanged = null;
            refresh?.Invoke();
        }
        void OnDisable() => ResetDraws();
        void OnDestroy() => ResetDraws();
    }
}
