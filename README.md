# Unity C# 通用代码规范

> **English summary:** A practical, Unity-specific C# coding and code-review guide covering naming, Unity null semantics, lifecycle and async rules, Unity API/performance boundaries, ScriptableObject usage, and a reusable review checklist. It is framework-agnostic and intended to be forked and adapted by teams.

面向所有 Unity C# 项目的通用编码与审查规范，聚焦基础、可迁移的 C# 语言约定与 Unity 引擎实践，不绑定具体项目架构、框架封装或业务逻辑。

## 适用范围

- 使用 C# 开发的 Unity 项目（文中的版本边界示例以 Unity 2021.3 LTS 为参考）
- 适用于日常开发、Code Review、代码重构与新人上手
- **不包含**特定项目的 MVC 框架、日志封装、资源加载封装、事件总线、本地存档、构建流程、版本管理流程等专属约定

> 规范用语：**必须**（强制要求）、**禁止**（强制禁止）、**推荐**（强烈建议遵循）、**避免**（不推荐，除非有充分理由）。

## 文档目录

| 文档 | 内容 |
|---|---|
| [01 - 命名](docs/01-naming.md) | 类型、方法、字段、变量、bool 的命名规则与常见错误命名 |
| [02 - 判空与可空值](docs/02-null-safety.md) | Unity 对象判空、不可能为 null 的值不判空、异步回调判空 |
| [03 - 代码风格](docs/03-code-style.md) | 修饰符与常量、格式与改动卫生、注释规范 |
| [04 - 设计与反模式](docs/04-design.md) | 单一职责、KISS/DRY/YAGNI、扩展方法、常见反模式与代码坏味道 |
| [05 - Unity 生命周期与异步](docs/05-unity-lifecycle-and-async.md) | MonoBehaviour 生命周期、静态实例、协程归属、异步资源加载 |
| [06 - Unity API 与性能](docs/06-unity-api-and-performance.md) | Unity API 正确用法、版本边界、GC 与性能、ScriptableObject |
| [07 - Code Review 清单](docs/07-review-checklist.md) | 改动原则、审查输出格式与可勾选检查清单 |

## 示例代码

`examples/` 目录下的片段仅用于演示正反例，不是完整可编译工程：

- [NullChecks.cs](examples/NullChecks.cs) — Unity 判空、非空值不判空、静态实例清理、异步回调判空
- [NamingExamples.cs](examples/NamingExamples.cs) — 命名与 bool 前缀
- [LifecycleExamples.cs](examples/LifecycleExamples.cs) — 生命周期、事件订阅、协程归属

## 使用方式

1. 新代码与本次修改的代码遵循本规范；存量代码作为参考，不强制顺手重构。
2. Code Review 可直接使用 [07 - Code Review 清单](docs/07-review-checklist.md)。
3. 团队已有约定与本文不一致时，在同一项目内保持一致优于个人偏好；新增约定应同步更新文档。

## 原则

- 正确性优先于简洁，简洁优先于聪明。
- 只改动任务需要的内容，不顺手重构无关代码。
- 规范用于减少缺陷与沟通成本，不做没有依据的教条约束。

## 来源与使用

本文整理自生产 Unity 客户端项目的日常编码与 Code Review 实践，已去除具体项目框架、业务规则与内部信息。团队可将其作为新代码与 PR 审查的基线，再叠加项目自身约定；也欢迎按各自项目调整。

## 许可

MIT，见 [LICENSE](LICENSE)。
