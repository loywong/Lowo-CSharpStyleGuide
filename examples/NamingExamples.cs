using UnityEngine;

namespace UnityCSharpStyleGuide.Examples
{
    /// <summary>
    /// 命名示例：类型/方法/属性 PascalCase，私有字段/局部变量/参数 camelCase，bool 使用判断型前缀。
    /// 仅作规范示例，不是完整可运行组件。
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        // 常量使用 PascalCase
        private const int MaxHealth = 100;
        private const float DefaultMoveSpeed = 5f;

        // 私有字段 camelCase；本示例采用 _camelCase 下划线风格，项目内必须统一
        [SerializeField] private float _moveSpeed = DefaultMoveSpeed;
        [SerializeField] private Transform _cameraTransform;

        // bool 使用 is / has / can / should 前缀
        private bool _isGrounded;
        private bool _hasInitialized;
        private bool _canJump;
        private int _remainingJumps;

        // 属性 PascalCase；bool 属性同样带前缀
        public bool IsDead { get; private set; }
        public float MoveSpeed => _moveSpeed;

        // 方法 PascalCase，动词开头
        public void MovePlayer(Vector3 direction, float deltaTime)
        {
            // 局部变量 camelCase；单字母仅用于循环计数
            Vector3 velocity = direction * _moveSpeed;
            for (int i = 0; i < _remainingJumps; i++)
            {
                // ...
            }

            transform.position += velocity * deltaTime;
        }

        public bool TryJump()
        {
            if (!_canJump || _remainingJumps <= 0)
            {
                return false;
            }

            _remainingJumps--;
            return true;
        }

        private void HandleGroundedChanged(bool isGrounded)
        {
            _isGrounded = isGrounded;
            _canJump = isGrounded;
        }

        // ─────────────────────────  错误命名（仅注释）  ─────────────────────────
        // int d;                 // 单字母命名（循环计数除外）
        // string strName;        // 匈牙利命名
        // object data;           // 含义模糊
        // bool opened;           // 裸 bool 命名
        // bool enable;           // 裸 bool 命名
        // bool dead;             // 裸 bool 命名
    }
}
