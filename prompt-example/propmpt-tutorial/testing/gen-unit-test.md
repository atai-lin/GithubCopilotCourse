# 產生單元測試

Copilot Chat 可以協助產生函式的單元測試。

一套好的單元測試對任何專案的成功都很重要，但撰寫這些測試往往非常耗時，也常被忽略。
Copilot Chat 可以協助你產生這些測試。

## 範例情境

假設你有一個 Python 函式，用來在更新資料庫前驗證資料。你需要建立單元測試，以確認驗證會如預期執行。你可以請 Copilot Chat 幫你產生這些測試。

```python id=validate-price
def validate_price(price: float):
  if price <= 0:
    raise ValueError("Price must be greater than 0")
  if price > 1000:
    raise ValueError("Price must be less than or equal to 1000")
```

## 範例提示詞

```copilot copy prompt ref=validate-price
/tests Generate unit tests for this function. Validate both success and failure, and include edge cases.
```

## 範例回應

> \[!NOTE] 以下回應僅為範例。Copilot Chat 的回答並非固定，因此你看到的結果可能與這裡不同。

如果這是你第一次請 Copilot Chat 產生單元測試，它可能會詢問是否要替專案設定單元測試。在這個範例中，我們假設你拒絕了這項建議。

Copilot 可能會先提供產生測試的策略，接著直接給出測試內容。

```python
import unittest
from generate_unit_tests import validate_price

class TestValidateProduct(unittest.TestCase):
  def test_price_zero(self):
    with self.assertRaises(ValueError) as context:
      validate_price(0)
    self.assertEqual(str(context.exception), "Price must be greater than 0")

  def test_price_negative(self):
    with self.assertRaises(ValueError) as context:
      validate_price(-10)
    self.assertEqual(str(context.exception), "Price must be greater than 0")

  def test_price_above_limit(self):
    with self.assertRaises(ValueError) as context:
      validate_price(1500)
    self.assertEqual(str(context.exception), "Price must be less than or equal to 1000")

  def test_price_edge_case_zero(self):
    with self.assertRaises(ValueError) as context:
      validate_price(0)
    self.assertEqual(str(context.exception), "Price must be greater than 0")

  def test_price_edge_case_max(self):
    try:
      validate_price(1000)
    except ValueError:
      self.fail("validate_price() raised ValueError unexpectedly!")

if __name__ == '__main__':
  unittest.main()
```
