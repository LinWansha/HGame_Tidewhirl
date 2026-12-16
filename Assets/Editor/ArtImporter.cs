using System;
using UnityEditor;
using UnityEngine;

namespace Tidewhirl
{
    // Keep the art at its source dimensions. Atlas coordinates are expressed in pixels.
    internal sealed class ArtImporter : AssetPostprocessor
    {
        internal const string Icon = "Assets/Brand/AppIcon.png";

        void OnPreprocessTexture()
        {
            bool icon = assetPath == Icon;
            if (!icon && !(assetPath.StartsWith("Assets/Resources/Art/", StringComparison.Ordinal) &&
                           assetPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase))) return;

            var texture = (TextureImporter)assetImporter;
            texture.textureType = TextureImporterType.Default;
            texture.textureShape = TextureImporterShape.Texture2D;
            texture.textureCompression = TextureImporterCompression.Uncompressed;
            texture.alphaSource = icon ? TextureImporterAlphaSource.None : TextureImporterAlphaSource.FromInput;
            texture.alphaIsTransparency = !icon;
            texture.sRGBTexture = true;
            texture.mipmapEnabled = false;
            texture.npotScale = TextureImporterNPOTScale.None;
            texture.maxTextureSize = 2048;
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
        }
    }
}
