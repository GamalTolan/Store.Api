using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Store.Infrastructure.Seeding;

public class JsonSeeder
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };
    public static async Task SeedEmpityAsync<TEntity, TModel>
        (DbSet<TEntity> dbSet,
        string fileName, Func<TModel, TEntity> map,
        CancellationToken ct) where TEntity : BaseEntity
    {
        if (await dbSet.AnyAsync(ct))
            return;
        var path = Path.Combine(AppContext.BaseDirectory, "Seeding", "Data", fileName);
        Console.WriteLine($"Looking for seed file at: {path}");

        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Seed file not found: {path}");
        }

        await using var stream = File.OpenRead(path);
        var models = await JsonSerializer.DeserializeAsync<List<TModel>>(stream, Options, ct);
        if (models is null || models.Count == 0) return;
        await dbSet.AddRangeAsync(models.Select(map), ct);

    }
    public static async Task SeedEmpityFromUrlAsync<TEntity, TModel>(
    DbSet<TEntity> dbSet,
    string url,
    Func<TModel, TEntity> map,
    HttpClient httpClient,
    CancellationToken ct) where TEntity : BaseEntity
    {
        if (await dbSet.AnyAsync(ct))
            return;
        await using var stream = await httpClient.GetStreamAsync(url, ct);
        var models = await JsonSerializer.DeserializeAsync<List<TModel>>(stream, Options, ct);
        if (models is null || models.Count == 0)
            return;
        await dbSet.AddRangeAsync(models.Select(map), ct);
    }

}