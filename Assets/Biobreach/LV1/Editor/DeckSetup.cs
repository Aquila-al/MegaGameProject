using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
using System.IO.Compression;
using System.Linq;
namespace Biobreach.LV1.EditorTools
{
    public static class DeckSetup
    {
        const string Dir="Assets/Biobreach/LV1/Resources/BBDeck";
        static T Load<T>(string tail) where T:UnityEngine.Object
        {
            var path=AssetDatabase.GetAllAssetPaths().FirstOrDefault(s=>s.EndsWith(tail));
            var obj=path==null ? null : AssetDatabase.LoadAssetAtPath<T>(path);
            if(!obj)throw new System.Exception("Missing asset (check Git LFS): "+tail);
            return obj;
        }
        [MenuItem("BIOBREACH/LV1/Install Deck")]
        public static void Install()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            var map=UnityEngine.Object.FindObjectOfType<LevelInstaller>();
            if(!map){Debug.LogError("Open LV1.unity first");return;}
            var path=EditorUtility.OpenFilePanel("CraftPixel - Free SciFi Command UI ZIP","","zip");
            if(string.IsNullOrEmpty(path))return;
            var guns=new[]{"b","d","i"}.Select(k=>Load<GameObject>("/FBX format/blaster-"+k+".fbx")).ToArray();
            var atlas=Load<Texture2D>("/kenney_blaster-kit_2.1/Models/FBX format/Textures/colormap.png");
            var crate=Load<GameObject>("/FBX (Unity)/Prop_Crate.fbx");
            var paint=Load<Texture2D>("/Textures/T_Props_Crates_BaseColor.png");
            Directory.CreateDirectory(Dir);
            File.WriteAllText(Dir+"/.gitignore","*.asset\n*.asset.meta\n");
            AssetDatabase.Refresh();
            using(var file=File.OpenRead(path))
            using(var zip=new ZipArchive(file,ZipArchiveMode.Read))
            foreach(string k in new[]{"04","06","07","08","09"})
            {
                var item=zip.Entries.First(e=>e.FullName.Contains("png_components_2x/"+k+"_"));
                string dest=Dir+"/Icon"+k+".asset";
                var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(dest);
                bool create=!tex;
                if(create)tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
                using(var stream=item.Open())
                using(var tmp=new MemoryStream())
                {
                    stream.CopyTo(tmp);
                    if(!tex.LoadImage(tmp.ToArray()))throw new IOException(item.Name);
                }
                if(create)AssetDatabase.CreateAsset(tex,dest);
                EditorUtility.SetDirty(tex);
            }
            Undo.RecordObject(map,"LV1 deck");
            map.blaster=guns;map.atlas=atlas;map.crate=crate;map.crateAtlas=paint;
            EditorUtility.SetDirty(map);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(map.gameObject.scene);
            Debug.Log("Deck installed. Save LV1 with Ctrl+S.");
        }
    }
}
