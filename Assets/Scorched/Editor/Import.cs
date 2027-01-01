using UnityEditor;
using UnityEngine;

namespace Scorched.EditorTools
{
    public class Import : AssetPostprocessor
    {
        public override uint GetVersion() => 4; // one more whenever the rules below change
        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/Scorched/")) return; var t = (TextureImporter)assetImporter; bool icon = assetPath.Contains("/Icons/") || assetPath.Contains("/Icon/");
            if (icon) { t.textureCompression = TextureImporterCompression.Uncompressed; t.npotScale = TextureImporterNPOTScale.None; t.wrapMode = TextureWrapMode.Clamp; t.mipmapEnabled = true; t.alphaIsTransparency = true; t.filterMode = FilterMode.Trilinear; return; }
            string nm = System.IO.Path.GetFileNameWithoutExtension(assetPath); if (nm.StartsWith("mat") && nm.EndsWith("_n")) t.sRGBTexture = false; if (nm == "skyhdr") { t.sRGBTexture = false; t.isReadable = true; t.mipmapEnabled = false; t.npotScale = TextureImporterNPOTScale.None; t.textureCompression = TextureImporterCompression.Uncompressed; return; } if (nm == "sim") { t.alphaIsTransparency = false; t.wrapMode = TextureWrapMode.Clamp; t.mipmapEnabled = true; t.textureCompression = TextureImporterCompression.CompressedHQ; t.maxTextureSize = 4096; return; } if (nm == "fx") { t.alphaIsTransparency = true; t.wrapMode = TextureWrapMode.Clamp; t.mipmapEnabled = true; t.textureCompression = TextureImporterCompression.CompressedHQ; t.maxTextureSize = 2048; return; } if (assetPath.Contains("/Flags/") || assetPath.Contains("/Photos/") || assetPath.Contains("/Maps/")) { t.wrapMode = TextureWrapMode.Clamp; t.npotScale = TextureImporterNPOTScale.None; t.mipmapEnabled = true; t.anisoLevel = 8; t.filterMode = FilterMode.Trilinear; t.textureCompression = TextureImporterCompression.Uncompressed; return; }
            if (assetPath.EndsWith("_n.jpg")) t.textureType = TextureImporterType.NormalMap; t.mipmapEnabled = true; t.anisoLevel = 8; t.wrapMode = TextureWrapMode.Repeat; t.filterMode = FilterMode.Trilinear; t.textureCompression = TextureImporterCompression.CompressedHQ; t.maxTextureSize = 2048;
        }
        void OnPreprocessAudio() { var a = (AudioImporter)assetImporter; var s = a.defaultSampleSettings; bool music = assetPath.Contains("music"); s.loadType = music ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = .7f; a.defaultSampleSettings = s; if (!music) a.forceToMono = true; }
    }
}
