# 彙整並摘要儲存庫活動

Copilot 可以從你關注的儲存庫中擷取關鍵資訊，幫助你掌握近期活動。

GitHub Copilot CLI 可以協助你摘要儲存庫最近的所有活動。Copilot CLI 會找出 issue、pull request、commit、CI 健康狀態與安全性通知等資訊，你可以要求它把這些內容整理成一份報告。

## 範例情境

你離開某個儲存庫一週後回來，需要快速補上進度。你希望用一份報告掌握近期活動與目前專案健康狀況，好安排接下來的工作優先順序。

## 範例提示詞

```text copy
Summarize activity in this repository over the past week. Highlight anything that looks blocked or urgent, and suggest what I should prioritize.
```

## 範例回應

> [!NOTE]
> 以下回應僅為範例。Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

```text
儲存庫活動摘要（過去 7 天）

P1 — 緊急
- `main` 的 CI 失敗：自從 commit `a1b2c3d`（"Refactor auth middleware"）之後，`build-and-test` workflow 一直是紅燈，導致後續 3 個 PR 無法合併。
- 安全性警示：有一個針對 `lodash` 的高嚴重性 Dependabot 警示（CVE-2025-12345）仍為開啟狀態，且尚未指派負責人。

P2 — 近期需要處理
- PR #482（"Add OAuth device flow support"）已有 2 個核准且檢查通過，但仍在等待 code owner 最後簽核，至今已 4 天。
- Issue #475（"Crash on startup with empty config file"）因回歸問題重新開啟；昨天新增了 5 則留言與一個重現案例。

P3 — 例行事項
- 新開了 4 個 issue，主要是小型 UI bug 與文件需求，沒有任何一個標記為 `bug:critical`。
- 共 12 個 commit 透過 6 個 PR 合併到 `main`，內容大多是相依套件更新與測試整理。

建議下一步：
1. 調查並修正失敗的 `build-and-test` workflow，解除 PR 合併阻塞。
2. 先分類並指派 Dependabot 警示的負責人。
3. 審查 PR #482，讓它可以盡快釋出。
```

## 延伸閱讀

* [GitHub Copilot CLI](/en/copilot/how-tos/copilot-cli)
