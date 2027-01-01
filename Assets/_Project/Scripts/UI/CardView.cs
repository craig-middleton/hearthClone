using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System;
using HearthstoneClone.Cards;

namespace HearthstoneClone.UI
{
    public class CardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, ICanvasRaycastFilter
    {
        [Header("UI References")]
        public TMP_Text nameText;
        public TMP_Text costText;
        public TMP_Text statsText;
        public Button button;
        public Image cardBackground;
        public Image artworkImage;

        [Header("Optional styled card face")]
        public GameObject faceUpDetails;
        public Sprite styledMinionFrame;
        public Sprite styledSpellFrame;
        public PortraitSilhouette portraitMask;
        public TMP_Text descriptionText;
        public TMP_Text attackText;
        public TMP_Text healthText;
        public AtlasContour frameContour;
        public Vector2[] minionOutline;
        public Vector2[] spellOutline;
        public Vector2[] backOutline;
        public Vector2 minionPortraitSize;
        public Vector2 spellPortraitSize;
        public Vector2 minionPortraitPosition;
        public Vector2 spellPortraitPosition;
        public Vector2[] spellPortraitOutline;
        public NativeCardFace nativeFace;

        [Header("Mulligan Visuals")]
        public Color normalColor = Color.white;
        public Color selectedForMulliganColor = new Color(0.4f, 0.4f, 0.4f);

        [Header("Face-Down Visuals")]
        [SerializeField] private Sprite cardBackSprite;

        [Header("Drag Visuals")]
        public float dragGhostAlpha = 0.8f;

        private CardInstance card;
        public CardInstance Card => card;
        public bool CanDragForPresentation => canDrag!=null&&canDrag();
        private Action<CardInstance> onMulliganToggled;
        private Action<CardInstance, CardView> onDragBegan;
        private Action<CardInstance, CardView, PointerEventData> onDragEnded;
        private Func<bool> canDrag;
        private bool isSelectedForMulligan;

        private GameObject dragGhost;
        private bool dragActive;
        private int dragPointerId;

        // Captured once, before ShowFaceDown can ever run, so the face-up path can restore
        // cardBackground's true prefab sprite (frame/background art) instead of guessing at it
        // with a null sprite - the first regression this fixed was exactly that guess being
        // wrong. Deliberately NOT caching/restoring the prefab's original color alongside it:
        // the prefab bakes cardBackground's color at a = 0.392 (a leftover value that was never
        // visible pre-feature because the old code unconditionally overwrote it to normalColor
        // every render) - restoring that raw cached alpha was the second regression (washed-out
        // face-up cards). normalColor (opaque) is the correct face-up restore, same as before
        // this feature existed.
        private Sprite originalCardBackgroundSprite;

        private void Awake()
        {
            if (cardBackground != null)
            {
                originalCardBackgroundSprite = cardBackground.sprite;
            }
        }

        // Playing a card from hand is drag-only (see CardView's IBeginDrag/IDrag/IEndDrag
        // implementation below) - button stays unwired here since click-to-play no longer
        // exists. SetCardForMulligan below still wires button.onClick for its own toggle flow.
        // canDragPredicate gates drag INITIATION (e.g. "is it this player's turn"), separate
        // from drop resolution's own eligibility check - an ineligible card shouldn't even
        // spawn a ghost when picked up.
        // faceDown defaults false so every pre-existing call site (the player's own hand)
        // is unaffected - only the opponent HandDisplay call passes a faceDown predicate's
        // result through. See HandDisplay.RenderHand.
        public void SetCard(CardInstance cardData, Action<CardInstance, CardView, PointerEventData> dragEndedCallback = null, Action<CardInstance, CardView> dragBeganCallback = null, Func<bool> canDragPredicate = null, bool faceDown = false)
        {
            if (cardData == null)
            {
                Debug.LogWarning("CardView.SetCard called with a null CardData — skipping.", this);
                return;
            }

            card = cardData;
            onDragEnded = dragEndedCallback;
            onDragBegan = dragBeganCallback;
            canDrag = canDragPredicate;

            if (faceDown)
            {
                ShowFaceDown();
            }
            else
            {
                WriteCardText();

                // Restores the cached prefab original sprite rather than nulling it - nulling it
                // blanked the card's frame/background art entirely (the regression this fixed).
                // Color is reset to normalColor (opaque), not the prefab's raw cached color -
                // see Awake's comment for why.
                if (cardBackground != null)
                {
                    cardBackground.sprite = FaceSprite();
                    cardBackground.color = normalColor;
                }
            }
            if(nativeFace!=null)nativeFace.Bind(card.Data,faceDown,normalColor);
        }

