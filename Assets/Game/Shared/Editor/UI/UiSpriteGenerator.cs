using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Shared.Editor.UI
{
    public static class UiSpriteGenerator
    {
        private const string OutputFolder = "Assets/Game/Shared/Content/Textures/UI/Generated";

        private const int SupersamplingSingle = 1;
        private const int SupersamplingSmooth = 4;

        private const int CardFrameSize = 64;
        private const float CardFrameBorder = 16f;
        private const float CardFrameCornerRadius = 16f;
        private const float CardFrameThickness = 3f;
        private const float CardFrameGradientAngle = 160f;
        private const float CardFrameStartValue = 1f;
        private const float CardFrameMiddlePosition = 0.45f;
        private const float CardFrameMiddleValue = 0.28f;
        private const float CardFrameEndValue = 0.55f;
        private const float CardFrameSheenAngle = 135f;
        private const float CardFrameSheenFadeEnd = 0.3f;

        private const int CardInnerLightWidth = 256;
        private const int CardInnerLightHeight = 128;
        private const float CardInnerLightHorizontalRadius = 0.63f;
        private const float CardInnerLightVerticalRadius = 1f;

        private const int FloorWidth = 256;
        private const int FloorHeight = 64;

        private const int LightBeamWidth = 256;
        private const int LightBeamHeight = 512;
        private const float LightBeamTopHalfWidth = 0.12f;
        private const float LightBeamBottomHalfWidth = 0.42f;
        private const float LightBeamTopEdgeSoftness = 0.03f;
        private const float LightBeamBottomEdgeSoftness = 0.08f;
        private const float LightBeamTopFadeLength = 0.08f;
        private const float LightBeamEdgeDimming = 0.4f;

        private const int RaysSize = 512;
        private const int RaysCount = 30;
        private const float RaysFraction = 0.16f;
        private const float RaysInnerFadeStart = 0f;
        private const float RaysOuterFadeEnd = 0.62f;
        private const float RaysEdgeSoftnessDegrees = 1.5f;
        private const int RaysWideCount = 16;
        private const float RaysWideFraction = 0.24f;
        private const float RaysWideEdgeSoftnessDegrees = 4f;

        private const int CardGlowSize = 200;
        private const float CardGlowBorder = 96f;
        private const float CardGlowInset = 72f;
        private const float CardGlowCornerRadius = 20f;
        private const float CardGlowRimThickness = 2f;
        private const float CardGlowWidth = 56f;
        private const float CardGlowStrength = 0.4f;

        private const int RingThinSize = 512;
        private const float RingThinRadius = 248f;
        private const float RingThinCoreHalfWidth = 1.5f;
        private const float RingThinInnerGlowWidth = 8f;
        private const float RingThinOuterGlowWidth = 5f;
        private const float RingThinGlowStrength = 0.3f;

        private const int RingClosedSize = 128;
        private const float RingClosedThickness = 12.5f;

        private const int SoftDotSize = 32;
        private const float SoftDotCoreRadius = 0.25f;

        private const int ShockwaveSize = 256;
        private const float ShockwaveRingRadius = 104f;
        private const float ShockwaveCoreHalfWidth = 2.5f;
        private const float ShockwaveInnerGlowWidth = 26f;
        private const float ShockwaveOuterGlowWidth = 12f;
        private const float ShockwaveGlowStrength = 0.4f;

        private const int ScanlinesSize = 64;
        private const int ScanlinesPeriod = 4;
        private const int ScanlinesLineThickness = 1;

        private const int ScanBarWidth = 256;
        private const int ScanBarHeight = 64;
        private const float ScanBarCoreWidth = 0.05f;
        private const float ScanBarHaloStrength = 0.44f;

        private const int SparkleSize = 64;
        private const float SparkleRayWidth = 0.07f;
        private const float SparkleRayTipScale = 0.15f;
        private const float SparkleCoreRadius = 0.12f;
        private const float SparkleHaloRadius = 0.5f;
        private const float SparkleHaloStrength = 0.25f;

        private const int DashedOutlineSize = 56;
        private const float DashedOutlineBorder = 16f;
        private const float DashedOutlineCornerRadius = 16f;
        private const float DashedOutlineThickness = 2f;
        private const float DashedOutlineDashLength = 8f;
        private const float DashedOutlineGapLength = 4f;

        private const int GlassGlareWidth = 256;
        private const int GlassGlareHeight = 128;
        private const float GlassGlareSlope = 0.35f;
        private const float GlassGlareFirstStart = 0.06f;
        private const float GlassGlareFirstEnd = 0.2f;
        private const float GlassGlareSecondStart = 0.38f;
        private const float GlassGlareSecondEnd = 0.44f;
        private const float GlassGlareSecondStrength = 0.5f;
        private const float GlassGlareSoftness = 0.012f;

        [MenuItem("Tools/UI/Generate Sprites")]
        public static void GenerateMenu()
        {
            var definitions = CreateDefinitions();

            foreach (var definition in definitions)
            {
                Generate(definition);
            }

            Debug.Log("UI sprites generated: " + definitions.Count + " in " + OutputFolder);
        }

        private static List<SpriteDefinition> CreateDefinitions()
        {
            var cardFrameSize = new Vector2(CardFrameSize, CardFrameSize);
            var dashedOutlineSize = new Vector2(DashedOutlineSize, DashedOutlineSize);
            var raysCenter = Vector2.one * (RaysSize * 0.5f);
            var shockwaveCenter = Vector2.one * (ShockwaveSize * 0.5f);
            var sparkleCenter = Vector2.one * (SparkleSize * 0.5f);
            var cardGlowSize = new Vector2(CardGlowSize, CardGlowSize);
            var softDotCenter = Vector2.one * (SoftDotSize * 0.5f);
            var ringClosedSize = new Vector2(RingClosedSize, RingClosedSize);
            var ringThinCenter = Vector2.one * (RingThinSize * 0.5f);
            var scanBarCenter = ScanBarHeight * 0.5f;

            return new List<SpriteDefinition>
            {
                new SpriteDefinition("CardFrame16", CardFrameSize, CardFrameSize, CardFrameBorder, TextureWrapMode.Clamp, SupersamplingSingle,
                    point => UiSpritePainter.RingAlpha(point, cardFrameSize, CardFrameCornerRadius, CardFrameThickness),
                    point => UiSpritePainter.ThreeStopRamp(
                        UiSpritePainter.LinearGradientProgress(point / cardFrameSize, CardFrameGradientAngle),
                        CardFrameStartValue,
                        CardFrameMiddlePosition,
                        CardFrameMiddleValue,
                        CardFrameEndValue)),

                new SpriteDefinition("CardFrameSheen16", CardFrameSize, CardFrameSize, CardFrameBorder, TextureWrapMode.Clamp, SupersamplingSingle,
                    point => UiSpritePainter.RingAlpha(point, cardFrameSize, CardFrameCornerRadius, CardFrameThickness)
                        * UiSpritePainter.SheenAlpha(
                            UiSpritePainter.LinearGradientProgress(point / cardFrameSize, CardFrameSheenAngle),
                            CardFrameSheenFadeEnd)),

                new SpriteDefinition("CardInnerLight", CardInnerLightWidth, CardInnerLightHeight, 0f, TextureWrapMode.Clamp, SupersamplingSingle,
                    point => UiSpritePainter.EllipseLightAlpha(
                        new Vector2(point.x / CardInnerLightWidth, point.y / CardInnerLightHeight),
                        new Vector2(0.5f, 1f),
                        new Vector2(CardInnerLightHorizontalRadius, CardInnerLightVerticalRadius))),

                new SpriteDefinition("Floor", FloorWidth, FloorHeight, 0f, TextureWrapMode.Clamp, SupersamplingSingle,
                    point => UiSpritePainter.EllipseLightAlpha(
                        new Vector2(point.x / FloorWidth, point.y / FloorHeight),
                        new Vector2(0.5f, 0.5f),
                        new Vector2(0.5f, 0.5f))),

                new SpriteDefinition("LightBeam", LightBeamWidth, LightBeamHeight, 0f, TextureWrapMode.Clamp, SupersamplingSingle,
                    point => UiSpritePainter.LightBeamAlpha(
                        new Vector2(point.x / LightBeamWidth, point.y / LightBeamHeight),
                        LightBeamTopHalfWidth,
                        LightBeamBottomHalfWidth,
                        LightBeamTopEdgeSoftness,
                        LightBeamBottomEdgeSoftness,
                        LightBeamTopFadeLength,
                        LightBeamEdgeDimming)),

                new SpriteDefinition("Rays", RaysSize, RaysSize, 0f, TextureWrapMode.Clamp, SupersamplingSmooth,
                    point => UiSpritePainter.RaysAlpha(
                        point - raysCenter,
                        RaysSize * 0.5f,
                        RaysCount,
                        RaysFraction,
                        RaysInnerFadeStart,
                        RaysOuterFadeEnd,
                        RaysEdgeSoftnessDegrees)),

                new SpriteDefinition("RaysWide", RaysSize, RaysSize, 0f, TextureWrapMode.Clamp, SupersamplingSmooth,
                    point => UiSpritePainter.RaysAlpha(
                        point - raysCenter,
                        RaysSize * 0.5f,
                        RaysWideCount,
                        RaysWideFraction,
                        RaysInnerFadeStart,
                        RaysOuterFadeEnd,
                        RaysWideEdgeSoftnessDegrees)),

                new SpriteDefinition("CardGlow", CardGlowSize, CardGlowSize, CardGlowBorder, TextureWrapMode.Clamp, SupersamplingSmooth,
                    point => UiSpritePainter.CardGlowAlpha(
                        point,
                        cardGlowSize,
                        CardGlowInset,
                        CardGlowCornerRadius,
                        CardGlowRimThickness,
                        CardGlowWidth,
                        CardGlowStrength)),

                new SpriteDefinition("RingThin", RingThinSize, RingThinSize, 0f, TextureWrapMode.Clamp, SupersamplingSmooth,
                    point => UiSpritePainter.ShockwaveAlpha(
                        (point - ringThinCenter).magnitude,
                        RingThinRadius,
                        RingThinCoreHalfWidth,
                        RingThinInnerGlowWidth,
                        RingThinOuterGlowWidth,
                        RingThinGlowStrength)),

                new SpriteDefinition("RingClosed", RingClosedSize, RingClosedSize, 0f, TextureWrapMode.Clamp, SupersamplingSmooth,
                    point => UiSpritePainter.RingAlpha(point, ringClosedSize, RingClosedSize * 0.5f, RingClosedThickness)),

                new SpriteDefinition("SoftDot", SoftDotSize, SoftDotSize, 0f, TextureWrapMode.Clamp, SupersamplingSmooth,
                    point => UiSpritePainter.SoftDotAlpha((point - softDotCenter).magnitude / softDotCenter.x, SoftDotCoreRadius)),

                new SpriteDefinition("Shockwave", ShockwaveSize, ShockwaveSize, 0f, TextureWrapMode.Clamp, SupersamplingSingle,
                    point => UiSpritePainter.ShockwaveAlpha(
                        (point - shockwaveCenter).magnitude,
                        ShockwaveRingRadius,
                        ShockwaveCoreHalfWidth,
                        ShockwaveInnerGlowWidth,
                        ShockwaveOuterGlowWidth,
                        ShockwaveGlowStrength)),

                new SpriteDefinition("Scanlines", ScanlinesSize, ScanlinesSize, 0f, TextureWrapMode.Repeat, SupersamplingSingle,
                    point => UiSpritePainter.ScanlinesAlpha(Mathf.FloorToInt(point.y), ScanlinesPeriod, ScanlinesLineThickness)),

                new SpriteDefinition("ScanBar", ScanBarWidth, ScanBarHeight, 0f, TextureWrapMode.Clamp, SupersamplingSingle,
                    point => UiSpritePainter.ScanBarAlpha((point.y - scanBarCenter) / scanBarCenter, ScanBarCoreWidth, ScanBarHaloStrength)),

                new SpriteDefinition("Sparkle", SparkleSize, SparkleSize, 0f, TextureWrapMode.Clamp, SupersamplingSmooth,
                    point => UiSpritePainter.SparkleAlpha(
                        (point - sparkleCenter) / sparkleCenter.x,
                        SparkleRayWidth,
                        SparkleRayTipScale,
                        SparkleCoreRadius,
                        SparkleHaloRadius,
                        SparkleHaloStrength)),

                new SpriteDefinition("GlassGlare", GlassGlareWidth, GlassGlareHeight, 0f, TextureWrapMode.Clamp, SupersamplingSmooth,
                    point => UiSpritePainter.GlassGlareAlpha(
                        new Vector2(point.x / GlassGlareWidth, point.y / GlassGlareHeight),
                        GlassGlareSlope,
                        GlassGlareFirstStart,
                        GlassGlareFirstEnd,
                        GlassGlareSecondStart,
                        GlassGlareSecondEnd,
                        GlassGlareSecondStrength,
                        GlassGlareSoftness)),

                new SpriteDefinition("DashedOutline16", DashedOutlineSize, DashedOutlineSize, DashedOutlineBorder, TextureWrapMode.Clamp, SupersamplingSingle,
                    point => UiSpritePainter.DashedRingAlpha(
                        point,
                        dashedOutlineSize,
                        DashedOutlineCornerRadius,
                        DashedOutlineThickness,
                        DashedOutlineDashLength,
                        DashedOutlineGapLength))
            };
        }

        private static void Generate(SpriteDefinition definition)
        {
            var assetPath = OutputFolder + "/" + definition.Name + ".png";
            var fullPath = Path.Combine(Path.GetDirectoryName(Application.dataPath), assetPath);

            File.WriteAllBytes(fullPath, Render(definition));
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

            var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = Vector4.one * definition.Border;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.sRGBTexture = true;
            importer.wrapMode = definition.WrapMode;
            importer.filterMode = FilterMode.Bilinear;
            importer.npotScale = TextureImporterNPOTScale.None;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);

            importer.SaveAndReimport();
        }

        private static byte[] Render(SpriteDefinition definition)
        {
            var pixels = new Color32[definition.Width * definition.Height];

            for (var y = 0; y < definition.Height; y++)
            {
                for (var x = 0; x < definition.Width; x++)
                {
                    var alpha = Sample(definition.Paint, definition.SamplesPerAxis, x, y);
                    var value = definition.Value == null ? 1f : Sample(definition.Value, definition.SamplesPerAxis, x, y);
                    var channel = (byte)Mathf.RoundToInt(value * byte.MaxValue);
                    pixels[y * definition.Width + x] = new Color32(channel, channel, channel, (byte)Mathf.RoundToInt(alpha * byte.MaxValue));
                }
            }

            var texture = new Texture2D(definition.Width, definition.Height, TextureFormat.RGBA32, false);

            try
            {
                texture.SetPixels32(pixels);

                return texture.EncodeToPNG();
            }
            finally
            {
                Object.DestroyImmediate(texture);
            }
        }

        private static float Sample(Func<Vector2, float> paint, int samples, int x, int y)
        {
            var sum = 0f;

            for (var sampleY = 0; sampleY < samples; sampleY++)
            {
                for (var sampleX = 0; sampleX < samples; sampleX++)
                {
                    var point = new Vector2(x + (sampleX + 0.5f) / samples, y + (sampleY + 0.5f) / samples);
                    sum += Mathf.Clamp01(paint(point));
                }
            }

            return sum / (samples * samples);
        }

        private sealed class SpriteDefinition
        {
            public SpriteDefinition(string name, int width, int height, float border, TextureWrapMode wrapMode, int samplesPerAxis, Func<Vector2, float> paint, Func<Vector2, float> value = null)
            {
                Value = value;
                Name = name;
                Width = width;
                Height = height;
                Border = border;
                WrapMode = wrapMode;
                SamplesPerAxis = samplesPerAxis;
                Paint = paint;
            }

            public string Name { get; }
            public int Width { get; }
            public int Height { get; }
            public float Border { get; }
            public TextureWrapMode WrapMode { get; }
            public int SamplesPerAxis { get; }
            public Func<Vector2, float> Paint { get; }
            public Func<Vector2, float> Value { get; }
        }
    }
}
