# 02 - 判空与可空值

判空的目标是覆盖**真实可能出现的空值**，而不是机械地堆叠 guard。Unity 引擎对象还存在“已销毁但引用仍在”的假 null，需要特殊处理。

## 1. Unity 对象判空

对于任何 `UnityEngine.Object`（包括 `MonoBehaviour`、`GameObject`、各类组件、`ScriptableObject`），**必须**使用 Unity 重载的布尔运算符：

```csharp
// 正确
if (healthBar) { /* 使用 healthBar */ }
if (!healthBar) return;

// 错误：会漏掉已销毁对象的“假 null”
if (healthBar != null) { }
if (healthBar == null) { }

// 错误：同样会绕过 Unity 重载
if (healthBar is null) { }
if (healthBar is not null) { }

// 错误：?. 绕过 Unity 生命周期检查，已销毁对象上可能继续访问
healthBar?.gameObject.SetActive(false);
```

### 1.1 对象本身与 gameObject

`if (obj)` 只检查对象本身是否存在，**不保证 `obj.gameObject` 仍可用**。对象池、独立销毁组件等场景应显式检查 `gameObject`：

```csharp
if (target && target.gameObject)
{
    target.gameObject.SetActive(false);
}
```

### 1.2 集合中的每个元素

集合或数组中包含 Unity 对象时，逐项处理：

```csharp
foreach (var image in images)
{
    if (!image) continue;
    image.sprite = icon;
}
```

## 2. 不可能为 null 的值不判空

只对存在可达 null 路径的值做防御。以下情况不应判空：

- 声明时就已初始化的字段：
  ```csharp
  private readonly List<string> _commands = new();
  // 直接使用 _commands，无需 if (_commands != null)
  ```
- 方法内刚刚 `new` 出来的对象
- 由私有方法唯一受控调用方保证非空的参数

```csharp
// 私有方法只有一个受控调用方，传入的字典已经初始化
private void Rebuild(Dictionary<uint, List<string>> commands)
{
    foreach (var pair in commands)
    {
        // ...
    }
}

// 错误：commands 不可能为 null，这里是死分支，还会掩盖真正的空值来源
if (commands != null)
{
    foreach (var pair in commands) { }
}
```

如果判空是在“掩盖”上游忘记初始化的问题，**必须**修复上游或记录错误并返回，而不是静默跳过。

## 3. 普通 C# 引用与事件委托

非 Unity 对象的普通 C# 引用、事件和委托可以使用 `?.`：

```csharp
public event Action<int> ScoreChanged;

private void NotifyScoreChanged(int score)
{
    ScoreChanged?.Invoke(score);
}

private void Configure(Config? config)
{
    var retryCount = config?.RetryCount ?? 0;
}
```

判断标准只有一个：**被调用的是不是 `UnityEngine.Object` 派生类型**。是则用 `if (obj)` / `if (!obj)`；不是则按常规 C# 写法处理。

## 4. 异步回调中的判空

异步资源加载、网络回调、定时回调可能在目标对象**已经销毁之后**才执行，也可能以 `null` 表示失败。因此在读取或赋值之前必须校验目标对象与加载结果：

```csharp
// 目标 UI 可能在加载完成前被销毁；加载失败时资源也可能为 null
private void OnIconLoaded(Sprite sprite)
{
    if (!sprite) return;
    if (!_icon) return;

    _icon.sprite = sprite;
}
```

注意点：

- 回调入口先检查宿主对象：`if (!this) return;` 或对具体目标 `if (!_icon) return;`。
- 集合中的所有 Unity 对象逐项检查，不能只检查集合本身。
- 加载结果为空、组件尚未装配好等情况要有明确失败分支，不要直接 `Instantiate(null)` 或访问成员。
- 等待多个异步对象就绪时，使用“回调已执行”的标志作为条件，**不要**使用 `while (target == null)` 一类以“目标非空”为条件的等待，否则加载失败时会永久等待。

## 5. 快速检查

- [ ] 新增/修改的 Unity 对象判空是否统一为 `if (obj)` / `if (!obj)`？
- [ ] 是否避免了 `!= null`、`is null` 与 `?.` 用于 Unity 对象？
- [ ] `if (obj)` 不足以说明 `gameObject` 可用时，是否显式检查了 `gameObject`？
- [ ] 是否删掉了不可能触发、只为“防御”而存在的死判空？
- [ ] 异步回调和集合元素是否逐项校验？
