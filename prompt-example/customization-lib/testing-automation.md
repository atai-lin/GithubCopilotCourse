# 測試自動化

針對撰寫單元測試的檔案專屬指令。


````text copy
---
applyTo: "tests/**/*.cs"
---

When writing C# .NET Core tests:

## Test Structure Essentials
- 使用 xUnit 作為主要測試框架
- 遵循 AAA pattern: Arrange, Act, Assert
- 撰寫可清楚說明被測行為的測試名稱
- 每個測試只聚焦一個明確行為

## Key Testing Practices
- 使用建構子或 IClassFixture 處理 setup 與 teardown
- Mock 外部相依（資料庫、API、檔案操作）
- 使用 [Theory] 與 [InlineData] 測試多個相似情境
- 測試 edge cases 與錯誤情況，而不只 happy path

## Example Test Pattern
```csharp
using Moq;
using Xunit;

public class UserServiceTests
{
    private readonly Mock<IEmailValidator> _emailValidatorMock;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _emailValidatorMock = new Mock<IEmailValidator>();
        _userService = new UserService(_emailValidatorMock.Object);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid")]
    [InlineData("@test.com")]
    public void Should_Reject_Invalid_Emails(string invalidEmail)
    {
        // Arrange
        var request = new CreateUserRequest { Email = invalidEmail };

        // Act + Assert
        var ex = Assert.Throws<ArgumentException>(() => _userService.CreateUser(request));
        Assert.Contains("Invalid email", ex.Message);
    }

    [Fact]
    public void Should_Handle_Validation_Failure()
    {
        // Arrange
        _emailValidatorMock
            .Setup(v => v.Validate("test@example.com"))
            .Throws(new HttpRequestException("Validator service unavailable"));

        var request = new CreateUserRequest { Email = "test@example.com" };

        // Act + Assert
        Assert.Throws<HttpRequestException>(() => _userService.CreateUser(request));
    }
}
```
````
