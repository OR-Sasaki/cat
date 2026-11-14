using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace Editor
{
    /// iOS ビルド時、EDM4U が生成した Podfile へ Pods の Deployment Target を引き上げる post_install を追記する
    /// 広告 SDK の podspec は iOS 10.0〜13.0 を指定しており、Pods の各ターゲットがその値になる。
    /// Xcode 27 は 15.0 未満をエラーにするため、Player Settings の Target minimum iOS Version まで揃える
    public static class PodsDeploymentTargetPostProcessor
    {
        /// 同じ Podfile へ二重に追記しないための目印
        const string Marker = "# PodsDeploymentTargetPostProcessor";

        /// EDM4U は 40 で Podfile を生成し、50 で pod install する。その間に差し込む
        [PostProcessBuild(45)]
        public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
        {
            if (target != BuildTarget.iOS) return;

            var podfilePath = Path.Combine(pathToBuiltProject, "Podfile");
            if (!File.Exists(podfilePath)) return;

            var podfile = File.ReadAllText(podfilePath);
            if (podfile.Contains(Marker)) return;

            // CocoaPods は post_install を 1 つしか許さない
            if (podfile.Contains("post_install"))
            {
                Debug.LogWarning("[PodsDeploymentTargetPostProcessor] Podfile に別の post_install があるため追記しない。Pods の Deployment Target は手動で揃えること。");
                return;
            }

            var minimumVersion = PlayerSettings.iOS.targetOSVersionString;
            var hook = $@"
{Marker}
post_install do |installer|
  installer.pods_project.targets.each do |pod_target|
    pod_target.build_configurations.each do |config|
      current = config.build_settings['IPHONEOS_DEPLOYMENT_TARGET']
      if current && Gem::Version.new(current) < Gem::Version.new('{minimumVersion}')
        config.build_settings['IPHONEOS_DEPLOYMENT_TARGET'] = '{minimumVersion}'
      end
    end
  end
end
";
            File.AppendAllText(podfilePath, hook.Replace("\r\n", "\n"));
            Debug.Log($"[PodsDeploymentTargetPostProcessor] Pods の Deployment Target を {minimumVersion} 以上へ揃える post_install を Podfile へ追記した。");
        }
    }
}
