// Unity 6 마이그레이션용 셰이더 기준 이미지 캡처/비교 도구.
// 2021에서 프로젝트 셰이더를 쓰는 모든 머티리얼을 고정 조건으로 렌더링해 EXR로 저장하고,
// Unity 6에서 같은 조건으로 다시 렌더링해 비교한다. 마이그레이션이 끝나면 삭제한다.
// 저장: images/<머티리얼 경로>.f32.gz (비교용 float 원본), .png (미리보기, 0~1로 잘림)
//
// 렌더 조건(머티리얼마다 4 x 3 = 12칸 아틀라스)
// - 열: 시간 t = 0.7 / 57.7 / 1000.5 (_Time, _TimeParameters, _SinTime, _CosTime 고정)
// - 행: 직교+CustomData / 직교 / 원근+CustomData / 직교+2D 라이트(USE_SHAPE_LIGHT_TYPE_0)
// - 메시: 20x20 양면 그리드, 기울어진 노멀, 정점 색, uv0.zw/uv1/uv2 = Custom Data
// - 패스: LightMode 기준 Universal2D → SRPDefaultUnlit(태그 없음) → UniversalForward → 0번
// - 카메라 환경 고정: 화면 색(_CameraOpaqueTexture, 2D는 _CameraSortingLayerTexture), 깊이(_CameraDepthTexture), 메인 라이트, 카메라 파라미터
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Migration
{
    public static class ShaderReferenceCapture
    {
        const string ReferenceRoot = "C:/GitHub/WinterSpring-Unity6-Reference";
        const int CellSize = 96;
        const int Cols = 3, Rows = 4;
        const float Tolerance = 2e-3f; // 상대 오차 (값이 1보다 크면 값 대비)

        static readonly float[] Times = { 0.7f, 57.7f, 1000.5f };
        static readonly Color Background = new Color(0.2f, 0.3f, 0.4f, 0.5f);
        static readonly string[] PassPriority = { "Universal2D", "SRPDefaultUnlit", "UniversalForward", "UniversalForwardOnly" };

        [MenuItem("Tools/Migration/Capture Shader References")]
        static void CaptureMenu() => Run(compare: false);

        [MenuItem("Tools/Migration/Compare With Shader References")]
        static void CompareMenu() => Run(compare: true);

        public static string Run(bool compare)
        {
            var dir = Path.Combine(ReferenceRoot, "images");
            Directory.CreateDirectory(dir);

            var targets = CollectMaterials();
            var report = new StringBuilder();
            var manifest = new StringBuilder("material\tshader\tshaderAsset\tpass\n");
            int compared = 0, failed = 0, missingRef = 0;
            var failures = new List<(float worst, string line)>();

            using (var ctx = new RenderContext())
            {
                try
                {
                    for (int i = 0; i < targets.Count; i++)
                    {
                        var mat = targets[i];
                        var matPath = AssetDatabase.GetAssetPath(mat);
                        if (EditorUtility.DisplayCancelableProgressBar(compare ? "Compare shader references" : "Capture shader references", matPath, (float)i / targets.Count))
                            break;

                        int pass = PickPass(mat.shader, out string passName);
                        var pixels = ctx.RenderAtlas(mat, pass);
                        var file = Path.Combine(dir, FileNameFor(matPath));
                        manifest.Append(matPath).Append('\t').Append(mat.shader.name).Append('\t')
                            .Append(AssetDatabase.GetAssetPath(mat.shader)).Append('\t').Append(passName).Append('\n');

                        if (!compare)
                        {
                            ctx.Save(pixels, file);
                            continue;
                        }

                        if (!File.Exists(file + ".f32.gz")) { missingRef++; report.AppendLine("NO-REF  " + matPath); continue; }
                        var reference = ctx.Load(file);
                        compared++;
                        if (!Diff(reference, pixels, out float worst, out int badPixels, out string where))
                        {
                            failed++;
                            failures.Add((worst, $"DIFF worst={worst:F4} badPixels={badPixels}/{pixels.Length} {where}  {matPath}  [{mat.shader.name}]"));
                            ctx.Save(pixels, Path.Combine(ReferenceRoot, "diff-" + Application.unityVersion, FileNameFor(matPath)));
                        }
                    }
                }
                finally { EditorUtility.ClearProgressBar(); }
            }

            var stamp = Application.unityVersion;
            File.WriteAllText(Path.Combine(ReferenceRoot, (compare ? "manifest-compare-" : "manifest-capture-") + stamp + ".tsv"), manifest.ToString());
            string summary;
            if (compare)
            {
                foreach (var f in failures.OrderByDescending(f => f.worst)) report.AppendLine(f.line);
                summary = $"[ShaderReference] Unity {stamp} compare: materials={targets.Count} compared={compared} differ={failed} noReference={missingRef}";
                File.WriteAllText(Path.Combine(ReferenceRoot, "compare-report-" + stamp + ".txt"), summary + "\n" + report);
            }
            else
            {
                summary = $"[ShaderReference] Unity {stamp} capture: materials={targets.Count} → {dir}";
            }
            Debug.Log(summary);
            return summary;
        }

        // 프로젝트에 들어 있는 셰이더(Assets/, embedded Spine 패키지)를 쓰는 머티리얼
        static List<Material> CollectMaterials()
        {
            var list = new List<Material>();
            foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith(".mat")) continue;
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null || mat.shader == null) continue;
                var shaderPath = AssetDatabase.GetAssetPath(mat.shader);
                bool projectShader = shaderPath.StartsWith("Assets/") || shaderPath.StartsWith("Packages/com.esotericsoftware");
                if (projectShader && !shaderPath.StartsWith("Assets/AmplifyShaderEditor/")) list.Add(mat);
            }
            list.Sort((a, b) => string.CompareOrdinal(AssetDatabase.GetAssetPath(a), AssetDatabase.GetAssetPath(b)));
            return list;
        }

        static int PickPass(Shader shader, out string name)
        {
            var lightMode = new ShaderTagId("LightMode");
            int count = shader.passCount;
            foreach (var wanted in PassPriority)
            {
                for (int p = 0; p < count; p++)
                {
                    var tag = shader.FindPassTagValue(p, lightMode).name;
                    if (string.IsNullOrEmpty(tag)) tag = "SRPDefaultUnlit";
                    if (tag == wanted) { name = wanted + "#" + p; return p; }
                }
            }
            name = "pass0";
            return 0;
        }

        static string FileNameFor(string assetPath)
        {
            var s = assetPath.Substring("Assets/".Length, assetPath.Length - "Assets/".Length - ".mat".Length).Replace('/', '~');
            foreach (var c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s;
        }

        static bool Diff(Color[] reference, Color[] now, out float worst, out int badPixels, out string where)
        {
            worst = 0; badPixels = 0; where = "";
            if (reference.Length != now.Length) { worst = 999; where = "size mismatch"; return false; }
            for (int p = 0; p < reference.Length; p++)
            {
                bool bad = false;
                for (int ch = 0; ch < 4; ch++)
                {
                    float a = reference[p][ch], b = now[p][ch];
                    float d = float.IsNaN(a) != float.IsNaN(b) ? 999f : Mathf.Abs(a - b) / Mathf.Max(1f, Mathf.Abs(a));
                    if (d > Tolerance) bad = true;
                    if (d > worst)
                    {
                        worst = d;
                        int x = p % (CellSize * Cols), y = p / (CellSize * Cols);
                        where = $"(t={Times[x / CellSize]} case={y / CellSize} ch={ch} ref={a:F4} now={b:F4})";
                    }
                }
                if (bad) badPixels++;
            }
            return badPixels == 0;
        }

        sealed class RenderContext : IDisposable
        {
            readonly Mesh meshCustom, meshPlain;
            readonly RenderTexture cell, atlas;
            readonly Texture2D readback;
            readonly Texture2D lightTex, sceneColorTex, sceneDepthTex;
            readonly Dictionary<int, Vector4> savedVectors = new Dictionary<int, Vector4>();
            readonly string[] vectorGlobals = { "_Time", "_TimeParameters", "_SinTime", "_CosTime", "unity_DeltaTime",
                "_ScreenParams", "_ScaledScreenParams", "_ProjectionParams", "_ZBufferParams", "unity_OrthoParams", "_WorldSpaceCameraPos",
                "_RTHandleScale", "_CameraOpaqueTexture_TexelSize", "_CameraDepthTexture_TexelSize", "_CameraSortingLayerTexture_TexelSize",
                "_MainLightPosition", "_MainLightColor", "_AdditionalLightsCount",
                "_RendererColor", "unity_SpriteColor", "unity_SpriteProps",
                "_ShapeLightBlendFactors0", "_ShapeLightMaskFilter0", "_ShapeLightInvertedFilter0" };
            readonly Dictionary<int, float> savedFloats = new Dictionary<int, float>();
            readonly string[] floatGlobals = { "_HDREmulationScale", "_UseSceneLighting" };
            readonly Dictionary<int, Texture> savedTextures = new Dictionary<int, Texture>();
            readonly string[] textureGlobals = { "_CameraOpaqueTexture", "_CameraDepthTexture", "_CameraSortingLayerTexture", "_ShapeLightTexture0" };

            public RenderContext()
            {
                meshCustom = BuildMesh(new Vector4(0.25f, 0.1f, 0, 0));
                meshPlain = BuildMesh(Vector4.zero);
                cell = new RenderTexture(CellSize, CellSize, 24, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
                atlas = new RenderTexture(CellSize * Cols, CellSize * Rows, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
                cell.Create(); atlas.Create();
                readback = new Texture2D(atlas.width, atlas.height, TextureFormat.RGBAFloat, false, true);

                // 2D 라이트 텍스처 대용: 좌우로 색이 바뀌는 그라데이션
                lightTex = new Texture2D(32, 32, TextureFormat.RGBAFloat, false, true) { wrapMode = TextureWrapMode.Clamp };
                var px = new Color[32 * 32];
                for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
                    px[y * 32 + x] = new Color(0.3f + x / 31f, 0.6f, 1.2f - y / 31f, 1f);
                lightTex.SetPixels(px); lightTex.Apply();

                // 화면 색(_CameraOpaqueTexture) 대용: 체커 + 그라데이션 (왜곡 셰이더가 UV를 흔들면 결과가 달라지도록)
                sceneColorTex = new Texture2D(32, 32, TextureFormat.RGBAFloat, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
                {
                    float checker = ((x / 4 + y / 4) & 1) == 0 ? 0.25f : 0f;
                    px[y * 32 + x] = new Color(0.2f + x / 40f + checker, 0.5f - y / 80f, 0.3f + checker, 1f);
                }
                sceneColorTex.SetPixels(px); sceneColorTex.Apply();

                // 깊이(_CameraDepthTexture) 대용: 비선형 깊이 0.2~0.8 그라데이션
                sceneDepthTex = new Texture2D(32, 32, TextureFormat.RFloat, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point };
                for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
                    px[y * 32 + x] = new Color(0.2f + 0.6f * (x + y) / 62f, 0, 0, 1);
                sceneDepthTex.SetPixels(px); sceneDepthTex.Apply();

                foreach (var n in vectorGlobals) savedVectors[Shader.PropertyToID(n)] = Shader.GetGlobalVector(n);
                foreach (var n in floatGlobals) savedFloats[Shader.PropertyToID(n)] = Shader.GetGlobalFloat(n);
                foreach (var n in textureGlobals) savedTextures[Shader.PropertyToID(n)] = Shader.GetGlobalTexture(n);
            }

            static Mesh BuildMesh(Vector4 custom)
            {
                const int N = 20;
                var verts = new List<Vector3>(); var norms = new List<Vector3>(); var tans = new List<Vector4>();
                var cols = new List<Color>(); var uv0 = new List<Vector4>(); var uv1 = new List<Vector4>(); var uv2 = new List<Vector4>();
                var tris = new List<int>();
                var n = new Vector3(0.3f, 0.4f, -0.866f).normalized;
                for (int y = 0; y <= N; y++) for (int x = 0; x <= N; x++)
                {
                    float u = (float)x / N, v = (float)y / N;
                    verts.Add(new Vector3(u * 2 - 1, v * 2 - 1, 0));
                    norms.Add(n); tans.Add(new Vector4(1, 0, 0, 1));
                    cols.Add(new Color(1f, 0.8f, 0.6f, 0.9f));
                    uv0.Add(new Vector4(u, v, custom.x, custom.y));
                    uv1.Add(new Vector4(u * 0.5f, v * 0.5f, custom.x * 1.2f, custom.y * 3f));
                    uv2.Add(new Vector4(0.2f, 0.4f, 0.6f, 0.8f));
                }
                for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
                {
                    int i = y * (N + 1) + x;
                    tris.AddRange(new[] { i, i + N + 1, i + 1, i + 1, i + N + 1, i + N + 2 });
                    tris.AddRange(new[] { i, i + 1, i + N + 1, i + 1, i + N + 2, i + N + 1 });
                }
                var m = new Mesh();
                m.SetVertices(verts); m.SetNormals(norms); m.SetTangents(tans); m.SetColors(cols);
                m.SetUVs(0, uv0); m.SetUVs(1, uv1); m.SetUVs(2, uv2); m.SetTriangles(tris, 0);
                return m;
            }

            public Color[] RenderAtlas(Material mat, int pass)
            {
                var view = Matrix4x4.Translate(new Vector3(0, 0, -3));
                var ortho = Matrix4x4.Ortho(-1.3f, 1.3f, -1.3f, 1.3f, 0.1f, 10f);
                var persp = Matrix4x4.Perspective(50f, 1f, 0.1f, 10f);

                for (int col = 0; col < Cols; col++)
                {
                    SetTime(Times[col]);
                    for (int row = 0; row < Rows; row++)
                    {
                        Mesh mesh = row == 1 ? meshPlain : meshCustom;
                        Matrix4x4 proj = row == 2 ? persp : ortho;
                        bool light = row == 3;

                        var cmd = new CommandBuffer { name = "ShaderReferenceCapture" };
                        if (light) cmd.EnableShaderKeyword("USE_SHAPE_LIGHT_TYPE_0"); else cmd.DisableShaderKeyword("USE_SHAPE_LIGHT_TYPE_0");
                        cmd.SetRenderTarget(cell);
                        cmd.ClearRenderTarget(true, true, Background);
                        cmd.SetViewProjectionMatrices(view, proj);
                        var screen = new Vector4(CellSize, CellSize, 1f + 1f / CellSize, 1f + 1f / CellSize);
                        cmd.SetGlobalVector("_ScreenParams", screen);
                        cmd.SetGlobalVector("_ScaledScreenParams", screen);
                        cmd.SetGlobalVector("_ProjectionParams", new Vector4(1f, 0.1f, 10f, 0.1f));
                        cmd.SetGlobalVector("_ZBufferParams", new Vector4(99f, 1f, 9.9f, 0.1f));
                        cmd.SetGlobalVector("unity_OrthoParams", row == 2 ? Vector4.zero : new Vector4(1.3f, 1.3f, 0f, 1f));
                        cmd.SetGlobalVector("_WorldSpaceCameraPos", new Vector4(0, 0, -3, 0));
                        cmd.SetGlobalVector("_RTHandleScale", Vector4.one);
                        // 카메라 텍스처와 메인 라이트 (실제 렌더링에서는 URP가 넣어 주는 값)
                        cmd.SetGlobalTexture("_CameraOpaqueTexture", sceneColorTex);
                        cmd.SetGlobalVector("_CameraOpaqueTexture_TexelSize", new Vector4(1f / 32, 1f / 32, 32, 32));
                        // 2D 렌더러의 화면 텍스처 (Shader Graph/CFXR 왜곡 셰이더가 2D에서 읽는 값)
                        cmd.SetGlobalTexture("_CameraSortingLayerTexture", sceneColorTex);
                        cmd.SetGlobalVector("_CameraSortingLayerTexture_TexelSize", new Vector4(1f / 32, 1f / 32, 32, 32));
                        cmd.SetGlobalTexture("_CameraDepthTexture", sceneDepthTex);
                        cmd.SetGlobalVector("_CameraDepthTexture_TexelSize", new Vector4(1f / 32, 1f / 32, 32, 32));
                        cmd.SetGlobalVector("_MainLightPosition", new Vector4(0.3f, 0.8f, -0.5f, 0f).normalized);
                        cmd.SetGlobalVector("_MainLightColor", new Vector4(1.1f, 0.95f, 0.8f, 1f));
                        cmd.SetGlobalVector("_AdditionalLightsCount", Vector4.zero);
                        cmd.SetGlobalVector("_RendererColor", Vector4.one);
                        cmd.SetGlobalVector("unity_SpriteColor", Vector4.one);
                        cmd.SetGlobalVector("unity_SpriteProps", new Vector4(1, 1, 0, 0));
                        cmd.SetGlobalTexture("_ShapeLightTexture0", lightTex);
                        cmd.SetGlobalVector("_ShapeLightBlendFactors0", new Vector4(1, 0, 0, 0));
                        cmd.SetGlobalVector("_ShapeLightMaskFilter0", Vector4.zero);
                        cmd.SetGlobalVector("_ShapeLightInvertedFilter0", Vector4.zero);
                        cmd.SetGlobalFloat("_HDREmulationScale", 1f);
                        cmd.SetGlobalFloat("_UseSceneLighting", 1f);
                        cmd.DrawMesh(mesh, Matrix4x4.identity, mat, 0, pass);
                        cmd.DisableShaderKeyword("USE_SHAPE_LIGHT_TYPE_0");
                        cmd.CopyTexture(cell, 0, 0, 0, 0, CellSize, CellSize, atlas, 0, 0, col * CellSize, row * CellSize);
                        Graphics.ExecuteCommandBuffer(cmd);
                        cmd.Release();
                    }
                }

                var prev = RenderTexture.active;
                RenderTexture.active = atlas;
                readback.ReadPixels(new Rect(0, 0, atlas.width, atlas.height), 0, 0);
                readback.Apply();
                RenderTexture.active = prev;
                return readback.GetPixels();
            }

            static void SetTime(float t)
            {
                Shader.SetGlobalVector("_Time", new Vector4(t / 20f, t, t * 2f, t * 3f));
                Shader.SetGlobalVector("_TimeParameters", new Vector4(t, Mathf.Sin(t), Mathf.Cos(t), 0));
                Shader.SetGlobalVector("_SinTime", new Vector4(Mathf.Sin(t / 8f), Mathf.Sin(t / 4f), Mathf.Sin(t / 2f), Mathf.Sin(t)));
                Shader.SetGlobalVector("_CosTime", new Vector4(Mathf.Cos(t / 8f), Mathf.Cos(t / 4f), Mathf.Cos(t / 2f), Mathf.Cos(t)));
                Shader.SetGlobalVector("unity_DeltaTime", new Vector4(1f / 60f, 60f, 1f / 60f, 60f));
            }

            // file: 확장자 없는 경로. 비교용 float 원본(.f32.gz)과 눈으로 볼 미리보기(.png)를 저장
            public void Save(Color[] pixels, string file)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                using (var fs = File.Create(file + ".f32.gz"))
                using (var gz = new System.IO.Compression.GZipStream(fs, System.IO.Compression.CompressionLevel.Optimal))
                using (var bw = new BinaryWriter(gz))
                {
                    bw.Write(pixels.Length);
                    foreach (var c in pixels) { bw.Write(c.r); bw.Write(c.g); bw.Write(c.b); bw.Write(c.a); }
                }
                var tex = new Texture2D(atlas.width, atlas.height, TextureFormat.RGBA32, false, false);
                var ldr = new Color[pixels.Length];
                for (int i = 0; i < pixels.Length; i++)
                    ldr[i] = new Color(Mathf.Clamp01(pixels[i].r), Mathf.Clamp01(pixels[i].g), Mathf.Clamp01(pixels[i].b), 1f);
                tex.SetPixels(ldr); tex.Apply();
                File.WriteAllBytes(file + ".png", tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
            }

            public Color[] Load(string file)
            {
                using (var fs = File.OpenRead(file + ".f32.gz"))
                using (var gz = new System.IO.Compression.GZipStream(fs, System.IO.Compression.CompressionMode.Decompress))
                using (var br = new BinaryReader(gz))
                {
                    var px = new Color[br.ReadInt32()];
                    for (int i = 0; i < px.Length; i++) px[i] = new Color(br.ReadSingle(), br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
                    return px;
                }
            }

            public void Dispose()
            {
                foreach (var kv in savedVectors) Shader.SetGlobalVector(kv.Key, kv.Value);
                foreach (var kv in savedFloats) Shader.SetGlobalFloat(kv.Key, kv.Value);
                foreach (var kv in savedTextures) Shader.SetGlobalTexture(kv.Key, kv.Value);
                Shader.DisableKeyword("USE_SHAPE_LIGHT_TYPE_0");
                UnityEngine.Object.DestroyImmediate(meshCustom); UnityEngine.Object.DestroyImmediate(meshPlain);
                cell.Release(); atlas.Release();
                UnityEngine.Object.DestroyImmediate(cell); UnityEngine.Object.DestroyImmediate(atlas);
                UnityEngine.Object.DestroyImmediate(readback); UnityEngine.Object.DestroyImmediate(lightTex);
                UnityEngine.Object.DestroyImmediate(sceneColorTex); UnityEngine.Object.DestroyImmediate(sceneDepthTex);
            }
        }
    }
}
