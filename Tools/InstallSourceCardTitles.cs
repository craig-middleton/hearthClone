using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using HearthstoneClone.Cards;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
// Narrow title-only authoring. Original Belwe and shared actor typography settings;
// no card data, scene, name geometry/UV, art, library references or broad SaveAssets.
public static class InstallSourceCardTitles
{
 static string Hash(string path){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","").ToLowerInvariant();}
 public static object Main(bool install=false)
 {
  if(EditorApplication.isPlaying||EditorSceneManager.GetActiveScene().isDirty)throw new Exception("Clean Edit mode required");
  var library=AssetDatabase.LoadAssetAtPath<NativeCardLibrary>("Assets/_Project/Art/NativeCards/NativeCards.asset");
  const string preview="Assets/_Project/Art/NativeCardTitlePreview";
  Directory.CreateDirectory(preview);AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
  var result=library.names.Select((entry,index)=>
  {
   if(entry.card==null||entry.texture==null)throw new Exception("Unbound native title");
   string target=AssetDatabase.GetAssetPath(entry.texture);
   string path=preview+"/"+index.ToString("00")+"_"+entry.card.name+".png";
   string before=Hash(target);
   PrototypeCardTypographyBaker.Bake(entry.card,entry.card.cardType==CardType.Spell,path);
   var cpu=new Texture2D(2,2);cpu.LoadImage(File.ReadAllBytes(path));
   int border=0;var pixels=cpu.GetPixels32();
   for(int y=0;y<cpu.height;y++)for(int x=0;x<cpu.width;x++)
    if((x==0||y==0||x==cpu.width-1||y==cpu.height-1)&&pixels[y*cpu.width+x].a>8)border++;
   var record=new{name=entry.card.cardName,asset=target,preview=path,beforeSha256=before,afterSha256=Hash(path),width=cpu.width,height=cpu.height,borderInk=border};
   UnityEngine.Object.DestroyImmediate(cpu);return record;
  }).ToArray();
  var clipped=result.Where(t=>t.borderInk>0).ToArray();
  if(clipped.Length>0)throw new Exception("Title outline touches capture edge: "+string.Join(", ",clipped.Select(t=>t.name)));
  if(install)
  {
   foreach(var entry in result)
   {
    File.Copy(entry.preview,entry.asset,true);
    AssetDatabase.ImportAsset(entry.asset,ImportAssetOptions.ForceSynchronousImport);
   }
  }
  return new{install,count=result.Length,titles=result};
 }
}
