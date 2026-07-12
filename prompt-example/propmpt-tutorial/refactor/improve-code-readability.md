# 提升程式碼可讀性與可維護性

Copilot Chat 可以建議讓程式碼更容易理解與維護的方法。

可讀性差的程式碼，對其他開發者來說通常很難維護與擴充。
Copilot Chat 可以從多個面向提供協助，例如：

* [改善變數命名](#改善變數命名)
* [避免連續條件判斷](#避免連續條件判斷)
* [減少巢狀邏輯](#減少巢狀邏輯)
* [把大型方法拆成更小、更易讀的方法](#把大型方法拆成更小更易讀的方法)

為程式碼加入說明也是提升可維護性的方式之一。

> [!NOTE]
> 本文顯示的回應僅為範例。
> Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

## 改善變數命名

具描述性的變數名稱與參數名稱，能讓人更容易理解其用途。

### 範例情境

以下 Vue 3 Composition API 元件會顯示某人的年齡資訊，但過於抽象的變數名稱讓用途不夠明確。

```vue id=log-persons-age
<script setup>
function showPersonAge(a, b, c) {
  if (c) {
    console.log(`${a} is ${b} years old.`)
  } else {
    console.log(`${a} does not want to reveal their age.`)
  }
}
</script>
```

### 範例提示詞

在編輯器中選取要修改的函式，然後詢問 Copilot Chat：

```copilot copy prompt ref=log-persons-age
Improve the variable names in this function
```

### 範例回應

Copilot 可能會建議改用更具描述性的變數名稱。

```vue
<script setup>
function showPersonAge(personName, personAge, shouldRevealAge) {
  if (shouldRevealAge) {
    console.log(`${personName} is ${personAge} years old.`)
  } else {
    console.log(`${personName} does not want to reveal their age.`)
  }
}
</script>
```

## 避免連續條件判斷

`if...else` 鏈通常不易閱讀，特別是當條件很多時更是如此。

### 範例情境

以下 C# 程式碼會輸出不同動物發出的聲音；若無法辨識動物種類，則輸出 `Unknown animal`。但這段 `if...else` 鏈讓程式碼顯得冗長。

```csharp id=animal-sound
public static string AnimalSound(string animalType)
{
    if (animalType == "dog")
    {
        return "Woof!";
    }
    else if (animalType == "cat")
    {
        return "Meow!";
    }
    else if (animalType == "bird")
    {
        return "Tweet!";
    }
    else
    {
        return "Unknown animal";
    }
}
```

### 範例提示詞

```copilot copy prompt ref=animal-sound
Simplify this code. Avoid using if/else chains but retain all function return values.
```

### 範例回應

Copilot 可能會建議改用對照表或 `switch` expression。

```csharp
public static string AnimalSound(string animalType)
{
    var animalSounds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["dog"] = "Woof!",
        ["cat"] = "Meow!",
        ["bird"] = "Tweet!"
    };

    return animalSounds.GetValueOrDefault(animalType, "Unknown animal");
}
```

## 減少巢狀邏輯

巢狀層級過深的結構會讓程式碼難以理解，進而提高未來修改或擴充時的難度。

### 範例情境

以下 C# 程式碼會根據三個參數，輸出與使用者帳號狀態相關的訊息。使用巢狀 `if` 讓程式碼變得過度複雜。

```csharp id=determine-access
public static string DetermineAccess(string userRole, bool hasPermission, bool isActive)
{
    if (userRole == "admin")
    {
        if (hasPermission)
        {
            if (isActive)
            {
                return "Active admin account with full access.";
            }

            return "Inactive admin account.";
        }

        return "Admin account lacks necessary permissions.";
    }

    return "Access denied.";
}
```

### 範例提示詞

```copilot copy prompt ref=determine-access
Rewrite this code to avoid the nested if/else statements
```

### 範例回應

Copilot 可能會建議使用 guard clause，提早處理條件並回傳對應訊息。

```csharp
public static string DetermineAccess(string userRole, bool hasPermission, bool isActive)
{
    if (!string.Equals(userRole, "admin", StringComparison.OrdinalIgnoreCase))
    {
        return "Access denied.";
    }

    if (!hasPermission)
    {
        return "Admin account lacks necessary permissions.";
    }

    if (!isActive)
    {
        return "Inactive admin account.";
    }

    return "Active admin account with full access.";
}
```

## 把大型方法拆成更小、更易讀的方法

如果方法或函式過長，通常很難快速掌握它實際在做什麼，進而讓維護變得困難。若一個方法同時處理多項工作，也往往不易在其他情境中重複使用。此外，想對每個工作個別測試時也會比較麻煩。

### 範例情境

以下 C# 方法會處理客戶訂單並輸出訊息。它把多項工作都放在同一個方法中。

```csharp id=process-order
public void ProcessOrder(Order order)
{
    if (order is null || order.Items.Count == 0)
    {
        throw new ArgumentException("Order is invalid.");
    }

    decimal totalPrice = 0;

    foreach (var item in order.Items)
    {
        totalPrice += item.Price * item.Quantity;
    }

    order.TotalPrice = totalPrice;
    order.Status = totalPrice > 0 ? "Processed" : "Pending";

    Console.WriteLine($"Order for customer {order.CustomerName} has been processed. Total price: {totalPrice}");
}
```

### 範例提示詞

```copilot copy prompt ref=process-order
How could the ProcessOrder method be refactored to be more useful and easier to maintain
```

### 範例回應

Copilot 可能會建議把這個方法拆成更小、職責更單一的方法。

```csharp
public void ProcessOrder(Order order)
{
    ValidateOrder(order);
    var totalPrice = CalculateTotalPrice(order);
    UpdateOrderStatus(order, totalPrice);
    PrintOrderSummary(order, totalPrice);
}

private static void ValidateOrder(Order order)
{
    if (order is null || order.Items.Count == 0)
    {
        throw new ArgumentException("Order is invalid.");
    }
}

private static decimal CalculateTotalPrice(Order order)
{
    decimal totalPrice = 0;

    foreach (var item in order.Items)
    {
        totalPrice += item.Price * item.Quantity;
    }

    order.TotalPrice = totalPrice;
    return totalPrice;
}

private static void UpdateOrderStatus(Order order, decimal totalPrice)
{
    order.Status = totalPrice > 0 ? "Processed" : "Pending";
}

private static void PrintOrderSummary(Order order, decimal totalPrice)
{
    Console.WriteLine($"Order for customer {order.CustomerName} has been processed. Total price: {totalPrice}");
}
```
