# 双商店首发核对表

2026-12-16 查阅 Apple、Google 官方公开要求。适用范围为 Unity 6 手机竖屏游戏，拟免费分发，离线游玩，无账号、广告或内购。以下各项均需按实际发行包和对应开发者后台验收。未勾选项不代表已通过。

## 发布前先确定

- [ ] 核对游戏名称、图标、字体、声音与美术的授权，确认发行主体、首发地区、对外客服邮箱和审核联系人。按目标地区核实法规。若在欧盟 App Store 分发，根据实际情况申报[交易者身份及公开联系方式](https://developer.apple.com/help/app-store-connect/manage-compliance-information/manage-european-union-digital-services-act-trader-requirements/)。
- [ ] 确认包名与定价。Google Play [包名永久且不能重用](https://support.google.com/googleplay/android-developer/answer/9859152?hl=en)。[一旦免费提供，同一包不能改为付费下载](https://support.google.com/googleplay/android-developer/answer/6334373?hl=en)。Apple 核对 Bundle ID、SKU 和开发团队。
- [ ] 发布可匿名访问、无地域限制的隐私政策网页及支持页面，提供真实联系方式。游戏内提供明显的隐私链接和客服入口。隐私页写清游戏或发行主体、收集和共享情况、用途、保存与删除方式、联系方式，核对本地存档与系统备份行为。Google 不接受 PDF 或访客可编辑的政策。[Google 用户数据](https://support.google.com/googleplay/android-developer/answer/10144311?hl=en) · [Apple 审核指南 1.5 和 5.1.1](https://developer.apple.com/app-store/review/guidelines/)
- [ ] 检查发行包的权限、Unity 服务、所有插件、真机联网行为和崩溃报告。仅在确认符合两家各自定义后申报无数据收集。无广告或支持离线游玩本身不足以作出该声明。[Google Data safety](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en) · [Apple App Privacy](https://developer.apple.com/app-store/app-privacy-details/)
- [ ] 使用合法激活的 Unity 6 和对应平台模块构建 Release 版。私钥、证书、密码与服务账号仅存入安全凭据库。真机检查首启、断网、教程、拖放边缘、前后台切换、中断恢复、存档、音效、异形屏、安全区和不同尺寸。留存设备型号、系统版本、结果、日志与缺陷复测记录。

## Google Play

- [ ] 进入 [Play Console](https://play.google.com/console/)，核对账号验证、分发协议和正式发布权限。[注册费](https://support.google.com/googleplay/android-developer/answer/6112435?hl=en)为一次性 25 美元。新个人账号还需按提示用 Play Console 移动端[验证实体 Android 设备](https://support.google.com/googleplay/android-developer/answer/14316361?hl=en)。
- [ ] 选择游戏、语言、地区、定价和支持邮箱。自 2026-08-31 起手机新应用的 [targetSdk 至少为 36](https://developer.android.com/google/play/requirements/target-sdk)。建议使用 IL2CPP + ARM64，核实[64 位架构](https://developer.android.com/google/play/requirements/64-bit)，检查所有原生库的 ELF 和 APK 对齐，在 [16 KB 页环境](https://developer.android.com/guide/practices/page-sizes)运行。
- [ ] 使用上传密钥[签名 AAB 并配置 Play App Signing](https://developer.android.com/studio/publish/app-signing)。递增 versionCode，检查分包安装、签名证书、合并后的 Manifest 和预发布报告。保留符号文件用于故障定位。
- [ ] [填写商店资料](https://support.google.com/googleplay/android-developer/answer/9859152?hl=en)，名称、短描述、完整描述分别不超过 30、80、4000 字符。按实际内容完成[受众、分级、访问限制、广告等声明](https://support.google.com/googleplay/android-developer/answer/9859455?hl=en)。即使不收集数据，进入封测或正式发布也要填写 Data safety。
- [ ] 按[素材规格](https://support.google.com/googleplay/android-developer/answer/9866151?hl=en)准备 512×512 的 32 位 PNG 图标（含 Alpha 通道，最多 1024 KB）和 1024×500 的置顶图（JPEG 或无 Alpha 的 24 位 PNG）。手机截图 2–8 张，单张不超过 8 MB。建议至少 3 张 1080×1920 的 9∶16 真实游戏画面，满足相关推荐位的截图条件。
- [ ] 建议先内测。**2023-11-13 后创建的个人开发者账号**需[封闭测试](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en)。申请时至少 12 位测试者已连续加入该封测满 14 天。记录真实反馈、改动和复测，再从控制台申请生产访问权限。内测不能替代此项，满期也不会自动上线。
- [ ] 取得权限后[创建正式版本](https://support.google.com/googleplay/android-developer/answer/9859348?hl=en)，检查版本说明、覆盖地区和发布设置，发送审核，核对实际发布状态。

## Apple App Store

- [ ] 核实 [Apple Developer Program](https://developer.apple.com/programs/enroll/) 会籍和协议。标准年费 99 美元，地区价格及豁免以苹果为准。[创建 App 记录](https://developer.apple.com/help/app-store-connect/create-an-app-record/add-a-new-app/)，确认 Bundle ID 与 Xcode 一致。提交审核需要 Account Holder、Admin 或 App Manager 权限。
- [ ] Unity 导出 iOS 工程，在 macOS 配置签名团队、分发证书与描述文件或自动签名。根据[生效要求](https://developer.apple.com/support/upcoming-requirements/)，2026-04-28 起使用 Xcode 26+ 和 iOS 26 SDK+，2026-09-09 起最低系统版本设为 iOS 13 或更高。若在 2027 年 4 月或之后提交，按[新要求](https://developer.apple.com/app-store/submitting/)使用 iOS 27 SDK+ 并将最低系统版本设为 iOS 15+。构建 SDK 版本和玩家最低系统版本是两个设置。
- [ ] 在 Xcode 工程中配置[应用图标](https://developer.apple.com/help/app-store-connect/manage-app-information/add-an-app-icon/)。归档后核验隐私报告、PrivacyInfo.xcprivacy 和需说明用途的 API。UnityFramework 在 [Apple 指定 SDK 名单](https://developer.apple.com/support/third-party-SDK-requirements/)中，需包含隐私清单，若作为二进制依赖还需相应签名。Validate 后[上传构建](https://developer.apple.com/help/app-store-connect/manage-builds/upload-builds/)，建议通过 TestFlight 验证。
- [ ] 补齐[名称与副标题](https://developer.apple.com/help/app-store-connect/reference/app-information/app-information/)（各最多 30 字符）、[关键词](https://developer.apple.com/help/app-store-connect/reference/app-information/platform-version-information/)（最多 100 字节）、说明、支持网址、隐私、分级、版权、[出口合规](https://developer.apple.com/help/app-store-connect/manage-app-information/overview-of-export-compliance/)、定价、地区及审核联系方式。审核备注写清无需登录和核心玩法入口。
- [ ] 依据[截图规格](https://developer.apple.com/help/app-store-connect/reference/app-information/screenshot-specifications/)准备 iPhone 中尺寸灵动岛屏幕截图（如 1206×2622），另备大尺寸（如 1320×2868）。支持 iPad 时加 13 英寸组（如 2064×2752）。每个必需尺寸 1–10 张 JPEG 或 PNG，不含 Alpha 通道和透明度。按提交时后台的设备分组复核。两店均应使用最终应用的实际运行画面。
- [ ] [选定已处理的构建](https://developer.apple.com/help/app-store-connect/manage-submissions-to-app-review/submit-an-app/)，核对自动或手动发布方式。点击 Add for Review 后，仍须在审核草稿中点击 Submit for Review。跟进审核消息及实际可下载状态。

## 发布凭据

每个平台分别留存 Git 提交号、版本号、构建号、文件 SHA-256、测试结果、提交时间、审核状态、地区和公开商店链接。只有在目标地区可从商店安装并完成首局后，才记录上线成功。
