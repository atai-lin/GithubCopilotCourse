---
applyTo: "**"
---

# 工作階段生命週期行為規範

> **背景說明**：此檔案對應 `.gemini/hooks/` 的 SessionStart (`init.js`) 與 SessionEnd (`end.js`) 行為。
> **GitHub Copilot CLI** 已支援原生 hooks，設定檔位於 `.github/hooks/project-hooks.json`，腳本位於 `.github/hooks/scripts/`。
> 此 instructions 檔案定義 Copilot **對話模式**（非 CLI 模式）下的等效行為。

## 工作階段開始（對應 SessionStart / init.js）

當開始一個新的對話或任務時，Copilot 應執行以下初始化行為：

1. **確認工作目錄**：了解當前專案結構與技術棧（Vue 3 / TypeScript / Pinia）
2. **讀取相關指令**：主動載入 `.github/copilot-instructions.md` 的規範
3. **識別任務類型**：
   - 若涉及 `.vue` 或 `.ts` 檔案 → 確認是否需要載入 `vue-reviewer` agent
   - 若要求安全稽核 → 確認是否需要載入 `security-auditor` agent
   - 若要求日報總結 → 確認是否需要載入 `daily-report` skill
4. **輸出初始確認**（可選）：簡要說明已準備好的工作上下文

## 工作階段結束（對應 SessionEnd / end.js）

當任務完成或用戶結束對話時，Copilot 應執行以下收尾行為：

1. **確認變更完整性**：
   - 所有建議的修改是否已套用？
   - 是否有未完成的 TODO 或 FIXME 需要提醒用戶？
2. **提示後續行動**（如適用）：
   - 是否需要執行測試：`pnpm test`
   - 是否需要提交變更：建議使用 `commit-message` prompt
   - 是否需要進行 Code Review：建議使用 `vue-reviewer` agent
3. **輸出結束摘要**（可選）：列出本次對話完成的主要變更項目

## 手動觸發等效指令

若需要手動模擬 hook 行為，可在終端機執行：

```bash
# 模擬 SessionStart（init.js 等效）
echo "GitHub Copilot session initialized — $(date)"

# 模擬 SessionEnd（end.js 等效）
echo "GitHub Copilot session ended — $(date)"
```
