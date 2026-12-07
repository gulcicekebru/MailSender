using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MailSender.Migrations
{
    /// <inheritdoc />
    public partial class migrate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MailAttachments",
                columns: table => new
                {
                    MailAttachmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<byte>(type: "tinyint", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MailTemplateTemplateId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MailAttachments", x => x.MailAttachmentId);
                    table.ForeignKey(
                        name: "FK_MailAttachments_MailTemplates_MailTemplateTemplateId",
                        column: x => x.MailTemplateTemplateId,
                        principalTable: "MailTemplates",
                        principalColumn: "TemplateId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_MailAttachments_MailTemplateTemplateId",
                table: "MailAttachments",
                column: "MailTemplateTemplateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MailAttachments");
        }
    }
}
