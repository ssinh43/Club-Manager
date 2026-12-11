using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace clubmanager.Migrations
{
    public partial class AddAccountLinksToClubRecords : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "ClubMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "JoinRequests",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE members
                SET [UserId] = accounts.[UserID]
                FROM [ClubMembers] AS members
                INNER JOIN (
                    SELECT LOWER(LTRIM(RTRIM([Email]))) AS NormalizedEmail, MIN([UserID]) AS [UserID]
                    FROM [tblUser]
                    WHERE NULLIF(LTRIM(RTRIM([Email])), N'') IS NOT NULL
                    GROUP BY LOWER(LTRIM(RTRIM([Email])))
                    HAVING COUNT(*) = 1
                ) AS accounts
                    ON accounts.NormalizedEmail = LOWER(LTRIM(RTRIM(members.[Email])))
                WHERE members.[UserId] IS NULL;

                UPDATE requests
                SET [UserId] = accounts.[UserID]
                FROM [JoinRequests] AS requests
                INNER JOIN (
                    SELECT LOWER(LTRIM(RTRIM([Email]))) AS NormalizedEmail, MIN([UserID]) AS [UserID]
                    FROM [tblUser]
                    WHERE NULLIF(LTRIM(RTRIM([Email])), N'') IS NOT NULL
                    GROUP BY LOWER(LTRIM(RTRIM([Email])))
                    HAVING COUNT(*) = 1
                ) AS accounts
                    ON accounts.NormalizedEmail = LOWER(LTRIM(RTRIM(requests.[Email])))
                WHERE requests.[UserId] IS NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_ClubMembers_UserId",
                table: "ClubMembers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_JoinRequests_UserId",
                table: "JoinRequests",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClubMembers_tblUser_UserId",
                table: "ClubMembers",
                column: "UserId",
                principalTable: "tblUser",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_JoinRequests_tblUser_UserId",
                table: "JoinRequests",
                column: "UserId",
                principalTable: "tblUser",
                principalColumn: "UserID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClubMembers_tblUser_UserId",
                table: "ClubMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_JoinRequests_tblUser_UserId",
                table: "JoinRequests");

            migrationBuilder.DropIndex(
                name: "IX_ClubMembers_UserId",
                table: "ClubMembers");

            migrationBuilder.DropIndex(
                name: "IX_JoinRequests_UserId",
                table: "JoinRequests");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ClubMembers");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "JoinRequests");
        }
    }
}
