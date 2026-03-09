using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskTrackingSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MultiTeamMembership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Teams_TeamId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_TeamId",
                table: "Users");

            // Migrate existing team assignments into the new join table BEFORE dropping the column.
            migrationBuilder.Sql(@"
                INSERT INTO UserTeams (UserId, TeamId)
                SELECT Id, TeamId
                FROM Users
                WHERE TeamId IS NOT NULL;
            ");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "Users");

            migrationBuilder.CreateTable(
                name: "UserTeams",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TeamId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTeams", x => new { x.UserId, x.TeamId });
                    table.ForeignKey(
                        name: "FK_UserTeams_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserTeams_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "UserTeams",
                columns: new[] { "TeamId", "UserId" },
                values: new object[,]
                {
                    { new Guid("a0000001-0000-0000-0000-000000000002"), new Guid("b0000001-0000-0000-0000-000000000003") },
                    { new Guid("a0000001-0000-0000-0000-000000000002"), new Guid("b0000001-0000-0000-0000-000000000005") },
                    { new Guid("a0000001-0000-0000-0000-000000000003"), new Guid("b0000001-0000-0000-0000-000000000006") },
                    { new Guid("a0000001-0000-0000-0000-000000000003"), new Guid("b0000001-0000-0000-0000-000000000007") },
                    { new Guid("a0000001-0000-0000-0000-000000000004"), new Guid("b0000001-0000-0000-0000-000000000008") },
                    { new Guid("a0000001-0000-0000-0000-000000000004"), new Guid("b0000001-0000-0000-0000-000000000009") },
                    { new Guid("a0000001-0000-0000-0000-000000000001"), new Guid("b0000001-0000-0000-0000-000000000010") },
                    { new Guid("a0000001-0000-0000-0000-000000000001"), new Guid("b0000001-0000-0000-0000-000000000011") },
                    { new Guid("a0000001-0000-0000-0000-000000000001"), new Guid("b0000001-0000-0000-0000-000000000012") },
                    { new Guid("a0000001-0000-0000-0000-000000000001"), new Guid("b0000001-0000-0000-0000-000000000013") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserTeams_TeamId",
                table: "UserTeams",
                column: "TeamId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserTeams");

            migrationBuilder.AddColumn<Guid>(
                name: "TeamId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000001"),
                column: "TeamId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000003"),
                column: "TeamId",
                value: new Guid("a0000001-0000-0000-0000-000000000002"));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000005"),
                column: "TeamId",
                value: new Guid("a0000001-0000-0000-0000-000000000002"));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000006"),
                column: "TeamId",
                value: new Guid("a0000001-0000-0000-0000-000000000003"));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000007"),
                column: "TeamId",
                value: new Guid("a0000001-0000-0000-0000-000000000003"));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000008"),
                column: "TeamId",
                value: new Guid("a0000001-0000-0000-0000-000000000004"));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000009"),
                column: "TeamId",
                value: new Guid("a0000001-0000-0000-0000-000000000004"));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000010"),
                column: "TeamId",
                value: new Guid("a0000001-0000-0000-0000-000000000001"));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000011"),
                column: "TeamId",
                value: new Guid("a0000001-0000-0000-0000-000000000001"));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000012"),
                column: "TeamId",
                value: new Guid("a0000001-0000-0000-0000-000000000001"));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000013"),
                column: "TeamId",
                value: new Guid("a0000001-0000-0000-0000-000000000001"));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000014"),
                column: "TeamId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000015"),
                column: "TeamId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000016"),
                column: "TeamId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000017"),
                column: "TeamId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000018"),
                column: "TeamId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000019"),
                column: "TeamId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000020"),
                column: "TeamId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000021"),
                column: "TeamId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000022"),
                column: "TeamId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("b0000001-0000-0000-0000-000000000023"),
                column: "TeamId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Users_TeamId",
                table: "Users",
                column: "TeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Teams_TeamId",
                table: "Users",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
