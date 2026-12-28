using HearthstoneClone.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    // The chooser shares the three lower disk faces with the idle captions.
    // It owns only the controls. The frontend owns the uncommitted choices.
    internal sealed class HeroSelectionMenu
    {
        readonly FrontEndController front;
        readonly Button entry;
        readonly TMP_Text hint;
        readonly TMP_Text[] rows;
        public bool Choosing => front.ChoosingHeroes;

        public HeroSelectionMenu(FrontEndController front, TMP_Text play, TMP_Text collection)
        {
            this.front = front;
            var parent = front.mainMenu.transform;
            // The original MenuButton slice and AtlasContour from the match.
            entry = Object.Instantiate(front.matchMenuButton, parent, false);
            entry.name = "Choose Heroes";
            entry.onClick = new Button.ButtonClickedEvent();
            entry.onClick.AddListener(front.ChooseHeroes);
            var rect = (RectTransform)entry.transform;
            rect.sizeDelta = new Vector2(272, 54);
            rect.anchoredPosition = new Vector2(520, -410);
            var title = entry.GetComponentInChildren<TMP_Text>(true);
            title.rectTransform.sizeDelta = new Vector2(230, 50);
            title.font = play.font;
            title.fontSharedMaterial = play.fontSharedMaterial;
            title.color = play.color;
            title.fontStyle = FontStyles.Normal;
            title.fontSize = 27;
            title.text = entry.name;

            hint = Object.Instantiate(collection, parent, false);
            hint.name = "Hero instructions";
            hint.rectTransform.anchorMin = hint.rectTransform.anchorMax = rect.anchorMin;
            hint.rectTransform.anchoredPosition = rect.anchoredPosition;
            hint.rectTransform.localRotation = Quaternion.identity;
            hint.rectTransform.sizeDelta = new Vector2(325, 60);
            hint.margin = Vector4.zero;
            hint.raycastTarget = false;
            hint.enabled = true;
            hint.fontSize = 25;
            hint.text = "Click a hero to switch";

            rows = new[]
            {
                Row("Player One Hero", () => front.ChangeHero(false)),
                Row("Player Two Hero", () => front.ChangeHero(true)),
                Row("Back From Heroes", front.BackFromHeroes)
            };
            rows[2].text = "Back";
            rows[0].fontSizeMax = rows[1].fontSizeMax = 24;
            Show(false);

            TMP_Text Row(string name, UnityEngine.Events.UnityAction action)
            {
                var label = Object.Instantiate(play, parent, false);
                label.name = name;
                label.raycastTarget = true;
                label.enabled = true;
                label.enableAutoSizing = true;
                label.fontSizeMin = 18;
                label.fontSizeMax = play.fontSize;
                var button = label.gameObject.AddComponent<Button>();
                button.targetGraphic = label;
                button.transition = Selectable.Transition.None;
                button.onClick.AddListener(action);
                return label;
            }
        }

        public void SetHeroes(HeroKind one, HeroKind two, bool manual)
        {
            rows[0].text = Caption(manual ? "P1" : "You", one);
            rows[1].text = Caption(manual ? "P2" : "AI", two);
        }

        static string Caption(string seat, HeroKind hero) => hero == HeroKind.Jaina
            ? seat + " - Jaina (Fireblast)" : seat + " - Garrosh (Armor Up)";

        public TMP_Text RowLabel(int index) => rows[index];

        public void Show(bool ready)
        {
            bool editing = ready && Choosing;
            if (entry.gameObject.activeSelf == (ready && !editing) && hint.gameObject.activeSelf == editing) return;
            entry.gameObject.SetActive(ready && !editing);
            hint.gameObject.SetActive(editing);
            foreach (var row in rows) row.gameObject.SetActive(editing);
        }
    }
}
