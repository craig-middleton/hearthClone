using System;
using System.IO;
using HearthstoneClone.UI;
using HearthstoneClone.Cards;
using TMPro;
using UnityEditor;
using UnityEngine;
public static class RefreshNativeCardNames
{
    public static string Main()
    {
        if(EditorApplication.isPlaying)throw new Exception("Edit mode required");
        var library=AssetDatabase.LoadAssetAtPath<NativeCardLibrary>("Assets/_Project/Art/NativeCards/NativeCards.asset");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/RecoveredInterface/Proof/Belwe.asset");
        foreach(var item in library.names)
        {
            string path=AssetDatabase.GetAssetPath(item.texture);
            if(item.card==null||string.IsNullOrEmpty(path))throw new Exception("Unbound source name");
            item.texture=PrototypeCardTypographyBaker.Bake(item.card,item.card.cardType==CardType.Spell,path);
        }
        var root=PrefabUtility.LoadPrefabContents("Assets/_Project/Prefabs/HearthstoneTable/TableCard.prefab");
        try
        {
            var face=root.GetComponent<NativeCardFace>();
            foreach(var label in face.labels)
            {
                if(label.role!=NativeCardRole.Description||!label.text.transform.IsChildOf(face.spellFace.transform))continue;
                var rect=label.text.rectTransform;
                if(Mathf.Abs(rect.sizeDelta.x-112.812f)<.2f)
                {
                    // Recover unused upper parchment space, leaving the lower
                    // edge and separate school label untouched. Idempotent.
                    rect.anchoredPosition+=Vector2.up*4;rect.sizeDelta+=new Vector2(6,8);
                }
            }
            PrefabUtility.SaveAsPrefabAsset(root,"Assets/_Project/Prefabs/HearthstoneTable/TableCard.prefab");
        }
        finally{PrefabUtility.UnloadPrefabContents(root);}
        EditorUtility.SetDirty(library);AssetDatabase.SaveAssets();
        return "Rebaked "+library.names.Length+" original Belwe titles with proportion-preserving source fit and outline; source mesh/UVs unchanged.";
    }
}
