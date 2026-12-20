using System;
using System.Collections;
using UnityEngine;

namespace UnityCSharpStyleGuide.Examples
{
    /// <summary>
    /// 生命周期与协程示例：Awake/Start/OnEnable/OnDisable/OnDestroy、静态实例清理、协程归属。
    /// 仅作规范示例，不是完整可运行组件。
    /// </summary>
    public class LifecycleExamples : MonoBehaviour
    {
        [SerializeField] private Transform _target;

        private Coroutine _waitRoutine;
        private bool _isTargetReady;

        public static LifecycleExamples Self { get; private set; }

        private void Awake()
        {
            // 初始化变量、缓存自身可获取的组件引用
            Self = this;
        }

        private void Start()
        {
            // 依赖其他对象就绪的最终初始化
            _isTargetReady = _target;
        }

        private void OnEnable()
        {
            // 订阅事件
            ExampleEvents.Paused += HandlePaused;
        }

        private void OnDisable()
        {
            // 与 OnEnable 成对退订
            ExampleEvents.Paused -= HandlePaused;
        }

        private void OnDestroy()
        {
            // 清理静态引用，且只在仍指向自己时清理
            if (Self == this)
            {
                Self = null;
            }

            // 停止自己启动的协程
            if (_waitRoutine != null)
            {
                StopCoroutine(_waitRoutine);
                _waitRoutine = null;
            }
        }

        private void HandlePaused(bool isPaused)
        {
            enabled = !isPaused;
        }

        // ─────────────────────────  协程归属  ─────────────────────────

        private void BeginWait()
        {
            // 无需并行的协程：先 Stop 再 Start，避免重复叠加
            if (_waitRoutine != null)
            {
                StopCoroutine(_waitRoutine);
            }

            // 使用自身的 StartCoroutine，不要挂到全局管理器上
            _waitRoutine = StartCoroutine(WaitUntilReady());
        }

        private void CancelWait()
        {
            // 只停止自己的协程，不要使用 StopAllCoroutines() 误杀其他流程
            if (_waitRoutine != null)
            {
                StopCoroutine(_waitRoutine);
                _waitRoutine = null;
            }
        }

        private IEnumerator WaitUntilReady()
        {
            while (!_isTargetReady)
            {
                yield return null;
            }

            _waitRoutine = null;
            // 使用 _target
        }

        // ─────────────────────────  非 MonoBehaviour 类的协程  ─────────────────────────

        // 普通 C# 类无法自己 StartCoroutine，必须由项目提供的全局 runner 启动；
        // 如果在全局 runner 上运行，需要由调用方负责停止，避免生命周期泄漏。
        public class NonMonoWaiter
        {
            private readonly MonoBehaviour _runner;
            private Coroutine _routine;

            public NonMonoWaiter(MonoBehaviour runner)
            {
                _runner = runner;
            }

            public void Run(IEnumerator enumerable)
            {
                Stop();
                _routine = _runner.StartCoroutine(enumerable);
            }

            public void Stop()
            {
                if (_routine == null || !_runner) return;

                _runner.StopCoroutine(_routine);
                _routine = null;
            }
        }
    }

    public static class ExampleEvents
    {
        public static event Action<bool> Paused;

        public static void RaisePaused(bool isPaused)
        {
            Paused?.Invoke(isPaused);
        }
    }
}
