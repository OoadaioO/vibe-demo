# Unity Image Generation 技能使用指南

## 技能概述

`unity-image-gen` 技能专门用于为 Unity 游戏开发生成优化的图片资源，自动处理透明背景需求。

## 触发方式

当你需要为 Unity 项目创建图片资源时，可以通过以下方式触发：

```
/unity-image-gen
```

或者直接描述需求：
- "帮我创建一个 Unity UI 按钮"
- "生成一个游戏角色精灵"
- "创建一个像素风格的游戏背景"

## 工作流程

### 1. 技能会询问你两个关键问题

**问题1: 资源类型**
- UI元素（按钮、图标、面板）→ 需要透明背景
- 角色或道具 → 需要透明背景
- 背景或场景 → 不需要透明背景
- 其他 → 自定义

**问题2: 艺术风格**
- 2D卡通/动漫风格
- 像素艺术
- 写实风格
- 扁平化设计

### 2. 自动处理流程

#### 不需要透明背景
直接使用 Gemini 生成图片 → 完成

#### 需要透明背景
1. 使用 Gemini 生成带纯色背景的图片
2. 使用 rembg 工具自动抠图
3. 删除临时文件
4. 返回透明背景的最终图片

## 使用示例

### 示例1: 创建 UI 按钮

```
用户: 帮我创建一个圆形的播放按钮，卡通风格

技能询问:
- 资源类型: UI元素
- 艺术风格: 2D卡通/动漫风格

技能执行:
1. 生成提示词: "round play button, cartoon style, green color, centered, solid blue background, clean edges, game UI asset"
2. 调用 gemini-mcp 生成临时图片
3. 使用 rembg 移除背景
4. 输出: play-button.png (透明背景)
```

### 示例2: 创建游戏背景

```
用户: 创建一个森林背景，像素风格

技能询问:
- 资源类型: 背景或场景
- 艺术风格: 像素艺术

技能执行:
1. 生成提示词: "pixel art forest background, 16-bit style, full scene, game background, vibrant colors"
2. 调用 gemini-mcp 生成图片
3. 输出: forest-background.png (不透明背景)
```

### 示例3: 创建角色精灵

```
用户: 创建一个可爱的机器人角色

技能询问:
- 资源类型: 角色或道具
- 艺术风格: 2D卡通/动漫风格

技能执行:
1. 生成提示词: "cute robot character, 2d cartoon style, t-pose, centered, solid blue background, clean edges, game sprite"
2. 调用 gemini-mcp 生成临时图片
3. 使用 rembg 移除背景
4. 输出: robot-character.png (透明背景)
```

## 技术细节

### 依赖工具

1. **gemini-mcp**: 用于图片生成
   - 位置: MCP 工具
   - 功能: 调用 Gemini API 生成图片

2. **rembg**: 用于背景移除
   - 位置: `/Users/boxu/program/minconda/envs/rembg/bin/rembg`
   - 功能: AI 驱动的背景移除

### 输出格式

- 格式: PNG
- 透明背景: 支持 alpha 通道
- 命名: 描述性文件名（如 `play-button.png`, `robot-character.png`）

## 最佳实践

1. **明确描述需求**: 提供详细的资源描述，包括风格、颜色、用途
2. **选择合适的艺术风格**: 确保与游戏整体风格一致
3. **考虑资源用途**: UI元素和角色通常需要透明背景，背景图不需要
4. **检查输出**: 生成后检查图片是否符合预期，必要时调整提示词重新生成

## 故障排除

### 问题1: rembg 工具不可用
**解决**: 确保 rembg 已安装在指定路径，或更新 SKILL.md 中的路径

### 问题2: 抠图效果不理想
**解决**:
- 确保生成时使用了纯色背景
- 尝试不同的纯色（绿色、蓝色、品红色）
- 调整提示词，要求更清晰的边缘

### 问题3: 生成的图片风格不统一
**解决**:
- 在提示词中明确指定艺术风格
- 保持同一项目使用相同的风格描述
- 参考之前成功的提示词

## 技能评分

根据 skill-creator-plus 分析：
- 总分: 57/100
- 优势: 结构清晰，包含完整的工作流程和示例
- 改进空间: 可以增强哲学性指导和赋能性表达

## 反馈和改进

如果你在使用过程中发现问题或有改进建议，可以：
1. 直接修改 `.claude/skills/unity-image-gen/SKILL.md`
2. 运行 `analyze_skill.py` 重新评估
3. 根据实际使用情况迭代优化
