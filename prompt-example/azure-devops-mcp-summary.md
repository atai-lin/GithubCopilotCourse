# Azure DevOps MCP 工具整理

專案：
- GitHub: https://github.com/microsoft/azure-devops-mcp
- Remote MCP 文件: https://learn.microsoft.com/en-us/azure/devops/mcp-server/remote-mcp-server?view=azure-devops
- Toolset 清單: https://github.com/microsoft/azure-devops-mcp/blob/main/docs/TOOLSET.md
- Getting Started: https://github.com/microsoft/azure-devops-mcp/blob/main/docs/GETTINGSTARTED.md

## 這是什麼

`azure-devops-mcp` 是 Microsoft 提供的 Azure DevOps MCP Server，讓支援 MCP 的 AI agent 可以直接讀取或操作 Azure DevOps 內容，例如：

- Projects
- Teams
- Work Items
- Repositories
- Pull Requests
- Pipelines / Builds
- Wiki
- Test Plans
- Advanced Security

安裝後，AI agent 可以直接透過自然語言去查詢與執行 Azure DevOps 相關工作。

## 官方建議

官方目前建議優先使用 `Remote MCP Server`。

- `Remote MCP Server`：官方推薦，未來主要更新方向在這邊
- `Local MCP Server`：仍可使用，適合明確需要本機 `stdio` MCP 的情境

README 明確指出 Azure DevOps Remote MCP Server 已經公開預覽，並建議使用者逐步移轉到 remote 版本。

## 安裝後可以做什麼

整體來說，這個 MCP 可分成幾個主要能力面向：

- 組織與專案資訊查詢
- 工作規劃與 Sprint 管理
- Work Item 查詢與更新
- Repo / Branch / PR 操作
- Pipelines / Builds / Logs / Artifacts
- Wiki 查詢與編修
- Test Plan / Test Case 管理
- Security Alert 查詢
- Enterprise Live Migration 預覽能力

---

## 1. Core

主要是組織與專案層級的基本查詢。

可用能力：

- 列出目前帳號可存取的 Azure DevOps organizations
- 列出 organization 內的 projects
- 列出某個 project 底下的 teams
- 查詢 identity IDs

典型用法：

- `列出我的 ADO organizations`
- `列出 Contoso organization 的 projects`
- `列出 Contoso 專案有哪些 teams`

---

## 2. Work / Iteration / Team Settings

這一塊主要是 Sprint、Iteration、Team 設定與 Capacity 管理。

可用能力：

- 列出 project 的所有 iterations
- 列出 team 被指派的 iterations
- 讀取 team settings
- 讀取 team capacity
- 讀取某個 iteration 下所有 team 的 capacity
- 建立 iterations
- 指派 iterations 給 team
- 更新 team member 在 iteration 的 capacity

典型用法：

- `列出這個 project 的所有 sprint`
- `查某個 team 目前使用哪些 iterations`
- `查目前 sprint 的 capacity`

---

## 3. Work Items

這是最核心的一塊之一，涵蓋 work item 的查詢、建立、更新、連結、評論與查詢執行。

可用能力：

- 依 ID 讀取單一 work item
- 依多個 IDs 批次抓取 work items
- 建立 work item
- 更新 work item 欄位
- 批次更新多筆 work items
- 在 parent work item 下建立 child work items
- 建立 work item 之間的 link
- 移除 work item link
- 將 work item 連結到 commit、build、pull request 等 artifact
- 將 work item 連到 PR
- 列出 work item comments
- 新增 comment
- 更新 comment
- 查看 work item revision 歷史
- 取得 work item type 資訊
- 列出與目前使用者相關的 work items
- 取得某個 iteration 的 work items
- 列出 backlog
- 列出 backlog 內的 work items
- 取得 saved query
- 執行 saved query
- 執行 WIQL 查詢
- 搜尋 work items
- 下載 work item attachment

典型用法：

- `查詢 #12345 的 work item 詳細資料`
- `列出目前 sprint 的 work items`
- `幫我建立一張 Bug work item`
- `把這張 work item 指到某個 PR`
- `查詢我目前被指派的工作`

---

## 4. Repositories / Branches / Pull Requests

這一塊包含 Azure Repos 常用的程式碼協作流程。

可用能力：

