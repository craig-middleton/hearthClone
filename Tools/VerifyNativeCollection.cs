using System;using System.Reflection;using System.Linq;using System.Collections.Generic;using System.Threading.Tasks;
using HearthstoneClone.Cards;using HearthstoneClone.UI;using UnityEngine;using UnityEngine.EventSystems;using UnityEngine.UI;using UnityEditor;
public static class VerifyNativeCollection
{
 static void Check(bool x,string message){if(!x)throw new Exception(message);}
 static async Task Until(Func<bool> ready,string message){var t=System.Diagnostics.Stopwatch.StartNew();while(!ready()){Check(t.Elapsed.TotalSeconds<15,message);await Task.Delay(20);}}
 static async Task Frame(){int frame=Time.frameCount;await Until(()=>Time.frameCount!=frame,"No game frames");Canvas.ForceUpdateCanvases();}
 static Button Hit(Button button)
 {
  Check(button.transform.position.x>=0&&button.transform.position.x<Screen.width&&button.transform.position.y>=0&&button.transform.position.y<Screen.height,"Source control centre outside viewport: "+button.name);
  var hits=new List<RaycastResult>();var pointer=new PointerEventData(EventSystem.current){position=button.transform.position};EventSystem.current.RaycastAll(pointer,hits);
  Check(hits.Count>0&&hits[0].gameObject.GetComponentInParent<Button>()==button,"Projected source control covered: "+button.name);return button;
 }
 static void Click(Button button){Hit(button);ExecuteEvents.Execute(button.gameObject,new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);}
 static async Task CheckCardDetails(FrontEndController front,NativeCollectionPresentation native)
 {
  var seen=new HashSet<string>();
  var db=UnityEngine.Object.FindAnyObjectByType<EffectTester>().Database;
  var cards=new HashSet<CardData>();
  int pages=(db.ActiveCards.Count+7)/8;
  for(int page=1;page<=pages;page++)
  {
   if(page>1){Click(front.nextButton);await Frame();await Frame();}
   var entries=native.LiveContent.GetComponentsInChildren<DeckCollectionEntry>();
   foreach(var entry in entries)
   {
    var data=entry.view.Card.Data;
    Check(cards.Add(data)&&db.IsActive(data),"Duplicate or retired card in book");
    var face=entry.view.nativeFace;
    var layers=face.GetComponentsInChildren<NativeCardLayer>();
    var gems=layers.Where(l=>l.library==entry.rarity).ToArray();
    var panel=layers.Single(l=>l.Definition.source.EndsWith("/Description_mesh [0]",StringComparison.Ordinal));
    string id=data.sourceCardId;
    {
     string tribe=db.PrintFor(data).tribe switch
     {
      CardTribe.Unknown when db.IdentityOf(data)==CardIdentity.Custom=>null,
      CardTribe.None=>null,
      CardTribe.Beast=>"Beast",
      CardTribe.Murloc=>"Murloc",
      CardTribe.Draenei=>"Draenei",
      CardTribe.Undead=>"Undead",
      _=>throw new Exception("Unverified tribe for "+id)
     };
     Check(!face.fallbackName.gameObject.activeSelf&&layers.Any(l=>l.Definition.role==NativeCardRole.Name&&
      l.enabled&&l.mainTexture==(face.study.Find(data)?.library??face.library).NameFor(data))&&layers.Any(l=>l.Definition.role==NativeCardRole.Artwork&&
      l.mainTexture==data.artwork.texture),"Wrong native title or portrait on "+id);
     Check(face.studyTribe.gameObject.activeInHierarchy==(tribe!=null)&&
      face.studyDecorations.Single().gameObject.activeInHierarchy==(tribe!=null)&&
      (tribe==null||face.studyTribe.text==tribe&&!face.studyTribe.isTextOverflowing&&
       !face.studyTribe.canvasRenderer.cull&&face.studyTribe.mesh.vertexCount>0),"Wrong or hidden tribe on "+id);
    }
    bool rare=id=="CS2_028",lich=id=="RLK_843";
    if(rare||lich||id=="CS2_231"||id=="EX1_405"||id=="EX1_275"||id=="CS1_069")
    {
     Check(seen.Add(id)&&gems.Length==2&&gems.All(g=>!g.raycastTarget&&!g.canvasRenderer.cull),"Missing, duplicate or interactive rarity on "+id);
     var ribbon=layers.Single(l=>l.Definition.source.EndsWith("/NameBanner_mesh [0]",StringComparison.Ordinal));
     Check(gems[0].layerIndex==0&&gems[0].transform.GetSiblingIndex()<ribbon.transform.GetSiblingIndex(),"Rim overlaps ribbon on "+id);
     Check(gems[1].layerIndex==(rare?2:1)&&gems[1].material.name==(rare?"Rare":"Common"),"Wrong gem on "+id);
     var gem=gems[1].material;
     Check(gem.shader.name=="HearthClone/UI/Collection Detail"&&gem.shader.isSupported&&
      !ShaderUtil.ShaderHasError(gem.shader)&&gem.GetFloat("_SurfaceMode")==2,"Missing collection gem shader on "+id);
     Check(gem.mainTexture.name=="GenFX_RarityGems"&&gem.mainTexture.mipmapCount==1&&
      gem.GetTexture("_ScrollingTex").name=="GenFX_clouds03"&&gem.GetFloat("_XSpeed")==5&&gem.GetFloat("_YSpeed")==.2f,
      "Gem atlas, reflection or source timing changed on "+id);
     var stones=gems[1].spell?entry.rarity.spell:entry.rarity.minion;
     Check(gem.mainTextureOffset==(rare?new Vector2(.5f,0):Vector2.zero)&&stones[1].uv.SequenceEqual(stones[2].uv),
      "Atlas offset leaked into reflection UVs on "+id);
     var icon=panel.material.GetTexture("_SecondTex");
     Check(panel.material.shader==gem.shader&&panel.material.GetFloat("_SurfaceMode")==1&&
      icon.name==(lich?"RLKIcon":"HallOfFameIcon")&&icon.mipmapCount==(lich?9:1)&&
      panel.Definition.secondaryUV.Length==panel.Definition.points.Length,"Wrong set stamp on "+id);
    }
    else Check(gems.Length==0&&panel.material==face.study.baselinePaint,"Unverified card decorations on "+data.cardName);
    foreach(var label in face.labels.Where(l=>l.text.gameObject.activeInHierarchy))
    {
     var text=label.text;
     if(label.role==NativeCardRole.Description)
     {
      Check(text.fontSharedMaterial==entry.rulesInk&&text.text==(data.description??"")&&!text.isTextOverflowing,"Description mismatch on "+data.cardName);
      if(text.text.Length==0)continue;
      string parsed=text.GetParsedText();
      Check(parsed==text.text.Replace("<b>","").Replace("</b>",""),"Visible rules changed on "+data.cardName);
      foreach(string ending in new[]{"this turn.","Freeze it.","Freeze them."})
       if(parsed.EndsWith(ending,StringComparison.Ordinal))
       {
        var glyphs=text.textInfo.characterInfo;
        Check(glyphs[parsed.Length-ending.Length].lineNumber==glyphs[parsed.Length-1].lineNumber,"Split ending on "+data.cardName);
       }
     }
     if(label.role==NativeCardRole.Attack||label.role==NativeCardRole.Health)
      Check(text.fontSharedMaterial==entry.statInk&&text.fontSize>=40&&!text.isTextOverflowing&&
       text.text==(label.role==NativeCardRole.Attack?data.attack:data.health).ToString(),"Stat mismatch on "+data.cardName);
    }
   }
  }
  Check(cards.SetEquals(db.ActiveCards)&&seen.Count==6,"Expected active collection and six verified set marks");
  for(int i=1;i<pages;i++){Click(front.previousButton);await Frame();await Frame();}
 }

