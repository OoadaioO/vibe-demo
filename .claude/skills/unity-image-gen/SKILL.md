---
name: unity-image-gen
description: >
  Generate game assets for Unity development with intelligent transparency handling.
  Triggered when creating images for Unity projects, UI elements, characters, props, or backgrounds.
  Automatically handles transparent vs opaque backgrounds based on asset type.
---

# Unity Image Generation

为 Unity 游戏开发生成优化的图片资源，智能处理透明背景需求。

## Philosophy: 游戏资源的上下文思维

游戏资源的创建不仅仅是生成图片，而是理解资源在游戏中的角色和用途。

**生成资源前，先思考**:
- 这个资源在游戏中扮演什么角色？（UI元素、角色、道具、背景）
- 它需要与其他元素叠加吗？
- 游戏的整体艺术风格是什么？
- 资源的使用场景和尺寸要求？

**核心原则**:
1. **透明度基于用途**: 需要叠加的元素用透明背景，完整场景用不透明背景
2. **风格一致性**: 提示词应反映游戏的艺术风格（像素风、卡通、写实等）
3. **技术优化**: 使用纯色背景便于抠图，避免复杂背景干扰
4. **工作流清洁**: 只保留最终结果，清理中间文件

## 工作流程

### 1. 理解需求

使用 AskUserQuestion 工具询问用户：

```
questions:
  - question: "这个图片资源在游戏中的用途是什么？"
    header: "资源类型"
    options:
      - label: "UI元素（按钮、图标、面板）"
        description: "需要透明背景，用于界面叠加"
      - label: "角色或道具"
        description: "需要透明背景，用于游戏场景中"
      - label: "背景或场景"
        description: "不需要透明背景，作为完整画面"
      - label: "其他"
        description: "自定义用途"

  - question: "游戏的艺术风格是什么？"
    header: "艺术风格"
    options:
      - label: "2D卡通/动漫风格"
        description: "色彩鲜艳，线条清晰"
      - label: "像素艺术"
        description: "复古像素风格"
      - label: "写实风格"
        description: "接近真实照片"
      - label: "扁平化设计"
        description: "简洁的扁平风格"
```

### 2. 生成策略决策

根据用户回答决定生成策略：

**需要透明背景的情况**:
- UI元素（按钮、图标、面板、HUD元素）
- 角色精灵（玩家角色、NPC、敌人）
- 游戏道具（武器、物品、收集品）
- 粒子效果元素

**不需要透明背景的情况**:
- 背景图（天空、地面、墙壁）
- 完整场景（关卡背景、菜单背景）
- 纹理贴图（地面纹理、墙面纹理）

### 3. 提示词优化

根据资源类型和艺术风格优化提示词：

**透明背景资源的提示词模板**:
```
[资源描述], [艺术风格], centered, isolated object,
solid color background (#00FF00 or similar bright color),
clean edges, game asset, high quality
```

**示例**:
- UI按钮: "round game button, cartoon style, centered, isolated object, solid green background, clean edges, game asset"
- 角色: "cute robot character, 2d cartoon style, t-pose, centered, solid blue background, clean edges, game sprite"

**不透明背景资源的提示词模板**:
```
[资源描述], [艺术风格], full scene,
game background, seamless, high quality
```

### 4. 执行生成

#### 情况A: 不需要透明背景

直接使用 gemini-mcp 工具生成：

```
mcp__gemini-mcp__generate-image:
  prompt: [优化后的提示词]
  outputDir: [用户指定或默认当前目录]
  filename: [描述性文件名]
```

#### 情况B: 需要透明背景

**步骤1**: 使用 gemini-mcp 生成带纯色背景的图片

```
mcp__gemini-mcp__generate-image:
  prompt: [优化后的提示词，包含 "solid green background" 或类似]
  outputDir: [临时目录或当前目录]
  filename: [临时文件名-temp]
```

**步骤2**: 使用 rembg 工具抠图

```bash
/Users/boxu/program/minconda/envs/rembg/bin/rembg i [输入文件路径] [输出文件路径]
```

**步骤3**: 删除临时文件

```bash
rm [临时文件路径]
```

**步骤4**: 通知用户最终文件位置

## Anti-Patterns to Avoid

❌ **为所有资源都生成透明背景**
Why bad: 浪费处理时间，背景图不需要透明度
Better: 根据资源用途决定是否需要透明背景

❌ **使用复杂背景进行抠图**
Why bad: 抠图效果差，边缘不清晰
Better: 使用纯色背景（绿色、蓝色等）便于抠图

❌ **保留所有中间文件**
Why bad: 污染工作目录，用户只需要最终结果
Better: 只保留最终的透明背景图片

❌ **提示词缺乏游戏风格信息**
Why bad: 生成的资源风格不统一
Better: 在提示词中明确指定艺术风格

❌ **不询问直接假设需求**
Why bad: 可能生成不符合需求的资源
Better: 使用 AskUserQuestion 确认关键信息

❌ **忽略资源尺寸和比例**
Why bad: 生成的资源可能不适合 Unity 使用
Better: 在提示词中考虑常见的游戏资源尺寸

## Variation Guidance

**IMPORTANT**: 输出应该根据上下文变化，避免千篇一律。

**应该变化的维度**:
- **艺术风格**: 根据游戏类型调整（卡通、像素、写实、扁平）
- **提示词细节**: 根据具体需求添加特定描述
- **背景颜色**: 透明背景处理时可以使用不同纯色（绿、蓝、品红）
- **文件命名**: 使用描述性名称反映资源用途

**避免收敛到**:
- 总是使用相同的艺术风格描述
- 固定的提示词模板不做调整
- 总是使用绿色背景

**根据游戏类型调整**:
- 休闲游戏: 明亮、可爱、简单的风格
- 动作游戏: 动态、有力、细节丰富
- 策略游戏: 清晰、信息密集、功能性
- RPG游戏: 风格化、有个性、叙事性

## 技术细节

### Rembg 工具使用

Rembg 是一个基于 AI 的背景移除工具：

```bash
# 基本用法
/Users/boxu/program/minconda/envs/rembg/bin/rembg i input.png output.png

# 如果需要指定模型（可选）
/Users/boxu/program/minconda/envs/rembg/bin/rembg i -m u2net input.png output.png
```

### Unity 资源最佳实践

- **UI元素**: 通常使用 PNG 格式，透明背景，尺寸为2的幂次（256x256, 512x512）
- **角色精灵**: PNG 格式，透明背景，考虑动画帧
- **背景**: JPG 或 PNG，可以较大尺寸
- **图标**: 小尺寸（64x64, 128x128），透明背景

## 示例工作流

### 示例1: 生成UI按钮

1. 询问用户 → 确认是UI元素，卡通风格
2. 优化提示词: "round play button, cartoon style, green color, centered, solid blue background, clean edges, game UI asset"
3. 使用 gemini-mcp 生成临时图片
4. 使用 rembg 移除背景
5. 删除临时文件
6. 返回最终透明背景按钮

### 示例2: 生成游戏背景

1. 询问用户 → 确认是背景，像素风格
2. 优化提示词: "pixel art forest background, 16-bit style, full scene, game background, vibrant colors"
3. 直接使用 gemini-mcp 生成
4. 返回最终背景图

## Remember

Unity 游戏资源的生成是一个需要理解上下文的创造性过程。通过询问正确的问题、优化提示词、智能处理透明度，你可以为开发者提供即用的高质量游戏资源。

**每个游戏都有独特的风格和需求 - 让生成的资源反映这种独特性。**
