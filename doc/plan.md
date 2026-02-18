# Vibe Demo - MVP 开发计划

## 背景

这是一个 2D 俯视角生存射击游戏（类似 Vampire Survivors），目前是全新的空项目，需要从零开始实现所有核心系统。

**项目状态**：
- Unity 项目已初始化，配置了 URP 2D 渲染管线
- 有完整的 GDD 文档（`/Users/boxu/unity/vibe-demo/doc/GDD.md`）
- 代码实现进度：0%
- 所有脚本、预制体、资源都需要创建

**核心玩法**：
- 玩家手动移动 + 自动射击最近敌人
- 击杀敌人获得经验值，升级选择技能
- 面对不断涌来的敌人群，尽可能存活更长时间

---

## 开发策略

1. **最小可玩原型优先**：每个阶段结束都能运行和测试
2. **几何形状占位**：使用 Unity Sprite Renderer + 纯色代替美术资源
3. **渐进式复杂度**：从单一功能到组合系统
4. **快速验证**：每个功能完成后立即测试

---

## 阶段 1：核心玩法原型（优先级：最高）

### 目标
实现"玩家移动 + 敌人追踪 + 碰撞伤害"的基础循环。

### 任务清单

**1.1 场景和基础设置**
- 重命名 `SampleScene.unity` 为 `MainGame.unity`
- 创建目录结构：`Scripts/`, `Prefabs/`, `Materials/`
- 配置 2D 物理层级（Player, Enemy, Projectile）
- 设置主摄像机（Orthographic, Size: 10）
- 创建地图边界（BoxCollider2D）

**1.2 玩家移动系统**
- 创建 `Scripts/Player/PlayerController.cs`
  - 使用 Rigidbody2D.velocity 实现平滑移动
  - 支持 WASD 和方向键输入
  - 8 方向移动，边界限制
- 创建 `Scripts/Player/PlayerStats.cs`
  - 属性：moveSpeed, maxHealth, attackRange, attackDamage, fireRate
- 创建 `Prefabs/Player.prefab`
  - 蓝色圆形 Sprite (64x64)
  - Rigidbody2D (Dynamic, Gravity Scale = 0)
  - CircleCollider2D

**1.3 敌人 AI 系统**
- 创建 `Scripts/Enemy/EnemyBase.cs`
  - 属性：moveSpeed, maxHealth, contactDamage
- 创建 `Scripts/Enemy/EnemyAI.cs`
  - 简单直线追踪玩家
  - 使用 Vector2.MoveTowards 移动
- 创建 `Scripts/Enemy/EnemyHealth.cs`
  - TakeDamage() 方法
  - 死亡时销毁并掉落经验值
- 创建 `Prefabs/Enemy.prefab`
  - 红色方形 Sprite (48x48)
  - Rigidbody2D, BoxCollider2D
  - 标签："Enemy"

**1.4 碰撞伤害系统**
- 创建 `Scripts/Player/PlayerHealth.cs`
  - TakeDamage() 方法
  - 死亡判定（currentHealth <= 0）
  - 死亡时暂停游戏（Time.timeScale = 0）
- 创建 `Scripts/Enemy/DamageOnContact.cs`
  - OnTriggerEnter2D 检测碰撞
  - 调用 PlayerHealth.TakeDamage()

**1.5 敌人生成系统**
- 创建 `Scripts/Enemy/EnemySpawner.cs`
  - 在屏幕外围随机位置生成敌人
  - 初始生成间隔：2 秒
  - 随时间递减生成间隔（最小 0.5 秒）

### 验证标准
- [ ] 玩家可以用 WASD 流畅移动
- [ ] 敌人持续生成并追踪玩家
- [ ] 玩家被敌人接触会受伤
- [ ] 玩家死亡时游戏暂停

---

## 阶段 2：自动射击系统（优先级：高）

### 目标
实现玩家自动射击最近敌人，让玩家可以反击。

### 任务清单

**2.1 自动射击逻辑**
- 创建 `Scripts/Player/AutoShoot.cs`
  - FindClosestEnemy() 方法（使用 Physics2D.OverlapCircleAll）
  - 射击冷却计时器
  - 实例化子弹 Prefab 朝向目标

**2.2 子弹系统**
- 创建 `Scripts/Weapon/Bullet.cs`
  - 属性：speed, damage, lifetime
  - 直线飞行，超时自动销毁
  - OnTriggerEnter2D：击中敌人造成伤害
- 创建 `Prefabs/Bullet.prefab`
  - 黄色小圆形 Sprite (16x16)
  - CircleCollider2D (IsTrigger = true)
  - Layer: Projectile

**2.3 对象池优化（可选）**
- 创建 `Scripts/System/ObjectPool.cs`
  - 预生成对象，Get/Return 方法
  - 应用于子弹和敌人

