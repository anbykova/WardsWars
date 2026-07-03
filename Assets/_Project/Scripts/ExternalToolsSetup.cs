#if UNITY_EDITOR
using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

public static class ExternalToolsSetup
{
    [MenuItem("Tools/Project Setup/Configure External Script Editor")]
    public static void ConfigureExternalEditor()
    {
        // Try to detect and set VS Code
        if (TrySetVSCode())
        {
            Debug.Log("✓ Visual Studio Code configured as External Script Editor");
            return;
        }

        // Try to detect and set Cursor
        if (TrySetCursor())
        {
            Debug.Log("✓ Cursor configured as External Script Editor");
            return;
        }

        Debug.LogWarning("Could not find VS Code or Cursor. Please configure External Script Editor manually in " +
                        "Unity Preferences > External Tools");
    }

    private static bool TrySetVSCode()
    {
        // Common VS Code installation paths on macOS
        string[] vscodeSearchPaths = new[]
        {
            "/Applications/Visual Studio Code.app/Contents/Resources/app/bin/code",
            System.IO.Path.Combine(System.Environment.GetEnvironmentVariable("HOME") ?? "", 
                ".local/share/applications/code"),
        };

        foreach (var path in vscodeSearchPaths)
        {
            if (System.IO.File.Exists(path))
            {
                EditorPrefs.SetString("kScriptsDefaultApp", path);
                EditorPrefs.SetString("kScriptEditorArgs", "");
                return true;
            }
        }

        return false;
    }

    private static bool TrySetCursor()
    {
        // Common Cursor installation path on macOS
        string cursorPath = "/Applications/Cursor.app/Contents/Resources/app/bin/cursor";

        if (System.IO.File.Exists(cursorPath))
        {
            EditorPrefs.SetString("kScriptsDefaultApp", cursorPath);
            EditorPrefs.SetString("kScriptEditorArgs", "");
            return true;
        }

        return false;
    }

    [MenuItem("Tools/Project Setup/Open Preferences")]
    public static void OpenPreferences()
    {
        EditorApplication.ExecuteMenuItem("Edit/Preferences...");
    }
}
#endif
