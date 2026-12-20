using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UnityCSharpStyleGuide.Examples
{
    /// <summary>
    /// 判空示例：Unity 对象判空、非空值不判空、静态实例清理、异步回调判空。
    /// 仅作规范示例，不是完整可运行组件。
    /// </summary>
    public class NullCheckExamples : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private List<Image> _icons = new List<Image>();

        private readonly List<string> _commands = new List<string>();

        public static NullCheckExamples Self { get; private set; }

        private void Awake()
        {
            Self = this;
        }

        private void OnDestroy()
        {
            // 只清理仍指向自己的静态引用
            if (Self == this)
            {
                Self = null;
            }
        }

        // ─────────────────────────  正确示例  ─────────────────────────

        private void UseUnityObject(Image image)
        {
            // 正确：Unity 重载 bool
            if (image)
            {
                image.enabled = true;
            }

            // 正确：提前返回
            if (!image)
            {
                return;
            }

            // 正确：对象与 gameObject 都需要时显式检查
            if (image && image.gameObject)
            {
                image.gameObject.SetActive(true);
            }
        }

        private void UseProvablyNonNull()
        {
            // 字段在声明时已初始化，无需判空
            _commands.Add("run");
        }

        // 私有方法唯一调用方保证 commands 已初始化，无需判空
        private void Rebuild(Dictionary<uint, List<string>> commands)
        {
            foreach (var pair in commands)
            {
                foreach (var command in pair.Value)
                {
                    _commands.Add(command);
                }
            }
        }

        // 普通 C# 事件/委托可以使用 ?.
        public event Action<int> ScoreChanged;

        private void NotifyScoreChanged(int score)
        {
            ScoreChanged?.Invoke(score);
        }

        // ─────────────────────────  异步回调  ─────────────────────────

        // 假设的项目异步加载封装：失败时可能以 null 回调
        private void LoadIcon(string path)
        {
            LoadSpriteAsync(path, sprite =>
            {
                // 回调可能在宿主销毁后才执行
                if (!this) return;
                if (!sprite) return;
                if (!_icon) return;

                _icon.sprite = sprite;
            });
        }

        private void ApplyIconToAll(Sprite sprite)
        {
            if (!sprite) return;

            // 集合中的 Unity 对象逐项校验
            foreach (var icon in _icons)
            {
                if (!icon) continue;
                icon.sprite = sprite;
            }
        }

        // ─────────────────────────  错误示例（仅注释，不要这样写）  ─────────────────────────

        // if (image != null) { }        // 错误：漏掉已销毁对象的假 null
        // if (image is null) { }        // 错误：同样绕过 Unity 重载
        // image?.gameObject.SetActive(false); // 错误：?. 绕过 Unity 生命周期检查
        // if (_commands != null) { }    // 错误：不可能为 null 的死分支

        // 仅为让示例文件通过语法检查的占位方法，实际项目由资源系统提供
        private void LoadSpriteAsync(string path, Action<Sprite> onLoaded)
        {
            onLoaded?.Invoke(null);
        }
    }
}
