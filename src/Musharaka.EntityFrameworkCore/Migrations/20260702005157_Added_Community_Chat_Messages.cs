using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Musharaka.Migrations
{
    /// <inheritdoc />
    public partial class Added_Community_Chat_Messages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppCommunityChatMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommunityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChannelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReplyToMessageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Body = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    IsPinned = table.Column<bool>(type: "bit", nullable: false),
                    PinnedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PinnedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppCommunityChatMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppCommunityChatMessages_AppCommunityChannels_ChannelId",
                        column: x => x.ChannelId,
                        principalTable: "AppCommunityChannels",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AppCommunityChatMessages_AppStudyCommunities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "AppStudyCommunities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AppCommunityChatAttachments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommunityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChannelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MessageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BlobName = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppCommunityChatAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppCommunityChatAttachments_AppCommunityChatMessages_MessageId",
                        column: x => x.MessageId,
                        principalTable: "AppCommunityChatMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppCommunityChatAttachments_CommunityId_ChannelId",
                table: "AppCommunityChatAttachments",
                columns: new[] { "CommunityId", "ChannelId" });

            migrationBuilder.CreateIndex(
                name: "IX_AppCommunityChatAttachments_MessageId",
                table: "AppCommunityChatAttachments",
                column: "MessageId");

            migrationBuilder.CreateIndex(
                name: "IX_AppCommunityChatMessages_ChannelId_CreationTime",
                table: "AppCommunityChatMessages",
                columns: new[] { "ChannelId", "CreationTime" });

            migrationBuilder.CreateIndex(
                name: "IX_AppCommunityChatMessages_ChannelId_IsPinned_PinnedAt",
                table: "AppCommunityChatMessages",
                columns: new[] { "ChannelId", "IsPinned", "PinnedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_AppCommunityChatMessages_CommunityId",
                table: "AppCommunityChatMessages",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_AppCommunityChatMessages_ReplyToMessageId",
                table: "AppCommunityChatMessages",
                column: "ReplyToMessageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppCommunityChatAttachments");

            migrationBuilder.DropTable(
                name: "AppCommunityChatMessages");
        }
    }
}
