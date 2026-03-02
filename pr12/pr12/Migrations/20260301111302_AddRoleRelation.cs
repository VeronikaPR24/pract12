using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace pr12.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.foreign_keys 
                           WHERE name = 'FK_Users_Roles_RoleId')
                BEGIN
                    ALTER TABLE Users DROP CONSTRAINT FK_Users_Roles_RoleId
                END");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes 
                           WHERE name = 'IX_Users_RoleId' AND object_id = OBJECT_ID('Users'))
                BEGIN
                    DROP INDEX IX_Users_RoleId ON Users
                END");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "Users");

            migrationBuilder.AddColumn<int>(
                name: "RoleId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Title" },
                values: new object[,]
                {
                    { "Пользователь" },
                    { "Администратор" },
                    { "Менеджер" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Roles_RoleId",
                table: "Users",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Roles_RoleId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_RoleId",
                table: "Users");

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Title",
                keyValue: "Пользователь");

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Title",
                keyValue: "Администратор");

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Title",
                keyValue: "Менеджер");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "Users");
        }
    }
}