- 列出 project 內所有 repos
- 依名稱或 ID 查 repo 詳細資料
- 列出 repo branches
- 列出目前使用者建立的 branches
- 查指定 branch 詳細資訊
- 從某個 source branch 建立新 branch
- 搜尋 commits
- 列出 PRs
- 用 commit 反查 PRs
- 查單一 PR 詳細資料
- 查 PR 的檔案差異與變更內容
- 建立 PR
- 更新 PR 屬性
- 新增或移除 reviewer
- 對 PR 投票
- 列出 PR discussion threads
- 列出某 thread 的 comments
- 建立新的 PR thread
- 更新既有 PR thread
- 回覆 PR comment
- 列出 repo 某個目錄下的檔案與資料夾
- 讀取指定版本的檔案內容
- 進行 code search

典型用法：

- `列出 Contoso 專案所有 repos`
- `列出某個 repo 的最近 PR`
- `查 PR 123 的 diff`
- `幫我建立一個 PR 並加 reviewer`
- `搜尋 repo 中出現 ConnectionString 的程式碼`

---

## 5. Pipelines / Builds / Logs / Artifacts

這一塊對 CI/CD 很有用，適合讓 agent 幫你查 build 狀態與偵錯。

可用能力：

- 建立新的 pipeline
- 列出 builds
- 查 build 狀態
- 取得 build 完整 logs
- 取得特定 log ID 的內容
- 查 build 關聯的 commits / changes
- 列出 build definitions / pipeline definitions
- 查 pipeline definition revision 歷史
- 觸發 pipeline run
- 取得單一 pipeline run
- 列出 pipeline runs
- 更新 build stage，例如 cancel、retry、run
- 列出 build artifacts
- 下載指定 artifact

典型用法：

- `列出最近失敗的 builds`
- `抓出這次 build 的 log`
- `這個 build 失敗原因是什麼`
- `幫我重新跑 pipeline`
- `下載這次 build 的 artifact`

---

## 6. Wiki

可把 Azure DevOps Wiki 當成知識庫，由 agent 協助查詢與更新。

可用能力：

- 列出 project 或 organization 內的 wikis
- 查某個 wiki 的詳細資訊
- 列出 wiki pages
- 取得 wiki page metadata
- 取得 wiki page content
- 建立或更新 wiki page
- 依關鍵字搜尋 wiki

典型用法：

- `列出這個 project 的所有 wiki`
- `讀取 /Architecture/Overview`
- `建立一頁新的 onboarding 文件`
- `搜尋 wiki 裡的 authentication 文件`

---

## 7. Test Plans / Test Suites / Test Cases

這一塊適合測試管理與驗證流程。

可用能力：

- 列出 test plans
- 建立 test plan
- 列出 test suites
- 建立 test suite
- 將 test cases 加入 suite
- 列出 suite 裡的 test cases
- 建立 test case work item
- 更新 test case steps
- 取得某個 build 的 test results

典型用法：

- `列出目前專案的 test plans`
- `在某個 test plan 下建立 suite`
- `新增一筆 test case`
- `查某次 build 的測試結果`

---

## 8. Advanced Security

這一塊是安全面查詢。

可用能力：

- 取得 repository 的 Advanced Security alerts
- 取得指定 alert 詳細資訊

典型用法：

- `列出 repo 目前的 security alerts`
- `查 alert 123 的詳細內容`

---

## 9. Enterprise Live Migration（Preview）

這是預覽功能，預設不會開啟。

可用能力：

- 列出 migrations
- 查 migration 狀態
- 取得 cutover review
- 取得 GitHub App device flow config
- 列出 pipelines 與 rewiring 狀態
- 建立 migration
- 暫停 migration
- 恢復 migration
- 設定 cutover 日期
- 取消 cutover
- 核准 cutover
- 放棄 migration
- 提交 pipelines rewiring
- 更新 pipelines rewiring 設定
- 刪除 terminal migration 的 pipeline clones

如果要啟用 remote 的 ELM toolset，需要額外設定：

```json
{
  "servers": {
    "ado-remote-mcp": {
      "url": "https://mcp.dev.azure.com/{organization}",
      "type": "http",
      "headers": {
        "X-MCP-Toolsets": "elm"
      }
    }
  },
  "inputs": []
}
```

---

## Remote 與 Local 的使用差異

### Remote MCP Server

官方推薦的基本設定：

```json
{
  "servers": {
    "ado-remote-mcp": {
      "url": "https://mcp.dev.azure.com/{organization}",
      "type": "http"
    }
  },
  "inputs": []
}
```

Remote 版還支援額外 header 控制：

- `X-MCP-Toolsets`：只載入指定工具集合
- `X-MCP-Tools`：只載入指定工具
- `X-MCP-Readonly`：唯讀模式
- `X-MCP-Insiders`：搶先使用新工具或新版本行為

