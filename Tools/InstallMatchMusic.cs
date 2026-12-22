using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using HearthstoneClone.UI;
public static class InstallMatchMusic
{
 public static string Main()
 {
  HearthSceneAuthoring.Require();
  var e=UnityEngine.Object.FindAnyObjectByType<EffectTester>();
  if(e==null || e.musicSource==null || e.musicTracks==null)throw new InvalidOperationException("Missing music bindings");
  var paths=Directory.GetFiles("Assets/_Project/Audio/MatchMusic","*.ogg").OrderBy(p=>p).ToArray();
  var clips=paths.Select(path=>AssetDatabase.LoadAssetAtPath<AudioClip>(path)).ToArray();
  if(paths.Length!=10 || clips.Any(clip=>clip==null) || clips.Distinct().Count()!=10 ||
     paths.Any(path=>AssetImporter.GetAtPath(path) is not AudioImporter))
   throw new InvalidDataException("Expected ten distinct imported music tracks");
  var imported=new System.Collections.Generic.List<AudioClip>();
  foreach(var path in paths)
  {
   var importer=(AudioImporter)AssetImporter.GetAtPath(path);var settings=importer.defaultSampleSettings;
   settings.loadType=AudioClipLoadType.Streaming;settings.compressionFormat=AudioCompressionFormat.Vorbis;settings.quality=.8f;
   importer.defaultSampleSettings=settings;importer.SaveAndReimport();
   var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(path);if(clip==null)throw new Exception("Music import failed: "+path);
   imported.Add(clip);
  }
  e.musicTracks.Clear();e.musicTracks.AddRange(imported);
  e.musicSource.playOnAwake=false;e.musicSource.loop=true;e.musicSource.spatialBlend=0;
  EditorUtility.SetDirty(e);EditorUtility.SetDirty(e.musicSource);
  foreach(var component in e.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Component>(true)))
   if(component!=null&&PrefabUtility.IsPartOfPrefabInstance(component))PrefabUtility.RecordPrefabInstancePropertyModifications(component);
  EditorSceneManager.MarkSceneDirty(e.gameObject.scene);HearthSceneAuthoring.Save(e.gameObject.scene);
  return "Installed ten native-source music tracks as streaming Vorbis assets";
 }
}
