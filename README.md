# SharpKit

C# 学习与实验工具箱。名字来自 `#` 的读法 sharp + kit（工具箱）：既放跟书和教程练手写下的语法练习，也放随手刷到想法时的实现，以及后面要做的小工具原型。

- 目标框架：`net10.0`（C# 14，控制台应用，`ImplicitUsings` + `Nullable` 均开启）
- 命名空间：`SharpKit`
- 当前入口：`Binary.Subtract` / `Binary.Multiply` / `Binary.Bit`（其余章节调用被注释）

## 0. 这个仓库准备装什么

| 方向 | 形态 | 状态 |
|---|---|---|
| C# 语法与知识点练习 | 就是当前这个控制台项目 | 进行中 |
| Godot 里的 C# 脚本 | Godot 项目（`project.godot` 驱动，独立目录） | 待建 |
| WPF / WinForms 小应用 | 各自独立 csproj（`UseWPF` / `UseWindowsForms`） | 待建 |
| 射频测试上位机 + 工业通讯 | 独立 csproj，串口 / Modbus / TCP 等 | 待建 |

这些方向的目标框架、依赖、调试方式都不一样，**不要挤进同一个 csproj**。等第二个项目落地时，把现有控制台项目挪到 `src/Console/`，新项目各占 `src/<名字>/`，再逐个 `dotnet sln add` 挂到根目录的 `SharpKit.sln` 上。现在只有一个项目，先不折腾目录结构。

---

## 1. 环境要求

| 组件 | 要求 | 说明 |
|---|---|---|
| .NET SDK | **10.0.400 或更高** | ⚠️ 硬要求，不是推荐项。Dev Kit 11 的工作区工具链跑在 .NET 10 上，低于此版本会构建失败（见第 6 节 MSB4062）。两台机器必须一致 |
| VS Code | 1.106 及以上 | C# 扩展的 `engines` 要求 |
| C# 扩展 `ms-dotnettools.csharp` | **11.x** | 本机实测 11.10.7 |
| C# Dev Kit `ms-dotnettools.csdevkit` | **11.x** | 本机实测 11.12.10。⚠️ 必须与 C# 扩展同为 11 大版本 |
| .NET Install Tool | 自动安装 | 上面两个扩展的依赖，无需手动装 |

一条命令核对扩展版本：

```bash
code --list-extensions --show-versions | grep dotnettools
```

两台机器的 `csharp` 与 `csdevkit` **主版本号都必须是 11**。补丁号不要求完全相同，但不要出现「C# 11.x + Dev Kit 3.x」这种跨代混搭——那是这个仓库历史上连踩三个报错的根源。

SDK 版本由 `global.json` 钉住：

```json
{ "sdk": { "version": "10.0.400", "rollForward": "latestFeature" } }
```

意思是「至少要 10.0.4xx，可以向上用更高的 10.x 补丁/功能带，但不许退到 SDK 9」。所以哪天某台机器只装了 SDK 9，会立刻报 `NETSDK1141`，而不是变成一堆看不懂的编译错误。

> 历史注记：早期本仓库曾锁在 `csharp 2.160.4` + `csdevkit 3.40.215`（老工具链），现已统一升级到 11.x + `net10.0`。如果你在别的文档里看到那套版本号，是过期的。

---

## 2. 首次在另一台机器跑通

```bash
# ① 克隆（地址换成你的远程仓库）
git clone <仓库地址> D:\Project\Csharp\SharpKit
cd D:\Project\Csharp\SharpKit

# ② 用 VS Code 打开「文件夹」，不要只打开单个 .cs 文件
code .
```

**③ 确认环境**：`dotnet --version` 为 `10.0.4xx` 或更高；扩展是 11.x 的 C# + Dev Kit（对照第 1 节命令）。缺 Dev Kit 就装：

```bash
code --install-extension ms-dotnettools.csdevkit
```

**④ 运行**，两种方式任选：

```bash
dotnet run              # 终端方式
```

或在 VS Code 里按 `F5`。Dev Kit 11 的调试器会自动从 csproj 推构建和启动参数，**不需要** `tasks.json` 里的 `build` 任务参与。

首次打开会自动 restore 并生成 `obj/`、`bin/`、`.vs/`，耗时几十秒属正常。

### 期望输出

```text
2
System.Int32
36
十进制原值：-9，二进制表示：1111_1111_1111_1111_1111_1111_1111_0111
```

看到这四行就说明环境完全跑通了。

> 构建时会报 2 个 `CS0219` 警告（`chapter4/元组.cs` 里 `person2`、`person3` 赋值未使用），这是练习代码本身的预期现象，不影响运行。

---

## 3. 目录结构

