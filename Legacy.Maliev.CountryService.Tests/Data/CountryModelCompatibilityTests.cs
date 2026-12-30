using System.Data;
using Legacy.Maliev.CountryService.Data;
using Legacy.Maliev.CountryService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Legacy.Maliev.CountryService.Tests.Data;

public sealed class CountryModelCompatibilityTests
{
    [Fact]
    public void CountryModel_MatchesMigrationSnapshotWithoutConnecting()
    {
        var options = new DbContextOptionsBuilder<CountryDbContext>()
            .UseNpgsql("Host=localhost;Database=unused;Username=unused")
            .Options;
        using var context = new CountryDbContext(options);

        Assert.Equal(ConnectionState.Closed, context.Database.GetDbConnection().State);
        Assert.False(context.Database.HasPendingModelChanges());
        Assert.Equal(ConnectionState.Closed, context.Database.GetDbConnection().State);
    }

    /// <summary>Checks both nullable timestamp conversions before any database precision reduction.</summary>
    [Theory]
    [InlineData(nameof(Country.CreatedDate))]
    [InlineData(nameof(Country.ModifiedDate))]
    public void CountryTimestamp_UtcAndImportedValues_PreserveNullableWallClockTicks(string propertyName)
    {
        var options = new DbContextOptionsBuilder<CountryDbContext>()
            .UseNpgsql("Host=localhost;Database=unused;Username=unused")
            .Options;
        using var context = new CountryDbContext(options);

        Assert.Equal(ConnectionState.Closed, context.Database.GetDbConnection().State);
        var property = context.Model.FindEntityType(typeof(Country))!.FindProperty(propertyName)!;
        Assert.True(property.IsNullable);
        var converter = property.GetTypeMapping().Converter;
        Assert.NotNull(converter);
        Assert.Null(converter.ConvertToProvider(null));
        Assert.Null(converter.ConvertFromProvider(null));

        var utc = new DateTime(2024, 2, 29, 23, 59, 59, DateTimeKind.Utc).AddTicks(1_234_567);
        var stored = Assert.IsType<DateTime>(converter.ConvertToProvider(utc));
        Assert.Equal(utc.Ticks, stored.Ticks);
        Assert.Equal(DateTimeKind.Unspecified, stored.Kind);

        var imported = Assert.IsType<DateTime>(converter.ConvertFromProvider(stored));
        Assert.Equal(utc.Ticks, imported.Ticks);
        Assert.Equal(DateTimeKind.Unspecified, imported.Kind);
        Assert.Equal(ConnectionState.Closed, context.Database.GetDbConnection().State);
    }

    [Fact]
    public void CountryMapping_PreservesLegacyTableAndColumnContract()
    {
        var options = new DbContextOptionsBuilder<CountryDbContext>()
            .UseNpgsql("Host=localhost;Database=unused;Username=unused")
            .Options;
        using var context = new CountryDbContext(options);

        var entity = context.Model.FindEntityType(typeof(Country));
        Assert.NotNull(entity);
        Assert.Equal("Country", entity.GetTableName());
        var table = StoreObjectIdentifier.Table("Country", null);
        Assert.Equal("ID", entity.FindProperty(nameof(Country.Id))!.GetColumnName(table));
        Assert.Equal(50, entity.FindProperty(nameof(Country.Name))!.GetMaxLength());
        Assert.Equal(50, entity.FindProperty(nameof(Country.Continent))!.GetMaxLength());
        Assert.Equal(30, entity.FindProperty(nameof(Country.CountryCode))!.GetMaxLength());
        Assert.Equal(2, entity.FindProperty(nameof(Country.Iso2))!.GetMaxLength());
        Assert.Equal(3, entity.FindProperty(nameof(Country.Iso3))!.GetMaxLength());

        var created = entity.FindProperty(nameof(Country.CreatedDate))!;
        var modified = entity.FindProperty(nameof(Country.ModifiedDate))!;
        Assert.Equal("timestamp without time zone", created.GetColumnType());
        Assert.Equal("timestamp without time zone", modified.GetColumnType());
        Assert.Equal("CURRENT_TIMESTAMP AT TIME ZONE 'UTC'", created.GetDefaultValueSql());
        Assert.Equal("CURRENT_TIMESTAMP AT TIME ZONE 'UTC'", modified.GetDefaultValueSql());
    }
}
