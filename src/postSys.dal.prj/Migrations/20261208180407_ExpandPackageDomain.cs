using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PostSys.Dal.Migrations
{
    /// <inheritdoc />
    public partial class ExpandPackageDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_packages_postman_package_postman_id",
                table: "packages");

            migrationBuilder.AlterColumn<Guid>(
                name: "package_postman_id",
                table: "packages",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "package_apartment",
                table: "packages",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "package_building",
                table: "packages",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "1");

            migrationBuilder.AddColumn<string>(
                name: "package_city",
                table: "packages",
                type: "character varying(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "Не указан");

            migrationBuilder.AddColumn<string>(
                name: "package_street",
                table: "packages",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "Не указана");

            migrationBuilder.AddColumn<double>(
                name: "package_width",
                table: "packages",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<Guid>(
                name: "package_recipient_client_id",
                table: "packages",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE packages
                SET package_recipient_client_id = package_client_id
                WHERE package_recipient_client_id IS NULL;
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "package_recipient_client_id",
                table: "packages",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.Sql(
                """
                UPDATE packages
                SET package_status = 'Delivered'
                WHERE package_status = 'End';
                """);

            migrationBuilder.CreateIndex(
                name: "ix_packages_package_recipient_client_id",
                table: "packages",
                column: "package_recipient_client_id");

            migrationBuilder.AddForeignKey(
                name: "fk_packages_clients_package_recipient_client_id",
                table: "packages",
                column: "package_recipient_client_id",
                principalTable: "clients",
                principalColumn: "client_id");

            migrationBuilder.AddForeignKey(
                name: "fk_packages_postman_package_postman_id",
                table: "packages",
                column: "package_postman_id",
                principalTable: "postmen",
                principalColumn: "postman_id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE packages
                SET package_status = 'End'
                WHERE package_status = 'Delivered';
                """);

            migrationBuilder.DropForeignKey(
                name: "fk_packages_clients_package_recipient_client_id",
                table: "packages");

            migrationBuilder.DropForeignKey(
                name: "fk_packages_postman_package_postman_id",
                table: "packages");

            migrationBuilder.DropIndex(
                name: "ix_packages_package_recipient_client_id",
                table: "packages");

            migrationBuilder.DropColumn(
                name: "package_apartment",
                table: "packages");

            migrationBuilder.DropColumn(
                name: "package_building",
                table: "packages");

            migrationBuilder.DropColumn(
                name: "package_city",
                table: "packages");

            migrationBuilder.DropColumn(
                name: "package_recipient_client_id",
                table: "packages");

            migrationBuilder.DropColumn(
                name: "package_street",
                table: "packages");

            migrationBuilder.DropColumn(
                name: "package_width",
                table: "packages");

            migrationBuilder.AlterColumn<Guid>(
                name: "package_postman_id",
                table: "packages",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "fk_packages_postman_package_postman_id",
                table: "packages",
                column: "package_postman_id",
                principalTable: "postmen",
                principalColumn: "postman_id");
        }
    }
}