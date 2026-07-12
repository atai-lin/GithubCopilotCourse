# Azure DevOps MCP 工具整理

## 這是什麼

`azure-devops-mcp` 是 Microsoft 提供的 Azure DevOps MCP Server，讓支援 MCP 的 AI agent 可以直接讀取或操作 Azure DevOps 內容，例如：


安裝後，AI agent 可以直接透過自然語言去查詢與執行 Azure DevOps 相關工作。


官方目前建議優先使用 `Remote MCP Server`。

---

## Azure DevOps MCP Tools 逐一說明

以下是 Azure DevOps MCP toolset 的完整用途總表，依 domain 分類整理。

### 1. Advanced Security

- `mcp_ado_advsec_get_alerts`：查詢指定 repo 的安全性警示清單，可依嚴重度、狀態、規則、分支等條件過濾。
- `mcp_ado_advsec_get_alert_details`：取得單一安全性警示的詳細內容。

### 2. Core

- `mcp_ado_core_list_projects`：列出組織內可存取的專案。
- `mcp_ado_core_list_project_teams`：列出指定專案中的 teams。
- `mcp_ado_core_get_identity_ids`：依搜尋條件查詢 Azure DevOps identity ID。

### 3. Pipelines

- `mcp_ado_pipelines_create_pipeline`：用 YAML 設定建立新的 pipeline definition。
- `mcp_ado_pipelines_get_builds`：查詢 builds 清單，可搭配分支、狀態、結果等條件。
- `mcp_ado_pipelines_get_build_status`：查看單一 build 的狀態。
- `mcp_ado_pipelines_get_build_log`：取得 build 的完整 log。
- `mcp_ado_pipelines_get_build_log_by_id`：依 log ID 讀取指定 log 內容。
- `mcp_ado_pipelines_get_build_changes`：查看某次 build 對應的 commits / changes。
- `mcp_ado_pipelines_get_build_definitions`：列出專案中的 build/pipeline definitions。
- `mcp_ado_pipelines_get_build_definition_revisions`：查看 build definition 的 revision 歷史。
- `mcp_ado_pipelines_run_pipeline`：觸發 pipeline run。
- `mcp_ado_pipelines_get_run`：讀取某次 pipeline run 的詳細資訊。
- `mcp_ado_pipelines_list_runs`：列出某個 pipeline 的最近 runs。
- `mcp_ado_pipelines_update_build_stage`：更新 build stage 狀態，例如 cancel、retry、run。
- `mcp_ado_pipelines_list_artifacts`：列出 build 產出的 artifacts。
- `mcp_ado_pipelines_download_artifact`：下載指定 artifact 到本機。

### 4. Repositories

- `mcp_ado_repo_list_repos_by_project`：列出專案底下所有 repositories。
- `mcp_ado_repo_get_repo_by_name_or_id`：依名稱或 ID 取得 repository 資訊。
- `mcp_ado_repo_list_branches_by_repo`：列出 repository 的 branches。
- `mcp_ado_repo_list_my_branches_by_repo`：列出目前使用者建立的 branches。
- `mcp_ado_repo_get_branch_by_name`：取得指定 branch 的詳細資料。
- `mcp_ado_repo_create_branch`：從來源 branch 建立新 branch。
- `mcp_ado_repo_search_commits`：搜尋 commits，可依作者、日期、分支、repo 等條件篩選。
- `mcp_ado_repo_list_pull_requests_by_repo_or_project`：列出指定 repo 或專案中的 PR。
- `mcp_ado_repo_list_pull_requests_by_commits`：依 commit 找出包含它的 PR。
- `mcp_ado_repo_get_pull_request_by_id`：取得單一 PR 詳細資料。
- `mcp_ado_repo_get_pull_request_changes`：取得 PR 的 diff 與逐行變更內容。
- `mcp_ado_repo_create_pull_request`：建立新的 PR。
- `mcp_ado_repo_update_pull_request`：更新 PR 設定，例如標題、描述、merge 策略、狀態。
- `mcp_ado_repo_update_pull_request_reviewers`：新增或移除 PR reviewers。
- `mcp_ado_repo_vote_pull_request`：對 PR 投票 / 表達審查意見。
- `mcp_ado_repo_list_pull_request_threads`：列出 PR 的留言 threads。
- `mcp_ado_repo_list_pull_request_thread_comments`：列出 thread 裡的 comments。
- `mcp_ado_repo_create_pull_request_thread`：在 PR 上建立新的 comment thread。
- `mcp_ado_repo_update_pull_request_thread`：更新既有 PR thread 的狀態或內容。
- `mcp_ado_repo_reply_to_comment`：回覆某一則 PR comment。
- `mcp_ado_repo_list_directory`：列出 repo 某目錄下的檔案與資料夾。
- `mcp_ado_repo_get_file_content`：讀取指定版本的檔案內容。

### 5. Search

- `mcp_ado_search_code`：跨 repositories 搜尋程式碼。
- `mcp_ado_search_wiki`：搜尋 wiki 頁面內容。
- `mcp_ado_search_workitem`：搜尋 work item，支援文字與欄位條件。

