using HearthstoneClone.Cards;
using TMPro;
using UnityEngine;

namespace HearthstoneClone.UI
{
    public class DeckCollectionEntry : MonoBehaviour
    {
        // Original RGB and effect masks, imported for the smaller book cards.
        [System.Serializable] public struct Paint
        {
            public Texture2D source;
            public Texture2D collection;
        }
        public Paint[] framePaint;
        public NativeCardLibrary rarity;
        public Material expertMark, lichKingMark, statInk, rulesInk;
        public CardView view;
        public TMP_Text copies;
        // Runtime only. Never serialize a link from input to a world copy.
        internal DeckCollectionEntry Projection { get; set; }

        // TMP parses this on the visible copy only. CardData, the label's
        // source text and the search index retain the original description.
        sealed class BookRules : ITextPreprocessor
        {
            public string PreprocessText(string text)
            {
                if(string.IsNullOrEmpty(text))return text;
                // Keep short endings such as "this turn." or "Freeze it."
                // together without joining numeric stat lines like "+3/+3.".
                int gap=text.LastIndexOf(' ');
                if(gap>0&&gap+1<text.Length&&text.Length-gap<=6&&char.IsLetter(text[gap+1]))
                    text=text.Insert(gap,"<nobr>")+"</nobr>";

                // The recovered Franklin asset adds 0.07 em to bold glyphs.
                // Tighten just those runs while retaining keyword emphasis.
                return text.Replace("<b>","<b><cspace=-0.045em>").Replace("</b>","</cspace></b>");
            }
        }
        static readonly BookRules Rules=new BookRules();

        void FitLettering()
        {
            var face=view.nativeFace;
            foreach(var label in face.labels)
            {
                var text=label.text;
                if(!text.gameObject.activeInHierarchy)continue;
                var rect=text.rectTransform;
                if(label.role==NativeCardRole.Attack||label.role==NativeCardRole.Health)
                {
                    // The source UberText box includes much less leading than
                    // TMP. Give Belwe room to fit without shifting the pivots.
                    rect.sizeDelta=new Vector2(39,52);
                    text.fontSize=text.fontSizeMax=42;
                    text.fontSharedMaterial=statInk;
                    text.UpdateMeshPadding();
                }
                else if(label.role==NativeCardRole.Description)
                {
                    bool spell=face.spellFace.activeSelf;
                    bool plate=spell||face.studyTribe!=null&&face.studyTribe.gameObject.activeSelf;
                    rect.sizeDelta=spell?new Vector2(114,52):new Vector2(128,55);
                    rect.anchoredPosition=new Vector2(spell?3.4f:4,plate?-65:-68);
                    text.fontSize=text.fontSizeMax=15.3f;
                    text.textPreprocessor=Rules;
                    text.lineSpacing=-39;
                    text.characterSpacing=-1.3f;
                    text.wordSpacing=1;
                    text.fontSharedMaterial=rulesInk;
                    text.UpdateMeshPadding();
                }
            }
        }

        // Only the visible book copy calls this. Rarity and set follow the
        // exact DBF card variant, never its display name or portrait.
        internal Material BindDetails(NativeCardLayer[] layers, CardPrint print)
        {
            var face=view.nativeFace;
            FitLettering();
            const int frame=0,common=1,rare=2;
            // Only use the recovered fittings. Unmarked or unsupported prints
            // retain the plain panel, including Free Basic cards and prototypes.
            int gem = print.rarity switch
            {
                CardRarity.Common => common,
                CardRarity.Rare => rare,
                _ => -1
            };
            Material mark = print.set switch
            {
                CardSet.Expert1 => expertMark,
                CardSet.ReturnOfTheLichKing => lichKingMark,
                _ => null
            };
            if (gem < 0 || mark == null) return null;
            bool ability=face.spellFace.activeSelf;
            var parent=(ability?face.spellFace:face.minionFace).transform;
            // The metal fitting extends under the name ribbon. Only the
            // stone should be drawn in front of it.
            var ribbon=System.Array.Find(layers,l=>l.Definition.source.EndsWith("/NameBanner_mesh [0]",System.StringComparison.Ordinal));
            AddLayer(frame).SetSiblingIndex(ribbon.transform.GetSiblingIndex());
            AddLayer(gem);
            return mark;

            RectTransform AddLayer(int index)
            {
                var go=new GameObject((ability?rarity.spell:rarity.minion)[index].source,
                    typeof(RectTransform),typeof(CanvasRenderer),typeof(NativeCardLayer));
                var rect=(RectTransform)go.transform;
                rect.SetParent(parent,false);
                rect.sizeDelta=new Vector2(180,270);
                var layer=go.GetComponent<NativeCardLayer>();
                layer.spell=ability;
                layer.library=rarity;
                layer.layerIndex=index;
                layer.material=layer.Definition.sourceMaterial!=null?layer.Definition.sourceMaterial:face.study.baselinePaint;
                layer.raycastTarget=false;
                return rect;
            }
        }
    }
}
