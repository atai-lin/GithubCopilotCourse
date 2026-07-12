# 第一條自訂指令

使用這個簡單範例建立並測試你的第一條自訂指令。

## 關於自訂

你可以用兩類檔案來自訂 GitHub Copilot 的回應：

* **自訂指令**：為 GitHub Copilot 在所有互動中的行為提供持續性的引導。
* **Prompt file（公開預覽）**：定義可在需要時呼叫的特定任務重用提示。Prompt file 僅適用於 VS Code、Visual Studio 與 JetBrains IDE。

雖然自訂指令有助於在每個 AI 工作流程中補充脈絡，prompt file 則能讓你只在特定聊天互動中加入額外說明。

最常見且支援最廣的是 repository 自訂指令；不過你也可以建立個人與組織層級的自訂指令，僅供 GitHub 上的 GitHub Copilot Chat 使用。建立 repository 自訂指令有兩種方式：

* 整個 repository 共用的指令：在 repository 根目錄建立 `copilot-instructions.md` 檔案，套用到所有檔案。
* 路徑專屬指令：建立一個或多個 `.instructions.md` 檔案，並透過 `applyTo` 欄位只套用到特定檔案或目錄。目前 Copilot Chat、GitHub.com 與 Visual Studio Code 的 Copilot coding agent 支援路徑專屬指令。

## 你的第一條指令

先從以下核心自訂指令開始，幫助 GitHub Copilot 理解你的程式碼偏好。

### 關於撰寫函式的指令

```markdown copy
When writing functions, always:
- 加上具描述性的 JSDoc 註解
- 包含輸入驗證
- 在錯誤情況下使用 early return
- 使用有意義的變數命名
- 在註解中至少加入一個使用範例
```

這些指令會改變 GitHub Copilot 產生函式的方式。

## 試用看看

若想快速測試自訂指令帶來的差異，可以在 Copilot Chat 中使用個人自訂指令。

1. 先前往 [github.com/copilot](https://github.com/copilot?ref_product=copilot\&ref_type=trial\&ref_style=text)，並輸入以下提示：

   `Create a JavaScript function that calculates the area of a circle`

**未使用自訂指令時**，你可能會得到以下輸出：


```javascript
function areaOfCircle(radius) {
    if (typeof radius !== 'number' || radius < 0) {
        throw new Error('Radius must be a non-negative number');
    }
    return Math.PI * radius * radius;
}
```

1. 接著點選頁面左下角的個人頭像，進入 **Personal instructions**。將上面的指令貼到文字框後，按下 **Save**。

   然後再次輸入剛剛的提示。

**使用自訂指令後**，你可能會得到以下輸出：


```javascript
/**
 * Calculates the area of a circle given its radius.
 * * @param {number} radius - The radius of the circle. Must be a positive number.
 * @returns {number|null} The area of the circle, or null if the input is invalid.
 * * @example
 * // returns 78.53981633974483
 * areaOfCircle(5);
 * * @example
 * // returns null (invalid input)
 * areaOfCircle(-2);
 */
function areaOfCircle(radius) {
  if (typeof radius !== "number" || isNaN(radius) || radius <= 0) {
    // Invalid input: radius must be a positive number
    return null;
  }

  const area = Math.PI * Math.pow(radius, 2);
  return area;
}

// Example usage:
console.log(areaOfCircle(5));   // 78.53981633974483
console.log(areaOfCircle(-2));  // null
```
