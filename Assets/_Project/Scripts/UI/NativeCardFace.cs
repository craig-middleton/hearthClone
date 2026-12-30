using System;
using HearthstoneClone.Cards;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HearthstoneClone.UI
{
    [Serializable] public class NativeCardText
    {
        public TMP_Text text;
        public NativeCardRole role;
        public Color ink;
    }
    public class NativeCardFace : MonoBehaviour
    {
        public NativeCardLibrary library;
        public GameObject minionFace,spellFace;
        public Graphic[] legacyGraphics;
        public NativeCardText[] labels;
        public TMP_Text fallbackName;
        public NativeCardStudy study;
        public NativeCardLayer[] studyDecorations;
        public TMP_Text studyTribe;
        // Shared by the book and table. Preserve source text, search and rules.
        sealed class CardRules : ITextPreprocessor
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
        static readonly CardRules Rules=new CardRules();

        // TMP does not serialize preprocessors when a drag or moving card is cloned.
        void OnEnable()
        {
            if(study==null||study.surfaces==null||labels==null)return;
            foreach(var label in labels)
                if(label.role==NativeCardRole.Description)label.text.textPreprocessor=Rules;
        }

        void FitLettering(Material statInk, Material rulesInk, bool hasSchool)
        {
            foreach(var label in labels)
            {
                var text=label.text;
                if(!text.transform.IsChildOf((spellFace.activeSelf ? spellFace : minionFace).transform))continue;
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
                    bool spell=spellFace.activeSelf;
                    bool plate=spell ? hasSchool : studyTribe!=null&&studyTribe.gameObject.activeSelf;
                    rect.sizeDelta=spell?new Vector2(114,52):new Vector2(128,55);
                    rect.anchoredPosition=new Vector2(spell?3.4f:4,plate ? -65 : (spell ? -72 : -68));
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

        // Keep one pair of fittings per view. Serialized references follow snapshots
        // and drag clones, including a rebind to another print or the opposite type.
        [SerializeField, HideInInspector] NativeCardLayer rim, stone;

        internal Material BindDetails(NativeCardLayer[] layers, CardPrint print,
            NativeCardLibrary rarity, Material expertMark, Material lichKingMark,
            Material statInk, Material rulesInk, bool hasSchool)
        {
            FitLettering(statInk,rulesInk,hasSchool);
            int gem=print.rarity switch
            {
                CardRarity.Common=>1,
                CardRarity.Rare=>2,
                _=>-1
            };
            Material mark=print.set switch
            {
                CardSet.Expert1=>expertMark,
                CardSet.ReturnOfTheLichKing=>lichKingMark,
                _=>null
            };
            if(gem<0||mark==null||rarity==null)
            {
                if(rim!=null)rim.gameObject.SetActive(false);
                if(stone!=null)stone.gameObject.SetActive(false);
                return null;
            }
            bool spell=spellFace.activeSelf;
            var parent=(spell?spellFace:minionFace).transform;
            var ribbon=Array.Find(layers,l=>l.spell==spell && l.Definition.source.EndsWith("/NameBanner_mesh [0]",StringComparison.Ordinal));
            // Park the rim last before measuring the ribbon, even on a repeat bind.
            Fit(ref rim,0);
            rim.transform.SetSiblingIndex(ribbon.transform.GetSiblingIndex());
            Fit(ref stone,gem);
            return mark;

            void Fit(ref NativeCardLayer layer,int index)
            {
                if(layer==null)
                {
                    var go=new GameObject("Card fitting",typeof(RectTransform),typeof(CanvasRenderer),typeof(NativeCardLayer));
                    layer=go.GetComponent<NativeCardLayer>();
                    layer.raycastTarget=false;
                    layer.rectTransform.sizeDelta=new Vector2(180,270);
                }
                layer.transform.SetParent(parent,false);
                layer.transform.SetAsLastSibling();
                layer.library=rarity;
                layer.spell=spell;
                layer.layerIndex=index;
                layer.name=layer.Definition.source;
                layer.material=layer.Definition.sourceMaterial!=null?layer.Definition.sourceMaterial:study.baselinePaint;
                layer.gameObject.SetActive(true);
                layer.SetAllDirty();
            }
        }

        void OnRectTransformDimensionsChange()
        {
            if(minionFace==null||spellFace==null)return;
            var rect=((RectTransform)transform).rect;
            float scale=Mathf.Min(rect.width/180,rect.height/270);
            minionFace.transform.localScale=spellFace.transform.localScale=Vector3.one*scale;
        }
        // Binding is explicit. Ghost clones retain serialized mesh/text/texture payloads.
        public void Bind(CardData data,bool faceDown,Color tint)
        {
            minionFace.SetActive(!faceDown&&data.cardType==CardType.Minion);
            spellFace.SetActive(!faceDown&&data.cardType==CardType.Spell);
            if(faceDown)return;
            foreach(var graphic in legacyGraphics)if(graphic!=null)graphic.enabled=false;
            var owner=GetComponent<CardView>();
            owner.cardBackground.enabled=true;owner.cardBackground.color=Color.clear;
            var entry=study!=null?study.Find(data):null;
            // The surface library carries mesh, UV and material data. Names remain
            // keyed by the card asset, including prints added after the source study.
            var titleLibrary=entry!=null ? entry.library : library;
            var title=titleLibrary.NameFor(data);
            bool book=GetComponentInParent<DeckCollectionEntry>(true)!=null;
            bool table=!book && study!=null && study.surfaces!=null;
            bool school=data.cardType==CardType.Spell && data.spellSchool!=SpellSchool.None;
            var tribe=data.sourcePrint.tribe;
            bool showTribe=study!=null && study.surfaces!=null && data.cardType==CardType.Minion && tribe!=CardTribe.None && tribe!=CardTribe.Unknown;
            var surfaces=table ? study.surfaces : titleLibrary;
            if(study!=null && (table || entry!=null || showTribe))
            {
                for(var parent=transform;parent!=null;parent=parent.parent)
                    if(parent.TryGetComponent<Canvas>(out var canvas))
                        canvas.additionalShaderChannels|=AdditionalCanvasShaderChannels.TexCoord1|AdditionalCanvasShaderChannels.Normal;
            }
            if(studyTribe!=null)
            {
                studyTribe.gameObject.SetActive(showTribe);
                if(showTribe)
                {
                    studyTribe.text=tribe.ToString();
                    studyTribe.rectTransform.anchoredPosition=study.tribePosition;
                    studyTribe.rectTransform.sizeDelta=study.tribeSize;
                }
            }
            var layers=GetComponentsInChildren<NativeCardLayer>(true);
            // The visible book copy has its own set marks and ink. Its projection
            // calls BindDetails once, after cloning the input view.
            var mark=table ? BindDetails(layers,data.sourcePrint,study.rarity,study.expertMark,
                study.lichKingMark,study.statInk,study.rulesInk,school) : null;
            foreach(var part in layers)
            {
                if(part==rim||part==stone)continue;
                bool decoration=Array.IndexOf(studyDecorations??Array.Empty<NativeCardLayer>(),part)>=0;
                if(decoration)
                {
                    part.gameObject.SetActive(showTribe);
                    if(!showTribe)continue;
                }
                part.library=decoration ? study.surfaces : surfaces;
                var mesh=part.Definition;
                // Coin and the legacy spell have a plain panel. A set mark is
                // specific to a print and belongs only to the first submesh.
                bool panel=mesh.source.Contains("/Description_mesh [");
                if(table && part.spell && panel && !school)part.library=library;
                mesh=part.Definition;
                if(study!=null)
                {
                    part.material=mesh.sourceMaterial!=null ? mesh.sourceMaterial :
                        mesh.role==NativeCardRole.Name ? null : study.baselinePaint;
                    if(table && panel && mesh.source.EndsWith("[0]",StringComparison.Ordinal))
                        part.material=mark!=null ? mark : study.baselinePaint;
                }
                part.artwork=data.artwork;
                part.nameTexture=title;
                part.enabled=mesh.role!=NativeCardRole.Name||title!=null;
                part.SetVerticesDirty();
                part.SetMaterialDirty();
            }
            foreach(var label in labels)
            {
                label.text.text=Value(label.role,data);
                if(study!=null&&label.role==NativeCardRole.School&&label.text.transform.IsChildOf(spellFace.transform))
                    label.text.rectTransform.anchoredPosition=school ? study.schoolPosition : study.baselineSchoolPosition;
            }
            fallbackName.gameObject.SetActive(title==null);fallbackName.text=data.cardName;
            SetTint(tint);
        }
        static string Value(NativeCardRole role,CardData data)
        {
            switch(role)
            {
                case NativeCardRole.Cost:return data.manaCost.ToString();
                case NativeCardRole.Attack:return data.attack.ToString();
                case NativeCardRole.Health:return data.health.ToString();
                case NativeCardRole.Description:return data.description;
                case NativeCardRole.School:return data.spellSchool==SpellSchool.None?"":data.spellSchool.ToString();
                default:return data.cardName;
            }
        }
        public void SetTint(Color tint)
        {
            foreach(var part in GetComponentsInChildren<NativeCardLayer>(true))part.color=tint;
            foreach(var label in labels)label.text.color=label.ink*tint;
            fallbackName.color=tint;
            if(studyTribe!=null)studyTribe.color=tint;
        }
    }
}
