#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Starlight.Editor
{
    public static class AdventureChecks
    {
        const string Folder="Assets/JANBAdvanced/Scenes/";
        static readonly string[] Names={"JANB_MainMenu","JANB_Adv_Level1_VisualEdit","JANB_Adv_Level2","JANB_Adv_Level3_VisualEdit","JANB_Adv_Level4","JANB_Ending"};
        static string[] Paths => Names.Select(n=>Folder+n+".unity").ToArray();

        [MenuItem("Tools/Starlight/Repair Adventure Scene List")]
        public static void RepairSceneList()
        {
            var paths=Paths;
            foreach(var path in paths)
                if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(path))
                    throw new InvalidOperationException("Missing scene: "+path);
            var others=EditorBuildSettings.scenes.Where(scene=>!paths.Contains(scene.path));
            EditorBuildSettings.scenes=paths.Select(path=>new EditorBuildSettingsScene(path,true))
                .Concat(others).ToArray();
            Debug.Log("Starlight: enabled six adventure scenes in the active scene list.");
        }

        [MenuItem("Tools/Starlight/Open Main Menu")]
        public static void Open()
        {
            if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Paths[0]);
        }

        [MenuItem("Tools/Starlight/Use Selected Map Visuals")]
        public static void UseSelectedMap()
        {
            var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var selected=Selection.activeGameObject;
            var roots=scene.GetRootGameObjects();
            var original=roots.FirstOrDefault(g=>g.name=="Environment" && g.GetComponentInChildren<DistrictLayout>(true));
            if(!original || !selected || selected.scene!=scene || selected.transform.parent ||
                selected==original || !selected.activeSelf || !selected.GetComponentInChildren<Renderer>() ||
                selected.GetComponentInChildren<Camera>(true) || selected.GetComponentInChildren<Journey>(true) ||
                selected.GetComponentInChildren<Landmark>(true) || selected.GetComponentInChildren<Collider>(true) ||
                selected.GetComponentInChildren<Light>(true))
            {
                EditorUtility.DisplayDialog("Map visuals","Select a separate active root model in an adventure level. Use a visual-only model with no colliders, cameras, lights or gameplay scripts.","OK");
                return;
            }
            if(roots.Any(g=>g.GetComponentInChildren<MapVisualOverride>(true)))
            {
                EditorUtility.DisplayDialog("Map visuals","Remove the previous Map Visual Override component before choosing a different model.","OK");
                return;
            }
            var replacement=Undo.AddComponent<MapVisualOverride>(selected);
            Undo.RecordObject(replacement,"Bind map visuals");
            replacement.Bind(original.transform);
            PrefabUtility.RecordPrefabInstancePropertyModifications(replacement);
            EditorSceneManager.MarkSceneDirty(scene);
        }

        [MenuItem("Tools/Starlight/Align District Models")]
        public static void AlignModels()
        {
            var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var layout=scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<DistrictLayout>(true)).SingleOrDefault();
            if(!layout) { Debug.LogWarning("Open a JANB_Adv_Level scene first."); return; }
            foreach(Transform room in layout.transform)
                foreach(Transform slot in room)
                {
                    var pivot=slot.Find("Model pivot");
                    if(!pivot) continue;
                    Undo.RecordObject(pivot,"Align district models");
                    Require(DistrictLayout.Fit(pivot),room.name+" / "+slot.name);
                }
            EditorSceneManager.MarkSceneDirty(scene);
        }

        static void ValidateDistrict(DistrictLayout district)
        {
            int count=0;
            foreach(Transform room in district.transform)
                foreach(Transform slot in room)
                {
                    string context=room.name+" / "+slot.name;
                    var pivot=slot.Find("Model pivot");
                    Require(pivot && pivot.childCount==1,context+" FBX");
                    Require(DistrictLayout.Fit(pivot),context+" mesh bounds");
                    var renderers=pivot.GetComponentsInChildren<Renderer>(true);
                    Require(renderers.Length>0 && renderers.All(r=>r.sharedMaterials.Length>0 &&
                        r.sharedMaterials.All(m=>m && m.shader && m.shader.name=="Universal Render Pipeline/Lit")),context+" URP");
                    foreach(var material in renderers.SelectMany(r=>r.sharedMaterials))
                        if(material.name.EndsWith("_colormap") || material.name.Contains("MI_Trim_"))
                            Require(material.GetTexture("_BaseMap"),context+" texture");
                    count++;
                }
            Require(count>0,"Missing district models");
            Debug.Log($"Starlight {district.gameObject.scene.name} checked {count} environment models");
        }

        [MenuItem("Tools/Starlight/Validate Adventure")]
        public static void Validate()
        {
            Require(EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).Take(6).SequenceEqual(Paths),"Build Profiles");
            Require(Resources.Load<TextAsset>("StarlightGlyphs"),"StarlightGlyphs");
            Require(Resources.Load<Texture2D>("Toybox/Storybook"),"Storybook");
            foreach(string id in new[]{"Heart","Star"})
            {
                var mesh=Resources.Load<GameObject>("Toybox/"+id)?.GetComponentInChildren<MeshFilter>(true)?.sharedMesh;
                Require(mesh && mesh.vertexCount>0 && mesh.bounds.size.magnitude>0,"FX mesh "+id);
            }
            var gate=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/JANBAdvanced/Prefabs/portal_animation_perfect_loop.prefab");
            var ring=gate?.GetComponentInChildren<MeshFilter>(true)?.sharedMesh;
            var effect=gate?.GetComponentInChildren<MeshRenderer>(true)?.sharedMaterial;
            var animationData=Resources.Load<TextAsset>("PortalLoop");
            Require(ring && ring.isReadable && animationData && animationData.bytes.Length==250*ring.vertexCount*3,"PortalLoop frames");
            Require(effect && effect.shader && effect.shader.name=="JANB/PortalLoop" && !ShaderUtil.ShaderHasError(effect.shader),"PortalLoop shader");
            var perZone=new[]{3,5,6};
            var expectedHealth=new[]{150,100,75};
            var expectedBoss=new[]{100,200,350};
            var expectedBuff=new[]{30,18,10};
            for(int i=0;i<3;i++)
            {
                var config=Resources.Load<DifficultyConfig>("Mode"+i);
                Require(config && Enumerable.Range(0,4).All(z=>config.Count(z)==perZone[i]) && config.robots==6*(i+1),"Mode"+i);
                Require(config.health==expectedHealth[i] && config.bossHealth==expectedBoss[i]
                    && Mathf.Approximately(config.buffSeconds,expectedBuff[i]),"HP or buff / Mode"+i);
            }
            for(int i=0;i<Paths.Length;i++)
            {
                var scene=EditorSceneManager.OpenPreviewScene(Paths[i]);
                try
                {
                    var nodes=scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<Transform>(true)).ToArray();
                    foreach(var t in nodes)
                    {
                        Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0,scene.name+" / "+t.name);
                        if(t.TryGetComponent<MeshFilter>(out var filter)) Require(filter.sharedMesh,t.name+" mesh");
                        if(t.TryGetComponent<MeshRenderer>(out var render))
                            Require(render.sharedMaterials.All(m=>m && m.shader && m.shader.name!="Hidden/InternalErrorShader"),t.name+" material");
                    }
                    if(i>=1 && i<=4)
                        ValidateDistrict(nodes.Select(t=>t.GetComponent<DistrictLayout>()).Single(x=>x));
                    var journey=nodes.Select(t=>t.GetComponent<Journey>()).Single(x=>x);
                    Require(journey.level==i && journey.projectile.GetComponent<Comet>() && journey.projectile.GetComponent<Rigidbody>(),"Comet / "+i);
                    var ball=journey.projectile;
                    var body=ball.GetComponent<Rigidbody>();
                    var shell=ball.GetComponent<Collider>();
                    Require(shell && shell.enabled && !shell.isTrigger && !body.isKinematic &&
                        !body.useGravity && body.detectCollisions && journey.shotSpeed>0,"Projectile physics / "+scene.name);
                    foreach(var part in ball.GetComponentsInChildren<Transform>(true))
                        Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(part.gameObject)==0,"Projectile / "+part.name);
                    Require(journey.starMaterial && journey.heartMaterial,"particle materials");
                    Require(nodes.Count(t=>t.GetComponent<Camera>() && t.CompareTag("MainCamera"))==1,"MainCamera");
                    Require(nodes.Count(t=>t.GetComponent<CharacterController>())==1,"Player");
                    var points=nodes.Select(t=>t.GetComponent<Landmark>()).Where(x=>x).ToDictionary(x=>x.key);
                    foreach(var point in points.Values)
                    {
                        var visual=point.transform.Find("Visual");
                        Require(visual && visual.GetComponentInChildren<Renderer>(true) && point.GetComponent<BoxCollider>(),point.key+" / Visual");
                    }
                    string[] layouts={"","Warm Home","Neon Arcade","Factory production","Candy court"};
                    if(i>=1 && i<=4)
                    {
                        string[] sites={"","Walnut Gallery","Plaza","Industry","Citadel"};
                        var site=nodes.Single(t=>t.name==sites[i]+(i==1?"":" district"));
                        Require(site.gameObject.activeSelf && site.GetComponentsInChildren<MeshRenderer>(true).Length>0,
                                scene.name+" missing vertical environment");
                        if(i==3) Require(nodes.Any(t=>t.name=="Loading apron") && nodes.Any(t=>t.name=="Harbour foundation"),"Street connection");
                        else if(i==1) Require(!points.Values.Any(p=>p.kind=="passage" && p.gameObject.activeSelf) &&
                            new[]{"Walnut tread slope","Pink Kitchen","Pink Bedroom","Crimson Studio"}.All(name=>nodes.Any(t=>t.name==name && t.gameObject.activeSelf)) && points["bottle"].transform.position.y<3 && points["baby"].transform.position.y>4,"Single house");
                        else Require(points.ContainsKey("inbound") && points.ContainsKey("outbound"),scene.name+" return route");
                        foreach(var passage in points.Values.Where(p=>p.kind=="passage"))
                        {
                            Require(passage.landing!=Vector3.zero && !string.IsNullOrWhiteSpace(passage.label),passage.key+" destination");
                            Require(string.IsNullOrEmpty(passage.lockFlag) || passage.lockFlag=="keys" || points.ContainsKey(passage.lockFlag),passage.key+" unlock");
                        }
                        if(i==2) Require(points["inbound"].lockFlag=="mallKey" && points["mallKey"].requires=="zone2","Mall access");
                        if(i==4) Require(nodes.Any(t=>t.name=="O_Complete_Stone_Tiled_Castle district") &&
                            points["throne"].requires=="seal" && points["crypt"].lockFlag=="keys","Crypt access");
                        var region=nodes.Single(t=>t.name==layouts[i]);
                        Require(region.gameObject.activeSelf==(i!=1) && region.GetComponentsInChildren<MeshRenderer>(true).Length>20,
                                scene.name+" demo geometry");
                        if(i>=3) Require(nodes.Any(t=>t.name=="Vault passage" && t.gameObject.activeSelf),scene.name+" passage");
                    }
                    if(i==1) Require(points["bottle"].requires=="" && points["baby"].requires=="bottle","Feeding sequence");
                    if(i==2)
                    {
                        Require(points.ContainsKey("sling"),"Training sling");
                        for(int zone=0;zone<4;zone++)
                            for(int slot=0;slot<perZone.Max();slot++)
                            {
                                string id="target"+zone+"_"+slot;
                                Require(points.TryGetValue(id,out var target) && target.kind=="target" &&
                                    target.zone==zone && target.slot==slot &&
                                    target.requires==(zone==0?"sling":"zone"+(zone-1)),id);
                            }
                    }
                    if(i==3) Require(points.Values.Count(x=>x.kind=="robot")==18 && points.ContainsKey("portal"),"Factory");
                    if(i==4) Require(points.ContainsKey("king") && points.ContainsKey("sling") && points.ContainsKey("restore"),"Castle");
                    Debug.Log($"Starlight {scene.name} checked {nodes.Length} transforms, {points.Count} landmarks");
                }
                finally { EditorSceneManager.ClosePreviewScene(scene); }
            }
            Debug.Log("Starlight: scene validation passed");
        }

        static void Require(bool ok,string context)
        {
            if(!ok) throw new InvalidOperationException("Starlight check failed: "+context);
        }

        [MenuItem("Tools/Starlight/Build Windows x64")]
        public static void BuildWindows()
        {
            Validate();
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64))
                throw new InvalidOperationException("Install Windows Build Support in Unity Hub first.");
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string destination=EditorUtility.SaveFilePanel("Windows x64", "", "JustANormalBaby", "exe");
            if(string.IsNullOrEmpty(destination)) return;
            var result=BuildPipeline.BuildPlayer(Paths,destination,BuildTarget.StandaloneWindows64,BuildOptions.CleanBuildCache);
            Require(result.summary.result==BuildResult.Succeeded,"Windows x64");
        }
    }
}
#endif
