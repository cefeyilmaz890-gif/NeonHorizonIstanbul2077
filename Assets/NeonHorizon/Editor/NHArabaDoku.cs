using UnityEditor;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Dokulu arabaların atlas ayarı (8 araba, her biri 2048).</summary>
    public class NHArabaDoku : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/Tex/NH_Araba")) return; TextureImporter i = (TextureImporter)assetImporter; bool n = assetPath.EndsWith("N.png"), a = assetPath.EndsWith("A.png");
            i.textureType = n ? TextureImporterType.NormalMap : TextureImporterType.Default; if (!n) i.sRGBTexture = a; i.alphaIsTransparency = false; i.alphaSource = TextureImporterAlphaSource.FromInput; i.maxTextureSize = a ? 8192 : 4096; i.mipmapEnabled = true; i.anisoLevel = 8; i.wrapMode = TextureWrapMode.Clamp; i.textureCompression = TextureImporterCompression.Compressed;
        }
    }
}
