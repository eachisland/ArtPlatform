using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtPlatformProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPrivateConversationsAndArtworkVisibility : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_AspNetUsers_ApplicationUserId",
                table: "Comments");

            migrationBuilder.DropIndex(
                name: "IX_Comments_ApplicationUserId",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Comments");

            migrationBuilder.Sql("""
                UPDATE [Artworks]
                SET [Visibility] = CASE
                    WHEN UPPER(TRIM([Visibility])) COLLATE Latin1_General_100_BIN2 = N'PUBLIC' THEN N'Public'
                    ELSE N'Private'
                END;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Visibility",
                table: "Artworks",
                type: "nvarchar(7)",
                maxLength: 7,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "Conversations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstParticipantId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SecondParticipantId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversations", x => x.Id);
                    table.CheckConstraint("CK_Conversations_ParticipantOrder", "[FirstParticipantId] COLLATE Latin1_General_100_BIN2 < [SecondParticipantId] COLLATE Latin1_General_100_BIN2 AND [FirstParticipantId] <> [SecondParticipantId]");
                    table.ForeignKey(
                        name: "FK_Conversations_AspNetUsers_FirstParticipantId",
                        column: x => x.FirstParticipantId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Conversations_AspNetUsers_SecondParticipantId",
                        column: x => x.SecondParticipantId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConversationId = table.Column<int>(type: "int", nullable: false),
                    SentByFirstParticipant = table.Column<bool>(type: "bit", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_Conversations_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Artworks_Visibility",
                table: "Artworks",
                sql: "([Visibility] COLLATE Latin1_General_100_BIN2 = N'Public' AND DATALENGTH([Visibility]) = 12) OR ([Visibility] COLLATE Latin1_General_100_BIN2 = N'Private' AND DATALENGTH([Visibility]) = 14)");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_FirstParticipantId_SecondParticipantId",
                table: "Conversations",
                columns: new[] { "FirstParticipantId", "SecondParticipantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_SecondParticipantId",
                table: "Conversations",
                column: "SecondParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ConversationId_SentAt_Id",
                table: "Messages",
                columns: new[] { "ConversationId", "SentAt", "Id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "Conversations");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Artworks_Visibility",
                table: "Artworks");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Comments",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Visibility",
                table: "Artworks",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(7)",
                oldMaxLength: 7);

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ApplicationUserId",
                table: "Comments",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_AspNetUsers_ApplicationUserId",
                table: "Comments",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
