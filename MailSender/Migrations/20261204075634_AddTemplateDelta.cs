using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MailSender.Migrations
{
    /// <inheritdoc />
    public partial class AddTemplateDelta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TemplateDelta",
                table: "MailTemplates",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TemplateDelta",
                table: "MailTemplates");
        }
    }
}
