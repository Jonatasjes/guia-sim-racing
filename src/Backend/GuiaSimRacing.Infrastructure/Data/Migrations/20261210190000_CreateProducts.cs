using GuiaSimRacing.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GuiaSimRacing.Infrastructure.Data.Migrations;

[DbContext(typeof(GuiaSimRacingDbContext))]
[Migration("20261210190000_CreateProducts")]
public partial class CreateProducts : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                brand = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                model = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                tier = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                review_content = table.Column<string>(type: "text", nullable: true),
                youtube_url = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.id);
                table.CheckConstraint(
                    "CK_Products_Tier",
                    "tier IN ('entry', 'intermediate', 'professional')");
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Products");
    }
}
