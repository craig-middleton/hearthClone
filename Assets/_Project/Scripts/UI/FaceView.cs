using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using HearthstoneClone.Core;

namespace HearthstoneClone.UI
{
    public class FaceView : MonoBehaviour
    {
        public Button button;
        public Image avatarImage;

        [Header("Health Gem")]
        [SerializeField] private Image healthGemImage;
        [SerializeField] private TMP_Text healthNumberText;
        [SerializeField] private GameObject armorDisplay;
        [SerializeField] private TMP_Text armorNumberText;

        // Player-only mana crystal row: left unassigned on the opponent's FaceView instance,
        // which is the gate - BuildManaCrystalRow() no-ops if either is null. Same
        // presence-of-an-Inspector-wire pattern HandDisplay already uses for OpponentHandPanel
        // (no HandFanLayout present = feature doesn't apply, no code-level flag needed).
        [Header("Mana Crystal Row (player only)")]
        [SerializeField] private Transform manaCrystalRow;
        [SerializeField] private GameObject manaCrystalPrefab;
        [SerializeField] private Sprite manaCrystalFullSprite;
        [SerializeField] private Sprite manaCrystalEmptySprite;
        [SerializeField] private Material manaCrystalFullMaterial;
        [SerializeField] private Material manaCrystalEmptyMaterial;

        // Optional per-hero deck widgets. HearthstoneTable wires both players' pockets;
        // scenes without these references keep the existing no-widget fallback.
        [Header("Deck Pile")]
        [SerializeField] private GameObject[] deckPileLayers;
        [SerializeField] private TMP_Text deckCountText;
        // Not serialized: supplied by the owner via SetPlayer() from the real deck size at game start.
        private int startingDeckSize = 30;

        [Header("Idle Animation")]
        public float breathScaleAmount = 0.03f;
        public float breathSpeed = 1.2f;
        public float swayAmount = 3f;
        public float swaySpeed = 0.8f;

        [Header("Spell Reaction")]
        public float reactionDuration = 0.25f;
        public Color damageFlashColor = new Color(1f, 0.3f, 0.3f);

        private Player player;
        private Action<Player> onClicked;

        public Player Player => player;

        private RectTransform avatarRect;
        private Vector3 avatarBaseScale;
        private Vector3 avatarBasePosition;
        private Color avatarBaseColor = Color.white;
        private Coroutine reactionRoutine;

        public void SetPlayer(Player playerData, Action<Player> clickCallback, int deckRemaining = 0, int startingDeckSize = 0)
        {
            if (startingDeckSize > 0) this.startingDeckSize = startingDeckSize;

            if (playerData == null)
            {
                Debug.LogWarning("FaceView.SetPlayer called with a null Player — skipping.", this);
                return;
            }

            player = playerData;
            onClicked = clickCallback;
            if(armorDisplay!=null)armorDisplay.SetActive(player.Armor>0);
            if(armorNumberText!=null)armorNumberText.text=player.Armor.ToString();

            if (healthNumberText != null)
            {
                healthNumberText.text = player.Health.ToString();
                healthNumberText.color = player.Health < player.MaxHealth
                    ? new Color(1f, .2f, .15f) : Color.white;
            }
            else
            {
                Debug.LogWarning("FaceView: 'healthNumberText' is not assigned in the Inspector — health will not render.", this);
            }

            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() =>
                {
                    if (!MinionTargetButton.Consumes(button)) onClicked?.Invoke(player);
                });
            }
            else
            {
                Debug.LogWarning("FaceView: 'button' is not assigned in the Inspector — this face cannot be clicked to be attacked.", this);
            }

            if (avatarImage != null && avatarRect == null)
            {
                avatarRect = avatarImage.rectTransform;
                avatarBaseScale = avatarRect.localScale;
                avatarBasePosition = avatarRect.localPosition;
                avatarBaseColor = avatarImage.color;
            }

