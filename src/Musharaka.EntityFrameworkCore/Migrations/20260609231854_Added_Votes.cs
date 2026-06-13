using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Musharaka.Migrations
{
    /// <inheritdoc />
    public partial class Added_Votes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppVotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AnswerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TargetType = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppVotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppVotes_AppAnswers_AnswerId",
                        column: x => x.AnswerId,
                        principalTable: "AppAnswers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AppVotes_AppQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "AppQuestions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppVotes_AnswerId",
                table: "AppVotes",
                column: "AnswerId");

            migrationBuilder.CreateIndex(
                name: "IX_AppVotes_QuestionId",
                table: "AppVotes",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_AppVotes_UserId_AnswerId",
                table: "AppVotes",
                columns: new[] { "UserId", "AnswerId" },
                unique: true,
                filter: "[AnswerId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AppVotes_UserId_QuestionId",
                table: "AppVotes",
                columns: new[] { "UserId", "QuestionId" },
                unique: true,
                filter: "[QuestionId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppVotes");
        }
    }
}
