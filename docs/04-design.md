# 04 - 设计与反模式

## 1. 单一职责（SRP）

- 新增的 `MonoBehaviour`、控制器或普通类应只有一项职责。
- 方法只做一件事，方法名应能准确概括它。
- 新增方法建议控制在 **25 行左右**；超过时应优先考虑拆分步骤（行数不是硬指标，清晰度优先）。
- **避免布尔开关参数**，它会隐藏方法实际有两种行为：

```csharp
// 不推荐
public float GetAngle(bool degrees) { /* ... */ }

// 推荐：拆成语义明确的接口
public float GetAngleInDegrees() { /* ... */ }
public float GetAngleInRadians() { /* ... */ }
```

- 存量遗留的“上帝类”不要求顺手拆分；发现风险时作为疑问或技术债单独提出。

## 2. KISS / DRY / YAGNI

- **KISS**：简单优于聪明，不过度设计，不构建“上帝对象”。
- **DRY**：重复逻辑抽取为方法；但不要为一次性逻辑制造抽象。
- **YAGNI**：不为“将来可能用到”添加功能、配置项、接口或灵活性。
- 新增代码中不留无用字段、方法、分支和死代码。
- 不确定是否需要某个抽象时，先用最直接的实现；等第二个真实使用场景出现再抽象。

## 3. 扩展方法

扩展方法适合扩展 UnityEngine 或第三方库的 API，让调用点更自然：

```csharp
public static class TransformExtensions
{
    public static void ResetTransformation(this Transform transform)
    {
        transform.localScale = Vector3.one;
        transform.rotation = Quaternion.identity;
        transform.position = Vector3.zero;
    }
}
```

使用注意：

- 只扩展自己无法修改的类型；自己的业务类型优先直接加成员方法。
- 避免把重逻辑藏进扩展方法；扩展方法仍应遵循单一职责与命名规范。

## 4. 常见反模式

| 反模式 | 问题 | 修复方向 |
|---|---|---|
| 数据使用 `public` 字段 | 破坏封装，外部可随意修改 | 私有字段 + `[SerializeField]`，按需提供属性 |
| `Update` 轮询 | 浪费 CPU，逻辑分散 | 事件、协程或触发器 |
| `SendMessage` / `BroadcastMessage` | 慢且无编译期检查，难重构 | C# 事件或直接引用 |
| `Invoke` / `InvokeRepeating` | 字符串调用，无法静态重构 | 协程或计时器 |
| 热路径 `FindObjectOfType` | O(n) 搜索开销 | 缓存引用或事件 |
| 用 `PlayerPrefs` 存复杂游戏状态 | 无校验、易篡改、难扩展 | 序列化存档/项目本地存档；`PlayerPrefs` 仅适合少量简单设置 |

## 5. 常见代码坏味道

| 坏味道 | 表现 | 修复方向 |
|---|---|---|
| 命名晦涩 | 名字看不出意图 | 使用直白、具体的名字 |
| 无谓复杂 | 过度设计、上帝对象 | 拆成更小的专责部分 |
| 僵化 | 小改动牵动多处 | 检查 SRP 与依赖方向 |
| 脆弱 | 小改动引发连锁故障 | 检查耦合与隐式依赖 |
| 难以复用 | 逻辑与上下文强耦合 | 解耦，提取纯逻辑 |
| 重复代码 | 复制粘贴的逻辑 | 抽取公共方法 |
| 注释过多 | 每行都注释，代码本身难读 | 用更好的命名和结构，删除同义注释 |