### 验证标准
- [ ] 玩家自动射击最近的敌人
- [ ] 子弹可以击杀敌人
- [ ] 玩家可以通过走位和射击生存

---

## 阶段 3：经验值与升级系统（优先级：高）

### 目标
实现经验值收集、升级机制、技能选择 UI。

### 任务清单

**3.1 经验值系统**
- 创建 `Scripts/Collectible/ExperienceGem.cs`
  - 自动飞向玩家（磁铁效果）
  - 被收集时调用 ExperienceManager
- 创建 `Scripts/System/ExperienceManager.cs`
  - 属性：currentExp, currentLevel, expToNextLevel
  - AddExperience() 方法
  - 升级时触发 OnLevelUp 事件
- 创建 `Prefabs/ExperienceGem.prefab`
  - 绿色菱形 Sprite (24x24)
- 修改 `EnemyHealth.cs`：死亡时生成经验宝石

**3.2 技能数据系统**
- 创建 `Scripts/System/SkillData.cs` (ScriptableObject)
  - 属性：skillName, description, icon, type, maxLevel
  - 武器类：weaponPrefab
  - 属性类：statType, statBonus
- 创建 `Scripts/System/SkillManager.cs`
  - List<SkillData> allSkills
  - GetRandomSkills(int count) 方法
  - ApplySkill(SkillData skill) 方法
- 创建 3 个技能 ScriptableObject：
  1. 子弹技能（增加伤害）
  2. 攻击速度提升（+15%）
  3. 移动速度提升（+10%）

**3.3 技能选择 UI**
- 创建 `Scripts/UI/UIManager.cs`
- 创建 `Scripts/UI/SkillSelectionUI.cs`
  - ShowSkillSelection() 方法
  - 暂停游戏（Time.timeScale = 0）
  - 显示 3 个技能卡片
- 创建 `Scripts/UI/SkillCard.cs`
  - 显示技能图标、名称、描述
  - 点击按钮应用技能
- 创建 UI 层级结构：
  ```
  Canvas
  └── SkillSelectionPanel
      ├── Title Text: "Skill Choice"
      ├── SkillCard1
      ├── SkillCard2
      └── SkillCard3
  ```

**3.4 技能应用系统**
- 创建 `Scripts/Weapon/WeaponBase.cs`（武器基类）
- 实现 SkillManager.ApplySkill() 逻辑
  - 武器类：实例化武器 Prefab
  - 属性类：修改 PlayerStats 属性

### 验证标准
- [ ] 击杀敌人掉落经验宝石
- [ ] 升级时显示技能选择界面
- [ ] 选择技能后效果正确应用
- [ ] 玩家可以感受到成长

---

## 阶段 4：游戏循环与 UI（优先级：高）

### 目标
实现完整的游戏循环：开始、进行、失败、重新开始。

### 任务清单

**4.1 游戏管理器**
- 创建 `Scripts/System/GameManager.cs`（单例模式）
  - GameState 枚举（Idle, Playing, Paused, GameOver）
  - 属性：gameTime, killCount
  - 方法：StartGame(), PauseGame(), GameOver(), RestartGame()

**4.2 游戏内 HUD**
- 创建 `Scripts/UI/GameHUD.cs`
- 创建 UI 元素：
  ```
  GameHUD
  ├── TopBar
  │   ├── TimerText (00:00)
  │   └── ExpBar (Slider)
  │       └── LevelText (LV 1)
  ├── HealthBar (Slider)
  │   └── HealthText (100/100)
  └── KillCountText (Kills: 0)
  ```
- 实现更新方法：UpdateHealth(), UpdateExp(), UpdateTimer()

**4.3 失败结算 UI**
- 创建 `Scripts/UI/GameOverUI.cs`
- 创建 UI 结构：
  ```
  GameOverPanel
  ├── Title: "DEFEAT"
  ├── StatsPanel
  │   ├── SurvivalTime
  │   ├── KillCount
  │   └── Level
  └── RestartButton
  ```
- 实现 ShowGameOver() 和 OnRestartClick()

**4.4 游戏流程整合**
- 修改 PlayerHealth.cs：死亡时调用 GameManager.GameOver()
- 修改 EnemyHealth.cs：死亡时增加 GameManager.killCount
- 修改 ExperienceManager.cs：升级时调用 GameManager.PauseGame()

### 验证标准
- [ ] 完整的游戏循环可运行
- [ ] UI 正确显示游戏状态
- [ ] 失败后可以重新开始

---

## 阶段 5：完善与优化（优先级：中）

### 目标
优化游戏体验，添加视觉反馈，平衡性调整。

### 任务清单

