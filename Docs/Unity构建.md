# Tidewhirl · Unity 6 构建与交付

## 开发环境

用 Unity Hub 安装 [Unity 6000.3.30f1 LTS](https://unity.com/releases/editor/whats-new/6000.3.30f1)，修订号 `2fdaaa454674`。按所用方案[激活许可证](https://docs.unity.com/en-us/hub/manage-license)。在 Hub 增加 Android Build Support、Android SDK & NDK Tools、OpenJDK 和 iOS Build Support。使用 Hub 随附的 Android 工具链，确认 SDK Platforms 包含 API 36。

在 Unity Hub 中选择“添加本地项目”，选中 [Client/Tidewhirl/](../Client/Tidewhirl/)，等待首次导入，在 Project 窗口打开 `Assets/Scenes/Main.unity`，选择竖屏比例并按 Play。场景没有预置物体，游戏通过 `RuntimeInitializeOnLoadMethod` 初始化。相机、声音和界面在运行时创建。项目使用内置渲染管线、Gamma 色彩空间、传统输入和本地资源。服务设置中关闭广告、分析、购买和崩溃上报。商店隐私声明仍需结合最终二进制与网络实测核对。

下表中的 `Assets/`、`Packages/` 和 `ProjectSettings/` 均相对于 `Client/Tidewhirl/`。Unity 编辑器和工程内部的资源路径保持 `Assets/...`。从仓库根目录定位同一资源时加上 `Client/Tidewhirl/` 前缀。

| 设置 | 位置与约定 |
|---|---|
| 标题、版本与应用 ID | `ProjectSettings/ProjectSettings.asset` 的 `productName`、`bundleVersion`、`applicationIdentifier`。当前暂定 `com.linwansha.tidewhirl`，首次注册前确认开发者主体及可用性 |
| 唯一场景 | `ProjectSettings/EditorBuildSettings.asset` 的路径和 GUID 必须与 `Assets/Scenes/Main.unity.meta` 一致 |
| 导入规则 | `Assets/Editor/ArtImporter.cs` 处理 `Assets/Resources/Art/**/*.png`，保留透明度，禁用纹理压缩、Mip Map、非二次幂缩放，采用双线性过滤，最大边长 2048 |
| 图标 | `Assets/Brand/AppIcon.png` 为 1024 × 1024 RGB，构建入口按 Unity 返回的尺寸列表分配默认图标与平台图标，Android 使用 Legacy 图标。归档后核查 Android 形状裁切及 iOS 图标目录 |
| 发布构建 | `Tools/Unity/build.sh` 调用 `Assets/Editor/MobileBuild.cs`，配置签名、构建号、公开链接和输出目录。编辑器普通 Build 按钮不执行这套发布流程 |

## 执行命令

在仓库根目录使用 macOS 或 Linux 的 Bash。脚本会检测 Hub 默认路径。自定义安装可将 `UNITY_EDITOR` 指向 Unity **可执行文件**，macOS 需包含 `Unity.app/Contents/MacOS/Unity`。每次调用只复制 `Client/Tidewhirl/` 内的 `Assets`、`Packages` 和 `ProjectSettings` 到仓库的 `Builds/` 临时子目录，退出时清理，避免签名信息写回源工程。首次导入可能较慢。日志位于 `Logs/unity-<模式>.log`。仅在命令返回成功后使用本次产物。

| 命令 | 输入 | 产物 |
|---|---|---|
| `Tools/Unity/build.sh apk` | 已激活编辑器、Android 模块 | `Builds/Android/Tidewhirl-dev.apk`，开发构建，调试签名，包名后缀 `.dev` |
| `Tools/Unity/build.sh aab` | 公共发布变量和 Android 上传密钥 | `Builds/Android/Tidewhirl.aab`，正式签名 Android App Bundle |
| `Tools/Unity/build.sh ios` | 公共发布变量和 Apple 开发团队 ID | `Builds/iOS/Unity-iPhone.xcodeproj`，需继续归档和签名 |

Android 均使用 IL2CPP、ARM64、最低 API 26、目标 API 36。开发包可用 `adb install -r Builds/Android/Tidewhirl-dev.apk` 测试，开发与正式版本存档独立。AAB 使用上传密钥签名，Play 分发采用 Play App Signing。用 JDK 的 `jarsigner -verify -verbose -certs Builds/Android/Tidewhirl.aab` 核实签名，并用 `keytool -printcert -jarfile Builds/Android/Tidewhirl.aab` 对照上传证书指纹。通过 Play 内测检查分包安装、16 KB 内存页兼容性、隐私链接和恢复存档。

### 发布时的环境变量

通过本机凭据管理器或 CI 密钥库注入变量。不要把私钥、密钥库、访问令牌或密码写进仓库、命令行参数或日志。凭据在构建机本地使用，公开链接会打入客户端。

| 变量 | 使用范围 | 要求 |
|---|---|---|
| `BUILD_NUMBER` | aab、ios | 从 1 开始递增的十进制整数，最大 2100000000，同步为 Android versionCode 或 iOS buildNumber |
| `SUPPORT_URL`、`PRIVACY_URL` | aab、ios | 支持页与隐私页的公开 HTTPS 地址，先用匿名浏览器核实可用性和正文。脚本做基本格式检查 |
| `ANDROID_KEYSTORE`、`ANDROID_KEY_ALIAS` | aab | 上传密钥库文件的绝对路径及其中的私钥别名 |
| `ANDROID_KEYSTORE_PASS`、`ANDROID_KEY_PASS` | aab | 密钥库和对应私钥的密码 |
| `APPLE_TEAM_ID` | ios | 已授权团队的 10 位大写字母与数字 ID。自动签名的凭据和权限在 Xcode 归档时验证 |

正式构建在临时工程内写入 `Assets/Resources/PublicLinks.json`，包含 `support` 与 `privacy` 两个字符串字段，运行时通过 `Resources.Load<TextAsset>("PublicLinks")` 获取。开发包默认不嵌入发布链接。正式版本若缺少变量会停止。实际发布前在手机上打开两个入口，检查链接、目标内容和返回游戏操作。

### iOS 归档

导出目标为 iPhone、最低 iOS 15.0、真机 SDK。为了保护已有的 Xcode 改动，重复导出前先移动原 `Builds/iOS`。根据 [Unity iOS 构建流程](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-building-and-delivering/build-process)，导出后在具备权限的 Mac 上使用当前受支持的 Xcode 和 iOS SDK。按 [Apple 提交要求](https://developer.apple.com/app-store/submitting/)复核版本。最低运行系统与构建 SDK 是两个不同的值。

1. 在 Xcode 打开 `Builds/iOS/Unity-iPhone.xcodeproj`。确认 `Unity-iPhone` 的 Bundle Identifier、Signing & Capabilities、开发团队、签名证书与描述文件。签名身份需与 App Store Connect 的同一应用记录匹配。
2. 选择任意真机目标，使用 Product → Archive。也可在已完成签名配置的 Mac 运行以下命令。

```bash
xcodebuild -project Builds/iOS/Unity-iPhone.xcodeproj \
  -scheme Unity-iPhone -configuration Release \
  -destination 'generic/platform=iOS' \
  -archivePath "$PWD/Builds/Tidewhirl.xcarchive" archive
```

3. 在 Organizer 检查归档、图标、隐私报告和签名，执行 Validate App，再选择 Distribute App → App Store Connect。上传、TestFlight、提交审核、正式分发分别记录结果。导出 Xcode 工程成功只确认了第一阶段。

## 可独立执行的 C# 编译检查

`Tools/Unity/check-csharp.sh` 使用 .NET SDK 8 的 Roslyn 和 Unity 6 官方编辑器中的托管程序集。macOS 可将 `UNITY_MANAGED` 指向 `Unity.app/Contents/Managed/UnityEngine`，Linux 示例见下。

```bash
export UNITY_MANAGED="$HOME/Unity/Hub/Editor/6000.3.30f1/Editor/Data/Managed/UnityEngine"
Tools/Unity/check-csharp.sh
```

检查对 Android 和 iOS 分别编译运行时、编辑器环境下的运行时，以及独立的编辑器程序集。遵循 C# 9 和 .NET Standard 2.1。此项检查可提前发现类型和 API 错误。资源导入、实际场景初始化、IL2CPP、Gradle、Xcode 和真机行为均需另外验证。勿将 Unity 程序集复制进项目或发布包以外的代码交付物。
