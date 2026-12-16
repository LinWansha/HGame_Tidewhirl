using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Tidewhirl
{
    // Entrypoints for Tools/Unity/build.sh. Only modify the disposable project copy.
    public static class MobileBuild
    {
        const string Scene = "Assets/Scenes/Main.unity";
        const string LinksPath = "Assets/Resources/PublicLinks.json";

        [Serializable]
        sealed class ReleaseLinks
        {
            public string support;
            public string privacy;
        }

        public static void DevelopmentApk() => Build(BuildTarget.Android, true, "Android/Tidewhirl-dev.apk");
        public static void ReleaseAab() => Build(BuildTarget.Android, false, "Android/Tidewhirl.aab");
        public static void ExportIos() => Build(BuildTarget.iOS, false, "iOS");

        static string Required(string name)
        {
            string value = Environment.GetEnvironmentVariable(name);
            if (string.IsNullOrWhiteSpace(value)) throw new BuildFailedException("Missing " + name);
            return value;
        }

        static string PublicUrl(string name)
        {
            string value = Required(name).Trim();
            if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
                uri.Scheme != Uri.UriSchemeHttps || uri.UserInfo.Length != 0 ||
                uri.IsLoopback || uri.HostNameType != UriHostNameType.Dns || !uri.Host.Contains(".") ||
                Regex.IsMatch(uri.Host, @"(^|\.)(local|test|example|invalid|example\.(com|org|net))$",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                throw new BuildFailedException(name + " must be a public HTTPS URL.");
            return uri.AbsoluteUri;
        }

        static int ReleaseNumber()
        {
            if (!int.TryParse(Required("BUILD_NUMBER"), NumberStyles.None, CultureInfo.InvariantCulture,
                    out var number) || number < 1 || number > 2100000000)
                throw new BuildFailedException("BUILD_NUMBER must be between 1 and 2100000000.");
            return number;
        }

        static void Build(BuildTarget target, bool development, string name)
        {
            string staging = Path.GetFullPath(Required("TIDEWHIRL_STAGING"));
            if (staging != Directory.GetParent(Application.dataPath).FullName ||
                !File.Exists(Path.Combine(staging, ".tidewhirl-staging")))
                throw new BuildFailedException("Use Tools/Unity/build.sh to create an isolated build.");
            if (Application.unityVersion != "6000.3.30f1")
                throw new BuildFailedException("Expected Unity 6000.3.30f1, got " + Application.unityVersion);
            if (EditorUserBuildSettings.activeBuildTarget != target ||
                !BuildPipeline.IsBuildTargetSupported(BuildPipeline.GetBuildTargetGroup(target), target))
                throw new BuildFailedException("Check the installed build support module for " + target);
            if (!File.Exists(Scene) || File.Exists(LinksPath))
                throw new BuildFailedException("Check Main.unity and remove any stale generated PublicLinks.json.");
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(ArtImporter.Icon);
            if (!icon || icon.width != 1024 || icon.height != 1024)
                throw new BuildFailedException("Expected a 1024 x 1024 image at " + ArtImporter.Icon);
            SetIcons(NamedBuildTarget.Unknown, icon);
            SetIcons(target == BuildTarget.Android ? NamedBuildTarget.Android : NamedBuildTarget.iOS, icon);

            int buildNumber = development ? 1 : ReleaseNumber();
            string output = Path.Combine(staging, "Output", name);
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            try
            {
                if (!development)
                {
                    var links = new ReleaseLinks { support = PublicUrl("SUPPORT_URL"), privacy = PublicUrl("PRIVACY_URL") };
                    File.WriteAllText(LinksPath, JsonUtility.ToJson(links), new UTF8Encoding(false));
                    AssetDatabase.ImportAsset(LinksPath, ImportAssetOptions.ForceSynchronousImport);
                    if (AssetDatabase.LoadAssetAtPath<TextAsset>(LinksPath) == null)
                        throw new BuildFailedException("Could not import the release links.");
                }

                if (target == BuildTarget.Android) ConfigureAndroid(development, buildNumber);
                else ConfigureIos(buildNumber);

                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { Scene },
                    target = target,
                    locationPathName = output,
                    options = BuildOptions.StrictMode | (development ? BuildOptions.Development : BuildOptions.None)
                });
                if (report == null || report.summary.result != BuildResult.Succeeded)
                    throw new BuildFailedException("Build failed for " + name + ". Check the Unity log.");
                Debug.Log("Tidewhirl built " + name + " " + PlayerSettings.bundleVersion + " (" + buildNumber + ")");
            }
            finally
            {
                if (target == BuildTarget.Android)
                {
                    PlayerSettings.Android.keystorePass = "";
                    PlayerSettings.Android.keyaliasPass = "";
                }
                if (File.Exists(LinksPath)) AssetDatabase.DeleteAsset(LinksPath);
            }
        }

        static void SetIcons(NamedBuildTarget target, Texture2D source)
        {
            // Unity ignores an array that does not match the platform's complete list of sizes.
            int count = PlayerSettings.GetIconSizes(target, IconKind.Any).Length;
            if (count == 0) return;
            var icons = new Texture2D[count];
            Array.Fill(icons, source);
            PlayerSettings.SetIcons(target, icons, IconKind.Any);
        }

        static void ConfigureAndroid(bool development, int buildNumber)
        {
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            EditorUserBuildSettings.buildAppBundle = !development;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
            PlayerSettings.Android.bundleVersionCode = buildNumber;
            PlayerSettings.Android.useCustomKeystore = !development;
            if (development)
            {
                string id = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, id + ".dev");
                return;
            }

            string key = Required("ANDROID_KEYSTORE");
            if (!Path.IsPathRooted(key) || !File.Exists(key))
                throw new BuildFailedException("ANDROID_KEYSTORE must point to an existing absolute file path.");
            PlayerSettings.Android.keystoreName = key;
            PlayerSettings.Android.keystorePass = Required("ANDROID_KEYSTORE_PASS");
            PlayerSettings.Android.keyaliasName = Required("ANDROID_KEY_ALIAS");
            PlayerSettings.Android.keyaliasPass = Required("ANDROID_KEY_PASS");
        }

        static void ConfigureIos(int buildNumber)
        {
            string team = Required("APPLE_TEAM_ID");
            if (!Regex.IsMatch(team, @"\A[A-Z0-9]{10}\z"))
                throw new BuildFailedException("APPLE_TEAM_ID must contain 10 uppercase letters or digits.");
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneOnly;
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
            PlayerSettings.iOS.buildNumber = buildNumber.ToString(CultureInfo.InvariantCulture);
            PlayerSettings.iOS.appleDeveloperTeamID = team;
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;
        }
    }
}
