using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Toolbars;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Danmaku.EditorTools
{
    // 메인 툴바의 씬 전환 드롭다운. SceneFolder 안의 씬이 자동으로 목록에 뜬다.
    [InitializeOnLoad]
    static class SceneSwitcher
    {
        const string ElementPath = "Danmaku/Scene Switcher";
        const string SceneFolder = "Assets/Scenes";
        const string ShownKey = "Danmaku.SceneSwitcher.Shown";

        static SceneSwitcher()
        {
            EditorSceneManager.activeSceneChangedInEditMode += (_, _) => Refresh();
            SceneManager.activeSceneChanged += (_, _) => Refresh();
            EditorApplication.playModeStateChanged += _ => Refresh();
            EditorApplication.projectChanged += Refresh; // 씬 이름 변경 / 다른 이름으로 저장
            EditorApplication.delayCall += ShowOnce;
        }

        // 유니티는 사용자 툴바 항목을 숨김 상태로 등록하므로 처음 한 번만 켜 준다.
        // 이후에 직접 숨기면 그 상태를 유지한다.
        static void ShowOnce()
        {
            if (Application.isBatchMode) return;
            if (EditorUserSettings.GetConfigValue(ShownKey) == "1") return;

            foreach (var window in Resources.FindObjectsOfTypeAll<EditorWindow>())
            {
                if (!window.TryGetOverlay(ElementPath, out var overlay)) continue;

                overlay.displayed = true;
                EditorUserSettings.SetConfigValue(ShownKey, "1");
                return;
            }
        }

        static void Refresh() => MainToolbar.Refresh(ElementPath);

        [MainToolbarElement(ElementPath, defaultDockPosition = MainToolbarDockPosition.Middle)]
        static MainToolbarElement Create()
        {
            string sceneName = SceneManager.GetActiveScene().name;
            if (string.IsNullOrEmpty(sceneName)) sceneName = "Untitled";

            var icon = EditorGUIUtility.IconContent("SceneAsset Icon").image as Texture2D;
            var content = new MainToolbarContent(sceneName, icon, "씬 전환");
            return new MainToolbarDropdown(content, ShowMenu)
            {
                enabled = !EditorApplication.isPlayingOrWillChangePlaymode
            };
        }

        static void ShowMenu(Rect rect)
        {
            var menu = new GenericMenu();
            string activePath = SceneManager.GetActiveScene().path;

            foreach (string path in FindScenePaths())
            {
                // 하위 폴더는 서브메뉴가 된다.
                string label = path.Substring(SceneFolder.Length + 1);
                label = label.Substring(0, label.Length - ".unity".Length);
                menu.AddItem(new GUIContent(label), path == activePath, () => Open(path));
            }

            if (menu.GetItemCount() == 0)
                menu.AddDisabledItem(new GUIContent($"{SceneFolder}에 씬이 없음"));

            menu.DropDown(rect);
        }

        static string[] FindScenePaths()
        {
            if (!AssetDatabase.IsValidFolder(SceneFolder)) return Array.Empty<string>();

            return AssetDatabase.FindAssets("t:Scene", new[] { SceneFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        static void Open(string path)
        {
            // 저장 안 한 변경이 있으면 물어보고, 취소하면 전환하지 않는다.
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(path);
        }
    }
}
