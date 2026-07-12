# 管理相依套件更新

Copilot Chat 可以協助你設定 Dependabot，簡化相依套件更新流程。

## 自動更新相依套件

### 範例情境

假設你的專案依賴許多函式庫與套件。存在漏洞或已過時的相依套件會帶來安全風險，可能影響你的專案，以及其他依賴它的專案。

Copilot Chat 可以協助你設定 Dependabot 處理安全性更新與版本更新，讓你的相依套件持續維持在較安全且較新的版本。

開始前，請先確認 Dependabot 已在儲存庫的「設定」中完整啟用。

1. 在「Code security」設定下，確認 **Dependabot alerts** 與 **Dependabot security updates** 都已設為啟用。
2. 建立空的 `.github/dependabot.yml` 檔案，並提交到儲存庫。

### 範例提示詞

請先確保你的儲存庫已與提示詞連結，以便提供上下文。

```copilot copy
Analyze the codebase and project structure of this repository. Detect all package managers and package ecosystems in use, including their respective locations (e.g., npm, yarn, pip, maven, gradle, composer, github-actions, etc.).

For each detected ecosystem, create a configuration entry in a single, top-level .github/dependabot.yml file that enables security and version updates on a reasonable schedule. Use the recommended best practices for each ecosystem. Clearly specify the directory for each ecosystem detected. If multiple ecosystems or multiple directories are present, include them all in the configuration.

In the output, include any notes on the configuration or best practices, as well as next steps that include how to commit the dependabot.yml file to the repository via the GitHub web browser and how to check that Dependabot version updates and Dependabot security updates are enabled.
```

### 範例輸出

Copilot Chat 會分析你的程式碼庫，並替你撰寫 `dependabot.yml` 設定檔內容，讓 Dependabot 知道需要掃描哪些相依套件。

```yaml
version: 2
updates:
  # Python (pip)
  - package-ecosystem: "pip"
    directory: "/"                     # Location of requirements.txt
    schedule:
      interval: "weekly"               # Weekly updates are a good balance for libraries
      day: "sunday"
      time: "06:00"
      timezone: "UTC"
    open-pull-requests-limit: 5
    allow:
      - dependency-type: "all"
    commit-message:
      prefix: "pip"
    labels:
      - "dependencies"
      - "python"
    ignore:
      - dependency-name: "pip"         # Ignore pip self-updates

  # GitHub Actions
  - package-ecosystem: "github-actions"
    directory: "/"                     # Looks for workflow files under .github/workflows/
    schedule:
      interval: "weekly"
      day: "sunday"
      time: "06:00"
      timezone: "UTC"
    open-pull-requests-limit: 5
    commit-message:
      prefix: "actions"
    labels:
      - "dependencies"
      - "github-actions"
```

當你把 `dependabot.yml` 檔案提交到儲存庫後，只要偵測到存在漏洞或已過時的相依套件，Dependabot 就會開始替儲存庫建立 pull request。

## 自訂相依套件管理

### 範例情境

假設你的團隊已使用基本 Dependabot 設定數個月，並且收到大量相依套件更新的 pull request。不過，你發現：

* 因為沒有自動指派審查者，pull request 長時間無人審查。
* 你希望透過標籤，自動把 pull request 加入團隊的專案看板。
* CI 同時處理過多相依套件 pull request，負擔過重。
* 你收到了許多不影響正式環境的開發相依套件更新。

你想自訂 Dependabot 設定，讓它更符合團隊工作流程，例如自動把 pull request 指派給正確的團隊成員、加入標籤以便納入專案看板、限制開啟中的 pull request 數量，並只關注正式環境相依套件。

Copilot Chat 可以替你撰寫更新版的 `dependabot.yml`，讓設定更符合團隊需求。

### 範例提示詞

```copilot copy
I want to customize my pull requests for Dependabot security and version updates, so that:

* Pull requests are automatically assigned to the team "octocat-reviewers."
* The label "security-management" is automatically added to every pull request.
* The number of open Dependabot PRs is limited.
* Development dependencies are ignored.

Draft an update to the dependabot.yml file in my repository that specifies these customization options.
```


### 範例輸出

```yaml
version: 2
updates:
  # Python (pip)
  - package-ecosystem: "pip"
    directory: "/"
    schedule:
      interval: "weekly"
      day: "sunday"
      time: "06:00"
      timezone: "UTC"
    open-pull-requests-limit: 5
    allow:
      - dependency-type: "production"     # Ignore development dependencies
    assignees:
      - "octocat-reviewers"               # Assign PRs to the team
    labels:
      - "dependencies"
      - "security-management"             # Custom label for all PRs
      - "python"
    commit-message:
      prefix: "pip"
    ignore:
      - dependency-name: "pip"
```
