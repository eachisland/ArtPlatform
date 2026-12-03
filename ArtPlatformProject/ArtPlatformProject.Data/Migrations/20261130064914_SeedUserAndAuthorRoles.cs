using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtPlatformProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedUserAndAuthorRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
                SELECT [Role].[Id], [Role].[Name], [Role].[NormalizedName], CONVERT(nvarchar(36), NEWID())
                FROM (VALUES
                    (N'864127ea-642e-4d0c-a396-dcdf2696e91d', N'User', N'USER'),
                    (N'685c8be1-9be1-4129-bd69-166bb7eb4499', N'Author', N'AUTHOR')
                ) AS [Role] ([Id], [Name], [NormalizedName])
                WHERE NOT EXISTS (
                    SELECT 1 FROM [AspNetRoles] AS [Existing]
                    WHERE [Existing].[NormalizedName] = [Role].[NormalizedName]
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM [AspNetRoles]
                WHERE [Id] IN (N'864127ea-642e-4d0c-a396-dcdf2696e91d', N'685c8be1-9be1-4129-bd69-166bb7eb4499');
                """);
        }
    }
}