**5.1 视觉反馈优化**
- 伤害数字显示（DamageText.cs）
- 击中特效（简单粒子系统）
- 玩家受伤反馈（屏幕边缘红色闪烁）
- 经验宝石磁铁效果优化

**5.2 音效集成（可选）**
- 创建 SoundManager.cs
- 添加音效：射击、受击、收集、升级、失败

**5.3 平衡性调整**
- 调整敌人生成曲线
- 调整敌人属性曲线
- 调整经验值需求
- 测试并调整技能效果

### 验证标准
- [ ] 游戏体验流畅
- [ ] 视觉反馈清晰
- [ ] 平衡性合理

---

## 关键文件路径

### 核心脚本
```
Assets/Scripts/
├── Player/
│   ├── PlayerController.cs
│   ├── PlayerStats.cs
│   ├── PlayerHealth.cs
│   └── AutoShoot.cs
├── Enemy/
│   ├── EnemyBase.cs
│   ├── EnemyAI.cs
│   ├── EnemyHealth.cs
│   ├── EnemySpawner.cs
│   └── DamageOnContact.cs
├── Weapon/
│   ├── WeaponBase.cs
│   └── Bullet.cs
├── System/
│   ├── GameManager.cs
│   ├── ExperienceManager.cs
│   ├── SkillManager.cs
│   ├── SkillData.cs
│   └── ObjectPool.cs (可选)
├── UI/
│   ├── UIManager.cs
│   ├── GameHUD.cs
│   ├── GameOverUI.cs
│   ├── SkillSelectionUI.cs
│   └── SkillCard.cs
└── Collectible/
    └── ExperienceGem.cs
```

### 预制体
```
Assets/Prefabs/
├── Player.prefab
├── Enemy.prefab
├── Bullet.prefab
├── ExperienceGem.prefab
└── UI/
    ├── GameHUD.prefab
    ├── GameOverPanel.prefab
    └── SkillSelectionPanel.prefab
```

### ScriptableObjects
```
Assets/ScriptableObjects/Skills/
├── BulletSkill.asset
├── FireRateBoost.asset
└── MoveSpeedBoost.asset
```

---

## 实现顺序与依赖关系

**阶段 1 依赖**：
- PlayerController → PlayerStats
- PlayerHealth → PlayerStats
- EnemyAI → PlayerController（需要找到玩家）
- DamageOnContact → PlayerHealth

**阶段 2 依赖**：
- AutoShoot → PlayerStats, EnemyBase
- Bullet → EnemyHealth

**阶段 3 依赖**：
- ExperienceGem → ExperienceManager
- SkillManager → SkillData, PlayerStats
- SkillSelectionUI → SkillManager

**阶段 4 依赖**：
- GameManager → 所有其他系统
- GameHUD → GameManager, PlayerHealth, ExperienceManager
- GameOverUI → GameManager

---

## 测试验证方法

### 阶段 1 测试
1. 运行场景，使用 WASD 移动玩家
2. 观察敌人是否持续生成并追踪玩家
3. 让敌人接触玩家，检查血量是否减少
4. 等待血量归零，确认游戏暂停

### 阶段 2 测试
1. 运行场景，观察玩家是否自动射击
2. 确认子弹击中敌人后敌人死亡
3. 测试射击频率是否符合预期

### 阶段 3 测试
1. 击杀敌人，确认掉落经验宝石
2. 收集经验宝石，观察经验条增长
3. 升级时确认技能选择界面显示
4. 选择技能后确认效果应用

### 阶段 4 测试
1. 完整游玩一局，观察 HUD 是否正确更新
2. 死亡后确认结算界面显示
3. 点击重新开始，确认场景正确重载

### 阶段 5 测试
1. 多次完整游玩，评估游戏体验
2. 调整参数，测试平衡性
3. 确认所有视觉反馈正常工作

---

## 临时资源策略

使用 Unity 基础功能快速创建占位资源：

**Sprites**：
- 玩家：蓝色圆形（使用 Unity 默认 Sprite 或 Sprite Shape）
- 敌人：红色方形
- 子弹：黄色小圆形
- 经验宝石：绿色菱形

**UI**：
- 使用 Unity UI 默认样式
- TextMeshPro 显示文字
- Slider 组件显示血条和经验条
- Panel 组件作为背景

**特效**：
- 简单的粒子系统（白色闪光）
- UI Image 淡入淡出（受伤反馈）

---

## 预期成果

完成所有阶段后，将实现一个完整的 MVP：
- ✅ 玩家可以移动和自动射击
- ✅ 敌人持续生成并追踪玩家
- ✅ 经验值和升级系统运作正常
- ✅ 技能选择和应用功能完整
- ✅ 完整的游戏循环（开始-进行-失败-重新开始）
- ✅ 清晰的 UI 反馈

单局游戏时长：3-10 分钟
可重复游玩，每次选择不同技能组合
