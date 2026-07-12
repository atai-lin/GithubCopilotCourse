using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BasicWebApiSample.Migrations
{
    /// <inheritdoc />
    public partial class SeedTodoItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TodoItems",
                columns: new[] { "Id", "IsCompleted", "Title" },
                values: new object[,]
                {
                    { 1, true, "完成 ASP.NET Core Web API 範例" },
                    { 2, true, "建立 SQL Server 資料表" },
                    { 3, false, "測試 GET /api/todos" },
                    { 4, false, "測試 POST /api/todos" },
                    { 5, false, "查看 Swagger API 文件" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TodoItems",
                keyColumn: "Id",
                keyValues: new object[] { 1, 2, 3, 4, 5 });
        }
    }
}
