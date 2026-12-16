# HGame_Tidewhirl

**[Play Tidewhirl · 免登录在线试玩](https://tidewhirl.mildwalnut512.chatgpt.site)**
用手机或电脑浏览器打开即可。滑动相邻宝石，或依次点选两枚宝石。进度保存在当前浏览器中。

**Tidewhirl** 是一款面向海外英语市场的竖屏海岛三消游戏，使用 Unity 6.3 LTS。六座岛屿共 120 关，另有每日 25 步挑战和不限步数的 Zen 模式。进度保存在本机。当前版本没有账号、广告或内购。

<p align="center">
<img width="23%" src="Docs/Preview/level.png" alt="首关收集红心与贝壳">
<img width="23%" src="Docs/Preview/result.png" alt="首关三星结算">
<img width="23%" src="Docs/Preview/islands.png" alt="海岛地图">
<img width="23%" src="Docs/Preview/daily.png" alt="每日挑战">
</p>

上图来自同源 C# 浏览器试玩版。Unity 原生包尚待签名和真机验收，两家商店均未提审。详见[验证记录](Docs/验证记录.md)。

## 玩法

- 滑动一格，或依次点选相邻的两个棋子。横排或竖排连成三个即可消除。首关把左上角的紫贝壳向右滑动，可完成第一次范围合成。
- 四连生成直线棋子，五连生成彩虹珍珠，T 形或 L 形生成范围棋子。两个特殊棋子相邻时可以直接交换组合。
- 连锁与特殊棋子为 **Whirl** 充能。满五格后，直接点 Whirl 可重排。先点一枚普通棋子再点 Whirl，可将它变成彩虹珍珠。两种操作均不消耗移动步数。
- 左上角暂停菜单可切换模式、查看教程和控制声音。右上角地图可重玩已解锁关卡。Daily run 按 UTC 日期生成。Zen mode 记录单局最高分。

## 仓库结构

**Unity Hub 只需添加 [Client/Tidewhirl/](Client/Tidewhirl/)**。Git 操作、测试和构建命令都从仓库根目录执行。

```text
HGame_Tidewhirl/
├── Client/Tidewhirl/       Unity 6 客户端
│   ├── Assets/             场景、脚本和运行时资源
│   ├── Packages/           Unity 依赖
│   └── ProjectSettings/    引擎版本和平台配置
├── ArtSource/              美术源文件和生成脚本
├── Docs/                   产品调研、设计、工程文档和验证记录
├── Store/                  商店文案、发行素材和支持页模板
├── Tests/                  规则测试和交互回放
└── Tools/                  Unity 打包、网页试玩构建和工程检查
```

## 在本地运行

**Unity**　用 Unity Hub 安装 `6000.3.30f1` 和对应平台模块，选择 `Client/Tidewhirl/`，在编辑器中打开 [Assets/Scenes/Main.unity](Client/Tidewhirl/Assets/Scenes/Main.unity)，选择竖屏并运行。场景由脚本在运行时初始化。命令行构建和签名配置见 [Unity 构建](Docs/Unity构建.md)。

**浏览器**　安装 .NET 8 SDK 和 Python 3.9+，在仓库根目录执行下列命令。首次构建需还原 NuGet 依赖。生成的 HTML 可独立保存，运行时无需联网。

```sh
python3 Tools/Web/build.py Builds/Web/index.html
python3 -m http.server 3000 --bind 127.0.0.1 --directory Builds/Web
```

打开 [本机试玩页](http://127.0.0.1:3000/)。浏览器和 Unity 共享关卡、交互、界面与动画源码。浏览器版本使用 .NET WebAssembly 和 Canvas。[构建与测试说明](Tools/Web/README.md)。

## 项目资料

| 想了解的内容 | 入口 |
| --- | --- |
| 选型和海外竞品 | [收入排名与估算](Docs/mass.md) · [15 张榜单的采样记录](Docs/gross.csv) · [全球活跃度](Docs/active.md) |
| 关卡设计 | [玩法、计分、生成与调优](Docs/关卡设计.md) |
| 工程开发 | [代码结构、资源和变更流程](Docs/开发流程.md) · [验证记录](Docs/验证记录.md) |
| 打包与分发 | [Unity 移动端构建](Docs/Unity构建.md) · [双商店上架清单](Docs/store-checklist.md) |
| 发行素材 | [英文文案、审核说明、隐私和支持模板](Store/README.md) · [图标与置顶图](Store/Artwork/) |

项目沿用仓库的 [MIT 许可证](LICENSE)。Fredoka 字体单独适用 [SIL Open Font License](ArtSource/Fonts/OFL.txt)。浏览器构建附带 .NET 运行时及相关第三方许可。仓库不含 Unity 编辑器、原生工具链或发行凭据。
