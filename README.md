# SharpKit

C# 学习与实验工具箱。名字来自 `#` 的读法 sharp + kit（工具箱）：既放跟书和教程练手写下的语法练习，也放随手刷到想法时的实现，以及后面要做的小工具原型。

- 目标框架：`net9.0`（控制台应用，`ImplicitUsings` + `Nullable` 均开启）
- 命名空间：`SharpKit`
- 当前入口：`Binary.Subtract` / `Binary.Multiply` / `Binary.Bit`（其余章节调用被注释）

## 0. 这个仓库准备装什么

| 方向 | 形态 | 状态 |
|---|---|---|
| C# 语法与知识点练习 | 就是当前这个控制台项目 | 进行中 |
| Godot 里的 C# 脚本 | Godot 项目（`project.godot` 驱动，独立目录） | 待建 |
| WPF / WinForms 小应用 | 各自独立 csproj（`UseWPF` / `UseWindowsForms`） | 待建 |
| 射频测试上位机 + 工业通讯 | 独立 csproj，串口 / Modbus / TCP 等 | 待建 |

这些方向的目标框架、依赖、调试方式都不一样，**不要挤进同一个 csproj**。等第二个项目落地时，把这里升级成 solution：根目录放 `SharpKit.sln`，现有控制台项目挪到 `src/Console/`，新项目各占 `src/<名字>/`。现在只有一个项目，先不折腾目录结构。

---

## 1. 环境要求

| 组件 | 要求 | 说明 |
|---|---|---|
| .NET SDK | **10.0.400 或更高** | ⚠️ 硬要求，不是推荐项。Dev Kit 11 的工具链跑在 .NET 10 上，SDK 低于 10.0.400 会构建失败（见第 6 节 MSB4062）。两台机器必须一致，用 `dotnet --version` 核对 |
| VS Code | 1.106 及以上 | C# 扩展的 `engines` 要求 `^1.106.0` |
| C# 扩展 `ms-dotnettools.csharp` | **11.x** | 稳定版当前为 11.10.7 |
| C# Dev Kit `ms-dotnettools.csdevkit` | **11.x** | ⚠️ 必须与 C# 扩展同为 11 大版本，见第 6 节 |
| .NET Install Tool | 自动安装 | 上面两个扩展的依赖，无需手动装 |

一条命令核对扩展版本：

```bash
code --list-extensions --show-versions | grep dotnettools
```

正常情况下应输出三行，其中 `csharp` 与 `csdevkit` 的主版本号都必须是 `11`。

---

## 2. 首次在另一台机器跑通

```bash
# ① 克隆（地址换成你的远程仓库）
git clone <仓库地址> D:\Project\Csharp\SharpKit
cd D:\Project\Csharp\SharpKit

# ② 用 VS Code 打开「文件夹」，不要只打开单个 .cs 文件
code .
```

**③ 确认扩展**：在扩展面板里检查 C# 与 C# Dev Kit 都是 11.x（对照第 1 节命令）。缺 Dev Kit 就装：

```bash
code --install-extension ms-dotnettools.csdevkit
code --install-extension ms-dotnettools.csharp
```

**④ 运行**，两种方式任选：

```bash
dotnet run              # 终端方式
```

或在 VS Code 里按 `F5`（调试）。C# Dev Kit 11 的调试器会自动构建项目，不需要 `tasks.json` 里的 `build` 任务参与。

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
├── SharpKit.sln              解决方案文件：Dev Kit 11 靠它加载项目并把项目交给调试器
├── SharpKit.csproj          项目定义：net9.0 / Exe / ImplicitUsings / Nullable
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
│   └── tasks.json           build / publish / watch 任务
└── .gitignore               只提交源码与配置，排除构建产物
```

`bin/`、`obj/`、`.vs/` 均为本机生成物，**不进仓库**，克隆后自动重建。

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
2. **不要手工改 `.vscode/launch.json` 里的调试类型**。它只写 `type: dotnet` + `projectPath`，不含任何绝对路径或 TFM，靠 Dev Kit 自己解析。改了反而两边不一致。
3. **改完先 build 再 commit**，避免把编译不过的状态推上去。

---

## 6. 常见问题

**Q: 一打开就弹「需要 C# 开发工具包版本 11 或更高版本，请切换到预发行版本」**

C# 扩展 11.x 在激活时会硬校验 `C# Dev Kit 主版本 >= 11`，而 Dev Kit 还停在 3.x。修法是把 Dev Kit 升到 11.x 稳定版（**不需要**用预发行版本）：

```bash
code --install-extension ms-dotnettools.csdevkit --force
```

装完按 `Ctrl+Shift+P` → `Developer: Reload Window`。

**紧接着必须装 .NET 10 SDK（10.0.400 及以上）**，否则会撞上下一条的 MSB4062。项目本身仍然 targeting `net9.0` 没关系——SDK 10 能编 `net9.0`。

**Q: 打开项目后卡在 "Loading projects"，或没有任何代码提示**

看输出面板里的 `C# Dev Kit` 和 `C# LSP Trace Logs` 两个通道。多数情况是扩展版本不配对（见上一条），或 `dotnet` 不在 PATH 里。

**Q: 拉完代码，`git status` 显示每个 `.cs` 文件都被修改了，但内容看着一样**

换行符差异。在两台机器上都确认一下：

```bash
git config --get core.autocrlf     # 应该都是 true
```

如果某台是 `false`，改成 `git config --global core.autocrlf true`，然后 `git checkout -- .` 让文件按新规则重新检出。

