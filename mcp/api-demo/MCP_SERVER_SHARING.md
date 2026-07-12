# MCP Server 分享給其他人連線的做法

## 1. 本機型

意思是別人各自在自己電腦上跑你的 MCP server，再由 Copilot / VS Code 連本機 `stdio`。

這種做法適合：

- 團隊內部
- 開發測試
- 權限模型簡單的情境

## 2. 遠端型

意思是把 MCP server 部署成一個網路服務，別人用 `http` 直接連你的 URL。

現在的 `TodoMcpServer` 是 `stdio` server，所以它本質上屬於第 1 種。

如果要真的提供給別人連，可以用下面這個方式判斷。

## 做法比較

### 保持 `stdio`，分享原始碼或執行檔

別人要安裝 .NET、拿到你的專案或 DLL，再在自己的 `mcp.json` 設定 `command` / `args`。

優點：

- 最簡單
- 不用自己架主機

缺點：

- 每個人都要本機安裝與設定
- 不是集中式服務

### 包成工具發布

例如做成 `dotnet tool`、npm 套件、Docker image。

優點：

- 別人比較容易安裝

缺點：

- 本質仍是本機型 MCP
- 不是真正的遠端連線

### 改成 HTTP MCP server

部署到 VM / 容器 / 雲端，提供像 `https://your-domain.com/mcp` 這樣的 endpoint。

優點：

- 真正可以讓多人直接連線

缺點：

- 需要處理部署
- 需要處理 TLS
- 需要處理認證
- 需要處理流量與權限

## 如果你要給其他人直接連，標準做法是改成 HTTP MCP server

原因是 VS Code 官方 `mcp.json` 已直接支援：

```json
{
  "servers": {
    "my-server": {
      "type": "http",
      "url": "https://your-domain.com/mcp"
    }
  }
}
```

MCP 官方也把 remote MCP servers 定位成網際網路上可被多個 client 使用的模式，重點是：

- server 架在網路上
- client 只要知道 URL 就能連
- 通常會搭配認證


## 實務上需要做的事

- 把現在的 `stdio` server 改成 `HTTP` transport
- 部署到一台可公開或內網可達的主機
- 綁定正式網域，例如 `mcp.yourcompany.com`
- 開 HTTPS
- 加上認證機制
  - 常見是 API key
  - Bearer token
  - OAuth
- 規劃多使用者隔離
  - 不然所有人看到的是同一份資料與同一組權限
- 加上 log、rate limit、timeout、health check

