# 根據 GitHub Issue 實作功能

將 GitHub issue 交給 GitHub Copilot CLI，然後引導對話朝實作該功能的方向前進。

GitHub Copilot CLI 可以讀取 GitHub issue、提出實作計畫，並起草符合需求的程式碼變更。由於這個流程是以對話方式進行，因此你可以修正錯誤假設、指出相關檔案，並在 GitHub Copilot CLI 執行過程中逐步調整處理方式。

## 範例情境

假設你在一個平台團隊工作，該團隊負責維護一套供客戶訂閱使用的內部 Node.js 計費 API。產品經理建立了一個 issue，要求新增 `GET /subscriptions/{id}/plan` 端點，回傳指定訂閱所附加的方案資料，並一併更新單元測試與 OpenAPI 規格。此 issue 包含所需的回應結構、訂閱不存在或已取消時的錯誤情境，以及可作為參考模式的既有 `/subscriptions/{id}` 端點連結。你可以把這個 issue 交給 GitHub Copilot CLI，讓它建立 route、controller 與測試骨架，然後開啟 pull request。

## 範例工作流程

GitHub Copilot CLI 可以直接讀取 GitHub issue、規劃工作、撰寫程式碼、執行測試，並開啟 pull request。

### 將 issue 納入上下文

從儲存庫根目錄開始，並以 URL 或 `owner/repo#number` 參照 issue。
GitHub Copilot CLI 會使用 GitHub MCP server 取得 issue 內文、留言與關聯項目，並在後續整個工作階段中保留這些上下文。

```text copy
Read octo-org/billing-api#482 and any issues or PRs it links to. 
Summarize what needs to be implemented before we plan the work.
```

### 起草實作計畫 `/plan`

切換到規劃模式，讓 GitHub Copilot CLI 在實際修改任何檔案前，先思考需要變更的內容。

```text copy
/plan Implement the subscription lookup endpoint described in the issue. 
Follow the same conventions as the existing GET /subscriptions/{id} endpoint.
```

> [!NOTE]
> 以下回應僅為範例。Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

GitHub Copilot CLI 會回傳類似以下的計畫：

```text
1. Add a `getPlanForSubscription` method in `src/services/subscriptionService.ts` that reuses the existing billing client, throws `NotFoundError` when the subscription or plan does not exist, and throws `CancelledSubscriptionError` when the subscription has been cancelled.
1. Add a `GET /subscriptions/:id/plan` route in `src/routes/subscriptions.ts`, mirroring the error handling in the sibling `GET /subscriptions/:id` route and mapping `CancelledSubscriptionError` to a `410` response.
1. Update `openapi/subscriptions.yaml` with the new path, response schema, and `404` and `410` responses.
1. Add unit tests in `test/services/subscriptionService.test.ts` and `test/routes/subscriptions.test.ts` covering the success case, missing subscription, cancelled subscription, and missing plan.
1. Run the test suite and update the changelog entry.
```

檢查這份計畫，對任何看起來不對的地方提出修正意見，並在核准前要求 GitHub Copilot CLI 更新內容。例如，你可能會回覆 `Use the existing error classes in src/errors—NotFoundError for missing subscriptions or plans and CancelledSubscriptionError for cancelled subscriptions rather than introducing new ones`，要求它調整相關步驟。

### 開始實作，並在需要時引導調整

核准計畫後開始撰寫程式碼。
GitHub Copilot CLI 會逐步執行，並在套用每項變更前先顯示內容。如果它走錯方向，你可以中斷並重新導正。

例如，假設 GitHub Copilot CLI 在 `getPlanForSubscription` 方法中新增了一個新的資料庫查詢，而不是重用你們團隊標準採用的計費 client。你可以讓它停下來並改變方向：

```text copy
Don't add a new query here. The billing client in 
src/clients/billingClient.ts already exposes a getPlan method. 
Use that and update the service to handle its NotFound response.
```

GitHub Copilot CLI 會修改程式碼，並繼續執行剩餘的計畫步驟。

### 產生並執行單元測試

當 GitHub Copilot CLI 進入測試步驟時，它會根據既有測試檔案中的模式，產生對應的測試骨架。針對這個方案端點，它可能會加入以下情境：

* 回傳有效訂閱所對應的方案記錄。
* 當訂閱不存在時回傳 `404`。
* 當訂閱已取消時回傳 `410`。
* 當訂閱未附加方案時回傳 `404`。

寫完測試後，GitHub Copilot CLI 會在終端執行測試，讓你能立即看到結果。

```text copy
Run the test suite for the new endpoint and fix any failures.
```

如果測試失敗，GitHub Copilot CLI 會讀取失敗輸出、更新實作，然後重新執行，直到測試套件全部通過。請檢查每一項修正，確認它處理的是根本原因，而不是只是掩蓋問題。

### 使用 `/diff` 檢視變更

使用 `/diff` 查看整個工作階段中所有變更的摘要視圖。

```text copy
/diff
```

如果發現錯誤，請在提交前要求 GitHub Copilot CLI 修正。例如，你可以回覆 `Revert the formatting changes in src/routes/subscriptions.ts to only keep the new route handler`，把差異範圍限制在預期的修改。

### 開啟 pull request

完成實作、測試與檢查後，要求 GitHub Copilot CLI 開啟 pull request。它會使用 GitHub MCP server 推送分支並建立 pull request。

```text copy
Commit the changes on a new branch, push it, and open a pull request 
against main. Link it to octo-org/billing-api#482 and summarize the 
implementation, the tests added, and any follow-up work.
```

GitHub Copilot CLI 會回傳 pull request 的 URL，讓你可以從該連結繼續後續流程。
