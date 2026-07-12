# 為效能最佳化進行重構

Copilot Chat 可以建議如何加快執行速度偏慢的程式碼。

現有程式碼也許可以正常運作，但效率不佳，進而造成效能瓶頸。常見會影響效能的寫法包括低效率迴圈、不必要的計算，以及過多的記憶體配置。

Copilot Chat 可以找出效能熱點，並建議重構策略，例如最佳化資料結構、減少重複計算，以及提升演算法效率。它也可能建議加入快取機制，或把部分操作平行化，以進一步改善效能。

## 範例情境

以下 C# 程式碼會印出前 10,000 個質數中的每第 1000 個質數。程式碼內含計時器，並會在最後一行輸出總執行時間。這個程式通常需要數秒才能跑完。

```csharp id=slow-prime
using System.Diagnostics;

static bool IsPrime(int number)
{
    if (number <= 1)
    {
        return false;
    }

    for (var divisor = 2; divisor < number; divisor++)
    {
        if (number % divisor == 0)
        {
            return false;
        }
    }

    return true;
}

static List<int> Every1000thPrime()
{
    var primes = new List<int>();
    var number = 2;

    while (primes.Count < 10000)
    {
        if (IsPrime(number))
        {
            primes.Add(number);
        }

        number++;
    }

    return Enumerable.Range(0, 10)
        .Select(index => primes[999 + index * 1000])
        .ToList();
}

var stopwatch = Stopwatch.StartNew();
var primes = Every1000thPrime();

foreach (var prime in primes)
{
    Console.WriteLine(prime);
}

stopwatch.Stop();
Console.WriteLine($"Time taken: {stopwatch.Elapsed.TotalSeconds:F10} seconds");
```

## 範例提示詞

```copilot copy prompt ref=slow-prime
Optimize this code for performance in .NET
```

## 範例回應

Copilot 可能會建議改用篩法，更有效率地產生質數。如果你實際執行這個版本，完成時間通常會明顯縮短。

> [!NOTE]
> Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

```csharp
using System.Diagnostics;

static List<int> SieveOfEratosthenes(int limit)
{
    var sieve = Enumerable.Repeat(true, limit + 1).ToArray();
    sieve[0] = false;
    sieve[1] = false;

    for (var start = 2; start * start <= limit; start++)
    {
        if (!sieve[start])
        {
            continue;
        }

        for (var multiple = start * start; multiple <= limit; multiple += start)
        {
            sieve[multiple] = false;
        }
    }

    return Enumerable.Range(2, limit - 1)
        .Where(number => sieve[number])
        .ToList();
}

static List<int> Every1000thPrime()
{
    const int limit = 105000;
    var primes = SieveOfEratosthenes(limit);

    return Enumerable.Range(0, 10)
        .Select(index => primes[999 + index * 1000])
        .ToList();
}

var stopwatch = Stopwatch.StartNew();
var primes = Every1000thPrime();

foreach (var prime in primes)
{
    Console.WriteLine(prime);
}

stopwatch.Stop();
Console.WriteLine($"Time taken: {stopwatch.Elapsed.TotalSeconds:F10} seconds");
```
