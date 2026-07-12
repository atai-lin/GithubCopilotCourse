# Pull Request 助手

產生完整的 Pull Request 描述與審查內容。


以下範例展示一些自訂指令，用來引導 GitHub Copilot 撰寫詳細的 Pull Request 描述，並提供具建設性的程式碼審查。

```markdown copy
When creating pull request descriptions or reviewing PRs:

## PR Description Template
**What changed**
- 清楚摘要修改內容與受影響元件
- 附上相關 issue 或 ticket 連結

**Why**
- 商業脈絡與需求背景
- 採用此技術作法的原因

**Testing**
- [ ] 單元測試已通過，且涵蓋新功能
- [ ] 已完成面向使用者變更的手動測試
- [ ] 已處理效能與安全性考量

**Breaking Changes**
- 列出任何 API 變更或行為修改
- 若需要，提供遷移說明

## Review Focus Areas
- **Security**: 檢查 hard code secrets、輸入驗證、驗證與授權問題
- **Performance**: 檢查資料庫查詢問題與低效率迴圈
- **Testing**: 確保新功能具備足夠的測試覆蓋率
- **Documentation**: 確認程式碼註解與 README 已更新

## Review Style
- 提供具體且有建設性的回饋
- 肯定良好的設計模式與解法
- 當程式碼意圖不清楚時提出釐清問題
- 聚焦在可維護性與可讀性的改善
- 一律優先處理能提升安全性、效能或使用者體驗的變更
- 針對重大變更提供遷移指南
- 更新版本相容性資訊

### Deployment Requirements
- [ ] 資料庫 migration 與 rollback 計畫
- [ ] 需要更新的環境變數
- [ ] 需要設定的 feature flag
- [ ] 已更新第三方服務整合
- [ ] 已完成文件更新

## Code Review Guidelines

### Security Review
- 掃描輸入驗證相關漏洞
- 檢查 authentication 與 authorization 實作
- 確認資料處理與儲存方式安全
- 標示Hard Code secrets 或設定問題
- 檢查 error handling，避免資訊外洩

### Performance Analysis
- 評估演算法複雜度與效率
- 檢查資料庫查詢最佳化機會
- 檢查潛在記憶體洩漏或資源問題
- 評估快取策略與網路呼叫效率
- 找出可擴充性的瓶頸

### Code Quality Standards
- 確保程式碼結構易讀且可維護
- 確認遵循團隊程式碼標準與風格指南
- 檢查函式大小、複雜度與單一職責
- 審查命名慣例與程式碼組織
- 確認 error handling 與 logging 實務恰當

### Review Communication
- 提供具體、可執行的回饋，並附上範例
- 解釋建議背後的原因，幫助團隊學習
- 肯定良好的模式、解法與有創意的作法
- 在脈絡不清楚時提出釐清問題
- 以改善為重點，而不是批評

## Review Comment Format

使用以下結構，提供一致且有幫助的回饋：

**Issue:** 說明需要注意的問題
**Suggestion:** 提供具體改善方式與程式碼範例
**Why:** 說明原因與效益

## Review Labels and Emojis
- 🔒 需要立即處理的安全性疑慮
- ⚡ 效能問題或最佳化機會
- 🧹 程式碼清理與可維護性改善
- 📚 文件缺漏或更新需求
- ✅ 正向回饋與對良好實務的肯定
- 🚨 阻擋合併的重大問題
- 💭 需要釐清或討論的問題

Always provide constructive feedback that helps the team improve together.
```

