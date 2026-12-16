# 离线试玩包

## 公开试玩页

[Tidewhirl 在线试玩](https://tidewhirl.mildwalnut512.chatgpt.site) 对访客开放。使用手机或电脑的现代浏览器即可。首次打开需下载游戏文件，存档按网址和浏览器分别保存。早期云开发环境的预览链接需要登录，不能用来分发试玩版。

公开版使用 `python3 Tools/Web/build.py Builds/Web/index.html` 生成的单文件，作为静态网站的 `dist/index.html` 部署。更新游戏后需重建并重新发布。发布后用未登录的客户端检查首页返回 HTTP 200、没有跳转到登录页，再比对解压后的响应正文与本地构建文件的 SHA-256 摘要。

## 本地构建

`Web.csproj` 通过仓库根目录的 [Directory.Build.props](../../Directory.Build.props) 读取 [Client/Tidewhirl/Assets](../../Client/Tidewhirl/Assets/) 下的 `Scripts/Core` 与 `Scripts/View`。浏览器端只提供画布、音效、输入、链接和本机存档。Unity 的宿主、Player、触控安全区和签名发布流程仍需单独验证。这个 HTML 不作为 Google Play 或 App Store 的提交包。

## 构建和运行

1. 安装 .NET 8 SDK 和 Python 3.9 或更高版本，初次还原需连接 NuGet。项目包含已导出的 PNG 和 WAV。若更改美术源文件，请先重新导出。
2. 在仓库根目录执行 `python3 Tools/Web/build.py`，默认输出 `Builds/Web/Tidewhirl.html`。可在命令末尾传入目标 HTML 的路径。若 `dotnet` 不在系统路径中，可把 `DOTNET` 环境变量指向该可执行文件。
3. 下载完整 HTML，在现代桌面浏览器中打开。若浏览器的安全策略拦截本地 HTML，可执行 `python3 -m http.server 5000 --bind 127.0.0.1 --directory Builds/Web`，打开 `http://127.0.0.1:5000/Tidewhirl.html`。手机请使用支持 WebAssembly、模块脚本与 DecompressionStream 的浏览器，系统文件预览器可能不会执行脚本。
4. 点击、触摸或滑动进行操作，手势结束时按起终点距离是否超过画布宽度 3% 判定滑动，Esc 对应游戏的返回。存档仅保留在当前浏览器来源，禁用本地存储时只在当前页面生效。下载后重命名文件、切换浏览器或更换网址时存档可能不继承。

## 实现和验证边界

- `build.py` 调用 `dotnet publish`，读取发行清单，打包 .NET 运行时、程序、PNG 和 WAV。离线文件使用 Blob 模块，打包时将运行时脚本中的 `import.meta.url` 定位基准改为 `document.baseURI`。所有模块由内存中的资源加载器提供，HTML 内嵌运行时和第三方许可声明。
- 画布按 CSS 像素映射实际设备像素，像素比最高为 3。触控坐标按同一比例缩放。首次触摸后创建音频上下文。
- 回归测试可使用 `python3 Tools/Web/smoke.py Builds/Web/Tidewhirl.html`。需要 Python Playwright 及 Chromium，可用 `CHROMIUM` 指定已安装的可执行文件。脚本在离线浏览器中仅注入 HTML，检查是否有额外 HTTP 请求、启动异常和空画面。它不会启用真实网络，也不会验证商店包或本地文件协议。

## 回放第一关

安装 Playwright 并准备 Chromium 后，运行 `python3 Tools/Web/playthrough.py Builds/Web/index.html`。测试将依次点击首关的十组换位，核验三星存档和第二关解锁，再切换地图与每日挑战。默认截图目录为 `Docs/Preview`，可通过 `--out` 更改。测试固定浏览器动画的时间步长以加快回放。若改动首关布局，应重新记录实际通过路径。