 static async Task CheckFilters(FrontEndController front,NativeCollectionPresentation native)
 {
  Button Control(string name)=>front.deckScreen.transform.Find(name).GetComponent<Button>();
  DeckCollectionEntry[] Cards()=>front.collectionGrid.GetComponentsInChildren<DeckCollectionEntry>();
  async Task Settle(){await Frame();await Frame();}
  var db=UnityEngine.Object.FindAnyObjectByType<EffectTester>().Database;
  int Expected(CardClass hero)=>db.ActiveCards.Count(c=>db.PrintFor(c).cardClass==hero);
  var field=front.deckScreen.GetComponentInChildren<TMPro.TMP_InputField>();
  Check(field!=null&&field.text==""&&front.ResultCount==db.ActiveCards.Count,"Collection did not open unfiltered");
  foreach(var name in new[]{"Death Knight","Demon Hunter","Druid","Hunter","Mage","Paladin","Priest","Rogue","Shaman","Warlock","Warrior","Neutral"})
   Hit(Control("Class "+name));
  foreach(var cost in new[]{"0","1","2","3","4","5","6","7+"})Hit(Control("Mana "+cost));
  var hits=new List<RaycastResult>();
  EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=field.transform.position},hits);
  Check(hits.Count>0&&hits[0].gameObject.GetComponentInParent<TMPro.TMP_InputField>()==field,"Search covered");
  Click(front.nextButton);await Settle();
  Click(Control("Class Mage"));await Settle();
  Check(front.ResultCount==Expected(CardClass.Mage)&&Cards().Length==Math.Min(8,front.ResultCount)&&!front.previousButton.interactable&&front.nextButton.interactable==(front.ResultCount>8),"Class did not reset pagination");
  Check(native.LiveContent.GetComponentsInChildren<TMPro.TMP_Text>().Any(t=>t.text=="Mage"),"Mage heading missing");
  Check(front.ResultCount==10&&Cards().Length==8,"Wrong first Mage page");
  var magePage=Cards().Select(e=>e.view.Card.Data).ToArray();
  Click(front.nextButton);await Settle();
  Check(Cards().Length==2&&!front.nextButton.interactable&&
   magePage.Concat(Cards().Select(e=>e.view.Card.Data)).Distinct().Count()==10,"Missing or duplicated second Mage page");
  foreach(string id in new[]{"CS2_026","CS2_023","EX1_277"})
  {
   var spell=db.BySourceId(id);
   Click(Control("Mana "+spell.manaCost));await Settle();
   field.text=spell.cardName;await Settle();
   Check(front.ResultCount==1&&Cards().Single().view.Card.Data==spell&&front.ManaFilter==spell.manaCost,
    "Mage spell search or mana filter "+id);
   Click(Control("Clear search"));await Settle();
   Click(Control("Mana "+spell.manaCost));await Settle();
  }
  Click(Control("Mana 2"));await Settle();
  Check(Cards().Length==2&&Cards().All(e=>e.view.Card.Data.manaCost==2),"Mage + cost intersection");
  field.text="  FREEZE it  ";await Settle();
  Check(Cards().Single().view.Card.Data.sourceCardId=="CS2_024","Rules text did not match");
  field.text="FrOsTbOlT";await Settle();
  Check(Cards().Single().view.Card.Data.sourceCardId=="CS2_024","Name search failed");
  Click(Cards().Single().view.button);await Settle();
  Check(front.Draft.Count==1&&Cards().Single().copies.text=="x1","Remaining copy count failed");
  Click(Control("Clear search"));await Settle();
  Check(field.text==""&&Cards().Length==2,"Search reset disturbed class or mana");
  Click(Control("Class Neutral"));await Settle();
  void CheckNeutralCost(int mana,params string[] expected)
  {
   var ids=Cards().Select(e=>e.view.Card.Data.sourceCardId).ToArray();
   Check(front.ManaFilter==mana&&ids.Length==expected.Length&&new HashSet<string>(ids).SetEquals(expected)&&
    front.ResultCount==expected.Length&&front.Draft.Count==1,"Neutral mana filter "+mana);
  }
  CheckNeutralCost(2,"CS2_120","CS2_121","CS2_172");
  Click(Control("Mana 4"));await Settle();
  CheckNeutralCost(4,"CS2_119","CS2_182","CS2_179","CS2_131");
  Click(Control("Mana 6"));await Settle();
  CheckNeutralCost(6,"CS2_200","CS2_213");
  Click(Control("Mana 1"));await Settle();
  CheckNeutralCost(1,"EX1_405","CS2_168");
  Click(Control("Mana 5"));await Settle();
  CheckNeutralCost(5,"CS1_069");
  Click(Control("Mana 5"));await Settle();
  field.text="Charge";await Settle();
  CheckNeutralCost(-1,"CS2_124","CS2_131","CS2_213");
  Click(Control("Clear search"));await Settle();
  Click(Control("Mana 2"));await Settle();
  Click(Control("Class Warrior"));await Settle();
  Check(front.ResultCount==0&&Cards().Length==0&&!front.previousButton.interactable&&!front.nextButton.interactable&&
   native.page.Find("NoMatchFound").gameObject.activeInHierarchy&&front.Draft.Count==1,"Empty state or draft failed");
  Click(Control("Class Neutral"));await Settle();
  Click(Control("Mana 2"));await Settle();
  Check(front.ResultCount==Expected(CardClass.Neutral)&&Cards().Length==Math.Min(8,front.ResultCount)&&!native.page.Find("NoMatchFound").gameObject.activeInHierarchy,"Neutral cards not restored");
  Click(Control("Class Neutral"));await Settle();
  Click(Control("Mana 7+"));await Settle();
  Check(Cards().Length==2&&Cards().All(e=>e.view.Card.Data.manaCost>=7),"7+ filter failed");
  Click(Control("Mana 7+"));await Settle();
  Click(front.clearButton);await Settle();
  Check(front.Draft.Count==0&&front.ResultCount==db.ActiveCards.Count&&Cards().Length==8,"Clearing draft after filtering failed");
 }
 static async Task CheckBrowser(FrontEndController front,NativeCollectionPresentation native)
 {
  async Task Settle(){await Frame();await Frame();}
  Button Tile(int i)=>front.selectedList.GetChild(i).GetComponent<Button>();
  var bounds=native.bindings.Single(b=>b.target==front.selectedScroll.transform).source;
  var track=bounds.parent.parent.Find("ScrollBar");
  var shadow=bounds.parent.parent.parent.Find("DeckTrayInnerShadow").GetComponent<Renderer>();
  void Browser()
  {
   Check(front.BrowsingDecks&&front.Draft.Count==0&&!front.saveButton.interactable&&
    !front.clearButton.interactable&&!front.SaveDeck(),"Browsing must never save or clear a deck");
   bool scrollable=front.DeckCount>=8;
   Check(track.gameObject.activeInHierarchy&&track.Find("ScrollBarSliderThumb").gameObject.activeSelf==scrollable&&
    Quaternion.Angle(track.localRotation,scrollable?Quaternion.identity:Quaternion.Euler(0,0,180))<.01f,"Wrong deck tray scroll face");
   Check(shadow.sharedMaterial.renderQueue>3000,"Deck frame drawn above its shadow");
   var live=native.LiveContent;
   var labels=live.GetComponentsInChildren<TMPro.TMP_Text>();
   foreach(var label in new[]{"My Decks","Decks",front.DeckCount+"/27","Clear Deck","Save Deck","Back"})
    Check(labels.Any(t=>t.text==label&&t.mesh.vertexCount>0&&!t.canvasRenderer.cull),"Missing browser label "+label);
   var scroll=live.GetComponentInChildren<ScrollRect>();
   Check(scroll.content.childCount==front.selectedList.childCount&&scroll.content.childCount>=9&&
    !scroll.GetComponentsInChildren<DeckListEntry>().Any(),"Missing slots or editor bars leaked through browser");
   for(int i=0;i<Math.Min(8,scroll.content.childCount);i++)
   {
    var row=scroll.content.GetChild(i);
    var parts=row.GetComponentsInChildren<NativeCollectionBar>();
    Check(parts.Length==(i<front.DeckCount?3:i==front.DeckCount?2:1)&&parts.All(b=>b.paint!=null&&
     b.uv.Length==b.points.Length&&b.triangles.Length>=6&&!b.canvasRenderer.cull),"Missing deck tile layer "+i);
    if(i>front.DeckCount)
    {
     Check(Tile(i)==null,"Empty slot has an action");
     var shader=parts[0].material.shader;
     Check(shader.name=="HearthClone/UI/Deck Slot Trim"&&shader.isSupported&&!ShaderUtil.ShaderHasError(shader)&&
      parts[0].paint.name=="decktraydoor_trim","Missing source slot trim or unsupported shader");
     continue;
    }
    var tile=Hit(Tile(i));
    var caption=row.GetComponentInChildren<TMPro.TMP_Text>();
    Check(!caption.isTextOverflowing&&caption.text==tile.name&&
     Vector2.Distance(native.sourceCamera.WorldToScreenPoint(row.position),tile.transform.position)<1,"Tile hit or text misaligned "+i);
   }
  }
  Browser();
  if(front.DeckCount>0)
  {
   Click(Tile(0));await Settle();
   Check(!front.BrowsingDecks&&front.Draft.Count==30&&front.saveButton.interactable,"Existing deck not editable");
   Click(front.clearButton);await Settle();
   Check(front.Draft.Count==0&&front.SavedDeck.Count==30,"Clear changed saved selection");
   Click(front.backButton);await Settle();Browser();
   Click(Tile(0));await Settle();
   Check(front.Draft.Count==30,"Unsaved clear survived Back");
   Click(front.backButton);await Settle();
  }
  if(front.DeckCount<FrontEndController.DeckLimit)
  {
   if(front.DeckCount>=8){front.selectedScroll.verticalNormalizedPosition=0;await Settle();}
   var create=Tile(front.DeckCount);
   Check(create.name=="New Deck","Missing New Deck action");
   Click(create);await Settle();
  }
  else
  {
   front.NewDeck();Check(front.BrowsingDecks,"Deck limit bypassed");
   Click(Tile(0));await Settle();Click(front.clearButton);await Settle();
  }
  Check(!front.BrowsingDecks&&front.Draft.Count==0,"Expected empty editor");
  Check(shadow.sharedMaterial.renderQueue<3000&&Quaternion.Angle(track.localRotation,Quaternion.identity)<.01f,
   "Browser shadow or blank track leaked into the editor");
 }
 static async Task<string> AtCurrentViewport()
 {
  Check(EditorApplication.isPlaying,"Play required");
  var game=UnityEngine.Object.FindAnyObjectByType<EffectTester>();var front=game.frontEnd;var menu=front.mainMenu.GetComponent<NativeMenuPresentation>();
  try
  {
   front.ShowMenu();await Until(()=>menu.InputReady,"Hub not ready");front.ChooseDeck();await Until(()=>front.deckScreen.activeInHierarchy,"Collection never opened");await Frame();await Frame();
   var native=front.deckScreen.GetComponent<NativeCollectionPresentation>();Check(native!=null&&native.sourceCamera.isActiveAndEnabled&&native.worldRoot.activeInHierarchy,"Original collection camera/root inactive");
   Check(!menu.menuRoot.activeInHierarchy&&!menu.menuCamera.isActiveAndEnabled&&!front.tableSurface.activeSelf,"Collection leaked hub or board");
   Check(native.worldRoot.GetComponentsInChildren<AudioListener>(true).Length==0,"Collection duplicated listener");
   var content=native.LiveContent;
   Check(content!=null&&content.activeInHierarchy&&front.deckScreen.GetComponent<CanvasGroup>().alpha==0,"Collection must draw only once");
   Check(native.worldRoot.GetComponentsInChildren<MonoBehaviour>(true).All(b=>b!=null&&(b is UnityEngine.Rendering.Universal.UniversalAdditionalCameraData||b.transform.IsChildOf(content.transform))),"Source client behaviour imported");
   Check(content.GetComponentsInChildren<Graphic>(true).All(g=>!g.raycastTarget)&&content.GetComponentsInChildren<Selectable>(true).All(b=>!b.enabled)&&content.GetComponentsInChildren<ScrollRect>(true).All(b=>!b.enabled),"World copy has active input");
   Check(content.GetComponentsInChildren<Canvas>().All(c=>c.renderMode==RenderMode.WorldSpace&&c.worldCamera==native.sourceCamera),"Preview escaped world depth");
   await CheckBrowser(front,native);content=native.LiveContent;
   foreach(var label in new[]{"Back","Clear Deck","Save Deck","Collection","My Deck",front.pageLabel.text})
    Check(content.GetComponentsInChildren<TMPro.TMP_Text>().Any(t=>t.text==label&&t.mesh.vertexCount>0&&!t.canvasRenderer.cull),"Missing live text "+label);
   Check(native.page.Find("BasePage")!=null&&native.worldRoot.GetComponentsInChildren<Transform>(true).Any(t=>t.name=="BookBack_mesh"),"Source book/page missing");
   Check(!front.collectionGrid.GetComponent<GridLayoutGroup>().enabled,"LayoutGroup clobbers source positions");
   front.clearButton.onClick.Invoke();await Frame();await Frame();
   bool HasHint()=>native.LiveContent.GetComponentsInChildren<TMPro.TMP_Text>().Any(t=>t.text=="Choose cards\nfor your deck");
   Check(HasHint(),"Empty tray instruction missing");
   var frame=native.LiveContent.transform.Find("Clear deck frame/Button");
   Check(frame!=null&&Vector2.Distance(native.sourceCamera.WorldToScreenPoint(frame.position),front.clearButton.transform.position)<1,"Clear artwork and button disagree");
   var entries=front.collectionGrid.GetComponentsInChildren<DeckCollectionEntry>();Check(entries.Length==8,"Source desktop page isn't 4x2");
   var world=native.LiveContent.GetComponentsInChildren<DeckCollectionEntry>();
   Check(world.Length==entries.Length,"Wrong live page size");
   for(int i=0;i<entries.Length;i++)
   {
    var e=entries[i];Hit(e.view.button);
    var p=native.sourceCamera.WorldToScreenPoint(world[i].transform.position);
    Check(Vector2.Distance(p,e.transform.position)<1&&e.view.Card.Data==world[i].view.Card.Data&&e.copies.text==world[i].copies.text,"Card input and artwork disagree at slot "+i);
   }
   Hit(front.nextButton);Hit(front.backButton);Hit(front.clearButton);Hit(front.saveButton);
   Click(entries[0].view.button);await Frame();await Frame();
   var row=front.selectedList.GetComponentsInChildren<DeckListEntry>().Single();Hit(row.button);
   Check(world[0]!=null && entries[0]!=null && world[0].copies.text=="x1" && entries[0].copies.text=="x1",
    "Single edit replaced the page or missed a remaining count");
   Click(entries[0].view.button);await Frame();await Frame();
   Check(row!=null&&row.quantity.text=="x2"&&!entries[0].view.button.interactable&&world[0].copies.text=="x0"&&
    native.LiveContent.GetComponentsInChildren<DeckListEntry>().Single().quantity.text=="x2",
    "Second copy replaced the input row or left stale projection");
   Click(row.button);await Frame();await Frame();
   Check(front.Draft.Count==1&&entries[0].view.button.interactable&&world[0].copies.text=="x1",
    "Removing a duplicate did not restore the original action");
   var visibleRow=native.LiveContent.GetComponentsInChildren<DeckListEntry>().Single();
   Check(!HasHint()&&visibleRow.cardName.mesh.vertexCount>0&&!visibleRow.cardName.canvasRenderer.cull,"Populated tray still empty or label hidden");
   Check(visibleRow.cardName.text==row.cardName.text&&Vector2.Distance(native.sourceCamera.WorldToScreenPoint(visibleRow.transform.position),row.transform.position)<1,"Deck row and input differ "+native.sourceCamera.WorldToScreenPoint(visibleRow.transform.position).ToString("F3")+" vs "+row.transform.position.ToString("F3")+" names "+visibleRow.cardName.text+" / "+row.cardName.text+" content "+native.LiveContent.GetComponentInChildren<ScrollRect>().content.anchoredPosition+" vs "+front.selectedScroll.content.anchoredPosition);
   Check(row.GetComponentsInChildren<NativeTargetPart>().Length==0,"Legacy row geometry overlaps original portrait");
   var bars=row.GetComponentsInChildren<NativeCollectionBar>();Check(bars.Length>0&&bars.All(b=>b.points.Length>0&&b.uv.Length==b.points.Length&&(b.paint!=null||b.artworkSource!=null&&b.artworkSource.sprite!=null)),"Original deck bar mesh/paint missing");
   Check(Mathf.Abs(row.GetComponent<LayoutElement>().preferredHeight-front.selectedScroll.viewport.rect.width*native.rowAspect)<.1f,"Deck row source aspect lost on viewport fit");
   Click(row.button);await Frame();Check(front.Draft.Count==0,"Projected row did not remove a copy");
   var first=front.collectionGrid.GetComponentsInChildren<DeckCollectionEntry>().First().view.Card.Data;
   Click(front.nextButton);await Frame();await Frame();Check(front.collectionGrid.GetComponentsInChildren<DeckCollectionEntry>().All(e=>e.view.Card.Data!=first),"Next arrow did not change page");
   Check(native.LiveContent.GetComponentsInChildren<TMPro.TMP_Text>().Any(t=>t.text==front.pageLabel.text&&t.text.StartsWith("Page 2 ")),"Page indicator failed to update");
   Hit(front.previousButton);Click(front.previousButton);await Frame();await Frame();Check(front.collectionGrid.GetComponentsInChildren<DeckCollectionEntry>().First().view.Card.Data==first,"Previous arrow did not restore page");
   Check(entries[0]!=null&&entries[0].gameObject.activeInHierarchy&&world[0]!=null&&world[0].gameObject.activeInHierarchy,
    "Returning to the previous page discarded cached cards");
   Click(entries[0].view.button);await Frame();await Frame();
   Check(front.Draft.Count==1&&world[0].copies.text=="x1","Reused input retained extra listeners or wrong card");
   Click(front.clearButton);await Frame();await Frame();
   await CheckCardDetails(front,native);
   await CheckFilters(front,native);
   // Fill past the viewport, scroll the original input, then remove the
   // bottom visible row. Scrolling must not rebuild the page or take input.
   foreach(var card in game.Database.ActiveCards)front.AddCard(card);
   await Frame();await Frame();
   var page=native.LiveContent;var scroll=front.selectedScroll;
   var inputs=front.selectedList.GetComponentsInChildren<DeckListEntry>();
   var copies=page.GetComponentsInChildren<DeckListEntry>();
   Check(inputs.Length==Math.Min(game.Database.ActiveCards.Count,DeckSelection.DeckSize)&&inputs.Select(r=>r.cardName.text).SequenceEqual(copies.Select(r=>r.cardName.text))&&
    copies.All(r=>!r.button.enabled&&r.GetComponentsInChildren<Graphic>(true).All(g=>!g.raycastTarget)),
    "Batch fill lost row order or introduced interactive copies");
   Check(scroll.content.rect.height>scroll.viewport.rect.height,"Fixture did not overflow tray");
   scroll.verticalNormalizedPosition=0;await Frame();await Frame();
   Check(native.LiveContent==page,"Scrolling rebuilt world content");
   var last=front.selectedList.GetComponentsInChildren<DeckListEntry>().Last();
   var visibleLast=page.GetComponentsInChildren<DeckListEntry>().Last();
   Check(Vector2.Distance(native.sourceCamera.WorldToScreenPoint(visibleLast.transform.position),last.transform.position)<1,"Scrolled rows and input differ "+native.sourceCamera.WorldToScreenPoint(visibleLast.transform.position).ToString("F3")+" vs "+last.transform.position.ToString("F3"));
   int before=front.Draft.Count;Click(last.button);await Frame();Check(front.Draft.Count==before-1,"Clicked scrolled row did not remove card");
   await Frame();
   Check(page.GetComponentsInChildren<DeckListEntry>().Length==before-1&&inputs[0]!=null&&copies[0]!=null,
    "Scrolled removal retained a row or replaced an unaffected row");
   Click(front.clearButton);await Frame();await Frame();Check(front.Draft.Count==0&&native.LiveContent.GetComponentsInChildren<DeckListEntry>().Length==0,"Clear retained live rows");
   Click(front.backButton);await Frame();await Frame();Check(front.BrowsingDecks,"Expected return to My Decks");
   Click(front.backButton);await Until(()=>menu.InputReady,"Source return did not settle");Check(!native.worldRoot.activeInHierarchy&&!native.sourceCamera.isActiveAndEnabled&&native.LiveContent==null,"Returned hub leaked collection camera/root");
   return "Deck browser tiles, labels, raycasts, editor return, draft cancellation, all active card details, six verified set and rarity markings, class, mana, search, empty state, remaining copies, draft isolation, source book/page/tray/bar geometry, 4x2 card projection, live label meshes, card/row/arrow/back/clear/save raycasts, scrolled row alignment and removal, source row aspect, page navigation, no client behaviours/listeners, camera lifecycle and unchanged saved-deck bytes passed at "+Screen.width+"x"+Screen.height;
  }
  finally{front.ShowMenu();}
 }
 public static async Task<string> Main()
 {
  const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance|BindingFlags.FlattenHierarchy;
  var window=Resources.FindObjectsOfTypeAll<EditorWindow>().First(w=>w.GetType().FullName=="UnityEditor.GameView");var selected=window.GetType().GetProperty("selectedSizeIndex",flags);int old=(int)selected.GetValue(window);
  var sizes=typeof(Editor).Assembly.GetType("UnityEditor.GameViewSizes");var group=sizes.GetMethod("GetGroup",flags).Invoke(sizes.GetProperty("instance",flags).GetValue(null),new[]{window.GetType().GetProperty("currentSizeGroupType",flags).GetValue(window)});var type=group.GetType();var added=new List<int>();var reports=new List<string>();
  try
  {
   foreach(var size in new[]{new Vector2Int(1240,700),new Vector2Int(1200,900)})
   {
    int count=(int)type.GetMethod("GetTotalCount",flags).Invoke(group,null),index=-1;
    for(int i=0;i<count;i++){var item=type.GetMethod("GetGameViewSize",flags).Invoke(group,new object[]{i});var t=item.GetType();if((int)t.GetProperty("width",flags).GetValue(item)==size.x&&(int)t.GetProperty("height",flags).GetValue(item)==size.y){index=i;break;}}
    if(index<0){index=count;var entry=Activator.CreateInstance(typeof(Editor).Assembly.GetType("UnityEditor.GameViewSize"),flags,null,new object[]{Enum.Parse(typeof(Editor).Assembly.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),size.x,size.y,"Temporary collection review"},null);type.GetMethod("AddCustomSize",flags).Invoke(group,new[]{entry});added.Add(index);}
    selected.SetValue(window,index);window.Repaint();await Until(()=>Screen.width==size.x&&Screen.height==size.y,"Collection viewport resize failed");await Frame();await Frame();
    var game=UnityEngine.Object.FindAnyObjectByType<EffectTester>();
    var preferences=new Dictionary<string,string>();
    var archive=new DeckArchive(game.Database,game.copiesPerCard,
        k=>preferences.TryGetValue(k,out var value)?value:null,(k,v)=>preferences[k]=v);
    Check(archive.Save(0,game.Database.ActiveCards.SelectMany(c=>new[]{c,c}).Take(DeckSelection.DeckSize).ToArray()),
        "Could not seed disposable collection slot");
    string bytes=preferences[DeckArchive.CurrentKey];
    await MatchReadiness.MenuReady(game.frontEnd);
    reports.Add(await game.frontEnd.VerifyWithDeckPreferences(preferences,_=>AtCurrentViewport()));
    Check(preferences.Count==1&&preferences[DeckArchive.CurrentKey]==bytes,"Collection navigation rewrote deck preferences");
   }
   return string.Join("; ",reports);
  }
  finally
  {
   selected.SetValue(window,old);foreach(int i in added.OrderByDescending(x=>x))type.GetMethod("RemoveCustomSize",flags).Invoke(group,new object[]{i});window.Repaint();
  }
 }

}
