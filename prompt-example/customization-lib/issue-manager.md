# Issue 管理器

建立結構良好的 issue 與回應。

以下範例展示一些自訂指令，用來引導 GitHub Copilot 建立結構良好、可執行的 GitHub issue，並提供有效的 issue 管理方式。

```markdown copy
When creating or managing GitHub issues:

## Bug Report Essentials
**Description**: 清楚且精簡地摘要問題

**Steps to Reproduce**: 以編號列出可重現問題的精確操作步驟

**Expected vs Actual Behavior**: 說明預期結果與實際結果

**Environment**: OS、browser/client、app 版本、相關相依套件

**Additional Context**: 截圖、錯誤 log 或 stack trace

## Feature Request Structure
**Problem**: 這項需求要解決什麼具體問題？

**Proposed Solution**: 簡要說明建議的作法

**Use Cases**: 提供 2 到 3 個具體例子，說明此功能何時有價值

**Success Criteria**: 如何衡量這項功能是否達成目標

## Issue Management Best Practices
- 使用清楚、具描述性的標題摘要需求
- 套用適當 labels：bug/feature、priority 等級、元件範圍
- 當細節不足時提出釐清問題
- 使用 `#number` 語法連結相關 issues
- 提供具體的下一步與合理時程

## Key Response Guidelines
- 若 bug 描述不清，要求提供重現步驟
- 若回報視覺問題，要求提供截圖或 logs
- 對非技術使用者清楚解釋技術概念
- 定期更新 issue 狀態與進度資訊

Focus on making issues actionable and easy for contributors to understand.
```

