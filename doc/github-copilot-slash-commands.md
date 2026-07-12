# GitHub Copilot Slash Commands

## Slash Commands 完整清單

> **適用範圍說明**：
> - **Chat**：Chat 側邊欄（`Cmd+Shift+I`）
> - **行內**：行內聊天（`Cmd+I`）
> - **Agent**：Chat 切換為 Agent 模式後可用

| 指令 | 適用範圍 | 功能說明 | 使用範例 |
|------|---------|---------|---------|
| `/explain` | Chat / 行內 | 說明選取的程式碼邏輯與運作方式 | 選取函式後輸入 `/explain` |
| `/fix` | Chat / 行內 | 分析並修正選取程式碼中的 bug 或問題 | 選取有錯誤的程式碼後輸入 `/fix` |
| `/tests` | Chat / 行內 | 為選取的程式碼自動生成單元測試 | `/tests using Jest` |
| `/doc` | Chat / 行內 | 為選取的程式碼產生文件註解（docstring） | 選取函式後輸入 `/doc` |
| `/optimize` | Chat | 分析選取程式碼的效能並提出優化建議 | 選取迴圈或演算法後輸入 `/optimize` |
| `/new` | Chat / Agent | 根據描述建立新的專案結構或檔案 | `/new create a React todo app` |
| `/newNotebook` | Chat | 建立新的 Jupyter Notebook | `/newNotebook for data analysis` |
| `/clear` | Chat | 清除目前的對話紀錄，開始新的對話 | 直接輸入 `/clear` |
| `/help` | Chat | 顯示 Copilot Chat 的使用說明與可用指令 | 直接輸入 `/help` |
| `/setupTests` | Chat | 協助設定測試框架與相關設定檔 | `/setupTests with Vitest` |
| `/init` | Chat | 掃描工作區並自動產生 Copilot 專案規範檔（詳見下方） | 直接輸入 `/init` |
| `/plan` | Agent | 針對目前任務產生執行計畫，讓你確認後再執行 | 直接輸入 `/plan` |
| `/compact` | Agent | 壓縮目前對話紀錄，保留重點減少 token 用量 | 直接輸入 `/compact` |
| `/skills` | Agent | 列出目前可用的 skills（擴充知識模組） | 直接輸入 `/skills` |
| `/find-skills` | Agent | 搜尋並安裝新的 skill | 直接輸入 `/find-skills` |
| `/prompts` | Agent | 列出並管理可用的 prompt 檔案（自訂 slash command）| 直接輸入 `/prompts` |
| `/tools` | Agent | 列出 Agent 目前可使用的工具（tools） | 直接輸入 `/tools` |
| `/plugins` | Agent | 列出已安裝的 plugin（擴充功能） | 直接輸入 `/plugins` |
| `/instructions` | Agent | 查看或管理目前生效的 instruction 設定檔 | 直接輸入 `/instructions` |
| `/autoApprove` | Agent | 開啟自動核准模式，Agent 執行操作時不再詢問確認 | 直接輸入 `/autoApprove` |
| `/autopilot` | Agent | 進入自動駕駛模式，Agent 自主連續執行多步驟任務 | 直接輸入 `/autopilot` |
| `/exitAutopilot` | Agent | 離開自動駕駛模式，恢復手動確認流程 | 直接輸入 `/exitAutopilot` |

### `/init` 產出的檔案

| 產出檔案 | 路徑 | 說明 |
|---------|------|------|
| `copilot-instructions.md` | `.github/copilot-instructions.md` | 專案層級的 Copilot 自訂指令，定義程式語言、框架偏好、命名規範、程式碼風格等。所有對話都會自動套用 |
| `AGENTS.md` | 專案根目錄 `AGENTS.md` | 定義 Agent 模式的行為準則，包含可使用的工具、禁止操作、測試與建置指令、目錄結構說明等，讓 Agent 更安全精準地操作工作區 |

> **運作方式**：`/init` 會分析工作區的語言、套件管理工具、框架、資料夾結構後，依據偵測結果自動生成上述檔案的初始內容，之後可手動調整細節。

## Chat Participants（`@` 參與者）

### 核心內建 Chat Participants

| 參與者 | 功能說明 | 使用範例 |
|--------|---------|---------|
| `@github` | 整合 GitHub 平台數據，查詢 Issues、PRs、Discussions | `@github 搜尋 react hooks 相關 issue` |
| `@vscode` | 專精於 VS Code 命令、設置與編輯器功能 | `@vscode 如何設定 format on save` |
| `@workspace` | 理解整個專案結構、檔案關聯與設計模式（VS Code 內建） | `@workspace 這個專案的架構是什麼？` |
| `@terminal` | 建議終端指令並排查執行錯誤（VS Code 內建） | `@terminal 這個錯誤怎麼解決？` |

