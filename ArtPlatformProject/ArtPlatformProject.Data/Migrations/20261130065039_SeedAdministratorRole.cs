using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtPlatformProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdministratorRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM [AspNetRoles] WHERE [NormalizedName] = N'ADMINISTRATOR')
                BEGIN
                    INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
                    VALUES (N'cf3cf7d8-7785-452b-8637-c639f6ea2caf', N'Administrator', N'ADMINISTRATOR', CONVERT(nvarchar(36), NEWID()));
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM [AspNetRoles] WHERE [Id] = N'cf3cf7d8-7785-452b-8637-c639f6ea2caf';
                """);
        }
    }
}
