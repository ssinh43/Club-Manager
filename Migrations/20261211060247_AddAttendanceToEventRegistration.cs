using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace clubmanager.Migrations
{
    /// <inheritdoc />
    public partial class AddAttendanceToEventRegistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AttendedDate",
                table: "EventRegistrations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAttended",
                table: "EventRegistrations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "EventRegistrations",
                type: "nvarchar(max)",
                nullable: true);

            // Các đăng ký tạo từ trước (nút Join của main) chưa có trạng thái
            migrationBuilder.Sql(
                "UPDATE EventRegistrations SET Status = N'Đã đăng ký' WHERE Status IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttendedDate",
                table: "EventRegistrations");

            migrationBuilder.DropColumn(
                name: "IsAttended",
                table: "EventRegistrations");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "EventRegistrations");
        }
    }
}