例如只啟用部分 toolset 並且唯讀：

```json
{
  "servers": {
    "ado-remote-mcp": {
      "url": "https://mcp.dev.azure.com/{organization}",
      "type": "http",
      "headers": {
        "X-MCP-Toolsets": "repos,wiki,wit",
        "X-MCP-Readonly": "true"
      }
    }
  },
  "inputs": []
}
```

### Local MCP Server

本機 `stdio` 版範例：

```json
{
  "inputs": [
    {
      "id": "ado_org",
      "type": "promptString",
      "description": "Azure DevOps organization name  (e.g. 'contoso')"
    }
  ],
  "servers": {
    "ado": {
      "type": "stdio",
      "command": "npx",
      "args": ["-y", "@azure-devops/mcp", "${input:ado_org}"]
    }
  }
}
```

如果想使用 nightly：

```json
{
  "inputs": [
    {
      "id": "ado_org",
      "type": "promptString",
      "description": "Azure DevOps organization name  (e.g. 'contoso')"
    }
  ],
  "servers": {
    "ado": {
      "type": "stdio",
      "command": "npx",
      "args": ["-y", "@azure-devops/mcp@next", "${input:ado_org}"]
    }
  }
}
```

---

## Local 版的 Domains

因為 Azure DevOps 工具面很大，local 版支援只載入特定 domain，避免一次載太多工具。

可用 domains：

- `core`
- `work`
- `work-items`
- `search`
- `test-plans`
- `repositories`
- `wiki`
- `pipelines`
- `advanced-security`

範例：

```json
{
  "inputs": [
    {
      "id": "ado_org",
      "type": "promptString",
      "description": "Azure DevOps organization name  (e.g. 'contoso')"
    }
  ],
  "servers": {
    "ado_with_filtered_domains": {
      "type": "stdio",
      "command": "npx",
      "args": ["-y", "@azure-devops/mcp", "${input:ado_org}", "-d", "core", "work", "work-items"]
    }
  }
}
```

官方建議至少啟用 `core`，這樣 agent 才能先取得 project 層級資訊。

---

## 常見使用情境

### 專案與規劃

- 列出 projects、teams、iterations
- 查 team settings 與 sprint capacity
- 查我的 work items 與 backlog items

### 開發與程式碼審查

- 列 repos、branches、commits
- 查 PR 狀態、diff、review comments
- 建立 PR、更新 reviewer、投票

### CI/CD 與偵錯

- 查 build 失敗原因
- 抓 build logs
- 查 pipeline runs
- 重新觸發 pipeline
- 下載 artifacts

### 文件管理

- 搜尋 wiki
- 讀取 wiki page
- 建立或更新 wiki 文件

### 測試管理

- 列 test plans / suites / cases
- 新增 test cases
- 查 build test results

### 安全與治理

- 查 security alerts
- 查 migration 狀態

---

## 實際可下的 Prompt 範例

- `List ADO projects`
- `List ADO Builds for 'Contoso'`
- `List ADO Repos for 'Contoso'`
- `List test plans for 'Contoso'`
- `List teams for project 'Contoso'`
- `List iterations for project 'Contoso'`
- `List my work items for project 'Contoso'`
- `List work items in current iteration for 'Contoso' project and 'Contoso Team'`
- `List all wikis in the 'Contoso' project`
- `Create a wiki page '/Architecture/Overview' with content about system design`
- `Update the wiki page '/Getting Started' with new onboarding instructions`
- `Get the content of the wiki page '/API/Authentication' from the Documentation wiki`

---

## 實務結論

如果你的目的是讓 AI agent 直接協助處理 Azure DevOps 日常工作，這個 MCP 已經可以覆蓋大多數常見流程：

- 查詢 Azure DevOps 專案與團隊資訊
- 管理與追蹤 Work Items
- 操作 Repo、Branch、PR
- 查詢與控制 Pipelines / Builds
- 管理 Wiki 文件
- 管理 Test Plans 與 Test Cases
- 查詢 Security Alerts

最值得注意的點有兩個：

- 官方目前優先推薦 `Remote MCP Server`
- 工具很多，建議依情境限制載入的 toolset 或 domain，避免模型上下文混亂

## 備註

Remote 文件也特別註明：可用工具清單可能不一定完全反映最新更新，因此正式使用前，仍建議以官方最新文件或實際 MCP tool discovery 結果為準。
