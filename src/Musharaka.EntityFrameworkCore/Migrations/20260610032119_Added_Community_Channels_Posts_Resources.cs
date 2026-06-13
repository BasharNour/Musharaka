using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Musharaka.Migrations
{
    /// <inheritdoc />
    public partial class Added_Community_Channels_Posts_Resources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JoinCode",
                table: "AppStudyCommunities",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Rules",
                table: "AppStudyCommunities",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "AppCommunityChannels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommunityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsReadOnly = table.Column<bool>(type: "bit", nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppCommunityChannels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppCommunityChannels_AppStudyCommunities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "AppStudyCommunities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AppCommunityResources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommunityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Url = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppCommunityResources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppCommunityResources_AppStudyCommunities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "AppStudyCommunities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AppCommunityPosts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommunityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChannelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: false),
                    IsPinned = table.Column<bool>(type: "bit", nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppCommunityPosts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppCommunityPosts_AppCommunityChannels_ChannelId",
                        column: x => x.ChannelId,
                        principalTable: "AppCommunityChannels",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AppCommunityPosts_AppStudyCommunities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "AppStudyCommunities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppCommunityChannels_CommunityId",
                table: "AppCommunityChannels",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_AppCommunityPosts_ChannelId",
                table: "AppCommunityPosts",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_AppCommunityPosts_CommunityId_ChannelId",
                table: "AppCommunityPosts",
                columns: new[] { "CommunityId", "ChannelId" });

            migrationBuilder.CreateIndex(
                name: "IX_AppCommunityResources_CommunityId",
                table: "AppCommunityResources",
                column: "CommunityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppCommunityPosts");

            migrationBuilder.DropTable(
                name: "AppCommunityResources");

            migrationBuilder.DropTable(
                name: "AppCommunityChannels");

            migrationBuilder.DropColumn(
                name: "JoinCode",
                table: "AppStudyCommunities");

            migrationBuilder.DropColumn(
                name: "Rules",
                table: "AppStudyCommunities");
        }
    }
}