            BuildManaCrystalRow();
            UpdateDeckPile(deckRemaining);
        }

        // Rebuilds the row from scratch every call, matching HandDisplay/BoardDisplay's
        // existing destroy-and-recreate pattern - needed anyway since the crystal COUNT changes
        // as MaxMana grows each turn, not just which crystals are lit. No-ops on the opponent's
        // FaceView instance, where manaCrystalRow/manaCrystalPrefab are left unassigned.
        private void BuildManaCrystalRow()
        {
            if(nativeManaRack!=null){nativeManaRack.SetMana(player);return;}
            if (manaCrystalRow == null || manaCrystalPrefab == null) return;

            foreach (Transform child in manaCrystalRow)
            {
                Destroy(child.gameObject);
            }

            for (int i = 0; i < player.MaxMana; i++)
            {
                GameObject crystalObj = Instantiate(manaCrystalPrefab, manaCrystalRow);
                Image crystalImage = crystalObj.GetComponent<Image>();
                if (crystalImage == null)
                {
                    Debug.LogWarning("FaceView: manaCrystalPrefab has no Image component.", this);
                    continue;
                }

                crystalImage.sprite = i < player.CurrentMana ? manaCrystalFullSprite : manaCrystalEmptySprite;
                Material paint = i < player.CurrentMana ? manaCrystalFullMaterial : manaCrystalEmptyMaterial;
                if (paint != null)
                {
                    crystalImage.material = paint;
                    crystalImage.color = crystalImage is NativeManaCrystal && i >= player.CurrentMana ? new Color(.35f,.4f,.55f) : Color.white;
                }
                else crystalImage.color = i < player.CurrentMana ? Color.white : new Color(.35f, .4f, .55f);
            }
        }

        // Steps deckPileLayers down as remaining crosses ratio thresholds of startingDeckSize
        // (layer i visible while remaining > startingDeckSize * i / layerCount), so the pile
        // reads as shrinking for any deck size without hardcoded card counts. No-ops on the
        // opponent's FaceView instance, where deckPileLayers/deckCountText are left unassigned.
        public NativeDeckPile nativeDeck;
        public NativeManaRack nativeManaRack;
        private void UpdateDeckPile(int remaining)
        {
            if(nativeDeck!=null)nativeDeck.SetRemaining(remaining);
            if (deckPileLayers == null || deckPileLayers.Length == 0 || deckCountText == null) return;

            deckCountText.text = remaining.ToString();

            int layerCount = deckPileLayers.Length;
            for (int i = 0; i < layerCount; i++)
            {
                float threshold = startingDeckSize * (float)i / layerCount;
                bool visible = remaining > threshold;
                if (deckPileLayers[i] != null)
                {
                    deckPileLayers[i].SetActive(visible);
                }
            }
        }

        // Called by SpellAnimationSequencer when a damage spell's travel effect lands.
        // Only tints avatarImage.color - Update() below drives avatarRect's scale/position
        // every frame for the idle sway, so a reaction that touched position/scale directly
        // would just get overwritten the next frame instead of composing with it.
        public void PlayDamageReaction()
        {
            if (avatarImage == null) return;

            if (reactionRoutine != null)
            {
                StopCoroutine(reactionRoutine);
            }
            reactionRoutine = StartCoroutine(FlashRoutine(damageFlashColor));
        }

        private IEnumerator FlashRoutine(Color flashColor)
        {
            float elapsed = 0f;
            while (elapsed < reactionDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / reactionDuration);
                float intensity = 1f - Mathf.Abs((t * 2f) - 1f);
                avatarImage.color = Color.Lerp(avatarBaseColor, flashColor, intensity);
                yield return null;
            }

            avatarImage.color = avatarBaseColor;
            reactionRoutine = null;
        }

        void Update()
        {
            if (avatarRect == null) return;

            float breath = 1f + Mathf.Sin(Time.time * breathSpeed) * breathScaleAmount;
            avatarRect.localScale = avatarBaseScale * breath;

            float sway = Mathf.Sin(Time.time * swaySpeed) * swayAmount;
            avatarRect.localPosition = avatarBasePosition + new Vector3(sway, 0f, 0f);
        }
    }
}
