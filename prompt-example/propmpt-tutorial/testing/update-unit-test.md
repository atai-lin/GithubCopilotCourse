# 更新單元測試以配合程式碼變更

Copilot Chat 可以協助你更新測試案例。

當程式碼發生變更時，更新測試來驗證新行為並捕捉新程式碼引入的 bug 非常重要。
Copilot Chat 可以協助你快速更新測試，讓測試套件與實作保持同步。

## 範例情境

假設你有一個 Python 函式 `calculate_discount`，用來計算指定購買金額的折扣。在原始程式碼中，金額超過 100 美元可享有 10% 折扣。你現在要修改函式邏輯，改成只有超過 150 美元時才有 10% 折扣，而超過 200 美元時則享有 20% 折扣。

### 原始程式碼

在原始程式碼中，購買金額超過 100 美元可獲得 10% 折扣。

```python
def calculate_discount(amount: float) -> float:
    if amount > 100:
        return amount * 0.1  # 10% discount
    return 0.0
```

### 更新後的程式碼

在更新後的程式碼中，只有超過 150 美元的金額會獲得 10% 折扣，而超過 200 美元的金額則會獲得 20% 折扣。

```python id=calculate_discount
def calculate_discount(amount: float) -> float:
    if amount > 200:
        return amount * 0.2  
    elif amount > 150:
        return amount * 0.1
    return 0.0
```

### 現有測試

這個範例展示的是為原始程式碼撰寫的既有測試。

```python
import unittest
from discount import calculate_discount

class TestCalculateDiscount(unittest.TestCase):
    def test_discount_above_100(self):
        # $140 should get a $14 discount (10%)
        self.assertAlmostEqual(calculate_discount(140), 14.0)
    
    def test_discount_below_100(self):
        # $80 should get no discount
        self.assertEqual(calculate_discount(80), 0.0)

    def test_discount_exactly_100(self):
        # $100 is not above 100, so no discount
        self.assertEqual(calculate_discount(100), 0.0)

if __name__ == '__main__':
    unittest.main()
```

## 範例提示詞

你可以請 Copilot Chat 找出並更新所有受到邏輯變更影響的測試。

```copilot
Given the update to the `calculate_discount` function, update the unit tests that may fail or become outdated as a result.
```

## 範例回應

> \[!NOTE] 以下回應僅為範例。Copilot Chat 的回答並非固定，因此你看到的結果可能與這裡不同。

Copilot Chat 會分析你的程式碼與現有測試，並找出哪些測試會失敗，或在程式碼變更後變得具有誤導性。

例如，Copilot Chat 可能會說明：

* `test_discount_above_100` 現在會**失敗**
* `test_discount_below_100` 和 `test_discount_exactly_100` 雖然仍會通過，但現在**具有誤導性**，因為 10% 折扣的門檻已經從 100 美元改成 150 美元。

此外，Copilot Chat 也能辨識任何**缺漏的測試覆蓋**，例如金額超過 200 美元時新增的 20% 折扣級距。

Copilot Chat 也會建議一組更新後的測試。

### 更新後的測試

```python
import unittest
from discount import calculate_discount

class TestCalculateDiscount(unittest.TestCase):
    def test_discount_above_200(self):
        # $250 should get a $50 discount (20%)
        self.assertAlmostEqual(calculate_discount(250), 50.0)

    def test_discount_above_150(self):
        # $175 should get a $17.50 discount (10%)
        self.assertAlmostEqual(calculate_discount(175), 17.5)

    def test_discount_at_or_below_150(self):
        # $150 is not above 150, so no discount
        self.assertEqual(calculate_discount(150), 0.0)
        # $80 should get no discount
        self.assertEqual(calculate_discount(80), 0.0)

if __name__ == '__main__':
    unittest.main()
```