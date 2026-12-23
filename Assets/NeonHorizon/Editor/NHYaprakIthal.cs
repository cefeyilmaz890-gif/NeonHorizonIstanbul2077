using UnityEditor;
using UnityEngine;

namespace NeonHorizon.EditorTools
{
    /// <summary>Yaprak atlası uzakta seyrelmesin diye alfa payı mip'lerde korunur.</summary>
    public class NHYaprakIthal : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.EndsWith("NH_Yaprak.png")) return; TextureImporter t = (TextureImporter)assetImporter; t.textureType = TextureImporterType.Default; t.sRGBTexture = true; t.alphaIsTransparency = false; t.mipmapEnabled = true; t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = .4f; t.mipmapFilter = TextureImporterMipFilter.KaiserFilter; t.wrapMode = TextureWrapMode.Clamp; t.maxTextureSize = 2048; t.anisoLevel = 4; t.textureCompression = TextureImporterCompression.CompressedHQ;
        }
    }
}
