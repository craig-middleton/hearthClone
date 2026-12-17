using System;using System.Reflection;using System.Linq;using System.Collections.Generic;using System.Threading.Tasks;
using HearthstoneClone.UI;using UnityEngine;using UnityEngine.EventSystems;using UnityEngine.UI;using UnityEditor;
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
 static async Task<string> AtCurrentViewport()
 {
  Check(EditorApplication.isPlaying,"Play required");const string key="HearthClone.SelectedDeck.v1";bool had=PlayerPrefs.HasKey(key);string bytes=PlayerPrefs.GetString(key,"");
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
   foreach(var label in new[]{"Back","Clear","Save Deck","Collection","My Deck",front.pageLabel.text})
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
   // Fill past the viewport, scroll the original input, then remove the
   // bottom visible row. Scrolling must not rebuild the page or take input.
   foreach(var card in game.cardPool)front.AddCard(card);
   await Frame();await Frame();
   var page=native.LiveContent;var scroll=front.selectedScroll;
   Check(scroll.content.rect.height>scroll.viewport.rect.height,"Fixture did not overflow tray");
   scroll.verticalNormalizedPosition=0;await Frame();await Frame();
   Check(native.LiveContent==page,"Scrolling rebuilt world content");
   var last=front.selectedList.GetComponentsInChildren<DeckListEntry>().Last();
   var visibleLast=page.GetComponentsInChildren<DeckListEntry>().Last();
   Check(Vector2.Distance(native.sourceCamera.WorldToScreenPoint(visibleLast.transform.position),last.transform.position)<1,"Scrolled rows and input differ "+native.sourceCamera.WorldToScreenPoint(visibleLast.transform.position).ToString("F3")+" vs "+last.transform.position.ToString("F3"));
   int before=front.Draft.Count;Click(last.button);await Frame();Check(front.Draft.Count==before-1,"Clicked scrolled row did not remove card");
   Click(front.clearButton);await Frame();await Frame();Check(front.Draft.Count==0&&native.LiveContent.GetComponentsInChildren<DeckListEntry>().Length==0,"Clear retained live rows");
   Click(front.backButton);await Until(()=>menu.InputReady,"Source return did not settle");Check(!native.worldRoot.activeInHierarchy&&!native.sourceCamera.isActiveAndEnabled&&native.LiveContent==null,"Returned hub leaked collection camera/root");
   Check(PlayerPrefs.HasKey(key)==had&&PlayerPrefs.GetString(key,"")==bytes,"Collection navigation rewrote saved deck");
   return "Source book/page/tray/bar geometry, 4x2 card projection, live label meshes, card/row/arrow/back/clear/save raycasts, scrolled row alignment and removal, source row aspect, page navigation, no client behaviours/listeners, camera lifecycle and unchanged saved-deck bytes passed at "+Screen.width+"x"+Screen.height;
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
    reports.Add(await AtCurrentViewport());
   }
   return string.Join("; ",reports);
  }
  finally
  {
   selected.SetValue(window,old);foreach(int i in added.OrderByDescending(x=>x))type.GetMethod("RemoveCustomSize",flags).Invoke(group,new object[]{i});window.Repaint();
  }
 }

}
