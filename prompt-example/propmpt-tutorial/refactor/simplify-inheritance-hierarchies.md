# 簡化複雜的繼承階層

Copilot Chat 可以協助你重構程式碼，避免類別之間出現多層繼承。

繼承階層過深，或在不適合的情況下使用繼承，都可能使程式碼難以維護、難以理解類別之間的關係，或難以在不破壞既有行為的前提下擴充類別。

Copilot Chat 可以建議把以繼承為主的設計重構成更具彈性的組合式設計，也就是優先使用組合而非繼承。它也可能建議套用策略模式或裝飾器模式，讓系統在不增加繼承複雜度的情況下，仍保有可擴充性。

## 範例情境

以下 C# 程式碼具有很深的繼承階層，每個類別都建立在前一個類別之上。這樣會形成很長的繼承鏈，導致很難判斷每個類別實際擁有哪些屬性。

這類多層繼承結構通常難以理解、修改與擴充。

```csharp id=employee-class
public class Employee
{
    public string Name { get; set; }
    public int EmployeeID { get; set; }
}

public class Manager : Employee
{
    public int NumberOfTeams { get; set; }
}

public class SeniorManager : Manager
{
    public string Region { get; set; }
}

public class Director : SeniorManager
{
    public int NumberOfDepartments { get; set; }
}

public class VicePresident : Director
{
    public string Division { get; set; }
}

public class President : VicePresident
{
    public string Company { get; set; }
}
```

## 範例提示詞

在這種情況下，你可能會決定保留一個父類別 `Employee`，讓其他類別只繼承它的屬性，而每個類別其餘需要的屬性則獨立宣告，避免再繼續往下繼承。

```copilot copy prompt ref=employee-class
Refactor this code so that classes only inherit the properties of the Employee class. All of the other properties that each class currently inherits should instead be declared independently in each class definition.
```

## 範例回應

> [!NOTE]
> 以下回應僅為範例。Copilot Chat 的回答並非固定，因此你看到的結果可能與此處不同。

Copilot 建議以下程式碼：

```csharp
public class Employee
{
    public string Name { get; set; }
    public int EmployeeID { get; set; }
}

public class Manager : Employee
{
    public int NumberOfTeams { get; set; }
}

public class SeniorManager : Employee
{
    public int NumberOfTeams { get; set; }
    public string Region { get; set; }
}

public class Director : Employee
{
    public int NumberOfTeams { get; set; }
    public string Region { get; set; }
    public int NumberOfDepartments { get; set; }
}

public class VicePresident : Employee
{
    public int NumberOfTeams { get; set; }
    public string Region { get; set; }
    public int NumberOfDepartments { get; set; }
    public string Division { get; set; }
}

public class President : Employee
{
    public int NumberOfTeams { get; set; }
    public string Region { get; set; }
    public int NumberOfDepartments { get; set; }
    public string Division { get; set; }
    public string Company { get; set; }
}
```
