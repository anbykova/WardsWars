#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Diagnostics;
using System.IO;
using Debug = UnityEngine.Debug;

public static class NetworkSetupHelper
{
    [MenuItem("Tools/Project Setup/Check Network Configuration")]
    public static void CheckNetworkConfiguration()
    {
        Debug.Log("========== Network Configuration Check ==========\n");

        // Check if Unity Editor is in Firewall exceptions
        CheckFirewallStatus();

        // Check Netcode and networking packages
        CheckNetworkingPackages();

        Debug.Log("\n========== Network Configuration Check Complete ==========");
        Debug.Log("For full firewall setup instructions, see: Assets/_Project/Documentation/NETWORKING_SETUP.md");
    }

    private static void CheckFirewallStatus()
    {
        Debug.Log("macOS Firewall Status:");

        try
        {
            // Check if pfctl shows firewall is enabled
            var process = new Process();
            process.StartInfo.FileName = "sudo";
            process.StartInfo.Arguments = "pfctl -s all | grep 'Status:'";
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.UseShellExecute = false;

            Debug.Log("⚠ Note: Firewall check requires 'sudo' - run manually if needed:");
            Debug.Log("  sudo pfctl -s all | grep 'Status:'");
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning("Could not check firewall status automatically: " + ex.Message);
        }

        Debug.Log("\nTo manually configure Firewall:");
        Debug.Log("1. Go to System Settings > General > Security & Privacy > Firewall Options");
        Debug.Log("2. Click the lock icon to unlock settings");
        Debug.Log("3. Click '+' and select your Unity.app (e.g., /Applications/Unity/Hub/Editor/6.0.0/Unity.app)");
        Debug.Log("4. Click 'Add' to allow Unity Editor through the firewall");
        Debug.Log("5. Lock the settings by clicking the lock icon again");
    }

    private static void CheckNetworkingPackages()
    {
        Debug.Log("\n\nNetworking Packages Status:");

        string[] requiredPackages = new[]
        {
            "com.unity.netcode.gameobjects",
            "com.unity.transport"
        };

        string manifestPath = Path.Combine(Application.dataPath, "..", "Packages", "manifest.json");
        string manifestContent = File.ReadAllText(manifestPath);

        foreach (var package in requiredPackages)
        {
            if (manifestContent.Contains($"\"{package}\""))
            {
                Debug.Log($"✓ {package}");
            }
            else
            {
                Debug.LogWarning($"✗ {package} - NOT INSTALLED");
            }
        }
    }

    [MenuItem("Tools/Project Setup/Open Firewall Preferences")]
    public static void OpenFirewallPreferences()
    {
        Debug.Log("Opening macOS System Settings...");
        Debug.Log("Navigate to: General > Security & Privacy > Firewall Options");

        // Try to open System Settings to Firewall section
        var process = new Process();
        process.StartInfo.FileName = "open";
        process.StartInfo.Arguments = "x-apple.systempreferences:com.apple.preference.security?General";
        process.StartInfo.UseShellExecute = true;

        try
        {
            process.Start();
        }
        catch
        {
            Debug.LogWarning("Could not open System Settings automatically. Please open manually:");
            Debug.LogWarning("System Settings > General > Security & Privacy > Firewall Options");
        }
    }
}
#endif
