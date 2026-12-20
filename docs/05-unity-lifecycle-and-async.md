# 05 - Unity 生命周期与异步

## 1. MonoBehaviour 生命周期

| 回调 | 职责 |
|---|---|
| `Awake` | 初始化变量、缓存组件引用、建立仅依赖自身的状态 |
| `Start` | 依赖其他对象就绪后的最终初始化 |
| `OnEnable` | 订阅事件、注册回调、启用监听 |
| `OnDisable` | 退订事件、注销回调、停止监听（与 `OnEnable` 对称） |
| `OnDestroy` | 清理静态引用、停止协程、释放资源、退订事件 |

常见问题：

- **该用 `Awake` 却写在 `Start`**：其他对象的 `Awake`/`OnEnable` 可能已经需要访问该组件，时序不稳定。
- **`OnDestroy` 未清理**：导致静态引用泄漏、空引用或访问已销毁对象。
- **事件订阅没有退订**：对象销毁后仍收到回调，调用到已销毁对象。
- **订阅与退订不对称**：在 `OnEnable` 订阅却只在 `OnDestroy` 退订，或在 `Awake` 订阅却在 `OnDisable` 退订；成对生命周期应保持一致。

```csharp
private void OnEnable()
{
    GameEvents.Paused += HandlePaused;
}

private void OnDisable()
{
    GameEvents.Paused -= HandlePaused;
}
```

## 2. 静态 MonoBehaviour 实例

使用静态字段或属性（如 `Self`、`Instance`）保存实例时，**必须**在 `OnDestroy` 中清理，并且只在仍指向当前实例时清理，避免旧对象销毁时误清新实例：

```csharp
public static PlayerController Self { get; private set; }

private void Awake()
{
    Self = this;
}

private void OnDestroy()
{
    if (Self == this)
    {
        Self = null;
    }
}
```

如果在编辑器禁用 Domain Reload（Enter Play Mode Options），还需要确保静态状态在 `OnEnable`/`Awake` 中重新建立或在 `OnDisable` 中复位，避免上一次运行的残留。

## 3. 协程

### 3.1 协程归属

- `MonoBehaviour` 内的协程**必须**使用自身的 `StartCoroutine` / `StopCoroutine`。
  - 对象销毁后自身协程会自动停止，不会在已销毁对象上继续执行。
  - 不要把 MonoBehaviour 的协程挂到全局管理器上，否则对象销毁后协程仍会继续运行并访问已销毁对象。
- 只有非 `MonoBehaviour` 的普通类才使用全局 runner 启动协程。
- 普通 `MonoBehaviour` 被 `SetActive(false)` 时协程会暂停，恢复激活后继续，设计等待逻辑时需考虑这一点。

### 3.2 启动与停止

- 无需并行的协程，启动前先 `StopCoroutine` 再 `StartCoroutine`，避免重复叠加。
- 单个流程的取消**不要**使用 `StopAllCoroutines()`，它会误杀同对象上的其他协程；保存协程句柄单独停止。
- 跨场景持续运行的 `Update` 应交给专门的全局驱动对象管理，而不是依赖某个会被销毁的场景对象。
- 异步方案跟随项目既有选型（协程或项目已引入的异步库），不要混用项目未引入的方案。

## 4. 异步回调与资源加载

### 4.1 回调可能晚于对象销毁

任何异步操作（资源加载、网络请求、定时回调）都可能在宿主对象销毁后才返回。回调入口必须校验目标对象仍然有效：

```csharp
private void LoadAndApply(string path)
{
    // 假设 LoadAsync 是项目提供的异步资源加载 API
    LoadAsync<Sprite>(path, sprite =>
    {
        // 宿主可能在加载期间被销毁
        if (!this) return;
        if (!_icon) return;
        if (!sprite) return;

        _icon.sprite = sprite;
    });
}
```

- 加载失败时，异步 API 可能以 `null` 回调（以项目实际封装为准）；调用方应将 `null` 视为失败分支并先判空，再 `Instantiate` / `GetComponent` / 赋值。
- 集合中的元素逐项检查，不能只检查集合本身。
- 校验必须是 Unity 重载 bool：`if (obj)` / `if (!obj)`，详见 [02 - 判空与可空值](02-null-safety.md)。

### 4.2 等待多个异步结果

需要等待多个异步子对象就绪时，用“回调已执行”的标志作为结束条件，而不是用“目标对象非空”作为 `while` 条件：

```csharp
private bool _isLoadDone;

private IEnumerator LoadAll()
{
    _isLoadDone = false;
    LoadSubObject(handle =>
    {
        // 即使加载失败，回调也会执行，用标志驱动流程
        _isLoadDone = true;
    });

    while (!_isLoadDone)
    {
        yield return null;
    }

    if (!_subObject)
    {
        Debug.LogError("Sub object load failed.");
        yield break;
    }

    // 使用 _subObject
}
```

### 4.3 快速刷新与过期回调

列表快速复用、界面快速切换时，较早发起的异步加载可能比新请求更晚返回。需要为每次加载记录“本次加载”的令牌或版本号，回调返回时比对令牌，过期结果直接丢弃，避免旧数据覆盖新数据。

## 5. 快速检查

- [ ] 初始化逻辑是否放在正确的生命周期回调中？
- [ ] `OnEnable`/`OnDisable` 的事件订阅是否成对？
- [ ] 静态单例是否在 `OnDestroy` 中按 `Self == this` 清理？
- [ ] 协程是否归属于对象自身？是否避免了 `StopAllCoroutines` 误杀？
- [ ] 异步回调是否检查了宿主与结果有效？是否处理了失败分支和过期回调？
