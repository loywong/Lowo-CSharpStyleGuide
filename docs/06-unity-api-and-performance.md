# 06 - Unity API 与性能

## 1. Unity API 正确使用

| 问题写法 | 正确做法 |
|---|---|
| 每帧调用 `GetComponent` | 在 `Awake()` 缓存，或用 `[SerializeField]` 在 Inspector 绑定 |
| `tag == "Enemy"` | 使用 `CompareTag("Enemy")` |
| 物理查询产生大量 GC 分配 | `Physics.OverlapSphereNonAlloc`、`Physics.RaycastNonAlloc` 等 NonAlloc 版本 |
| 频繁 `Instantiate` / `Destroy` | 对象池 |
| `Update` 中 `transform.Find` | 缓存引用或直接拖拽赋值 |
| 运行时 `GameObject.Find` | `[SerializeField]` 绑定或依赖注入 |
| 一个 `Update` 塞满逻辑 | 拆分为聚焦的方法或改为事件驱动 |
| 热路径调用 `FindObjectOfType` | 缓存引用或事件（该 API 为全场景搜索，开销较高） |
| `SendMessage` / `BroadcastMessage` | C# 事件或直接引用 |
| `Invoke` / `InvokeRepeating` | 协程或自建计时器 |
| 空字符串或字符串拼接比较频繁 | 缓存 `Animator.StringToHash` 等常量 |

## 2. API 版本边界

不要使用高于项目目标 Unity 版本的 API，也不要向低版本项目建议高版本 API。

以 **Unity 2021.3 LTS** 为例：

- 可用：
  - `FindObjectOfType`（较慢，避免热路径；有条件时缓存或改用其他方式）
  - `OverlapSphereNonAlloc`、`RaycastNonAlloc`
- 不可用（2023+/Unity 6 才有）：
  - `FindFirstObjectByType`、`FindAnyObjectByType`
  - `Awaitable`（2023.1+）
  - `Graphics.RenderPrimitives`（Unity 6）

版本差异较大时，在评审中明确目标 Unity 版本，而不是凭记忆推荐 API。

## 3. 性能与 GC

### 3.1 避免在 Update / FixedUpdate / LateUpdate 中分配

热路径中频繁分配会触发 GC 卡顿，以下操作需要避免：

- **字符串拼接**：使用 `StringBuilder` 或避免每帧拼接。
- **LINQ**：热路径改为 `for` / `foreach`。
- **值类型装箱**：避免转为 `object`，优先使用泛型。
- **返回新对象的方法**：`ToArray()`、`ToList()`、`new List<T>()` 等。
- **反复创建 `Vector3` / `Quaternion`**：常用值可缓存为 `static readonly`，并注意避免在循环中产生临时数组。

### 3.2 Update 方法膨胀

- `Update` 建议保持精简（约 10 行以内），避免塞入大量业务逻辑。
- 优先事件驱动而非每帧轮询。
- 时序逻辑使用协程或计时器。
- 物理相关逻辑放在 `FixedUpdate`，跟随相机放在 `LateUpdate`。

### 3.3 Draw Call 与物理

- 静态几何体启用静态合批；重复网格使用 GPU Instancing；精灵与 UI 使用图集。
- 优先使用原始碰撞体（Box/Sphere/Capsule）而非 Mesh Collider。
- 正确使用 LayerMask 过滤查询；不需要时关闭 Collider。
- 频繁查询的对象引用应在初始化时缓存，而不是在热路径中查找。

## 4. ScriptableObject

- ScriptableObject 用作**数据容器**（配置、属性、道具定义等）。
- 使用 `[CreateAssetMenu]` 方便在编辑器中创建资产。
- **不要**把 MonoBehaviour 逻辑塞进 ScriptableObject；需要运行时行为时，由使用数据的组件/系统负责执行。
- 运行时修改 SO 数据需谨慎：编辑器中会持久化修改资产，正式包中可能不会持久化；需要运行期状态时复制到普通运行时对象。

## 5. 快速检查

- [ ] 是否避免了热路径 `GetComponent`、`Find`、LINQ、字符串拼接和装箱？
- [ ] `Update` 是否足够精简？物理/相机逻辑是否放对回调？
- [ ] 是否使用了 NonAlloc 物理查询和对象池？
- [ ] 是否使用了高于项目 Unity 版本的 API？
- [ ] ScriptableObject 是否只承担数据容器职责？
