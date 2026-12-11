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
| .NET SDK | **9.0.300 或更高** | 两台机器必须一致，用 `dotnet --version` 核对。**不要装成 .NET 10 后把扩展也升到 11.x**，那个组合另有 SDK 10.0.400+ 的硬要求，见第 6 节 |
| VS Code | 1.106 及以上 | C# 扩展的 `engines` 要求 |
| C# 扩展 `ms-dotnettools.csharp` | **2.160.4（已 pin）** | ⚠️ 必须锁版本，**不能让它自动升到 11.x** |
| C# Dev Kit `ms-dotnettools.csdevkit` | **3.40.215（已 pin）** | ⚠️ 与 C# 扩展成对，两者都不能升到 11.x |
| .NET Install Tool | 自动安装 | 上面两个扩展的依赖，无需手动装 |

一条命令核对扩展版本：

```bash
code --list-extensions --show-versions | grep dotnettools
```

正常应输出 `ms-dotnettools.csharp@2.160.4` 与 `ms-dotnettools.csdevkit@3.40.215`。**主版本号出现 11 就是错的**，两台的版本必须完全一致。

> 版本已 `pin`，扩展面板里不会再自动升级。如果看到「有更新」提示（比如升到 11.x），**不要点更新**——11.x 那条线要求 .NET SDK 10.0.400+，且调试配置写法完全不同（见第 6 节）。

---

## 2. 首次在另一台机器跑通

```bash
# ① 克隆（地址换成你的远程仓库）
git clone <仓库地址> D:\Project\Csharp\SharpKit
cd D:\Project\Csharp\SharpKit

# ② 用 VS Code 打开「文件夹」，不要只打开单个 .cs 文件
code .
```

**③ 确认扩展**：C# 与 C# Dev Kit 分别是 `2.160.4` / `3.40.215`（对照第 1 节命令）。缺或版本不对，按精确版本装：

```bash
code --install-extension ms-dotnettools.csharp@2.160.4
code --install-extension ms-dotnettools.csdevkit@3.40.215
```

指定版本安装会自动 pin 住，之后不会被静默升级。

**④ 运行**，两种方式任选：

```bash
dotnet run              # 终端方式
```

或在 VS Code 里按 `F5`（调试）。这套工具链的 `coreclr` 调试类型依赖 `tasks.json` 里的 `build` 前置任务，先构建再启动。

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
│   ├── launch.json          F5 调试配置（type: coreclr，指向 bin/Debug/net9.0/SharpKit.dll）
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
2. **不要手工改 `.vscode/launch.json` 里的调试类型**。它只写 `type: coreclr` + `${workspaceFolder}` 相对路径的 dll，靠 2.160.4 + 3.40.215 这套工具链解析；换成 `dotnet` 类型只在 Dev Kit 11 下有效。
3. **改完先 build 再 commit**，避免把编译不过的状态推上去。

---

## 6. 常见问题

**Q: 一打开就弹「需要 C# 开发工具包版本 11 或更高版本，请切换到预发行版本」**

这是 **C# 扩展被升到 11.x 而 Dev Kit 还在 3.x** 时的硬校验报错（C# 11.x 激活时要求 `major(Dev Kit) >= 11`）。

本项目走的是相反路线：**两边都锁在 2.x / 3.x 这条线上**，所以正常不应该出现这条报错。真出现了，说明某台机器的 C# 扩展被自动升到 11.x 了，按精确版本退回：

```bash
code --install-extension ms-dotnettools.csharp@2.160.4 --force
code --install-extension ms-dotnettools.csdevkit@3.40.215 --force
```

装完 `Ctrl+Shift+P` → `Developer: Reload Window`。

> 11.x 那条线也能用，但代价是必须装 .NET SDK `10.0.400+`（Dev Kit 11 的工作区工具链跑在 .NET 10 上），且 `launch.json` 要换成 `dotnet` 调试类型。两条线**不能混搭**，混搭就是之前踩过的连续三个报错的来源。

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

**这是 Dev Kit 11.x 的症状，3.40.215 不会出现。** 出现在这里说明扩展被升到 11.x 了：它的工作区工具链（设计时构建 / ProjectData 缓存）用 .NET 10 编译，并把下面两个环境变量注入 **VS Code 内置终端**：