**Q: `NETSDK1004: 找不到资产文件 project.assets.json` / 包还原失败**

```bash
rm -rf bin obj && dotnet restore
```

**Q: 构建报 `MSB4062` —— 未能从 `Microsoft.NET.ProjectData.Tasks.dll` 加载任务，`System.Runtime, Version=10.0.0.0` 找不到**

Dev Kit 11 的工作区工具链（设计时构建 / ProjectData 缓存）是用 .NET 10 编译的，官方 changelog 写明要求 **.NET SDK `10.0.400+`**。更关键的是，它会把下面两个环境变量注入到 **VS Code 内置终端**：

| 变量 | 值 |
|---|---|
| `CustomAfterMicrosoftCommonTargets` | `<扩展目录>/dist/msbuild/Microsoft.NET.ProjectData.targets` |
| `CSDEVKIT_PROJECTDATA_TASKS_ASSEMBLY` | `<扩展目录>/dist/msbuild/Microsoft.NET.ProjectData.Tasks.dll` |

于是你在内置终端敲 `dotnet run`，MSBuild 也会被强制导入这份 targets；而宿主是 SDK 9（只有 `System.Runtime 9.0`），装不了 10.0 的程序集 → MSB4062。

两种解法：

```bash
# 解法一（根治，两台机器都要做）：装 .NET 10 SDK
winget install Microsoft.DotNet.SDK.10
# 或用命令面板里的 C# Doctor 安装 .NET SDK
```

```powershell
# 解法二（临时绕开）：不在内置终端里构建
# 另开一个 Windows Terminal / PowerShell，cd 到项目目录再 dotnet run
```

装好 SDK 10 后 `dotnet --version` 变成 `10.x`，内置终端里的注入反而成了正常路径。项目仍 targeting `net9.0`，运行时还是 9.0.x，行为不变。

**Q: F5 报「配置的类型 coreclr 不受支持」**

C# Dev Kit 11 换了调试器架构：C# 扩展里的 `coreclr` 类型带 `hiddenWhen: dotnet.debug.serviceBrokerAvailable` 条件，而 Dev Kit 一激活就会 `setContext("dotnet.debug.serviceBrokerAvailable", true)`，把 `coreclr` 隐藏，改由新的 `dotnet` 类型接管。所以老写法（`"type": "coreclr"` + `"program": ".../SharpKit.dll"`）会失效。

正确写法（本仓库的 `launch.json` 已是这个）：

```jsonc
{
    "name": "SharpKit (Debug)",
    "type": "dotnet",
    "request": "launch",
    "projectPath": "${workspaceFolder}/SharpKit.csproj"
}
```

`dotnet` 类型只接受 `projectPath`（和可选的 `launchConfigurationId`），不接受 `program` / `args` / `console`，构建与启动参数由 Dev Kit 从 csproj 和 `Properties/launchSettings.json` 里推导。反过来，如果某台机器没启用 Dev Kit（`serviceBrokerAvailable` 为 false），就要用回 `coreclr` + `program` 的老写法——这也是"两台机器扩展版本必须一致"的另一个原因。

**Q: F5 报「当前未加载任何 C# 项目」或「无法确定 SharpKit 要调试的程序。生成项目并重试」**

C# Dev Kit 11 的调试器（`dotnet` 类型）不再直接读 `program` 路径，而是问 Dev Kit 的**项目系统**要可执行目标；项目系统里没有任何项目登记时，就报这两条错。判断依据：资源管理器底部的 **Solution Explorer** 是空的，或者 `.vs/` 目录没被创建。

仓库里已经带了 `SharpKit.sln`，打开文件夹时 Dev Kit 会按它加载项目。

若仍出现，按顺序试：

1. `Ctrl+Shift+P` → `C#: Reload Projects`（有的版本叫 `.NET: Reload Project`）
2. 资源管理器面板底部展开 **Solution Explorer**，确认里面有 `SharpKit` 项目；右键项目 → 生成
3. 确认打开的是 `SharpKit` 文件夹本身，不是父目录 `D:\Project\Csharp`

**Q: 为什么仓库里要放一个 .sln（只有一个项目时）**

两个作用：一是让 Dev Kit 的项目系统有明确的加载入口（上面那条报错的根因）；二是你后续要加 Godot 外的 WPF/上位机项目时，直接 `dotnet sln add src/<项目>.csproj` 就能挂进来，不用重构目录。

**Q: 弹窗里那个「安装 coreclr 扩展」按钮点不点**

别点。它会去 Marketplace 搜一个叫 coreclr 的扩展，跟本项目无关；`coreclr` 一直是 C# 扩展内置贡献的调试器类型，不是独立扩展。同理，「生成项目并重试」是让你在 Dev Kit 里构建项目，不是装什么东西。

**Q: 中文文件名显示成 `"chapter4/switch\345\205\263\351\224\256\345\255\227.cs"`**

只是显示问题，不影响提交。设一下：

```bash
git config --global core.quotepath false
```

**Q: `dotnet --version` 两边不一样**

两边都必须是 **`10.0.400` 或更高**。低于这个版本不只是版本不一致的问题，而是 Dev Kit 11 会直接构建失败（见上面 MSB4062 那条）。SDK 支持多版本并存，装 SDK 10 不会卸掉 9。

---

## 7. 风格约定

- 缩进 4 空格；大括号另起一行（Allman）
- 文件编码 UTF-8（部分文件带 BOM，不影响编译）
- 练习代码允许保留注释掉的旧实现和调试输出
