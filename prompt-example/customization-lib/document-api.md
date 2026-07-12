# 撰寫 API 文件

根據程式碼產生完整的 API 文件。

此 prompt file 會透過分析 API 程式碼，為 REST API endpoint 產生 OpenAPI 3.0 規格，建立標準化、可供機器讀取的文件。

## OpenAPI 規格提示

```text copy
---
agent: 'agent'
description: '為 API endpoints 產生 OpenAPI 3.0 規格'
---

## Task

分析 API endpoint 程式碼，並以 YAML 格式產生有效的 OpenAPI 3.0 規格。

## OpenAPI Structure

產生完整的 OpenAPI 規格，包含：

1. **OpenAPI Header**
   - OpenAPI 版本（3.0.3）
   - API 資訊（title、description、version）
   - Server 設定

2. **Path Definitions**
   - HTTP method 與 path
   - Operation 摘要與說明
   - 用於分類的 tags

3. **Parameters Schema**
   - 具型別驗證的 path parameters
   - 含限制條件與預設值的 query parameters
   - 使用正確 JSON Schema 的 request body schema
   - 必填與選填參數區分

4. **Response Schemas**
   - 成功回應（200、201 等）及其 schema 定義
   - 錯誤回應（400、401、404、500）及其 error schema
   - Content-Type 規格
   - 貼近真實的 example values

5. **Components Section**
   - 可重複使用的 request/response model schemas
   - Security schemes（Bearer token、API key 等）
   - 通用 parameter 定義

## Requirements

- 產生可通過驗證的 OpenAPI 3.0.3 YAML
- 所有資料模型都使用正確的 JSON Schema
- 提供貼近真實的 example values，而非 placeholder
- 定義可重用 components，避免重複
- 加入適當的資料驗證（必填欄位、格式、限制條件）
- 在適用時加入 security requirements

Focus on: ${input:endpoint_focus:要為哪些特定 endpoint 撰寫文件？}

產生可直接用於 Swagger UI、Postman 與 code generator 的正式 OpenAPI 規格。
```

## 如何使用此 prompt file

1. 將上述內容另存為 `document-api.prompt.md`，並放在 `.github/prompts` 資料夾中。
2. 在 Visual Studio Code 中開啟 Copilot Chat 檢視，並輸入 `/document-api`。（可選）也可以輸入像 `endpoint_focus=GET /activities` 這樣的內容，指定要建立文件的 endpoint。

