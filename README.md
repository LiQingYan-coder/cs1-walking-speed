# Realistic Walking Speed (configurable) / 真实步速（可设置）

- [English](#english) — 1. Features · 2. Install · 3. Limits · 4. Next
- [中文](#中文) — 一、功能 · 二、安装 · 三、局限 · 四、下一步

> Cities: Skylines 1.21.2-f5 (offline / non-Steam build). 城市天际线 1.21.2-f5（离线版）. Self-made, personal use. 自制，个人使用。

## English

**Realistic Walking Speed (configurable) 1.1.1** — Sets citizen walking speed by age from gait studies, with an overall multiplier and a bicycle speed multiplier. Rewritten from the idea of egi's Realistic Walking Speed (Workshop 1412844620); no original code.

### 1. Features

- Five age groups, gender difference, overall multiplier.
- Bicycle speed multiplier (default 1.25).
- Applies instantly; disabling restores vanilla values.

### 2. Install

Building on section 1, installing is a file copy. Tested on 1.21.2-f5 only.

1. Copy the release folder `RealisticWalkingSpeed` (dll + CitiesHarmony.API.dll if present) to `%LOCALAPPDATA%\Colossal Order\Cities_Skylines\Addons\Mods\`.
2. Requires the Harmony mod (CitiesHarmony) unless the mod is read-only.
3. Enable it in Content Manager → Mods. All settings are in Options → Mod Settings and apply immediately.

### 3. Limits

- Speeds are in vanilla units; mods that also change m_walkSpeed will fight over it.

### 4. Next

Report issues with the game's `output_log.txt`; the mod logs with its own prefix.

---

## 中文

**真实步速（可设置） 1.1.1**：按年龄把行人步速设成研究里的真实值，可整体加减速，自行车可单独加速。思路来自 egi 的 Realistic Walking Speed（工坊 1412844620），代码重写，不含原作代码。

### 一、功能

- 五个年龄段、男女差异、整体倍率。
- 自行车速度倍率（默认 1.25）。
- 改了立即生效；关掉恢复原版。

### 二、安装

承接上一节，安装就是拷文件。只在 1.21.2-f5 上测过。

1. 把发布包里的 `RealisticWalkingSpeed` 文件夹（dll，以及附带的 CitiesHarmony.API.dll）拷到 `%LOCALAPPDATA%\Colossal Order\Cities_Skylines\Addons\Mods\`。
2. 需要先装 Harmony（CitiesHarmony），只读类 mod 除外。
3. 在「内容管理器 → 模组」里勾选。设置都在「选项 → 模组设置」，改了立即生效。

### 三、局限

- 数值是游戏单位；其他也改 m_walkSpeed 的 mod 会互相覆盖。

### 四、下一步

遇到问题附上游戏的 `output_log.txt`，本 mod 的日志都带自己的前缀。