| 变量 | 值 |
|---|---|
| `CustomAfterMicrosoftCommonTargets` | `<扩展目录>/dist/msbuild/Microsoft.NET.ProjectData.targets` |
| `CSDEVKIT_PROJECTDATA_TASKS_ASSEMBLY` | `<扩展目录>/dist/msbuild/Microsoft.NET.ProjectData.Tasks.dll` |

于是内置终端里的 `dotnet run` 会被强制导入这份 targets，而宿主是 SDK 9（只有 `System.Runtime 9.0`），装不了 10.0 的程序集 → MSB4062。

二选一：

```bash
# 方案 A（本项目采用）：把扩展退回 2.160.4 + 3.40.215
code --install-extension ms-dotnettools.csharp@2.160.4 --force
code --install-extension ms-dotnettools.csdevkit@3.40.215 --force
```

```bash
# 方案 B：坚持用 11.x，就得装 .NET 10 SDK（10.0.400+），并同步改 launch.json
winget install Microsoft.DotNet.SDK.10
```

临时绕开也行：不在内置终端构建，另开 Windows Terminal / 独立 PowerShell 跑 `dotnet run`（变量只注入内置终端）。

**Q: F5 报「配置的类型 dotnet 不受支持」**

`dotnet` 这个调试类型**只有 Dev Kit 11.x 才有**。当前工具链是 2.160.4 + 3.40.215，只能用 `coreclr`——本仓库的 `launch.json` 就是这个：

```jsonc
{
    "name": "SharpKit (Debug)",
    "type": "coreclr",
    "request": "launch",
    "preLaunchTask": "build",
    "program": "${workspaceFolder}/bin/Debug/net9.0/SharpKit.dll"
}
```

两种类型的对应关系：

| 工具链 | 调试类型 | 关键字段 |
|---|---|---|
| C# 2.x + Dev Kit 3.x（当前） | `coreclr` | `program` → 编译好的 dll 路径 |
| C# 11.x + Dev Kit 11.x | `dotnet` | `projectPath` → csproj，构建与启动参数由 Dev Kit 推导 |

`dotnet` 类型只接受 `projectPath`（和可选的 `launchConfigurationId`），不接受 `program` / `args` / `console`。**两边版本必须一致**，否则同一个 `launch.json` 在一台机器上必然失效。

**Q: F5 报「当前未加载任何 C# 项目」或「无法确定 SharpKit 要调试的程序」**

这条同样属于 Dev Kit 11.x（`dotnet` 类型不读 `program`，改问项目系统要可执行目标，项目系统空着就报错）。3.x + `coreclr` 不会出现。

仓库里已经带了 `SharpKit.sln`，它不是为了绕这条错，而是给将来升级留路：升到 Dev Kit 11 时解决方案是必需的项目加载入口；现在用 3.x 打开也能正常识别。

**Q: 弹窗里那个「安装 coreclr 扩展」按钮点不点**

别点。它会去 Marketplace 搜一个叫 coreclr 的扩展，跟本项目无关；`coreclr` 一直是 C# 扩展内置贡献的调试器类型，不是独立扩展。同理，「生成项目并重试」是让你在 Dev Kit 里构建项目，不是装什么东西。

**Q: 中文文件名显示成 `"chapter4/switch\345\205\263\351\224\256\345\255\227.cs"`**

只是显示问题，不影响提交。设一下：

```bash
git config --global core.quotepath false
```

**Q: `dotnet --version` 两边不一样**

两边都应是 **`9.0.300` 及以上**。低于要求会报 `NETSDK1045：当前 .NET SDK 不支持面向 .NET 9.0`，装 .NET 9 SDK 即可（可与其它版本并存）。注意别顺手把 .NET 10 + Dev Kit 11 那条线带进来，混搭会触发上面 MSB4062。

---

## 7. 风格约定

- 缩进 4 空格；大括号另起一行（Allman）
- 文件编码 UTF-8（部分文件带 BOM，不影响编译）
- 练习代码允许保留注释掉的旧实现和调试输出
