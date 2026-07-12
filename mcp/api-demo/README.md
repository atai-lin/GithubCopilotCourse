# API Demo

這個範例包含兩個部分：

- `BasicWebApiSample`
  - ASP.NET Core Web API
  - 提供 `Todo` CRUD API
- `TodoMcpServer`
  - 使用 C# MCP SDK 建立的本機 `stdio` MCP server
  - 透過 HTTP 呼叫 `BasicWebApiSample`

## 啟動順序

### 1. 啟動 Web API

先啟動 `BasicWebApiSample`：

```bash
cd BasicWebApiSample
dotnet run
```

預設會使用：

- `http://localhost:5280`

可以先確認 Swagger 是否正常：

- `http://localhost:5280/swagger/index.html`

## 2. 開啟這個 workspace

這個 repo 已經包含 MCP 設定檔：

- [.vscode/mcp.json](.vscode/mcp.json)

## 3. 在 VS Code / GitHub Copilot 手動啟動 MCP server

這個範例的 MCP server 不會自動啟動，要由使用者手動啟動。

在 VS Code 中：

1. 開啟 GitHub Copilot Chat
2. 找到 MCP servers / tools 管理介面
3. 手動啟動 `todo-mcp`

`todo-mcp` 會啟動：

- `TodoMcpServer`

並且連到：

- `http://localhost:5280`

## 4. 開始使用

啟動完成後，可以在 GitHub Copilot Chat 試這類指令：

- `列出所有 todo`
- `建立一筆 todo：title 是 Review MCP config`
- `把 todo 3 標成完成`
- `刪除 todo 5`

## 專案結構

```text
api-demo/
├── BasicWebApiSample/
├── TodoMcpServer/
├── .vscode/mcp.json
└── README.md
```

## 注意事項

- `TodoMcpServer` 目前是 `stdio` 型 MCP server，不是遠端 HTTP MCP server。
- 如果 `BasicWebApiSample` 沒有先啟動，MCP tools 會連不到 API。
- 如果你修改了 Web API 埠號，要同步更新：
  - `.vscode/mcp.json`
  - `TodoMcpServer/appsettings.json`