```text
SharpKit/
├── SharpKit.sln              解决方案：Dev Kit 11 按它加载项目，并把可执行目标交给 dotnet 调试器
├── SharpKit.csproj          项目定义：net10.0 / Exe / ImplicitUsings / Nullable
├── global.json               钉住 .NET SDK 10.0.4xx，防止误用 SDK 9
├── .editorconfig             缩进 4 空格、CRLF、末尾换行，跨机器统一
├── .gitattributes            行尾由仓库统一管理，避免「整文件假 diff」
├── Program.cs               入口 Main，注释行用来切换当前练习的章节
├── Binary.cs                位运算实现 Add / Negate / Subtract / Multiply / Bit
├── Logic.cs                 逻辑门：and or not xor xnor nor nand
├── chapter4/
│   ├── NullOperator.cs      class NullOperator — 条件运算符 ?:、空合并 ??、空条件访问 ?.
│   ├── switch关键字.cs       class SwitchKeyword — switch 模式匹配 + when 守卫
│   └── 元组.cs               class Tuple — 具名元组、元素名推断、元组解构
├── chapter5/
│   └── ref传引用.cs          class Ref — ref 参数 + 元组解构完成变量交换
├── .vscode/
│   ├── launch.json          F5 调试配置（type: dotnet，指向 SharpKit.csproj）
│   ├── tasks.json           build / publish / watch 手动任务
│   └── extensions.json      打开仓库时提示安装推荐扩展
└── .gitignore               只提交源码与配置，排除构建产物
```

`bin/`、`obj/`、`.vs/` 均为本机生成物，**不进仓库**，克隆后自动重建。产物路径是 `bin/Debug/net10.0/SharpKit.dll`。

---

## 4. 怎么加一个新练习

1. 在对应章节目录新建 `.cs` 文件，放进对应的子命名空间（`SharpKit.Chapter4` / `SharpKit.Chapter5`），写 `public static class Xxx`，方法用 `public static void m()`。**整个项目只有一个 `Main`**（在 `Program.cs`），不要在别处再建 `Main`。
2. 到 `Program.cs` 里把要跑的那一行取消注释，其余保持注释——同一时刻只留一个入口调用：
   ```csharp
   // Chapter4.NullOperator.m();
   // Chapter4.Tuple.m();
   // Chapter4.SwitchKeyword.m();
   Chapter5.Ref.m();
   ```
   注意调用名是**类名**不是文件名：`switch关键字.cs` 里的类是 `SwitchKeyword`，`元组.cs` 里的是 `Tuple`。
3. `dotnet run` 或 `F5` 验证。

---

## 5. 日常在两台机器之间同步

```bash
git pull        # 开始前先拉
# ...改代码...
git add -A
git commit -m "说明这次改了什么"
git push        # 结束推上去
```

三条硬性约定：

1. **不要手工拷贝 `bin/`、`obj/`、`.vs/`**。`obj/project.assets.json` 里记录的是本机的 SDK 路径和 NuGet 包路径，拷到另一台机器会出现还原失败、`NETSDK1004` 等看不出原因的报错。让目标机器自己 restore。
2. **不要手工改 `.vscode/launch.json` 的调试类型**。它只写 `type: dotnet` + `projectPath`，不含任何绝对路径或 TFM，靠 Dev Kit 自己解析。改了反而两边不一致。
3. **改完先 build 再 commit**，避免把编译不过的状态推上去。

行尾不用各自配 `core.autocrlf`——仓库里已有 `.gitattributes`（`* text=auto`），索引统一存 LF，检出按平台默认。所以换行符不会再造成「每个文件都被修改」的假 diff。

---

## 6. 常见问题

**Q: 一打开就弹「需要 C# 开发工具包版本 11 或更高版本，请切换到预发行版本」**

C# 扩展 11.x 激活时会硬校验 `major(Dev Kit) >= 11`，而 Dev Kit 还停在 3.x。本仓库两边都是 11.x，**不需要**用预发行版，也不需要忽略它——把 Dev Kit 升到 11.x 稳定版即可：

```bash
code --install-extension ms-dotnettools.csdevkit
```

装完 `Ctrl+Shift+P` → `Developer: Reload Window`。

**Q: 构建报 `MSB4062` —— 未能从 `Microsoft.NET.ProjectData.Tasks.dll` 加载任务，`System.Runtime, Version=10.0.0.0` 找不到**

**说明这台机器的 .NET SDK 低于 10.0.400**。Dev Kit 11 的工作区工具链（设计时构建 / ProjectData 缓存）用 .NET 10 编译，它还会把下面两个环境变量注入 VS Code 内置终端：

| 变量 | 值 |
|---|---|
| `CustomAfterMicrosoftCommonTargets` | `<扩展目录>/dist/msbuild/Microsoft.NET.ProjectData.targets` |
| `CSDEVKIT_PROJECTDATA_TASKS_ASSEMBLY` | `<扩展目录>/dist/msbuild/Microsoft.NET.ProjectData.Tasks.dll` |

