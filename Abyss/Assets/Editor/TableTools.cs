using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class TableTools {
 [MenuItem("Abyss/Create editable table")]
 public static void Create(){
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var root=new GameObject("Abyss",typeof(Camera),typeof(AudioListener),typeof(Sonar));
  var camera=root.GetComponent<Camera>();
  camera.clearFlags=CameraClearFlags.SolidColor;
  camera.backgroundColor=new Color32(4,13,26,255);
  camera.orthographic=true;camera.orthographicSize=350;
  camera.transform.position=new Vector3(210,-340,-10);
  foreach(var p in Reef.Layout()){
   var item=new GameObject(p.type.ToString()).AddComponent<Fixture>();
   item.kind=p.type;item.radius=p.radius;
   item.transform.position=new Vector3(p.a.X,-p.a.Y,0);
   var end=new GameObject("End").transform;
   end.parent=item.transform;end.position=new Vector3(p.b.X,-p.b.Y,0);
  }
  string path=AssetDatabase.GenerateUniqueAssetPath("Assets/Abyss.unity");
  EditorSceneManager.SaveScene(scene,path);
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
  PlayerSettings.defaultWebScreenWidth=1100;PlayerSettings.defaultWebScreenHeight=700;
  PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
 }
}
