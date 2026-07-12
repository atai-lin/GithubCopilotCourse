# 為環境永續進行重構

Copilot Chat 可以建議讓程式碼更節能的方法。

低效率使用運算資源的程式碼，可能導致更高的能源消耗，進而對環境造成負面影響。這類程式碼的常見例子包括高時間複雜度、過度使用記憶體，以及不必要的處理流程。

Copilot Chat 可以協助找出程式碼中低效率的演算法或資源密集操作，藉此改善能耗表現。透過建議更有效率的替代作法，它能幫助你降低軟體對環境的影響。

## 範例情境

以下 C# 程式碼會讀取大型文字檔並計算行數。但它會把整個檔案一次載入記憶體，對大型檔案而言效率不佳，也會提高能耗。它同時還手動逐行計數，而不是使用更適合的內建方式。

```csharp id=inefficient-code
static int CountLines(string fileName)
{
    var data = File.ReadAllText(fileName);
    var lines = data.Split('\n');
    var count = 0;

    foreach (var line in lines)
    {
        count++;
    }

    return count;
}

Console.WriteLine(CountLines("largefile.txt"));
```

## 範例提示詞

以下是一個可搭配 Copilot Chat 使用的提示詞，用來重構上述程式碼，以提升環境永續性：

```copilot copy prompt ref=inefficient-code
Refactor this .NET code to improve its environmental sustainability by reducing memory usage and computational overhead.
```

## 範例回應

> [!NOTE]
> Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

Copilot 可能會建議改用串流方式逐行讀取檔案，以降低記憶體使用量，並使用 `Count()` 讓意圖更清楚。

```csharp
static int CountLines(string fileName)
{
    return File.ReadLines(fileName).Count();
}

Console.WriteLine(CountLines("largefile.txt"));
```

## 延伸閱讀
