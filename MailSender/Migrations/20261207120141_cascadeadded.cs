using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MailSender.Migrations
{
    /// <inheritdoc />
    public partial class cascadeadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MailAttachments_MailTemplates_MailTemplateTemplateId",
                table: "MailAttachments");

            migrationBuilder.AddForeignKey(
                name: "FK_MailAttachments_MailTemplates_MailTemplateTemplateId",
                table: "MailAttachments",
                column: "MailTemplateTemplateId",
                principalTable: "MailTemplates",
                principalColumn: "TemplateId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MailAttachments_MailTemplates_MailTemplateTemplateId",
                table: "MailAttachments");

            migrationBuilder.AddForeignKey(
                name: "FK_MailAttachments_MailTemplates_MailTemplateTemplateId",
                table: "MailAttachments",
                column: "MailTemplateTemplateId",
                principalTable: "MailTemplates",
                principalColumn: "TemplateId");
        }
    }
}
