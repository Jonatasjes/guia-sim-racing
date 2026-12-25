using FluentMigrator;
using GuiaSimRacing.Domain.Links;
using System.Data;

namespace GuiaSimRacing.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.PRODUCT_SLUG_AND_REVIEW_DATE, "Adding the product slug and the review publication date")]
public class Version0000015 : ForwardOnlyMigration
{
    public override void Up()
    {
        Alter.Table("Products")
            .AddColumn("Slug").AsString(ProductSlug.MAX_LENGTH).Nullable()
            .AddColumn("ReviewPublishedAt").AsCustom("timestamp with time zone").Nullable();

        Execute.WithConnection(FillSlugs);

        Alter.Column("Slug").OnTable("Products").AsString(ProductSlug.MAX_LENGTH).NotNullable();
        Create.Index("IX_Products_Slug").OnTable("Products").OnColumn("Slug").Ascending().WithOptions().Unique();

        // A data real dos reviews já escritos não foi guardada: todos ficam com a de agora.
        Execute.Sql(@"
            UPDATE ""Products"" SET ""ReviewPublishedAt"" = now()
            WHERE COALESCE(""ReviewContent"", '') <> '' OR COALESCE(""YoutubeUrl"", '') <> '';");
    }

    private static void FillSlugs(IDbConnection connection, IDbTransaction transaction)
    {
        var products = new List<(Guid Id, string Name, string Sku)>();

        using (var select = connection.CreateCommand())
        {
            select.Transaction = transaction;
            select.CommandText = @"SELECT ""Id"", ""Name"", ""Sku"" FROM ""Products"" ORDER BY ""Sku""";

            using var reader = select.ExecuteReader();

            while (reader.Read())
                products.Add((reader.GetGuid(0), reader.GetString(1), reader.GetString(2)));
        }

        var taken = new HashSet<string>();

        foreach (var (id, name, sku) in products)
        {
            using var update = connection.CreateCommand();
            update.Transaction = transaction;
            update.CommandText = @"UPDATE ""Products"" SET ""Slug"" = @slug WHERE ""Id"" = @id";
            AddParameter(update, "slug", ProductSlug.Create(name, sku, taken));
            AddParameter(update, "id", id);
            update.ExecuteNonQuery();
        }
    }

    private static void AddParameter(IDbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
