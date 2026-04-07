using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FCI_Sohag.Data.Migrations
{
    /// <inheritdoc />
    public partial class mm11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Message",
                table: "SupportMessages");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "SupportMessages",
                newName: "SentAt");

            migrationBuilder.AddColumn<string>(
                name: "Content",
                table: "SupportMessages",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReceiverId",
                table: "SupportMessages",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupportMessages_ReceiverId",
                table: "SupportMessages",
                column: "ReceiverId");

            migrationBuilder.AddForeignKey(
                name: "FK_SupportMessages_AspNetUsers_ReceiverId",
                table: "SupportMessages",
                column: "ReceiverId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupportMessages_AspNetUsers_ReceiverId",
                table: "SupportMessages");

            migrationBuilder.DropIndex(
                name: "IX_SupportMessages_ReceiverId",
                table: "SupportMessages");

            migrationBuilder.DropColumn(
                name: "Content",
                table: "SupportMessages");

            migrationBuilder.DropColumn(
                name: "ReceiverId",
                table: "SupportMessages");

            migrationBuilder.RenameColumn(
                name: "SentAt",
                table: "SupportMessages",
                newName: "CreatedAt");

            migrationBuilder.AddColumn<string>(
                name: "Message",
                table: "SupportMessages",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");
        }
    }
}
