using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
// Editor preference repair only. No scene, player, graphics quality or log-filter changes.
public static class SetSafeGameViewResolution
{
 const BindingFlags B=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance|BindingFlags.FlattenHierarchy;
 public static async Task<object> Main()
 {
  var assembly=typeof(Editor).Assembly;var type=assembly.GetType("UnityEditor.GameView");
  var window=Resources.FindObjectsOfTypeAll<EditorWindow>().First(w=>type.IsInstanceOfType(w));
  var sizesType=assembly.GetType("UnityEditor.GameViewSizes");var sizes=sizesType.GetProperty("instance",B).GetValue(null);
  var group=sizesType.GetMethod("GetGroup",B).Invoke(sizes,new[]{type.GetProperty("currentSizeGroupType",B).GetValue(window)});
  int count=(int)group.GetType().GetMethod("GetTotalCount",B).Invoke(group,null),selected=-1;
  double budget=SystemInfo.graphicsMemorySize*.2/12*1024*1024;
  for(int i=0;i<count;i++)
  {
   var size=group.GetType().GetMethod("GetGameViewSize",B).Invoke(group,new object[]{i});var t=size.GetType();
   int width=(int)t.GetProperty("width",B).GetValue(size),height=(int)t.GetProperty("height",B).GetValue(size);
   if(width==1920&&height==1080&&(double)width*height<=budget){selected=i;break;}
  }
  if(selected<0)throw new Exception("FullHD is unavailable or exceeds this renderer's budget; choose a smaller fixed resolution");
  type.GetProperty("selectedSizeIndex",B).SetValue(window,selected);
  // Future temporary reference captures should restore this safe choice.
  if(SessionState.GetBool("HCRef.active",false))SessionState.SetInt("HCRef.old",selected);
  for(int i=0;i<30;i++){window.Repaint();await Task.Delay(20);}
  var target=type.GetProperty("targetRenderSize",B).GetValue(window);
  bool clamped=(bool)type.GetField("m_TargetClamped",B).GetValue(window);
  if(clamped)throw new Exception("GameView still reports a clamped target after FullHD selection");
  return new{selected,target=target.ToString(),clamped,SystemInfo.graphicsMemorySize,pixelBudget=budget,note="FullHD selected; no warning suppression or scene change"};
 }
}
