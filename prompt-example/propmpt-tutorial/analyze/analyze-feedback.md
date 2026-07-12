# 分析並採納使用者回饋

Copilot Chat 可以強化你把使用者回饋納入專案的流程。

蒐集並採納使用者回饋對產品開發非常重要，但這個過程往往不容易。開發者與產品團隊經常難以有效分析使用者回饋、排定優先順序，並依據回饋實作變更，同時又不影響現有工作流程或引入新的問題。

## 分析使用者回饋

使用者回饋可能數量龐大，也可能讓人難以判斷究竟該先回應哪些內容。

### 範例情境

假設你是一個常用開源儲存庫的維護者。由於社群非常投入這個專案，因此他們經常建立 issue 提供回饋，也常參與尚未解決的 issue 討論。你想回應這些回饋，但不確定該從哪裡開始。

### 範例提示詞

此範例假設你使用標籤來追蹤儲存庫中與使用者回饋相關的 issue。

前往儲存庫中的 **Issues** 分頁，然後輸入：

```copilot copy
Find the issues with the feedback label that have the most reactions, and categorize them based on sentiment.
```

> [!TIP]
> 如果你想試用這個提示，可以前往 [`microsoft/vscode`](https://github.com/microsoft/vscode/issues) 儲存庫。這個儲存庫使用標籤追蹤功能請求，你可以輸入：`Find the issues with the feature-request label that have the most reactions, and categorize them based on sentiment.`

### 範例回應

> [!NOTE]
> 以下回應僅為範例。Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

Copilot 會列出反應數最高的 issue，並為每個 issue 提供情緒分析。這份清單有助於你在決定工作優先順序時，做出更有依據的判斷。

例如：

```text
1. [Feedback] CLI error messages are difficult to understand
  * Issue URL: #321
  * Reactions: 543
  * Sentiment: Negative

1. [Feedback] Add API to enable third party integration
  * Issue URL: #210
  * Reactions: 482
  * Sentiment: Positive

1. [Feedback] Shortcut for --with-token CLI option
  * Issue URL: #426
  * Reactions: 187
  * Sentiment: Neutral to slightly positive
```

## 生成功能規格

功能規格提供開發計畫，有助於在實作新功能前進行溝通與協調。

### 範例情境

在這個情境中，你已選定一則要處理的使用者回饋。有人要求為現有的 CLI 選項提供快捷寫法。現在你要為這項功能擬定實作計畫。

### 範例提示詞

此範例假設你是在詢問與目前使用 Copilot Chat 的同一個儲存庫中的 issue。

```copilot copy
Write a feature specification for Issue #426.
```

### 範例回應

> [!NOTE]
> 以下回應僅為範例。Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

Copilot 會產生如下的功能規格。

```text
# Feature Specification for Issue #426: Shortcut for --with-token CLI option

## Description:
Currently, the --with-token option is used to to pass in a token to commands. Typing --with-token each time is cumbersome. This feature proposes a new flag -wt as a shortcut to quickly specify the --with-token option when running various commands.

## Problem:
Typing --with-token repeatedly is time-consuming and inconvenient for users who frequently use this option.

## Solution:
Introduce a new flag -wt that serves as a shortcut for the --with-token option.

## Feature Details:

### 1. Flag Introduction:
-wt will be introduced as a shorthand for --with-token.
Usage: <command> -wt <token>

### 2. Commands Affected:
All commands that currently support the --with-token option.

### 3. Backward Compatibility:
- The existing --with-token option will continue to work as before.
- No existing functionality will be removed or altered.

### 4. Documentation:
- Update documentation to include the new -wt flag.
- Provide examples and usage scenarios for the new flag.

### 5. Testing:
- Ensure thorough testing of the -wt flag across various commands.
- Test cases should include:
  - Valid and invalid tokens.
  - Interaction with other options.
  - Ensuring no regression in current --with-token functionality.

## Benefits:
- Improved user experience by reducing the amount of typing required.
- Streamlined command execution for users who frequently use the --with-token option.

## Potential Risks:
Minimal risk as this feature is an addition and does not alter existing functionality.
```
