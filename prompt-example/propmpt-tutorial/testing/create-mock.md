# 建立模擬物件以抽象化各層

Copilot Chat 可以協助建立可用於單元測試的模擬物件。

建立單元測試時，應確保測試彼此隔離，且不依賴外部服務。達成這個目標的一種方式，是建立模擬物件來抽象化應用程式的各層。
Copilot Chat 可以協助你產生建立這些模擬物件所需的程式碼。

## 範例情境

假設有一個以 TypeScript 建立的網站，用來顯示跑者清單。你有一個從資料庫取得跑者資料的服務，以及使用此服務的伺服器端程式碼。你想測試伺服器端程式碼，但不想真的呼叫資料庫。這時可以請 Copilot Chat 幫服務產生模擬物件。

```typescript id=mock-service
// SvelteKit example at +page.server.ts
import service from './service';

export async function load({ params }) {
  const runner = await service.getRunner(params.id);

  return {
    runner
  };
}
```

## 範例提示詞

這個範例假設你使用 [vitest](https://vitest.dev/) 進行測試，但也可以使用其他測試執行器。

```copilot copy prompt ref=mock-service
/tests Create a unit test to ensure the service is called correctly. Mock the service object.
```

如果你已經有希望 Copilot 參考的既有測試，也可以透過 `#file: path/to/test-file.js` 提供檔案路徑，並把這項資訊加進提示中。

## 範例回應

> \[!NOTE] 以下回應僅為範例。Copilot Chat 的回答並非固定，因此你看到的結果可能與這裡不同。

Copilot 可能會先提供它打算如何實作，再給出包含模擬物件的程式碼範例。

```typescript
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { load } from './+page.server.ts';

// Mock the entire service module
vi.mock('./service', () => ({
  default: {
    getRunner: vi.fn()
  }
}));

// Import the mocked service
import service from './service';

describe('load function', () => {
  const mockRunner = {
    id: '123',
    name: 'Test Runner',
    status: 'active'
  };

  beforeEach(() => {
    // Reset mock before each test
    vi.resetAllMocks();

    // Setup default mock implementation
    (service.getRunner as any).mockResolvedValue(mockRunner);
  });

  it('should fetch runner with correct id', async () => {
    const params = { id: '123' };
    const result = await load({ params });

    expect(service.getRunner).toHaveBeenCalledWith('123');
    expect(service.getRunner).toHaveBeenCalledTimes(1);
    expect(result).toEqual({ runner: mockRunner });
  });
});
```
