# Tidewhirl · 美区首发材料

本目录是英语（美国）商店草稿、审核说明和网站模板。尚未发布网页、提交审核或取得商店链接。勾选项用于记录实际验收，平台要求和测试门槛见[双商店首发核对表](../Docs/store-checklist.md)，构建步骤见 [Unity 构建说明](../Docs/Unity构建.md)。

## 文本和审核材料

| 提交位置 | 材料 | 使用方式 |
| --- | --- | --- |
| App Store Connect | [名称](app-store/en-US/name.txt) · [副标题](app-store/en-US/subtitle.txt) · [关键词](app-store/en-US/keywords.txt) · [宣传文本](app-store/en-US/promotional_text.txt) · [完整描述](app-store/en-US/description.txt) | 建议 Games → Puzzle，视后台可选项补充 Casual。首版没有 What's New 字段。 |
| Google Play Console | [标题](google-play/en-US/title.txt) · [短描述](google-play/en-US/short_description.txt) · [完整描述](google-play/en-US/full_description.txt) · [版本说明](google-play/en-US/release-notes.txt) | 建议 Game → Puzzle。发布记录的版本说明按后台要求放入 en-US 语言组。 |
| 两店审核 | [审核说明](review-notes.txt) | 供 Apple App Review Notes 使用。Google 的 App access 可按实际情况选全部功能无需特殊访问，若需说明再引用。审核联系人另填后台私有字段。 |
| 对外网页 | [支持页模板](templates/support.html) · [隐私政策模板](templates/privacy.html) | 填入真实发行主体、联系方式和数据实践后，生成独立静态 HTML。 |
| 视觉材料 | [美术目录](Artwork/) | 正式提交前逐个核对文件、授权与尺寸。截图应来自最终移动端运行画面。 |

在仓库根目录运行 `python3 Store/prepare.py`，检查文案长度、关键词、模板字段。Apple 关键词和审核备注按 UTF-8 字节计数。脚本不会访问开发者账号或提交资料。

## 生成支持页和隐私政策

发行人先核实正式安装包及网站实际的数据处理情况，然后通过构建环境提供下列值。网页中的说明段落需要完整英文句子，脚本会转义 HTML。所有填入页面的内容都将公开，切勿放入私钥、密码或私人审核联系信息。

| 环境变量 | 发行人需提供的内容 |
| --- | --- |
| `PUBLISHER_NAME` | 与商店登记一致、可公开的发行主体名称 |
| `PUBLIC_EMAIL` | 玩家可访问、有人接收支持与隐私请求的邮箱 |
| `EFFECTIVE_DATE` | 经确认的政策生效日期，采用 YYYY-MM-DD 格式 |
| `SUPPORT_URL` 与 `PRIVACY_URL` | 两个独立、长期可访问的公开 HTTPS 地址，与 Unity 发布构建和后台填写值一致 |
| `APP_SERVICES` | 核实 Unity、系统诊断、插件与网络行为后，说明游戏服务接收哪些数据、目的、接收方、处理方式、保存与删除规则。确无传输时说明核实结果。 |
| `WEBSITE_DATA` | 说明网站服务商、访问日志、IP、Cookie、用途、共享范围、保存与删除方式。模板自身不含脚本、跟踪像素或外部字体。 |
| `SUPPORT_HANDLING` | 说明客服邮件处理方、安全措施、共享范围、保留期限或判定规则、删除办法与例外。 |

1. 按最终版本人工校对所有固定段落，包括本地存档范围、系统备份、邮件、第三方服务和适用地区条款。如实际行为有变化，先调整模板和商店声明。
2. 在同一环境运行 `python3 Store/prepare.py --pages`。缺少字段时会退出。成功后仅在 `Store/out/` 生成 `support.html` 和 `privacy.html`，不自动部署。不直接部署模板。
3. 分别部署到上述公开地址。用未登录的手机浏览器检查 HTTPS、正文、互链、邮件地址和区域访问，确保没有替换标记、编辑权限或登录页。随后从正式安装包打开两条链接复测。
4. 以正式二进制、SDK 清单与实测数据流填写 [Apple App Privacy](https://developer.apple.com/app-store/app-privacy-details/) 和 [Google Data safety](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en)。离线游玩、无广告和无内购不能单独证明没有收集数据。

## 截图与素材清单

- [ ] 确认图标和图像源文件授权。Google Play 图标为 512 × 512 的 32 位 PNG，置顶图为 1024 × 500 的 JPEG 或无透明度的 PNG。iOS 应用图标检查 1024 × 1024 原图及最终归档。
- [ ] 建议按以下顺序从发行候选包截取竖屏画面。保留原始画面和对应关卡号，文案只描述当屏可见的真实功能。
- [ ] Google Play 手机组准备 3–8 张 1080 × 1920 截图。Apple 按后台设备组准备中、大尺寸 iPhone 图，例如 1206 × 2622 与 1320 × 2868，使用无透明通道的 RGB 图片。提交当天核对 [Google 规格](https://support.google.com/googleplay/android-developer/answer/9866151?hl=en) 和 [Apple 规格](https://developer.apple.com/help/app-store-connect/reference/app-information/screenshot-specifications/)。

| 顺序 | 应捕捉的画面 | 可选英文配文 |
| --- | --- | --- |
| 1 | 主棋盘、剩余步数与目标颜色 | Swap gems to meet your goals |
| 2 | 沙层与特殊棋子同屏 | Clear the sand, layer by layer |
| 3 | Whirl 蓄满且可用 | Choose when to shuffle |
| 4 | 海岛地图与通关星级 | Explore six islands |
| 5 | 每日挑战开局，显示 25 步 | Make 25 moves count |
| 6 | Zen 棋盘及无限步数标识 | Try a longer chain in Zen mode |

## 发行人交接

- [ ] 定下发行主体、公开名、品牌与商标核验、最终应用标识符、首发地区、免费定价、版权、审核联系人。两家商店账号和协议均已具备相应发布权限。
- [ ] 核实签名 AAB、iOS 归档、真机测试、平台要求的测试资格与版本号。离线验收至少包括保存星级、恢复最高解锁关、UTC 换日、音效持久化和 Zen 记录。核对 120 关、六个岛屿、音效及菜单路径与英文文案一致。
- [ ] 按最终包填写年龄分级、目标受众、广告、应用访问、隐私与出口合规问题。复查付费入口、第三方跟踪及受众声明，无依据的选项保持待核实。
- [ ] 分别记录商店、构建号、Git 提交、提交时间、审核状态、审核反馈和上线地区。待美区公开商店可下载且首局验证通过后，再写入真实商店链接和验收日期。
