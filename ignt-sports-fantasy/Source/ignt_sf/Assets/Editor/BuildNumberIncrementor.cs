#if UNITY_EDITOR
using com.krafton.fantasysports.core;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace com.krafton.fantasysports
{
    [CreateAssetMenu]
    public class BuildNumberIncrementor : ScriptableObject, IPreprocessBuildWithReport
    {
        public int callbackOrder { get { return 0; } }
        public StringVariableSO BuildNumber;

        public void OnPreprocessBuild(BuildReport report)
        {
            // Get the current version (e.g., "1.0.0")
            string currentVersion = PlayerSettings.bundleVersion;

            // Increment the build number based on the target platform
            if (report.summary.platform == BuildTarget.Android)
            {
                PlayerSettings.Android.bundleVersionCode += 1;
                Debug.Log("Android bundleVersionCode incremented to: " + PlayerSettings.Android.bundleVersionCode);
            }
            // else if (report.summary.platform == BuildTarget.iOS)
            // {
            //     // iOS build number is a string, so we need to convert to int, increment, and convert back
            //     int iOSBuildNumber = 0;
            //     if (int.TryParse(PlayerSettings.iOS.buildNumber, out iOSBuildNumber))
            //     {
            //         iOSBuildNumber += 1;
            //         PlayerSettings.iOS.buildNumber = iOSBuildNumber.ToString();
            //         Debug.Log("iOS buildNumber incremented to: " + PlayerSettings.iOS.buildNumber);
            //     }
            // }

            if (BuildNumber)
            {
                BuildNumber.Value = currentVersion;
            }
        }
    }
}

#endif