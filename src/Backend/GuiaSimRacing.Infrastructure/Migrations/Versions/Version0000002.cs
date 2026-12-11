using FluentMigrator;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.TABLE_CATEGORIES, "Creating Categories and ProductCategories tables")]
public class Version0000002 : ForwardOnlyMigration
{
    public override void Up()
    {
        Create.Table("Categories")
            .WithColumn("Id").AsGuid().PrimaryKey().NotNullable()
            .WithColumn("Name").AsString(100).NotNullable();

        Execute.Sql(@"CREATE UNIQUE INDEX ""IX_Categories_Name"" ON ""Categories"" (lower(""Name""));");

        Create.Table("ProductCategories")
            .WithColumn("ProductId").AsGuid().NotNullable().PrimaryKey("PK_ProductCategories")
                .ForeignKey("FK_ProductCategories_Products_ProductId", "Products", "Id").OnDelete(System.Data.Rule.Cascade)
            .WithColumn("CategoryId").AsGuid().NotNullable().PrimaryKey("PK_ProductCategories")
                .ForeignKey("FK_ProductCategories_Categories_CategoryId", "Categories", "Id").OnDelete(System.Data.Rule.Cascade);

        Create.Index("IX_ProductCategories_CategoryId").OnTable("ProductCategories").OnColumn("CategoryId");

        // Migra as categorias que já estavam gravadas como texto no produto.
        Execute.Sql(@"
            INSERT INTO ""Categories"" (""Id"", ""Name"")
            SELECT gen_random_uuid(), ""Name""
            FROM (
                SELECT DISTINCT ON (lower(trim(""Category""))) trim(""Category"") AS ""Name""
                FROM ""Products""
                WHERE ""Category"" IS NOT NULL AND trim(""Category"") <> ''
                ORDER BY lower(trim(""Category""))
            ) AS existing;

            INSERT INTO ""ProductCategories"" (""ProductId"", ""CategoryId"")
            SELECT product.""Id"", category.""Id""
            FROM ""Products"" product
            JOIN ""Categories"" category ON lower(category.""Name"") = lower(trim(product.""Category""));");

        Delete.Column("Category").FromTable("Products");
    }
}
