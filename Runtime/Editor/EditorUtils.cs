using System;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.Scripting.LifecycleManagement;
using Object = UnityEngine.Object;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Z3.Utils.Editor
{
    [NoAutoStaticsCleanup]
    public static class EditorUtils
    {
        /// <param name="relativePath"> Example: Assets/MyFolder/MyAsset.asset </param>
        public static T LoadOrCreateAsset<T>(string relativePath) where T : ScriptableObject
        {
#if UNITY_EDITOR
            T obj = AssetDatabase.LoadAssetAtPath<T>(relativePath);

            if (obj == null)
            {
                string fullpath = Path.GetFullPath(relativePath);
                string directory = Path.GetDirectoryName(fullpath);

                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                obj = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(obj, relativePath);
            }

            return obj;
#else
            throw EditorOperationExpection();
#endif
        }

        public static ScriptableObject CreateAssetInProject(Type type)
        {
#if UNITY_EDITOR
            string path = EditorUtility.SaveFilePanelInProject($"Create Asset of type {type}", $"{type.Name}.asset", "asset", string.Empty);

            if (string.IsNullOrEmpty(path))
                return null;

            ScriptableObject data = ScriptableObject.CreateInstance(type);
            AssetDatabase.CreateAsset(data, path);
            AssetDatabase.SaveAssets();
            return data;
#else
            throw EditorOperationExpection();
#endif
        }
        public static List<T> GetAllAssets<T>() where T : Object
        {
#if UNITY_EDITOR
            Type type = typeof(T);
            List<T> assets = new List<T>();
            string[] assetPaths = AssetDatabase.FindAssets($"t:{type.Name}");

            foreach (string assetPath in assetPaths)
            {
                string fullPath = AssetDatabase.GUIDToAssetPath(assetPath);
                T asset = AssetDatabase.LoadAssetAtPath<T>(fullPath);
                assets.Add(asset);
            }

            return assets;
#else
            throw EditorOperationExpection();
#endif
        }

        public static void DestroyAsset(Object obj)
        {
#if UNITY_EDITOR
            if (AssetDatabase.IsSubAsset(obj))
            {
                AssetDatabase.RemoveObjectFromAsset(obj);
                return;
            }

            string path = AssetDatabase.GetAssetPath(obj);
            AssetDatabase.DeleteAsset(path);
#else
            throw EditorOperationExpection();
#endif
        }

        public static IEnumerable<T> GetAllSubAssets<T>(Object target) where T : Object
        {
#if UNITY_EDITOR
            // Get path and sub items
            string path = AssetDatabase.GetAssetPath(target);
            List<Object> list = AssetDatabase.LoadAllAssetsAtPath(path).ToList();

            // Remove target
            list.Remove(target);

            // Return children
            return list.Select(o => o as T);
#else
            throw EditorOperationExpection();
#endif
        }

        public static string GetAssetGuid(Object asset)
        {
#if UNITY_EDITOR
            string assetPath = AssetDatabase.GetAssetPath(asset);
            return AssetDatabase.AssetPathToGUID(assetPath);
#else
            throw EditorOperationExpection();
#endif
        }
        public static TObject LoadAssetFromGUID<TObject>(string assetGuid) where TObject : Object
        {
#if UNITY_EDITOR
            string path = AssetDatabase.GUIDToAssetPath(assetGuid);
            return AssetDatabase.LoadAssetAtPath<TObject>(path);
#else
            throw EditorOperationExpection();
#endif
        }

        public static InvalidOperationException EditorOperationExpection() => new InvalidOperationException("This operation is only valid in the editor");

        // Utility method
        private static MethodInfo showColorPicker;

        /// <summary>
        /// <see cref="ColorPicker.Show(Action{Color}, Color, bool, bool, bool)"/>
        /// </summary>
        public static void ShowColorPicker(Action<Color> colorChangedCallback, Color color, bool showAlpha = true, bool hdr = false, bool setAlphaIfTransparentOnNextPick = false)
        {
#if UNITY_EDITOR
            if (showColorPicker == null)
            {
                showColorPicker = typeof(UnityEditor.Editor).Assembly
                    .GetType("UnityEditor.ColorPicker")
                    .GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .First(method => method.Name == "Show" && method.GetParameters().Length == 5);
            }

            showColorPicker.Invoke(null, new object[]
            {
                colorChangedCallback,
                color,
                showAlpha,
                hdr,
                setAlphaIfTransparentOnNextPick
            });
#else
            throw EditorOperationExpection();
#endif
        }
    }
}