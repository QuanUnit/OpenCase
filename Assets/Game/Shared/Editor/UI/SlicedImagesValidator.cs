using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Shared.Tools.UI;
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
        private const float PreviewCanvasWidth = 1920f;
        private const float PreviewCanvasHeight = 1080f;
        private const string PrefabsSearchRoot = "Assets/Game";

        [MenuItem("Tools/UI/Validate Sliced Images")]
        public static void ValidateMenu()
        {
            var prefabPaths = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabsSearchRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .ToList();

            var violations = FindViolations(prefabPaths);

            foreach (var violation in violations)
            {
                Debug.LogWarning(violation);
            }

            Debug.Log("Sliced images validation: " + violations.Count + " violation(s) in " + prefabPaths.Count + " prefab(s)");
        }

        public static IReadOnlyList<string> FindViolations(IEnumerable<string> prefabPaths)
        {
            var violations = new List<string>();
            var scene = EditorSceneManager.NewPreviewScene();

            try
            {
                foreach (var prefabPath in prefabPaths)
                {
                    CollectViolations(prefabPath, scene, violations);
                }
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }

            return violations;
        }

        private static void CollectViolations(string prefabPath, Scene scene, List<string> violations)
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
                canvasRect.sizeDelta = new Vector2(PreviewCanvasWidth, PreviewCanvasHeight);

                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvasRect);

                foreach (var child in instance.GetComponentsInChildren<Transform>(true))
                {
                    child.gameObject.SetActive(true);
                }

                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate(canvasRect);

                var runtimeSizedRects = CollectRuntimeSizedRects(instance);
                var images = instance.GetComponentsInChildren<Image>(true);

                foreach (var image in images)
                {
                    if (PrefabUtility.GetNearestPrefabInstanceRoot(image.gameObject) != instance)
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
                Object.DestroyImmediate(canvasObject);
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
