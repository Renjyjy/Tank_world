# 坦克迷宫（Tank Maze）

一款基于 Unity 2022 LTS 开发的 3D 坦克射击小游戏，个人独立完成。玩家操控坦克在迷宫中对抗固定炮台与巡逻坦克，击毁可破坏墙体、收集血包，并在限时通关后冲击本地排行榜。

> 求职方向：Unity 游戏开发 / 客户端开发
> 开发者：任晋钰

---

## 🎮 玩法介绍

- **移动与瞄准**：`WASD` 移动坦克，鼠标控制炮塔瞄准，左键开火。
- **敌人类型**：固定炮台（定点锁定射击）与巡逻坦克（遇障碍反向、进入范围后平滑锁定玩家）。
- **可破坏场景**：部分墙体可被炮弹击毁，产生碎片爆炸效果。
- **资源拾取**：击毁敌人或场景掉落血包，回血并计分。
- **胜负条件**：抵达地图指定「通关位置」获胜，血量归零则失败，进入结算面板。
- **排行榜**：按通关时间、得分排序的 Top 10 本地排行榜。

## ✨ 技术亮点

- **刚体物理与战斗**：基于 `Rigidbody` 实现坦克移动、转向与炮塔鼠标瞄准；开火冷却、炮弹预制体实例化与碰撞检测。
- **粒子特效与发光材质**：开火时在枪口动态生成 `MuzzleFlash` 枪口闪光粒子（0.3s 自动销毁），子弹采用 `GlowAdd` Additive 叠加发光材质（蓝/黄双色）+ 光晕贴图 `Emission` 自发光，实现子弹拖尾光效。
- **平滑摄像机跟随**：通过 `LateUpdate` 合成车体与炮塔朝向，实现自然的三方视角跟随。
- **敌人 AI**：巡逻敌人遇障反向；进入检测范围后炮塔平滑旋转锁定并开火（固定/移动两类敌人）。
- **可破坏墙体**：墙体受击自毁 + 碎片爆炸（`FragmentExplosion`）、血包掉落与拾取逻辑。
- **UI 系统**：登录场景 + 战斗场景切换；设置面板（音乐/音效音量）、暂停、结算面板与一键重开。
- **本地数据持久化**：`PlayerPrefs` 保存音量等设置；`PlayerPrefs` + `JsonUtility` 实现 Top 10 排行榜（含 JSON 损坏兜底处理）。
- **音频管理**：BGM 与战斗音效（开炮、爆炸、胜负、UI 点击）统一管理。

## 🛠️ 技术栈

| 分类 | 内容 |
| --- | --- |
| 引擎 | Unity 2022 LTS |
| 语言 | C# |
| 平台 | Windows |
| 核心模块 | Rigidbody 物理、UGUI、Prefab、场景管理、PlayerPrefs、JsonUtility |

## 📂 目录结构

```
Assets/Mypro/
├── Audio/            # BGM 与音效
├── Material/         # 材质（含 GlowAdd 发光材质等）
├── Models/           # 模型（Centauro II P 坦克、炮塔等）
├── Prefabs/          # 预制体（坦克、敌人、发光子弹、枪口闪光、碎片、血包等）
├── Scripts/
│   └── Tank迷宫项目/
│       ├── Play/              # 玩家坦克、子弹、血量、关卡控制
│       ├── FixedEnemy/        # 固定炮台 AI
│       ├── MoveEnemy/         # 巡逻坦克 AI
│       ├── DestroyWall/       # 可破坏墙体、碎片、血包
│       ├── WinZone/           # 通关位置
│       ├── UI界面管理/        # GameManager、登录菜单、排行榜
│       └── MusicManager/      # 音乐管理
├── Texture/          # 贴图（含光晕贴图 glow_blue/yellow_256）
└── Videos/           # 登录背景视频
```

## 🚀 运行方式

### 方式一：直接试玩（推荐）

在右侧 [Releases](../../releases) 下载最新版本，解压后双击 `tank.exe` 即可运行。

### 方式二：从源码构建

1. 安装 [Unity Hub](https://unity.com/download) 与 Unity 2022 LTS 版本；
2. 克隆本仓库；
3. 在 Unity Hub 中「打开项目」，选择本仓库根目录；
4. 打开场景 `Assets/Mypro/Scripts/Tank迷宫项目/TankMaze.unity` 或 `LoginScenes.unity`；
5. 点击 Play 运行，或通过 `File → Build Settings` 打包 Windows 版本。

## 🎬 演示视频

完整游戏演示（移动、射击、发光弹道、炮塔对战、通关结算）：

[▶ 观看演示视频](https://github.com/Renjyjy/Tank_world/releases/download/v1.0.0/TankMaze_Gameplay_Demo.mp4)

> 也可以到右侧 [Releases](../../releases) 直接下载 `TankMaze_Gameplay_Demo.mp4` 观看。

## 📷 截图

### 登录界面

![登录界面](Screenshots/login.png)

### 战斗场景

![战斗场景](Screenshots/gameplay.png)

### 发光子弹特效

开火时枪口生成闪光粒子，子弹采用 Additive 叠加发光材质，呈现发光拖尾弹道：

![发光子弹特效](Screenshots/bullet_glow.gif)

### 排行榜

![排行榜](Screenshots/leaderboard.png)

## 📄 许可证

本项目基于 [MIT License](LICENSE) 开源。