### 精選第三方與微軟官方 Copilot Extensions

| 參與者 | 提供者 | 功能說明 |
|--------|--------|---------|
| `@azure` | Microsoft | Azure 資源管理、部署、雲端架構建議與日誌分析 |
| `@mssql` | Microsoft | 具備 Schema 感知，協助撰寫 SQL 查詢、解釋表關聯、優化索引與資料庫架構設計 |
| `@docker` | Docker | 協助撰寫 Dockerfile、優化映像檔、分析安全漏洞 |
| `@mermaid-chart` | Mermaid Chart | 將程式碼邏輯快速轉換為 Mermaid 圖表 |

> **使用提示**：若輸入 `@` 後未出現上述 ID，請先至 VS Code Extensions 面板安裝對應套件（如 SQL Server (mssql)），並確保已登入 GitHub 帳號。部分功能可能需開啟 VS Code 的 Copilot Chat 預覽權限。
## Agent 模式

Chat 面板右上角切換為 **Agent** 模式，Copilot 可自動存取工作區、終端機、VS Code 狀態等上下文，無需手動指定參與者。

| 功能 | 作法 |
|------|------|
| 分析整個工作區的程式碼 | 切換 Agent 模式 → 直接描述問題 |
| 修正工作區範圍的問題 | 切換 Agent 模式 → 描述要修正的內容 |
| 說明終端機錯誤 | 切換 Agent 模式 → 貼上錯誤訊息 |
| 操作 VS Code 功能 | 切換 Agent 模式 → 描述操作需求 |
| 建立新專案 | 切換 Agent 模式 → `/new <描述>` |

> Agent 模式專用指令請參考上方「Slash Commands 完整清單」，適用範圍標示為 **Agent** 的項目。

## `#` Context Variables（上下文變數）

在 Chat 輸入框中輸入 `#` 可選擇要附加給 Copilot 的上下文來源。

| 語法 | 功能說明 | 使用情境 |
|------|----------|----------|
| `#selection` | 目前編輯器中選取的程式碼片段 | 針對特定選取區塊提問 |
| `#file` | 引用工作區中特定檔案的完整內容 | `#file:src/auth.ts 這裡有安全問題嗎？` |
| `#folder` | 引用整個資料夾的內容 | `#folder:src/components 說明這些元件` |
| `#editor` | 目前作用中編輯器視窗的全部內容 | 針對整個開啟檔案提問 |
| `#codebase` | 對整個工作區進行語義搜索（Agent 模式自動使用）| 架構問題、跨檔案查詢 |
| `#git` | 目前分支、暫存變更（staged changes）、diff 等 Git 狀態 | 詢問目前改了哪些東西 |
| `#terminal` | 終端機的目前狀態與輸出 | 詢問終端機顯示的內容 |
| `#terminalLastCommand` | 最後執行的終端指令及其完整輸出 | 排查指令失敗的原因 |
| `#terminalSelection` | 終端機中目前選取的文字 | 針對特定輸出片段提問 |
| `#problems` | VS Code「問題」面板中的錯誤與警告清單 | 請 Copilot 協助修正所有錯誤 |

> **提示**：多個 `#` 可以組合使用，例如 `#file:utils.ts #problems 幫我修正這個檔案的所有錯誤`

## 常用情境組合

| 情境 | 建議作法 |
|------|---------|
| 看不懂別人寫的程式碼 | 選取程式碼 → `/explain` |
| 程式跑出錯誤不知道怎麼改 | 選取錯誤區塊 → `/fix` |
| 想補上 JSDoc / docstring | 選取函式 → `/doc` |
| 想為某功能補測試 | 選取功能程式碼 → `/tests` |
| 想從零建立新專案 | Chat 面板 → `/new <描述>` |
| 想分析整個專案結構 | Agent 模式 → 直接詢問 |
| 想知道終端機錯誤原因 | Agent 模式 → 貼上錯誤訊息 |
| 想搜尋 GitHub issue | `@github` → 輸入關鍵字 |

## 注意事項

- **選取範圍**：`/explain`、`/fix`、`/doc`、`/tests` 需先選取程式碼，否則以整個檔案為上下文
- **追加說明**：指令後可加自然語言，例如 `/fix the null check`、`/tests with edge cases`
- **語言支援**：支援 TypeScript、Python、Java、C#、Go 等主流語言
- **快捷鍵**：
  - macOS：`Cmd+I`（行內聊天）、`Cmd+Shift+I`（Chat 側邊欄）
  - Windows/Linux：`Ctrl+I`（行內聊天）、`Ctrl+Shift+I`（Chat 側邊欄）

