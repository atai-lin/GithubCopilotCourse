# 產生單元測試

為程式碼建立有針對性的單元測試。

此 prompt file 會針對特定函式或方法產生聚焦的單元測試，著重於實際測試案例與可維護的程式碼。

## 單元測試產生提示

```text copy
---
agent: 'agent'
description: '為選取的函式或方法產生單元測試'
---

## Task

分析選取的函式／方法，並產生能完整驗證其行為的聚焦單元測試。

## Test Generation Strategy

1. **Core Functionality Tests**
   - 測試主要用途／預期行為
   - 驗證一般輸入下的回傳值
   - 使用貼近真實情境的資料進行測試

2. **Input Validation Tests**
   - 測試無效輸入型別
   - 測試 null/undefined 值
   - 測試空字串／陣列／物件
   - 測試邊界值（最小／最大、零、負數）

3. **Error Handling Tests**
   - 測試是否會拋出預期例外
   - 驗證錯誤訊息是否具意義
   - 測試對 edge cases 的妥善處理

4. **Side Effects Tests** (if applicable)
   - 驗證外部呼叫是否正確發生
   - 測試狀態變更
   - 驗證與相依元件的互動

## Test Structure Requirements

- 使用專案既有的測試框架與模式
- 遵循 AAA pattern: Arrange, Act, Assert
- 撰寫能清楚說明情境的測試名稱
- 使用 describe/context 區塊整理相關測試
- 乾淨地 mock 外部相依

Target function: ${input:function_name:要測試哪個函式或方法？}
Testing framework: ${input:framework:使用哪個框架？ (jest/vitest/mocha/pytest/rspec/etc)}

## Guidelines

- 產生 5 到 8 個聚焦的測試案例，涵蓋最重要情境
- 使用真實感測試資料，而不只是簡單範例
- 對複雜的測試 setup 或 assertion 加上註解
- 確保測試彼此獨立，且可用任意順序執行
- 著重測試行為，而非實作細節

建立能讓人對函式正確性有信心，並能協助防止回歸問題的測試。
```

## 如何使用此 prompt file

1. 將上述內容另存為 `generate-unit-tests.prompt.md`，並放在 `.github/prompts` 資料夾中。
2. 開啟包含待測函式的程式碼檔案。（可選）也可以先反白特定函式。
3. 在 Visual Studio Code 中開啟 Copilot Chat 檢視，然後輸入 `/generate-unit-tests`。例如，你也可以輸入 `function_name=fetchActivities` 與 `framework=pytest`，指定目標函式與測試框架。
