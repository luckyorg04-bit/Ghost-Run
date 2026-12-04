#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class GhostRunBuildSettings
{
    // Applied automatically before Android builds. Unity 6000.0.46f1 supports API 36.
    [InitializeOnLoadMethod]
    private static void ApplyEditorDefaults()
    {
        PlayerSettings.companyName = "Ghost Group of Industries";
        PlayerSettings.productName = "Ghost Run";
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.ghostgroup.ghostrun");
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
        PlayerSettings.Android.forceInternetPermission = true;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
    }

    [MenuItem("Ghost Run/Apply Android Release Settings")]
    public static void ApplyReleaseSettings()
    {
        ApplyEditorDefaults();
        AssetDatabase.SaveAssets();
        Debug.Log("Ghost Run Android release settings applied: API 36, ARM64, package com.ghostgroup.ghostrun.");
    }
}
#endif
