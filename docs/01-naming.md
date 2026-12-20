# 01 - 命名

命名应清晰表达意图，并保持全项目一致。**统一性高于个人偏好**：同一类成员不要混用多种风格。

## 1. 类型与成员

| 类型 | 规则 | 示例 |
|---|---|---|
| 类、结构体、枚举 | PascalCase | `PlayerController`、`GameStateMachine`、`DamageType` |
| 接口 | PascalCase，以 `I` 开头 | `IDamageable`、`IPoolable` |
| 方法、属性、事件 | PascalCase | `MovePlayer`、`Health`、`OnPlayerDied` |
| 常量 | PascalCase | `MaxRetryCount`、`DefaultSpeed` |
| 私有字段 | camelCase | `health`、`moveSpeed` |
| 局部变量、参数 | camelCase | `playerPosition`、`damage` |
| 枚举成员 | PascalCase | `DamageType.Physical` |

> 私有字段下划线：Unity 官方风格指南使用无下划线的 `camelCase`（如 `health`）。很多项目采用 `_camelCase`（如 `_moveSpeed`）以区分字段和局部变量。两种均可，但**必须全项目统一，不可混用**。本文示例采用 `_camelCase` 形式。

## 2. 布尔命名

bool 类型的字段、属性、局部变量和参数**必须**使用判断型前缀，让调用处读起来像一句判断：

| 允许的前缀 | 示例 |
|---|---|
| `is` | `isDead`、`isPlayerDead`、`isActive` |
| `has` | `hasInit`、`hasTarget` |
| `can` | `canJump`、`canInteract` |
| `should` | `shouldRespawn`、`shouldPlaySound` |

禁止语义模糊的裸命名：

```csharp
// 错误
bool opened;
bool enable;
bool dead;
bool usePhysics;

// 正确
bool isOpened;
bool isEnabled;
bool isDead;
bool isPhysicsEnabled;
```

> 布尔属性同样适用，如 `public bool IsSubscribed { get; private set; }`。

## 3. 避免的命名

| 问题 | 反例 | 改进 |
|---|---|---|
| 单字母命名（循环计数除外） | `int d` | `int elapsedTimeInDays` |
| 匈牙利命名 | `strName`、`iCount` | `name`、`count` |
| 含义模糊 | `data`、`temp`、`manager`、`obj` | 说明用途，如 `playerData`、`cachedTarget` |
| 拼写错误或随意缩写 | `recieve`、`pos` | `receive`、`position` |
| 与非 bool 名称混淆 | `isEnabled` 存 `int` | 名称与类型语义一致 |

循环计数允许使用 `i`、`j`、`k`，但嵌套层级较多时仍应使用有意义的名称。

## 4. 名称与作用域

- 名称长度随作用域增长：循环内短名称可以理解，字段和公开 API 应完整表达意图。
- 方法名以动词或动词短语开头（`CalculateDamage`、`TryGetComponent`），属性名使用名词（`MaxHealth`）。
- 不要用无意义前缀/后缀堆砌（如 `ManagerHelperUtil`）；职责需要拆分时优先拆分类型，而不是靠改名区分。
- 局部变量名不要遮蔽外层含义不同的字段；确需同名时使用 `this.` 明确访问。

## 5. 示例

```csharp
public class PlayerController : MonoBehaviour
{
    private const int MaxHealth = 100;

    [SerializeField] private float _moveSpeed;
    [SerializeField] private Transform _cameraTransform;

    private bool _isGrounded;
    private int _remainingJumps;

    public bool IsDead { get; private set; }

    public void MovePlayer(Vector3 direction, float deltaTime)
    {
        for (int i = 0; i < _remainingJumps; i++)
        {
            // ...
        }
    }

    private void HandleGroundedChanged(bool isGrounded)
    {
        _isGrounded = isGrounded;
    }
}
```
