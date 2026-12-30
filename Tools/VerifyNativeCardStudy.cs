using System;
using System.Linq;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class VerifyNativeCardStudy
{
 static void Check(bool value,string message){if(!value)throw new Exception(message);}
 static void Neutral(Material source)
 {
  var material=new Material(source);var texture=new Texture2D(4,4,TextureFormat.RGBAFloat,false,true);
  var target=RenderTexture.GetTemporary(4,4,0,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear);var before=RenderTexture.active;
  try
  {
   material.SetTexture("_SecondTex",Texture2D.whiteTexture);Graphics.Blit(Texture2D.whiteTexture,target,material);
   RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,4,4),0,0);texture.Apply();var pixel=texture.GetPixel(2,2);
   Check(Mathf.Abs(pixel.r-1)<.01f&&Mathf.Abs(pixel.g-1)<.01f&&Mathf.Abs(pixel.b-1)<.01f,
    "Source half-tint/mod2x darkens neutral white in the active color space");
  }
  finally{RenderTexture.active=before;RenderTexture.ReleaseTemporary(target);UnityEngine.Object.DestroyImmediate(texture);UnityEngine.Object.DestroyImmediate(material);}
 }
 public static async Task<string> Main()
 {
  var game=UnityEngine.Object.FindAnyObjectByType<EffectTester>();game.frontEnd.ShowMenu();
  var target=game.cardPool.Single(c=>c.cardName=="Ironfur Grizzly");
  var fire=game.cardPool.Single(c=>c.cardName=="Fireball");
  var control=game.cardPool.First(c=>c.cardType==CardType.Minion&&c.cardName!="Ironfur Grizzly");
  var otherSpell=game.cardPool.Single(c=>c.cardName=="Frostbolt");
  var probe=UnityEngine.Object.Instantiate(game.cardViewPrefab,game.frontEnd.mainMenu.transform).GetComponent<CardView>();
  try
  {
   var face=probe.nativeFace;Check(face.study!=null,"Study profile not installed");
   float tribeFontSize=0;
   // Reuse one view across both types, including old slots, both Mage Pupils
   // and the separate Coin. Switch directly between marked and plain prints.
   var sequence=new[]{target,fire,control,game.Database.BySourceId("CS2_028"),
    game.Database.BySourceId("CS2_231"),game.coinCard,otherSpell,fire};
   foreach(var card in sequence.Concat(game.Database.Cards).Append(game.coinCard))
   {
    probe.SetCard(new CardInstance(card));await Task.Delay(50);
    var layers=probe.GetComponentsInChildren<NativeCardLayer>().Where(p=>p.enabled).ToArray();
    var print=card.sourcePrint;
    bool marked=print.rarity==CardRarity.Common||print.rarity==CardRarity.Rare;
    var gems=layers.Where(p=>p.library==face.study.rarity).ToArray();
    Check(gems.Length==(marked?2:0),"Wrong rarity layer count on "+card.name);
    var panel=layers.Single(l=>l.Definition.source.EndsWith("/Description_mesh [0]",StringComparison.Ordinal));
    bool schoolPlate=card.cardType==CardType.Spell&&card.spellSchool!=SpellSchool.None;
    Check(panel.library==(card.cardType==CardType.Spell&&!schoolPlate?face.library:face.study.surfaces),
     "Wrong panel geometry on "+card.name);
    Check(panel.material==(!marked?face.study.baselinePaint:
     print.set==CardSet.Expert1?face.study.expertMark:face.study.lichKingMark),"Stale set mark on "+card.name);
    if(marked)
    {
     var ribbon=layers.Single(l=>l.Definition.source.EndsWith("/NameBanner_mesh [0]",StringComparison.Ordinal));
     Check(gems[0].layerIndex==0&&gems[1].layerIndex==(print.rarity==CardRarity.Common?1:2)&&
      gems[0].transform.GetSiblingIndex()<ribbon.transform.GetSiblingIndex()&&
      gems[1].transform.GetSiblingIndex()>ribbon.transform.GetSiblingIndex(),"Rarity order on "+card.name);
    }
    Check(!face.fallbackName.gameObject.activeSelf&&layers.Single(p=>p.Definition.role==NativeCardRole.Name).mainTexture==
      (face.study.Find(card)?.library??face.library).NameFor(card),"Incorrect curved title on "+card.name);
    foreach(var label in face.labels.Where(l=>l.text.gameObject.activeInHierarchy))
    {
     var text=label.text;
     text.ForceMeshUpdate();
     Check(!text.isTextOverflowing,"Overflow on "+card.name+" "+label.role);
     if(label.role==NativeCardRole.Description&&!string.IsNullOrEmpty(card.description))
      Check(text.GetParsedText()==card.description.Replace("<b>","").Replace("</b>",""),"Wrong rules on "+card.name);
     if(label.role==NativeCardRole.School)
      Check(text.text==(schoolPlate?card.spellSchool.ToString():"")&&text.rectTransform.anchoredPosition==
       (schoolPlate?face.study.schoolPosition:face.study.baselineSchoolPosition),"School label on "+card.name);
    }
    Check(layers.All(p=>!p.raycastTarget&&p.maskable),"Prototype intercepted input or bypassed clipping");
    bool hasTribe=print.tribe!=CardTribe.None&&print.tribe!=CardTribe.Unknown;
    Check(face.studyTribe.gameObject.activeInHierarchy==hasTribe&&
     face.studyDecorations.All(d=>d.gameObject.activeInHierarchy==hasTribe)&&
     (!hasTribe||face.studyTribe.text==print.tribe.ToString()&&!face.studyTribe.isTextOverflowing),
     "Wrong tribe on "+card.name);
    if(card==target)
    {
     Check(face.studyTribe.text=="Beast"&&face.studyDecorations.All(p=>p.gameObject.activeInHierarchy),"Original Grizzly tribe plate absent");
     face.studyTribe.ForceMeshUpdate();tribeFontSize=face.studyTribe.fontSize;
     Check(Vector2.Distance(face.studyTribe.rectTransform.sizeDelta,new Vector2(74.79374f,14.958747f))<.01f,
      "Beast label lost its original .85 x .17 source text box");
     foreach(var gem in layers.Where(p=>p.Definition.source.Contains("/Gem_Attack")||p.Definition.source.Contains("/Gem_Health")))
      Check(face.studyDecorations.All(p=>p.transform.GetSiblingIndex()<gem.transform.GetSiblingIndex()),
       "Beast plate draws over the attack sword or health droplet");
    }
    {
     var portrait=layers.Single(p=>p.Definition.role==NativeCardRole.Artwork);
     Check(portrait.mainTexture==card.artwork.texture,"Stale portrait on "+card.name);
     Check(portrait.Definition.secondaryUV.Length==portrait.Definition.points.Length,"Original second UV channel missing");
     Check(portrait.material.shader.isSupported&&portrait.material.shader.name=="HearthClone/UI/Prototype Original Card Surface","Source material adapter absent");
     if(card==fire)
     {
      Neutral(portrait.material);
      var school=face.labels.Single(l=>l.role==NativeCardRole.School&&l.text.transform.IsChildOf(face.spellFace.transform)).text;
      school.ForceMeshUpdate();
      Check(Mathf.Abs(school.fontSize-tribeFontSize)<.1f&&school.font==face.studyTribe.font&&school.fontSharedMaterial==face.studyTribe.fontSharedMaterial,
       "Beast/Fire labels use inconsistent font sizing or paint");
      var plate=layers.Single(p=>p.Definition.source.EndsWith("Description_mesh [1]"));
      float bottom=plate.Definition.triangles.Select(i=>plate.Definition.points[i].y).Min();
      Check(school.text=="Fire","Fireball school label missing");
      Check(Vector2.Distance(school.rectTransform.anchoredPosition,new Vector2(3.4838707f,-105.92626f))<.01f,
       "Fireball school label left the recovered RaceUberText source anchor");
      // TMP mesh bounds include transparent SDF padding. Check ink using the recovered
      // font's glyph metrics and TMP's final baseline/scale, not that padded quad.
      var glyphs=school.textInfo.characterInfo.Take(school.textInfo.characterCount).Where(c=>c.isVisible).ToArray();
      Check(glyphs.Length==4,"Fireball school glyphs not rendered");
      foreach(var glyph in glyphs)
      {
       var metrics=glyph.textElement.glyph.metrics;
       float top=glyph.baseLine+metrics.horizontalBearingY*glyph.scale;
       float low=top-metrics.height*glyph.scale;
       float inkBottom=face.spellFace.transform.InverseTransformPoint(school.transform.TransformPoint(new Vector3(0,low,0))).y;
       float inkTop=face.spellFace.transform.InverseTransformPoint(school.transform.TransformPoint(new Vector3(0,top,0))).y;
       Check(inkBottom>=bottom&&inkTop<=bottom+school.rectTransform.rect.height,
        $"Fireball school ink outside plate band: {inkBottom}..{inkTop}");
      }
     }
    }
   }
   probe.SetCard(new CardInstance(target),faceDown:true);await Task.Delay(30);
   Check(!face.minionFace.activeInHierarchy&&!face.studyTribe.gameObject.activeInHierarchy,"Concealed study card exposes its tribe");
   probe.SetCard(new CardInstance(target),canDragPredicate:()=>true);await Task.Delay(50);
   var pointer=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=probe.transform.position};
   probe.OnBeginDrag(pointer);await Task.Delay(50);
   var ghosts=probe.GetComponentInParent<Canvas>().rootCanvas.GetComponentsInChildren<CardView>().Where(v=>v.name.EndsWith("(DragGhost)")).ToArray();
   Check(ghosts.Length==1&&ghosts[0].nativeFace.studyTribe.gameObject.activeInHierarchy,"Drag ghost lost source prototype binding");
   probe.OnEndDrag(new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left,position=Vector2.zero});
   return "All catalogue faces and Coin, original UV2/materials/tribe/school anchor, shared label sizing, stat-gem foreground order and rendered school ink, marked and plain rebind, clipping/input isolation, concealment, drag ghost and GPU white-neutral source color-space check passed.";
  }
  finally{UnityEngine.Object.Destroy(probe.gameObject);game.frontEnd.ShowMenu();}
 }
}
