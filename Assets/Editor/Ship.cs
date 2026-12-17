using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
public class RosterImport : AssetPostprocessor
{
    void OnPreprocessModel()
    {
        if (assetPath=="Assets/Resources/Karst.fbx") {
            var kit=(ModelImporter)assetImporter;
            kit.isReadable=true;
            kit.importAnimation=false;
            kit.materialImportMode=ModelImporterMaterialImportMode.None;
            return;
        }
        if (!assetPath.StartsWith("Assets/Roster/") && !assetPath.StartsWith("Assets/Highlands/"))
            return;
        var m = (ModelImporter)assetImporter;
        m.animationType = ModelImporterAnimationType.Legacy;
        m.importAnimation = true;
        if (new[] { "Commander", "Infantry", "Militia", "Engineer" }.Contains(Path.GetFileNameWithoutExtension(assetPath).Replace("Rain","")))
        {
            // Keep sub-centimetre movements of the eyelids, lips and fingertips.
            m.animationCompression = ModelImporterAnimationCompression.KeyframeReduction;
            m.animationPositionError = .01f;
            m.animationRotationError = .07f;
            m.animationScaleError = .02f;
        }
        m.importLights = false;
        m.importCameras = false;
        m.materialImportMode = ModelImporterMaterialImportMode.None;
        m.generateSecondaryUV = false;
        m.isReadable = false;
    }
}
public static class Ship
{
    public static void Build()
    {
        var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/River.asset");
        if (!pipeline)
        {
            var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer, "Assets/Forward.asset");
            pipeline = UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(pipeline, "Assets/River.asset");
        }
        pipeline.msaaSampleCount = 2;
        pipeline.shadowDistance = 25;
        pipeline.supportsHDR = false;
        pipeline.shadowCascadeCount = 1;
        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = pipeline;
        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        if (!File.Exists("Assets/Resources/Field.mat"))
            AssetDatabase.CreateAsset(mat, "Assets/Resources/Field.mat");
        new GameObject("Match").AddComponent<Game.Presentation.Commander>();
        EditorSceneManager.SaveScene(sc, "Assets/Delta.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Delta.unity", true) };
        PlayerSettings.companyName = "Delta";
        PlayerSettings.productName = "Lac Hong";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = false;
        PlayerSettings.stripEngineCode = false;
        PlayerSettings.WebGL.template = "APPLICATION:Default";
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Low);
        AssetDatabase.SaveAssets();
        Packs();
        // Private LAN WebGL loads the roster from the same HTTP origin as the player.
        // Restore the editor policy even if the build fails.
        var policy = PlayerSettings.insecureHttpOption;
        BuildReport report;
        try
        {
            PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed;
            report = BuildPipeline.BuildPlayer(new[] { "Assets/Delta.unity" }, "Build", BuildTarget.WebGL, BuildOptions.None);
        }
        finally
        {
            PlayerSettings.insecureHttpOption = policy;
        }
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception(report.summary.result.ToString());
        Debug.Log("SHIP_OK " + report.summary.totalSize);
    }
    public static void Packs()
    {
        // Record what Unity actually imported, independently of Blender's FBX checks.
        var rows=new System.Collections.Generic.List<string>();
        foreach(var path in Directory.GetFiles("Assets/Roster","*.fbx",SearchOption.AllDirectories).Concat(Directory.GetFiles("Assets/Highlands","Rain*.fbx")).OrderBy(p=>p))
        {
            var file=path.Replace('\\','/');
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(file);
            var tracks=AssetDatabase.LoadAllAssetsAtPath(file).OfType<AnimationClip>()
                .Where(c=>!c.name.StartsWith("__preview__")).Select(c=>c.name.Split('|').Last()).OrderBy(c=>c);
            var anchors=prefab.GetComponentsInChildren<Transform>(true)
                .Where(t=>t.name.EndsWith("Fx") || t.name.StartsWith("Vapor")).Select(t=>t.name);
            rows.Add(file+";"+string.Join(",",tracks)+";"+string.Join(",",anchors)+";"+
                prefab.GetComponentsInChildren<Renderer>(true).Length);
        }
        Directory.CreateDirectory("QA/world");
        File.WriteAllLines("QA/world/unity.csv", rows.Where(s=>s.StartsWith("Assets/Roster/")));
        Directory.CreateDirectory("QA/VN13");
        File.WriteAllLines("QA/VN13/unity.csv", rows.Where(s=>s.StartsWith("Assets/Highlands/")));
        Directory.CreateDirectory("Build/Packs");
        var packs = Directory.GetDirectories("Assets/Roster").Select(d => new AssetBundleBuild
        {
            assetBundleName = Path.GetFileName(d) + ".bundle",
            assetNames = Directory.GetFiles(d, "*.fbx").Concat(Path.GetFileName(d)=="vietnam" ? Directory.GetFiles("Assets/Highlands","Rain*.fbx") : Directory.GetFiles(d,"Livery.png")).Select(p => p.Replace('\\', '/')).ToArray()
        }).ToArray();
        if (packs.Length != 11 || packs.Any(p => p.assetNames.Length != (p.assetBundleName=="vietnam.bundle" ? 22 : 12)))
            throw new Exception("Roster incomplete");
        if (!BuildPipeline.BuildAssetBundles("Build/Packs", packs, BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.WebGL))
            throw new Exception("Packs");
        Debug.Log("PACKS_OK");
    }
}
