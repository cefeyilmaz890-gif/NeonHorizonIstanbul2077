using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace NeonHorizon.EditorTools
{
    /// <summary>Kodla üretilen paletli modelleri Blender'a verir (BLENDER_ASSETS/kaynak). Blender çıktısı Resources/NeonHorizon/Mdl içine .bytes olarak döner.</summary>
    public static class NHBlenderAktar
    {
        public const string Root = "E:/NEON_HORIZON_STUDIO/BLENDER_ASSETS/";
        private static int count; private static long tris;
        private static void Put(string key, NHMeshBuilder b)
        {
            if (NHBlend.Count(b) == 0) return; count++; using (BinaryWriter w = new BinaryWriter(File.Create(Root + "kaynak/" + key + ".bin"))) { w.Write(NHBlend.Count(b)); int n = 0; foreach (NHMat m in NHBlend.Mats) if (b.subs[(int)m] != null && b.subs[(int)m].i.Count > 0) n++; w.Write(n); foreach (NHMat m in NHBlend.Mats) { NHMeshBuilder.Sub s = b.subs[(int)m]; if (s == null || s.i.Count == 0) continue; tris += s.i.Count / 3; w.Write((int)m); w.Write(s.v.Count); w.Write(s.i.Count); foreach (Vector3 v in s.v) { w.Write(v.x); w.Write(v.y); w.Write(v.z); } foreach (Vector3 v in s.n) { w.Write(v.x); w.Write(v.y); w.Write(v.z); } foreach (Vector2 v in s.uv) { w.Write(v.x); w.Write(v.y); } foreach (int i in s.i) w.Write(i); } }
        }
        /// <summary>cikti/*.bytes dosyalarını ve doku sayfalarını projeye alır; sayfalar 4x4 kareden 16 katmanlı dizi olur.</summary>
        /// <summary>Fotoğraf doku sayfalarını (betik/gercek.py çıktısı) projeye alır.</summary>
        public static string Real()
        {
            string tx = "Assets/NeonHorizon/Resources/NeonHorizon/Tex/", log = "gerçek doku";
            foreach (string t in new[] { "NH_GercekA", "NH_GercekN" })
            {
                File.Copy(Root + t + ".png", tx + t + ".png", true); UnityEditor.AssetDatabase.ImportAsset(tx + t + ".png"); UnityEditor.TextureImporter i = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(tx + t + ".png"); UnityEditor.TextureImporterSettings s = new UnityEditor.TextureImporterSettings(); i.ReadTextureSettings(s);
                s.textureShape = UnityEditor.TextureImporterShape.Texture2DArray; s.flipbookColumns = s.flipbookRows = 4; s.sRGBTexture = false; s.alphaIsTransparency = false; s.mipmapEnabled = true; s.wrapMode = TextureWrapMode.Repeat; s.aniso = 8; s.filterMode = FilterMode.Trilinear; i.SetTextureSettings(s); i.maxTextureSize = 4096; i.textureCompression = UnityEditor.TextureImporterCompression.Compressed; i.SaveAndReimport();
                Texture x = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture>(tx + t + ".png"); log += ", " + t + " " + x.dimension + " " + x.width + " " + (x as Texture2DArray)?.depth;
            }
            return log;
        }
        public static string Import()
        {
            string md = "Assets/NeonHorizon/Resources/NeonHorizon/Mdl", tx = "Assets/NeonHorizon/Resources/NeonHorizon/Tex/"; Directory.CreateDirectory(md); int n = 0; foreach (string f in Directory.GetFiles(Root + "cikti", "*.bytes")) { File.Copy(f, md + "/" + Path.GetFileName(f), true); n++; }
            foreach (string t in new[] { "NH_DokuA", "NH_DokuN" }) File.Copy(Root + t + ".png", tx + t + ".png", true); UnityEditor.AssetDatabase.Refresh(); string log = n + " model";
            foreach (string t in new[] { "NH_DokuA", "NH_DokuN" })
            {
                UnityEditor.TextureImporter i = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(tx + t + ".png"); UnityEditor.TextureImporterSettings s = new UnityEditor.TextureImporterSettings(); i.ReadTextureSettings(s);
                s.textureShape = UnityEditor.TextureImporterShape.Texture2DArray; s.flipbookColumns = s.flipbookRows = 4; s.sRGBTexture = false; s.alphaIsTransparency = false; s.mipmapEnabled = true; s.wrapMode = TextureWrapMode.Repeat; s.aniso = 8; s.filterMode = FilterMode.Trilinear; i.SetTextureSettings(s); i.maxTextureSize = 2048; i.textureCompression = UnityEditor.TextureImporterCompression.CompressedHQ; i.SaveAndReimport();
                Texture x = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture>(tx + t + ".png"); log += ", " + t + " " + x.dimension + " " + x.width + " " + (x as Texture2DArray)?.depth;
            }
            return log;
        }
        public static string Run()
        {
            count = 0; tris = 0; NHBlend.Off = true; System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew(); System.Text.StringBuilder log = new System.Text.StringBuilder();
            try
            {
                void Do(string k, Action<NHMeshBuilder> f) { NHMeshBuilder b = new NHMeshBuilder(); f(b); Put(k, b); }
                for (int t = 0; t < NHModels.CarTypes; t++) { int ty = t; Do("Araba_" + t + "_0", b => NHModels.Car(b, ty, NHBlend.Marker, false, false)); Do("Araba_" + t + "_1", b => NHModels.Car(b, ty, NHBlend.Marker, true, true)); Do("Teker_" + t, b => NHModels.Wheel(b, Matrix4x4.identity, Vector3.zero, NHModels.WheelR[ty], .23f, ty == NHModels.Sport ? NHCol.Cyan : (NHCol?)null)); }
                Do("Motor_0", b => NHModels.Bike(b, NHBlend.Marker, false)); Do("Motor_1", b => NHModels.Bike(b, NHBlend.Marker, true)); Do("Motor_2", b => NHModels.Bike(b, NHBlend.Marker, false, 1)); Do("Motor_3", b => NHModels.Bike(b, NHBlend.Marker, false, 2)); Do("Teker_6", b => NHModels.BikeWheel(b, true)); Do("Teker_7", b => NHModels.BikeWheel(b, false)); for (int t = 0; t < 4; t++) { int ty = t; Do("Tekne_" + t, b => NHModels.Boat(b, ty)); } Do("AV", NHModels.AV); Do("Tramvay", NHModels.Tram); Do("NostaljikTramvay", NHModels.OldTram);
                for (int v = 0; v < 32; v++) for (int k = 0; k < 4; k++) { int vv = v, kk = k; Do("Insan_" + v + "_" + k, b => NHModels.Human(b, kk, vv)); }
                MethodInfo gun = typeof(NHWeapons).GetMethod("Model", BindingFlags.Static | BindingFlags.NonPublic); for (int i = 0; i < NHWeapons.All.Length; i++) Put("Silah_" + i, (NHMeshBuilder)gun.Invoke(null, new object[] { i })); log.AppendLine("küçük modeller " + count + " adet, " + tris + " üçgen"); tris = 0;
                NHWorld.Init(NHBlend.Seed); NHNav.Build(); NHTransit.Plan(); log.AppendLine("dünya " + sw.Elapsed.TotalSeconds.ToString("0.0") + " sn");
                foreach (NHLandmarks.Part p in NHLandmarks.Build()) { if (p.name == "Ufuk" || p.m.Empty) continue; long t0 = tris; Put("Yapi_" + p.name, p.m); log.AppendLine("  " + p.name + " " + (tris - t0)); }
            }
            finally { NHBlend.Off = false; }
            log.AppendLine("toplam " + count + " dosya, " + sw.Elapsed.TotalSeconds.ToString("0.0") + " sn"); return log.ToString();
        }
    }
}
