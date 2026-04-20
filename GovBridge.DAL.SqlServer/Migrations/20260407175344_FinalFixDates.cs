using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GovBridge.DAL.SqlServer.Migrations
{
    public partial class FinalFixDates : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // USERS CƏDVƏLİ
            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedDate",
                table: "Users",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DeletedDate",
                table: "Users",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            // SERVICES CƏDVƏLİ
            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedDate",
                table: "Services",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DeletedDate",
                table: "Services",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            // DOCUMENT TYPES CƏDVƏLİ
            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedDate",
                table: "DocumentTypes",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DeletedDate",
                table: "DocumentTypes",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            // APPLICATIONS CƏDVƏLİ
            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedDate",
                table: "Applications",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DeletedDate",
                table: "Applications",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            // APPFILES CƏDVƏLİ
            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedDate",
                table: "AppFiles",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DeletedDate",
                table: "AppFiles",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Bura toxunmağa ehtiyac yoxdur
        }
    }
}