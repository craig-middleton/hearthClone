using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using HearthstoneClone.Core;

namespace HearthstoneClone.UI
{
    public class BoardDisplay : MonoBehaviour
    {
        public GameObject minionViewPrefab;
        public Transform boardPanel;

        // Rebuilt every RenderBoard call (views are destroyed/recreated each refresh),
        // so a Minion's Transform is only ever valid until the next refresh - callers
        // must resolve it fresh rather than caching it.
        private Dictionary<Minion, Transform> minionViewTransforms = new Dictionary<Minion, Transform>();

        private void Awake()
        {
            EnsureRaycastCatcher();
        }

        // Empty board space carries no raycastable Graphic by default - a bare RectTransform
        // panel isn't hit-testable, so EventSystem.current.RaycastAll returns zero hits there
        // even though the board is visually right under the pointer. A fully transparent Image
        // with raycastTarget on gives the whole panel bounds a hittable surface without changing
        // how it looks or affecting the visible board background (a separate, decorative
        // Image elsewhere - not reused here on purpose).
        private void EnsureRaycastCatcher()
        {
            if (boardPanel == null) return;

            Image catcherImage = boardPanel.GetComponent<Image>();
            bool justAdded = catcherImage == null;
            if (justAdded)
            {
                catcherImage = boardPanel.gameObject.AddComponent<Image>();
                catcherImage.color = new Color(0f, 0f, 0f, 0f);
            }
            catcherImage.raycastTarget = true;
        }

        public void RenderBoard(List<Minion> minions, Action<Minion> onMinionClicked = null, Minion selectedAttacker = null, bool showAttackEligibility = false)
        {
            if (boardPanel == null)
            {
                Debug.LogWarning("BoardDisplay.RenderBoard called with no boardPanel assigned.", this);
                return;
            }

            // Pinned indices captured BEFORE any destroy/instantiate touches the hierarchy,
            // so they reflect each held child's actual pre-death board slot. Sorted ascending
            // so the merge below can insert survivors around them in order.
            List<Transform> heldChildren = new List<Transform>();
            List<int> heldPinnedIndices = new List<int>();

            foreach (Transform child in boardPanel)
            {
                // A held view (SpellAnimationSequencer, on a lethal hit) still owns its own
                // destruction - see MinionView.BeginHold/EndHold. Its Minion has already been
                // removed from `minions` by the time this runs, so skipping it here can't
                // create a duplicate when the rebuild loop below runs.
                MinionView view = child.GetComponent<MinionView>();
                if (view != null && view.IsHeld)
                {
                    heldChildren.Add(child);
                    heldPinnedIndices.Add(child.GetSiblingIndex());
                    continue;
                }

                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }

            minionViewTransforms.Clear();

            if (minions == null) return;
            if (minionViewPrefab == null)
            {
                Debug.LogWarning("BoardDisplay.RenderBoard has no minionViewPrefab assigned.", this);
                return;
            }

            List<Transform> survivorViews = new List<Transform>();

            foreach (Minion minion in minions)
            {
                if (minion == null) continue;
                if (minion.IsDead) continue;

                GameObject minionObj = Instantiate(minionViewPrefab, boardPanel);
                MinionView view = minionObj.GetComponent<MinionView>();
                if (view == null)
                {
                    Debug.LogWarning("Instantiated minion prefab has no MinionView component.", this);
                    Destroy(minionObj);
                    continue;
                }

                bool isSelected = minion == selectedAttacker;
                view.SetMinion(minion, onMinionClicked, isSelected, showAttackEligibility);
                minionViewTransforms[minion] = view.transform;
                survivorViews.Add(view.transform);
            }

            // Held views are no longer ignoreLayout (MinionView.BeginHold now uses an
            // overrideSorting Canvas for draw order instead - see MinionView), so they stay
            // counted HorizontalLayoutGroup participants and their sibling index now controls
            // their actual layout slot, not just draw order. To keep survivors from reflowing,
            // rebuild the sibling order as a merge of the held views (pinned to their pre-death
            // index) and the freshly-instantiated survivors (in board order), inserting each
            // held view back at its original relative position instead of leaving it wherever
            // Destroy/Instantiate happened to put it.
            if (heldChildren.Count > 0)
            {
                List<int> sortedHeldOrder = new List<int>();
                for (int i = 0; i < heldChildren.Count; i++) sortedHeldOrder.Add(i);
                sortedHeldOrder.Sort((a, b) => heldPinnedIndices[a].CompareTo(heldPinnedIndices[b]));

                int survivorCursor = 0;
                int nextSiblingIndex = 0;
                foreach (int heldOrderIdx in sortedHeldOrder)
                {
                    int pinnedIndex = heldPinnedIndices[heldOrderIdx];
                    while (survivorCursor < survivorViews.Count && nextSiblingIndex < pinnedIndex)
                    {
                        survivorViews[survivorCursor].SetSiblingIndex(nextSiblingIndex);
                        survivorCursor++;
                        nextSiblingIndex++;
                    }

                    heldChildren[heldOrderIdx].SetSiblingIndex(nextSiblingIndex);
                    nextSiblingIndex++;
                }

                while (survivorCursor < survivorViews.Count)
                {
                    survivorViews[survivorCursor].SetSiblingIndex(nextSiblingIndex);
                    survivorCursor++;
                    nextSiblingIndex++;
                }
            }

            // World-space mist and shatter emit from the first LateUpdate. The
            // default canvas layout runs later, leaving every new view at centre.
            if (survivorViews.Count > 0 && boardPanel is RectTransform row &&
                survivorViews[0].TryGetComponent<NativeMinionPresentation>(out _))
                LayoutRebuilder.ForceRebuildLayoutImmediate(row);
        }