### 6. Test Plans

- `mcp_ado_testplan_list_test_plans`：列出專案中的 test plans。
- `mcp_ado_testplan_create_test_plan`：建立 test plan。
- `mcp_ado_testplan_list_test_suites`：列出 test plan 中的 test suites。
- `mcp_ado_testplan_create_test_suite`：建立 test suite。
- `mcp_ado_testplan_add_test_cases_to_suite`：把 test case 加入 suite。
- `mcp_ado_testplan_list_test_cases`：列出 suite 中的 test cases。
- `mcp_ado_testplan_create_test_case`：建立 test case work item。
- `mcp_ado_testplan_update_test_case_steps`：更新 test case 的步驟內容。
- `mcp_ado_testplan_show_test_results_from_build_id`：依 build ID 取得測試結果。

### 7. Wiki

- `mcp_ado_wiki_list_wikis`：列出 organization 或 project 的 wikis。
- `mcp_ado_wiki_get_wiki`：取得 wiki 詳細資訊。
- `mcp_ado_wiki_list_pages`：列出 wiki 的 pages。
- `mcp_ado_wiki_get_page`：取得 page metadata，不含內容。
- `mcp_ado_wiki_get_page_content`：讀取 wiki page 內容。
- `mcp_ado_wiki_create_or_update_page`：建立或更新 wiki 頁面。

### 8. Work Items

- `mcp_ado_wit_get_work_item`：依 ID 讀取單一 work item。
- `mcp_ado_wit_get_work_items_batch_by_ids`：批次取得多筆 work items。
- `mcp_ado_wit_create_work_item`：建立新的 work item。
- `mcp_ado_wit_update_work_item`：更新單一 work item 欄位。
- `mcp_ado_wit_update_work_items_batch`：批次更新多筆 work items。
- `mcp_ado_wit_add_child_work_items`：一次建立 parent 底下的一批 child work items。
- `mcp_ado_wit_work_items_link`：批次建立 work item 之間的關聯。
- `mcp_ado_wit_work_item_unlink`：移除 work item 的關聯。
- `mcp_ado_wit_add_artifact_link`：把 commit、build、branch、PR 等 artifact 掛到 work item。
- `mcp_ado_wit_link_work_item_to_pull_request`：把 work item 連到 PR。
- `mcp_ado_wit_list_work_item_comments`：列出 work item 的留言。
- `mcp_ado_wit_add_work_item_comment`：新增 work item comment。
- `mcp_ado_wit_update_work_item_comment`：更新既有 comment。
- `mcp_ado_wit_list_work_item_revisions`：查看 work item 的 revision 歷史。
- `mcp_ado_wit_get_work_item_type`：查詢 work item type 定義。
- `mcp_ado_wit_my_work_items`：列出與目前使用者相關的 work items。
- `mcp_ado_wit_get_work_items_for_iteration`：列出指定 iteration 的 work items。
- `mcp_ado_wit_list_backlogs`：列出 team 的 backlogs。
- `mcp_ado_wit_list_backlog_work_items`：列出 backlog 中的 work items。
- `mcp_ado_wit_get_query`：讀取儲存的 work item query。
- `mcp_ado_wit_get_query_results_by_id`：執行儲存 query 並取得結果。
- `mcp_ado_wit_query_by_wiql`：直接執行 WIQL 查詢。
- `mcp_ado_wit_get_work_item_attachment`：下載 work item 附件，可存本機或回傳 base64。

### 9. Work

- `mcp_ado_work_list_iterations`：列出專案中的所有 iterations。
- `mcp_ado_work_create_iterations`：建立新的 iterations。
- `mcp_ado_work_list_team_iterations`：列出某 team 已指派的 iterations。
- `mcp_ado_work_assign_iterations`：把 iterations 指派給 team。
- `mcp_ado_work_get_iteration_capacities`：查詢 iteration 內各 team 的 capacity。
- `mcp_ado_work_get_team_capacity`：查詢某 team 在特定 iteration 的 capacity。
- `mcp_ado_work_update_team_capacity`：更新 team member 在 iteration 的 capacity。
- `mcp_ado_work_get_team_settings`：讀取 team 的預設 iteration、backlog iteration 與 area path。

### 10. 最常用的實務搭配

- 專案與團隊：`mcp_ado_core_list_projects`、`mcp_ado_core_list_project_teams`、`mcp_ado_work_list_iterations`
- 工作項目：`mcp_ado_wit_my_work_items`、`mcp_ado_wit_query_by_wiql`、`mcp_ado_wit_update_work_item`
- 開發流程：`mcp_ado_repo_get_pull_request_by_id`、`mcp_ado_repo_get_pull_request_changes`、`mcp_ado_repo_vote_pull_request`
- CI/CD：`mcp_ado_pipelines_get_builds`、`mcp_ado_pipelines_get_build_log`、`mcp_ado_pipelines_run_pipeline`
- 測試：`mcp_ado_testplan_create_test_case`、`mcp_ado_testplan_add_test_cases_to_suite`、`mcp_ado_testplan_show_test_results_from_build_id`

