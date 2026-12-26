using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataImport.Migrations
{
    /// <inheritdoc />
    public partial class AddSanctionAliases : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SanctionAliases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SanctionDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AliasUid = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Category = table.Column<byte>(type: "tinyint", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanctionAliases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SanctionAliases_SanctionDetails_SanctionDetailId",
                        column: x => x.SanctionDetailId,
                        principalTable: "SanctionDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SanctionAliases_SanctionDetailId_AliasUid",
                table: "SanctionAliases",
                columns: new[] { "SanctionDetailId", "AliasUid" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SanctionAliases");
        }
    }
}