        // Returns null if the minion isn't currently rendered by this display (e.g. it
        // died, or it belongs to the other player's board).
        public Transform GetViewTransform(Minion minion)
        {
            if (minion == null) return null;
            return minionViewTransforms.TryGetValue(minion, out Transform t) ? t : null;
        }

        // Resolve a drop against current living model entries, never hierarchy children:
        // held dead views and pending-destroy objects can still occupy visual slots.
        // Positions are actual screen pixels in this project's overlay Canvas.
        public int GetInsertionPosition(IReadOnlyList<Minion> minions, float screenX)
        {
            if (minions == null) return 0;
            float firstX = 0, lastX = 0;
            bool hasView = false;
            for (int i = 0; i < minions.Count; i++)
            {
                var minion = minions[i];
                if (minion == null || minion.IsDead) continue;
                var view = GetViewTransform(minion);
                if (view == null || !view.gameObject.activeInHierarchy) continue;
                if (!hasView) { firstX = view.position.x; hasView = true; }
                lastX = view.position.x;
            }
            bool leftToRight = firstX <= lastX;
            for (int i = 0; i < minions.Count; i++)
            {
                var minion = minions[i];
                if (minion == null || minion.IsDead) continue;
                var view = GetViewTransform(minion);
                if (view == null || !view.gameObject.activeInHierarchy) continue;
                if (leftToRight ? screenX < view.position.x : screenX > view.position.x) return i;
            }
            return minions.Count;
        }

        // A deferred placement must be unambiguous. Never reserve an append slot
        // just because a live model is missing its view during a layout change.
        internal bool TryGetInsertionPosition(IReadOnlyList<Minion> row, float screenX, out int slot)
        {
            slot = 0;
            if (!float.IsFinite(screenX)) return false;
            float previous = 0;
            bool ascending = true;
            for (int i = 0; i < row.Count; i++)
            {
                var minion = row[i];
                if (minion == null || minion.IsDead) return false;
                var view = GetViewTransform(minion);
                if (view == null || !view.gameObject.activeInHierarchy) return false;
                float x = view.position.x;
                if (!float.IsFinite(x) || (i > 0 && Mathf.Approximately(x, previous))) return false;
                if (i == 1) ascending = x > previous;
                if (i > 1 && (x > previous) != ascending) return false;
                previous = x;
            }
            slot = GetInsertionPosition(row, screenX);
            return true;
        }

        // Screen-space bounds of this board's panel, for board-wide effects (e.g. Blizzard's
        // sweep) that need a region rather than a single minion's Transform. GameCorners are
        // already screen-space pixels here, same convention CardDragResolver/SpellAnimation-
        // Sequencer rely on elsewhere - GameCanvas is Screen Space - Overlay, so a
        // RectTransform's world position/corners never need a camera conversion.
        public Rect GetPanelScreenBounds()
        {
            if (boardPanel == null) return default;

            RectTransform panelRect = boardPanel as RectTransform;
            if (panelRect == null) return default;

            Vector3[] corners = new Vector3[4];
            panelRect.GetWorldCorners(corners);
            // corners: [0] bottom-left, [1] top-left, [2] top-right, [3] bottom-right.
            float xMin = corners[0].x;
            float yMin = corners[0].y;
            float xMax = corners[2].x;
            float yMax = corners[2].y;
            return new Rect(xMin, yMin, xMax - xMin, yMax - yMin);
        }
    }
}
