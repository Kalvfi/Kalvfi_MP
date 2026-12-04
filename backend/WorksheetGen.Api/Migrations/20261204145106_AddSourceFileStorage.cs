using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorksheetGen.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSourceFileStorage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "SourceDocuments",
                newName: "UploadedAt");

            migrationBuilder.AlterColumn<string>(
                name: "ExtractedText",
                table: "SourceDocuments",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "StorageKey",
                table: "SourceDocuments",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StorageKey",
                table: "SourceDocuments");

            migrationBuilder.RenameColumn(
                name: "UploadedAt",
                table: "SourceDocuments",
                newName: "CreatedAt");

            migrationBuilder.AlterColumn<string>(
                name: "ExtractedText",
                table: "SourceDocuments",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }
    }
}
