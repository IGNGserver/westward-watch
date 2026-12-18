using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Westward
{
    internal sealed class PixelArt : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Resources/")) return;
            var texture = (TextureImporter)assetImporter;
            texture.textureType = TextureImporterType.Default;
            texture.npotScale = TextureImporterNPOTScale.None;
            texture.maxTextureSize = 2048;
            texture.mipmapEnabled = false;
            texture.textureCompression = TextureImporterCompression.Uncompressed;
            texture.filterMode = FilterMode.Point;
        }
    }

    public static class WebBuild
    {
        public static void Build()
        {
            if (Application.unityVersion != "6000.0.65f1" ||
                EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL ||
                !BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
                throw new InvalidOperationException("Use Unity 6000.0.65f1 with Web Build Support.");

            const string entry = "Assets/Watch.unity";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var player = new GameObject("Watch", typeof(WatchPlayer));
            // Include the default sprite material in the build for pooled renderers.
            player.AddComponent<SpriteRenderer>().enabled = false;
            if (!EditorSceneManager.SaveScene(scene, entry))
                throw new InvalidOperationException("Cannot create entry scene.");

            PlayerSettings.productName = "Westward Watch";
            PlayerSettings.companyName = "IGNGserver";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.threadsSupport = false;
            PlayerSettings.runInBackground = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                target = BuildTarget.WebGL, scenes = new[] { entry },
                locationPathName = Environment.GetEnvironmentVariable("WATCH_OUTPUT"),
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Web build failed: " + report.summary.result);
        }
    }
}
