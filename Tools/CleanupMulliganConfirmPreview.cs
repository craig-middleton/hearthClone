using System.Linq;
using TMPro;
using UnityEngine;
public static class CleanupMulliganConfirmPreview
{
 // Own authoring preview only: never touch the real button or font assets.
 public static string Main()
 {
  int count=0;
  foreach(var canvas in Resources.FindObjectsOfTypeAll<Canvas>().Where(c=>c.name=="Temporary active Confirm text canvas"&&
   (c.gameObject.hideFlags&HideFlags.DontSave)!=0&&c.GetComponentsInChildren<TMP_Text>(true).Any(t=>t.name=="Temporary Confirm source glyph generator")).ToArray())
  {Object.DestroyImmediate(canvas.gameObject);count++;}
  return "Removed "+count+" orphaned Confirm baking canvases; current match and real button untouched.";
 }
}
