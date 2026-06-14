using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Musharaka.Migrations
{
    /// <inheritdoc />
    public partial class Added_Community_Join_Requests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppStudyCommunityJoinRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommunityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppStudyCommunityJoinRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppStudyCommunityJoinRequests_AppStudyCommunities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "AppStudyCommunities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppStudyCommunityJoinRequests_CommunityId",
                table: "AppStudyCommunityJoinRequests",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_AppStudyCommunityJoinRequests_CommunityId_UserId",
                table: "AppStudyCommunityJoinRequests",
                columns: new[] { "CommunityId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AppStudyCommunityJoinRequests_UserId",
                table: "AppStudyCommunityJoinRequests",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppStudyCommunityJoinRequests");
        }
    }
}