        // Opponent-hand concealment: hides every readable field and swaps cardBackground to the
        // real card-back sprite instead of writing the real card - the hand's card COUNT is
        // still correct (one CardView per card), but nothing about which card it is is visible.
        // Deliberately does not touch drag wiring: canDrag already governs whether a drag can
        // start at all (CardDragResolver.CanPlayerTwoDrag), independent of what's drawn here.
        private void ShowFaceDown()
        {
            if (faceUpDetails != null) faceUpDetails.SetActive(false);
            if (nameText != null) nameText.text = "";
            if (costText != null) costText.text = "";
            if (statsText != null) statsText.text = "";
            if (artworkImage != null) artworkImage.enabled = false;

            if (cardBackground != null)
            {
                cardBackground.sprite = cardBackSprite;
                cardBackground.color = Color.white;
            }
            SetOutline(backOutline);
        }

        public void SetCardForMulligan(CardInstance cardData, Action<CardInstance> toggleCallback, Func<bool> canToggle = null)
        {
            if (cardData == null)
            {
                Debug.LogWarning("CardView.SetCardForMulligan called with a null CardData — skipping.", this);
                return;
            }

            card = cardData;
            onMulliganToggled = toggleCallback;
            isSelectedForMulligan = false;
            canDrag = () => false;

            WriteCardText();
            UpdateMulliganVisual();
            if(nativeFace!=null)nativeFace.Bind(card.Data,false,normalColor);

            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() =>
                {
                    if (!button.interactable || (canToggle != null && !canToggle())) return;
                    isSelectedForMulligan = !isSelectedForMulligan;
                    UpdateMulliganVisual();
                    // Pass the CardInstance directly - it now has real per-copy identity (root
                    // fix for the CardData reference-identity issue), so the caller no longer
                    // needs to key off this CardView as an identity proxy.
                    onMulliganToggled?.Invoke(card);
                });
            }
            else
            {
                Debug.LogWarning("CardView: 'button' is not assigned in the Inspector — this card cannot be toggled for mulligan.", this);
            }
        }

        private void SetOutline(Vector2[] points)
        {
            if (frameContour == null) return;
            frameContour.outline = points;
            if (cardBackground != null) cardBackground.SetVerticesDirty();
        }

        private void WriteCardText()
        {
            if (faceUpDetails != null) faceUpDetails.SetActive(true);
            if (cardBackground != null) cardBackground.sprite = FaceSprite();
            SetOutline(card.Data.cardType == CardType.Minion ? minionOutline : spellOutline);
            if (portraitMask != null)
            {
                bool spell = card.Data.cardType == CardType.Spell;
                portraitMask.rectangle = spell;
                portraitMask.outline = spell ? spellPortraitOutline : null;
                Vector2 size = spell ? spellPortraitSize : minionPortraitSize;
                if (size.x > 0 && size.y > 0)
                {
                    portraitMask.rectTransform.sizeDelta = size;
                    portraitMask.rectTransform.anchoredPosition = spell ? spellPortraitPosition : minionPortraitPosition;
                }
                portraitMask.SetVerticesDirty();
            }
            if (descriptionText != null) descriptionText.text = card.Data.description;
            bool isMinion = card.Data.cardType == CardType.Minion;
            if (attackText != null)
            {
                attackText.transform.parent.gameObject.SetActive(isMinion);
                attackText.text = card.Data.attack.ToString();
            }
            if (healthText != null)
            {
                healthText.transform.parent.gameObject.SetActive(isMinion);
                healthText.text = card.Data.health.ToString();
            }
            if (nameText != null)
            {
                nameText.text = card.Data.cardName;
            }
            else
            {
                Debug.LogWarning("CardView: 'nameText' is not assigned in the Inspector — card name will not render.", this);
            }

            if (costText != null)
            {
                costText.text = card.Data.manaCost.ToString();
            }
            else
            {
                Debug.LogWarning("CardView: 'costText' is not assigned in the Inspector — card mana cost will not render.", this);
            }

            if (statsText != null)
            {
                statsText.text = card.Data.cardType == CardType.Minion
                    ? $"{card.Data.attack} / {card.Data.health}"
                    : "";
            }
            else
            {
                Debug.LogWarning("CardView: 'statsText' is not assigned in the Inspector — card attack/health will not render.", this);
            }

            if (artworkImage != null)
            {
                if (card.Data.artwork != null)
                {
                    artworkImage.sprite = card.Data.artwork;
                    artworkImage.enabled = true;
                    var fit = artworkImage.GetComponent<UnityEngine.UI.AspectRatioFitter>();
                    if (fit != null) fit.aspectRatio = card.Data.artwork.rect.width / card.Data.artwork.rect.height;
                }
                else
                {
                    artworkImage.enabled = false;
                }
            }
        }

        private Sprite FaceSprite()
        {
            Sprite styled = card.Data.cardType == CardType.Minion ? styledMinionFrame : styledSpellFrame;
            return styled != null ? styled : originalCardBackgroundSprite;
        }

        private void UpdateMulliganVisual()
        {
            GetComponent<NativeMulliganCard>()?.SetSelected(isSelectedForMulligan);
            if (cardBackground != null)
            {
                cardBackground.color = isSelectedForMulligan ? selectedForMulliganColor : normalColor;
            }
            if(nativeFace!=null)
            {
                nativeFace.SetTint(isSelectedForMulligan?selectedForMulliganColor:normalColor);
                if(cardBackground!=null)cardBackground.color=Color.clear;
            }
        }

        // The live view stays in its slot until the resolver has finished reading
        // the hand. Only the root-canvas visual travels with the accepted pointer.
        // Desktop hand ratios and transform durations from GrabCard and
        // ZoneHand.FocusCard. See Docs/Recovery/Phase-5-hand-motion.md.
        private const float PickupSeconds = .2f;
        private const float HeldScale = .7f / .62f;
        private const float ReturnMoveSeconds = .5f;
        private const float ReturnPoseSeconds = .25f;

        private HandFanLayout dragFan;
        private Canvas dragCanvas;
        private CanvasGroup sourceGroup;
        private (float alpha, bool blocks, bool interactable) sourceState;
        private Vector3 grabPoint, pickupScale, heldScale, pointerWorld;
        private float pickupTime;
        private (float time, Vector2 position, Vector3 rotation, Vector3 scale)? returning;

        internal event Action DragInterrupted;
        public event Action<PointerEventData> DragMoved;

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || dragActive || card == null) return;
            if (canDrag != null && !canDrag()) return;

            var fan = GetComponentInParent<HandFanLayout>();
            var canvas = GetComponentInParent<Canvas>()?.rootCanvas;
            if (canvas == null || (fan != null && fan.DragActive)) return;
            var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            var source = (RectTransform)transform;
            // BeginDrag can arrive several pixels after the press threshold.
            var press = eventData.pressPosition == Vector2.zero ? eventData.position : eventData.pressPosition;
            if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(source, press, camera, out var point)) return;
            grabPoint = source.InverseTransformPoint(point);
            if (!source.rect.Contains(grabPoint)) grabPoint = Vector3.zero;

            returning = null;
            dragActive = true;
            dragPointerId = eventData.pointerId;
            dragFan = fan;
            dragCanvas = canvas;
            onDragBegan?.Invoke(card, this);
            if (!dragActive) return;
            dragFan?.SetDragActive(true);

            dragGhost = Instantiate(gameObject, canvas.transform, true);
            dragGhost.name = $"{name} (DragGhost)";
            var ghost = (RectTransform)dragGhost.transform;
            pickupTime = Time.time;
            pickupScale = ghost.localScale;
            heldScale = pickupScale * (HeldScale / source.localScale.x);
            heldScale.z = pickupScale.z;

            var ghostGroup = Group(dragGhost);
            ghostGroup.blocksRaycasts = ghostGroup.interactable = false;
            ghostGroup.alpha = dragGhostAlpha;

            // A previously drawn card may already have its own CanvasGroup.
            sourceGroup = Group(gameObject);
            sourceState = (sourceGroup.alpha, sourceGroup.blocksRaycasts, sourceGroup.interactable);
            sourceGroup.alpha = 0f;
            sourceGroup.blocksRaycasts = sourceGroup.interactable = false;

            pointerWorld = point;
            OnDrag(eventData);
        }

        private static CanvasGroup Group(GameObject owner)
        {
            var group = owner.GetComponent<CanvasGroup>();
            return group != null ? group : owner.AddComponent<CanvasGroup>();
        }

        private bool Owns(PointerEventData data) => dragActive &&
            data.button == PointerEventData.InputButton.Left && data.pointerId == dragPointerId;

        public void OnDrag(PointerEventData eventData)
        {
            if (!Owns(eventData) || dragGhost == null) return;
            var camera = dragCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : dragCanvas.worldCamera;
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                (RectTransform)dragCanvas.transform, eventData.position, camera, out var point))
                pointerWorld = point;
            PositionHeldCard();
            DragMoved?.Invoke(eventData);
        }

        // Scale continues even when the pointer stops. Never filter pointer
        // movement or change the screen coordinates used for aiming and drops.
        private void LateUpdate()
        {
            if (dragActive && dragGhost != null) PositionHeldCard();
        }

        private void PositionHeldCard()
        {
            var ghost = dragGhost.transform;
            float t = (Time.time - pickupTime) / PickupSeconds;
            ghost.localScale = t >= 1f ? heldScale : Vector3.Lerp(pickupScale, heldScale, NativeCardMotionMath.OutExpo(t));
            ghost.position = pointerWorld - ghost.TransformVector(grabPoint);
        }

        public void CancelDrag() => Release(null);

        public void OnEndDrag(PointerEventData eventData)
        {
            if (Owns(eventData)) Release(eventData);
        }

        private void Release(PointerEventData drop)
        {
            if (!dragActive) return;
            dragActive = false;
            var fan = dragFan;
            dragFan = null;
            dragCanvas = null;
            if (fan != null) fan.SetDragActive(false);
            var held = dragGhost;
            dragGhost = null;
            if (held != null)
            {
                held.SetActive(false);
                Destroy(held);
            }
            if (sourceGroup != null)
            {
                sourceGroup.alpha = sourceState.alpha;
                sourceGroup.blocksRaycasts = sourceState.blocks;
                sourceGroup.interactable = sourceState.interactable;
                sourceGroup = null;
            }

            // A successful play retires this view synchronously. A pending
            // minion target disables dragging and anchors its ribbon here.
            var copy = card;
            if (drop != null) onDragEnded?.Invoke(copy, this, drop);
            if (held == null || fan == null || !isActiveAndEnabled || card != copy ||
                (canDrag != null && !canDrag()) || !fan.TryStartReturn(this)) return;

            var rect = (RectTransform)transform;
            rect.SetPositionAndRotation(held.transform.position, held.transform.rotation);
            float scale = held.transform.lossyScale.x / rect.parent.lossyScale.x;
            rect.localScale = new Vector3(scale, scale, 1f);
            returning = (Time.time, rect.anchoredPosition, rect.localEulerAngles, rect.localScale);
        }

        // The travelling face cannot intercept a board click. Once scale and
        // tilt have settled, hover or another pickup can interrupt the tail.
        internal bool InTransit => returning.HasValue && Time.time - returning.Value.time < ReturnPoseSeconds;
        public bool IsRaycastLocationValid(Vector2 point, Camera camera) => !InTransit;
        internal void StopReturn() => returning = null;

        internal bool SampleReturn(RectTransform rect, Vector2 position, Quaternion rotation, Vector3 scale)
        {
            if (!returning.HasValue) return false;
            var start = returning.Value;
            float elapsed = Time.time - start.time;
            float move = elapsed >= ReturnMoveSeconds ? 1f : NativeCardMotionMath.OutExpo(elapsed / ReturnMoveSeconds);
            float pose = elapsed >= ReturnPoseSeconds ? 1f : NativeCardMotionMath.OutExpo(elapsed / ReturnPoseSeconds);
            rect.anchoredPosition = Vector2.Lerp(start.position, position, move);
            rect.localRotation = NativeCardMotionMath.Euler(start.rotation, rotation.eulerAngles, pose);
            rect.localScale = Vector3.Lerp(start.scale, scale, pose);
            if (elapsed >= ReturnMoveSeconds) returning = null;
            return true;
        }

        private void OnDisable()
        {
            if (dragActive) DragInterrupted?.Invoke();
            CancelDrag();
            StopReturn();
        }
    }
}
