# 為網頁建立端對端測試

Copilot Chat 可以協助產生端對端測試。

為網頁建立端對端測試可能非常耗時且複雜，因為 HTML 往往是動態產生的。
Copilot Chat 可以透過建議必要的互動程式碼與驗證方式，協助你替網頁建立端對端測試。

## 範例情境

假設有一個 React 應用程式，會在網頁上顯示產品詳細資訊。你需要建立端對端測試，以確認產品資訊能正確顯示。你可以請 Copilot Chat 幫你產生這些測試。

```javascript id=product-details
import React, { useState, useEffect } from 'react';
import PropTypes from 'prop-types';

const ProductDetails = ({ productId = '1' }) => {
  const [product, setProduct] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const fetchProduct = async () => {
      try {
        const response = await fetch(`/api/product/${productId}`);
        if (!response.ok) {
          throw new Error('Product not found');
        }
        const data = await response.json();
        setProduct(data);
        setLoading(false);
      } catch (err) {
        setError(err.message);
        setLoading(false);
      }
    };

    fetchProduct();
    return;
  }, [productId]); // Add productId to dependency array

  if (loading) return <div>Loading...</div>;
  if (error) return <div>Error: {error}</div>;

  return (
    <div>
      {product && (
        <div>
          <h2>{product.name}</h2>
          <p>{product.description}</p>
          <p>Price: ${product.price}</p>
        </div>
      )}
    </div>
  );
};

ProductDetails.propTypes = {
  productId: PropTypes.string
};

export default ProductDetails;
```

## 範例提示詞

> \[!NOTE] 此範例使用 Playwright 進行端對端測試，但你也可以使用其他框架，例如 Selenium 或 Cypress。

```copilot copy prompt ref=product-details
Using Playwright, generate an e2e test to ensure the product displays correctly.
```

如果你已經有希望 Copilot 參考的既有測試，也可以透過 `#file: path/to/test-file.js` 提供檔案路徑，並把這項資訊加進提示中。

## 範例回應

> \[!NOTE] 以下回應僅為範例。Copilot Chat 的回答並非固定，因此你看到的結果可能與這裡不同。

Copilot 會回傳一份可套用在你的應用程式上的端對端測試。

```typescript
import { test, expect } from '@playwright/test';

test.describe('ProductDetails Component', () => {
  test.beforeEach(async ({ page }) => {
    // Set up API mocking
    await page.route('/api/product/1', async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          name: 'Test Product',
          description: 'This is a test product',
          price: 99.99
        })
      });
    });

    // Mock error response for product ID 999
    await page.route('/api/product/999', async (route) => {
      await route.fulfill({
        status: 404,
        contentType: 'application/json',
        body: JSON.stringify({ error: 'Product not found' })
      });
    });
  });

  test('displays loading state initially', async ({ page }) => {
    await page.goto('/product/1');
    const loadingElement = page.locator('text=Loading...');
    await expect(loadingElement).toBeVisible();
  });

  test('displays product details correctly', async ({ page }) => {
    await page.goto('/product/1');

    // Wait for loading to disappear
    await expect(page.getByText('Loading...')).toBeHidden();

    // Check all product details
    await expect(page.locator('h2')).toHaveText('Test Product');
    await expect(page.locator('text=This is a test product')).toBeVisible();
    await expect(page.locator('text=Price: $99.99')).toBeVisible();
  });

  test('displays error message when product not found', async ({ page }) => {
    await page.goto('/product/999');

    // Wait for loading to disappear
    await expect(page.getByText('Loading...')).toBeHidden();

    // Check error message
    await expect(page.locator('text=Error: Product not found')).toBeVisible();
  });
});
```
