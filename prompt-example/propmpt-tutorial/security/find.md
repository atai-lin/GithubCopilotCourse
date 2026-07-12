# 在程式碼中找出既有漏洞

Copilot Chat 可以協助你找出程式碼中的常見漏洞，並提供修正建議。

雖然許多開發者認為這些屬於「基本常識」，但多數新出現的安全漏洞，仍然常由跨網站指令碼攻擊（XSS）、SQL injection 與跨網站請求偽造（CSRF）等問題引起。這些漏洞可透過遵循安全程式設計實務來降低風險，例如使用參數化查詢、輸入驗證，以及避免將敏感資料Hard Code。GitHub Copilot 可以協助你偵測並處理這些問題。

## 範例情境

以下 JavaScript 程式碼存在潛在的 XSS 漏洞。如果 `name` 參數在顯示到頁面前未經正確清理，攻擊者可能會利用這個漏洞。

```javascript id=potential-xss
function displayName(name) {
  const nameElement = document.getElementById('name-display');
  nameElement.innerHTML = `Showing results for "${name}"`
}
```

## 範例提示詞

你可以要求 Copilot Chat 分析這段程式碼是否存在常見的安全漏洞，並針對找到的問題提供說明與修正建議。

```copilot copy prompt ref=potential-xss
Analyze this code for potential security vulnerabilities and suggest fixes.
```

## 範例回應

> [!NOTE]
> 以下回應僅為範例。Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

Copilot 會說明漏洞成因，並建議修改程式碼來修正它。

```javascript
function displayName(name) {
  const nameElement = document.getElementById('name-display');
  nameElement.textContent = `Showing results for "${name}"`;
}
```