于是终端里的 `dotnet run` 会被强制导入这份 targets；宿主若是 SDK 9（只有 `System.Runtime 9.0`），装不了 10.0 的程序集 → MSB4062。

```bash
winget install Microsoft.DotNet.SDK.10    # 装完 dotnet --version 应为 10.0.4xx
```

装 SDK 10 不会卸掉 9，`net10.0` 项目也不会倒回去依赖 9 的运行时装。**只装 .NET 10 运行时没用**——MSBuild 宿主进程来自 SDK 本身。

**Q: 改完 build 正常，但 VS Code 内置终端一直报 MSB4062（外部 PowerShell 却正常）**

VS Code 会把扩展注入的终端环境变量**按工作区持久化**存在 `User/workspaceStorage/<hash>/state.vscdb` 里，扩展升级/卸载都不会自动清理。装了 SDK 10 之后这条残留已无害（它指向的 targets 现在能被正常加载），若哪天确实要清：完全退出 VS Code，删除该 `state.vscdb` 与 `state.vscdb.backup` 两个文件即可（只丢这个窗口的布局和撤销栈）。

**Q: 构建报 `NETSDK1141` / 提示找不到 SDK**

`global.json` 要求 SDK 10.0.4xx，而这台机器只有 9.x。装 SDK 10 即可，不要改 `global.json` 去迁就旧 SDK——`net10.0` 项目本来就需要 SDK 10。

**Q: F5 报「配置的类型 coreclr 不受支持」**

`coreclr` 是老工具链的调试类型。C# 扩展 11.x 里它带 `hiddenWhen: dotnet.debug.serviceBrokerAvailable` 条件，而 Dev Kit 11 一激活就会把这个 context 置为 true，把 `coreclr` 隐藏、改由 `dotnet` 接管。本仓库的 `launch.json` 已是正确写法：

```jsonc
{
    "name": "SharpKit (Debug)",
    "type": "dotnet",
    "request": "launch",
    "projectPath": "${workspaceFolder}/SharpKit.csproj"
}
```

`dotnet` 类型只接受 `projectPath`（和可选的 `launchConfigurationId`），**不接受** `program` / `args` / `console`——写进去会报错。

**Q: F5 报「当前未加载任何 C# 项目」或「无法确定 SharpKit 要调试的程序。生成项目并重试」**

`dotnet` 类型不读 dll 路径，而是问 Dev Kit 的项目系统要可执行目标；项目系统里没有项目登记就报这两条。判断依据：资源管理器底部的 **Solution Explorer** 是空的，或 `.vs/` 没生成。

仓库已带 `SharpKit.sln`，正常打开文件夹就会加载。若仍出现，按顺序：

1. `Ctrl+Shift+P` → `C#: Reload Projects`
2. 展开 **Solution Explorer**，确认有 `SharpKit` 项目；右键 → 生成
3. 确认打开的是 `SharpKit` 文件夹本身，不是父目录 `D:\Project\Csharp`

**Q: 弹窗里那个「安装 coreclr 扩展」按钮点不点**

别点。它会去 Marketplace 搜一个叫 coreclr 的扩展，跟本项目无关；`coreclr` 是 C# 扩展内置贡献的调试器类型，从来不是独立扩展。「生成项目并重试」同理，是让你在 Dev Kit 里构建项目，不是装东西。

**Q: 打开项目后卡在 "Loading projects"，或没有任何代码提示**

看输出面板里的 `C# Dev Kit` 和 `C# LSP Trace Logs` 两个通道。多数是扩展跨代混搭（见第 1 节），或 `dotnet` 不在 PATH 里。

**Q: `NETSDK1004: 找不到资产文件 project.assets.json` / 包还原失败**

```bash
rm -rf bin obj && dotnet restore
```

**Q: 中文文件名显示成 `"chapter4/switch\345\205\263\351\224\256\345\255\227.cs"`**

只是显示问题，不影响提交：

```bash
git config --global core.quotepath false
```

**Q: `dotnet --version` 两边不一样**

两边都必须是 **`10.0.4xx` 或更高**。SDK 支持多版本并存，装 SDK 10 不会卸掉 9；`dotnet` 默认选最高版本，所以一般不用手工切。想固定到某一个就用 `global.json`（仓库里已有）。

---

## 7. 风格约定

- 缩进 4 空格；大括号另起一行（Allman）；文件末尾保留一个换行——以上由 `.editorconfig` 强制
- 文件编码 UTF-8（部分老文件带 BOM，不影响编译）
- 练习代码允许保留注释掉的旧实现和调试输出
