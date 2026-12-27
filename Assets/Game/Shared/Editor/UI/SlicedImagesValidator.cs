using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Shared.Tools.UI;
using Shared.UI.Layout.Orientation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Shared.Editor.UI
{
    public static class SlicedImagesValidator
    {
        private const float ReferencePixelsPerUnit = 100f;
        private const float LandscapeCanvasWidth = 1920f;
        private const float LandscapeCanvasHeight = 1080f;
        private const float PortraitCanvasWidth = 720f;
        private const float PortraitCanvasHeight = 1560f;
        private const string PrefabsSearchRoot = "Assets/Game";

        [MenuItem("Tools/UI/Validate Sliced Images")]
        public static void ValidateMenu()
        {
            var prefabPaths = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabsSearchRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .ToList();

            foreach (var orientation in Enum.GetValues(typeof(LayoutOrientation)).Cast<LayoutOrientation>())
            {
                var violations = FindViolations(prefabPaths, orientation);

                foreach (var violation in violations)
                {
                    Debug.LogWarning(orientation + ": " + violation);
                }

                Debug.Log("Sliced images validation (" + orientation + "): " + violations.Count + " violation(s) in " + prefabPaths.Count + " prefab(s)");
            }
        }

        public static IReadOnlyList<string> FindViolations(IEnumerable<string> prefabPaths, LayoutOrientation orientation)
        {
            var violations = new List<string>();
            var scene = EditorSceneManager.NewPreviewScene();

            try
            {
                foreach (var prefabPath in prefabPaths)
                {
                    CollectViolations(prefabPath, scene, orientation, violations);
                }
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }

            return violations;
        }

        private static void CollectViolations(string prefabPath, Scene scene, LayoutOrientation orientation, List<string> violations)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

            if (prefab == null)
            {
                return;
            }

            var canvasObject = new GameObject("TemporaryCanvas", typeof(RectTransform));

            try
            {
                SceneManager.MoveGameObjectToScene(canvasObject, scene);

                var canvasRect = (RectTransform)canvasObject.transform;
                canvasRect.anchorMin = Vector2.zero;
                canvasRect.anchorMax = Vector2.zero;
                canvasRect.pivot = new Vector2(0.5f, 0.5f);
                canvasRect.sizeDelta = GetPreviewCanvasSize(orientation);

                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvasRect);

                foreach (var child in instance.GetComponentsInChildren<Transform>(true))
                {
                    child.gameObject.SetActive(true);
                }

                var images = instance.GetComponentsInChildren<Image>(true)
                    .Where(image => PrefabUtility.GetNearestPrefabInstanceRoot(image.gameObject) == instance)
                    .ToList();

                if (orientation == LayoutOrientation.Portrait)
                {
                    ApplyOrientation(instance, canvasRect, orientation);
                }

                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate(canvasRect);

                var runtimeSizedRects = CollectRuntimeSizedRects(instance);

                foreach (var image in images)
                {
                    if (orientation == LayoutOrientation.Portrait && image.gameObject.activeInHierarchy == false)
                    {
                        continue;
                    }

                    if (runtimeSizedRects.Contains(image.rectTransform) == true)
                    {
                        continue;
                    }

                    var violation = Check(prefabPath, instance.transform, image);

                    if (violation != null)
                    {
                        violations.Add(violation);
                    }
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(canvasObject);
            }
        }

        private static Vector2 GetPreviewCanvasSize(LayoutOrientation orientation)
        {
            if (orientation == LayoutOrientation.Portrait)
            {
                return new Vector2(PortraitCanvasWidth, PortraitCanvasHeight);
            }

            return new Vector2(LandscapeCanvasWidth, LandscapeCanvasHeight);
        }

        private static void ApplyOrientation(GameObject instance, RectTransform canvasRect, LayoutOrientation orientation)
        {
            PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

            if (instance.TryGetComponent(out Canvas canvas) == true)
            {
                canvas.renderMode = RenderMode.WorldSpace;
                ((RectTransform)instance.transform).sizeDelta = canvasRect.sizeDelta;
            }

            foreach (var adapter in instance.GetComponentsInChildren<OrientationAdapter>(true))
            {
                adapter.Apply(orientation);
            }
        }

        private static HashSet<RectTransform> CollectRuntimeSizedRects(GameObject instance)
        {
            var rects = new HashSet<RectTransform>();

            foreach (var scrollbar in instance.GetComponentsInChildren<Scrollbar>(true))
            {
                if (scrollbar.handleRect != null)
                {
                    rects.Add(scrollbar.handleRect);
                }
            }

            foreach (var slider in instance.GetComponentsInChildren<Slider>(true))
            {
                if (slider.fillRect != null)
                {
                    rects.Add(slider.fillRect);
                }
            }

            return rects;
        }

        private static string Check(string prefabPath, Transform root, Image image)
        {
            if (image.type != Image.Type.Sliced || image.sprite == null)
            {
                return null;
            }

            var border = image.sprite.border;

            if (border == Vector4.zero)
            {
                return null;
            }

            var effectiveBorder = SlicedSpriteMath.ScaleBorder(border, image.sprite.pixelsPerUnit, ReferencePixelsPerUnit);
            var size = image.rectTransform.rect.size;
            var multiplier = image.pixelsPerUnitMultiplier;

            if (SlicedSpriteMath.IsDistorted(effectiveBorder, size, multiplier) == false)
            {
                return null;
            }

            var required = SlicedSpriteMath.RoundUpMultiplier(SlicedSpriteMath.GetMinimumMultiplier(effectiveBorder, size));

            return prefabPath + "/" + GetHierarchyPath(root, image.transform)
                + " size=" + Format(size.x) + "x" + Format(size.y)
                + " multiplier=" + Format(multiplier)
                + " required=" + Format(required);
        }

        private static string GetHierarchyPath(Transform root, Transform target)
        {
            var names = new List<string>();
            var current = target;

            while (current != null)
            {
                names.Add(current.name);

                if (current == root)
                {
                    break;
                }

                current = current.parent;
            }

            names.Reverse();

            return string.Join("/", names);
        }

        private static string Format(float value)
        {
            return value.ToString("0.##", CultureInfo.InvariantCulture);
        }
    }
}
