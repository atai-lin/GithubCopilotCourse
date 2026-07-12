---
mode: ask
description: 根據暫存區（staged）的 Git diff 自動生成符合規範的 commit 訊息
---

根據以下 Git 暫存區的 diff 內容，產生一則清晰且符合規範的 commit 訊息。

## 操作步驟

請先在終端機執行以下指令取得 diff：

```bash
git diff --staged
```

將輸出貼入對話，我會根據內容產生 commit 訊息。

## Commit 訊息格式規範

使用表情符號前綴表示變更類型：

| 表情符號 | 適用情境 | 範例 |
|---|---|---|
| ✨ | 新功能（New Feature） | `✨ 新增購物車數量加減功能` |
| 🐛 | 錯誤修復（Bug Fix） | `🐛 修復結帳頁面金額計算錯誤` |
| 🎨 | 樣式/排版調整（Style） | `🎨 調整首頁 Hero 區塊響應式布局` |
| 📚 | 文件更新（Documentation） | `📚 更新 API 文件與 README` |
| ♻️ | 重構（Refactor） | `♻️ 將 UserCard 邏輯抽取為 Composable` |
| ⚡️ | 效能優化（Performance） | `⚡️ 使用 virtual scroll 優化大型列表` |
| 🔒 | 安全性修復（Security） | `🔒 修復 XSS 漏洞於評論輸入框` |
| 🧪 | 測試（Tests） | `🧪 新增 useCartStore 單元測試` |
| 🔧 | 設定/工具調整（Config/Tooling） | `🔧 更新 ESLint 規則與 Tailwind 設定` |
| 🗑️ | 刪除（Removal） | `🗑️ 移除廢棄的 OldModal 元件` |

## 輸出格式

```
<emoji> <簡短描述>（50字以內）

- <變更項目 1>
- <變更項目 2>
- <變更項目 3>（如有）
```

若變更涉及 breaking change，請在訊息末尾加上：

```
BREAKING CHANGE: <說明影響範圍>
```