這份總表的用途是幫你快速對照「工具名稱」和「實際用途」。如果你要，我也可以下一步再幫你補成一份「按情境分類的速查表」，例如：查詢類、編輯類、PR 類、CI/CD 類、測試類。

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
      "url": "https://mcp.dev.azure.com/atailinwork",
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
      "url": "https://mcp.dev.azure.com/atailinwork",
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
      "url": "https://mcp.dev.azure.com/atailinwork",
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

---

## 本次實測：如何正確啟動 Azure DevOps（可重現流程）

以下是這次在本機實際排錯後，能穩定運作的啟動流程。

### A. 先完成 Azure CLI 登入（必要）

1. 執行 `az login`
2. 如果出現 subscription 選單，直接按 Enter 採用預設值，讓登入流程完整結束
3. 執行 `az account show --output table` 確認已登入

注意：

- 若卡在互動式 subscription 選單，後續 ADO 指令常會表面成功但沒有資料
- 這次實測有遇到 `Invalid selection`，按 Enter 完成選擇後即可恢復正常

### B. 完成 Azure DevOps PAT 登入（必要）

1. 執行 `az devops login`
2. 於終端貼上 PAT（Personal Access Token）

說明：

- `az login` 是 Azure 帳號層
- `az devops login` 是 Azure DevOps API 權限層
- 兩者都要完成，ADO CLI 查詢才會穩定

### C. 先用 CLI 驗證連線，再用 MCP

建議先跑一個最小驗證：

1. `az devops project list --org https://dev.azure.com/atailinwork --output table`

若可列出 `Demo`、`DemoPractice`，表示 ADO 組織權限已可用。

接著再查工作項目，例如：

1. `az boards query --org https://dev.azure.com/atailinwork --project Demo --wiql "Select [System.Id] From WorkItems Where [System.TeamProject] = 'Demo'" --output json`

### D. MCP 設定重點（Remote）

本 workspace 的 `.vscode/mcp.json` 使用：

- `ado-remote-mcp`
- `url`: `https://mcp.dev.azure.com/atailinwork`

這個設定本身是正確的；若仍看到 `VS30063: You are not authorized to access https://dev.azure.com`，代表 MCP 端授權狀態尚未就緒，優先回到 A、B、C 重新確認。

### D-1. 本 workspace 可直接使用的 MCP 設定

目前可用的 `.vscode/mcp.json`（Remote MCP）如下：

```json
{
  "servers": {
    "ado-remote-mcp": {
      "url": "https://mcp.dev.azure.com/atailinwork",
      "type": "http"
    }
  },
  "inputs": [
    {
      "id": "ado_org",
      "type": "promptString",
      "description": "Azure DevOps organization name (e.g., contoso).",
      "password": false
    },
    {
      "id": "ado_domain",
      "type": "promptString",
      "description": "Repeat to enable specific domains: core, work, work-items, search, test-plans, repositories, wiki, pipelines, advanced-security.",
      "password": false
    }
  ]
}
```

若你要限制只讀模式，可加上 headers：

```json
{
  "servers": {
    "ado-remote-mcp": {
      "url": "https://mcp.dev.azure.com/atailinwork",
      "type": "http",
      "headers": {
        "X-MCP-Readonly": "true"
      }
    }
  }
}
```

### D-2. 建議一併設定 Azure CLI 預設值（避免每次重打）

建議先設定 ADO 預設 organization 與 project：

```bash
az devops configure -d organization=https://dev.azure.com/atailinwork
az devops configure -d project=Demo
```

設定後可用下列指令確認：

```bash
az devops configure --list
```

### D-3. 一次性初始化指令（可複製）

```bash
az login
az account show --output table
az devops login
az devops configure -d organization=https://dev.azure.com/atailinwork
az devops configure -d project=Demo
az devops project list --output table
az boards query --project Demo --wiql "Select [System.Id] From WorkItems Where [System.TeamProject] = 'Demo'" --output table
```

若最後兩個指令可正常回應，代表 Azure DevOps CLI 與 MCP 所需授權大致已就緒。

### E. 常見錯誤與對應處理

- 錯誤：`VS30063: You are not authorized to access https://dev.azure.com`
  - 處理：重做 `az login` + `az devops login`，再用 `az devops project list` 驗證

- 現象：查詢指令 exit code 0，但結果空白
  - 處理：先確認是否真的有資料，再用最小 WIQL 驗證；同時檢查是否仍卡在互動式登入流程

- 現象：CLI 可查，MCP 不可查
  - 處理：多半是 MCP 連線授權上下文未刷新，先確保 CLI 完整登入，再重試 MCP 查詢

### F. 一次到位的啟動檢查清單

1. `az login` 已完成，且不是停在 subscription 選單
2. `az account show --output table` 正常
3. `az devops login` 已完成（PAT 已輸入）
4. `az devops project list --org https://dev.azure.com/atailinwork --output table` 可列專案
5. `az boards query ...` 可回傳資料
6. 再回 MCP 工具執行 ADO 查詢

依這個順序做，成功率最高，也最容易定位問題是在「Azure 帳號」、「DevOps PAT」，還是「MCP 授權上下文」。
