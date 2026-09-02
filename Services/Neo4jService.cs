using Neo4j.Driver;

namespace BankingFraudAI.Services;

public class Neo4jService : IAsyncDisposable
{
    private readonly IDriver _driver;

    public Neo4jService(
        string uri,
        string username,
        string password)
    {
        _driver =
            GraphDatabase.Driver(
                uri,
                AuthTokens.Basic(
                    username,
                    password));
    }

    public async Task<List<Dictionary<string, object>>>
        ExecuteReadAsync(
            string cypher,
            IDictionary<string, object>? parameters = null)
    {
        await using var session =
            _driver.AsyncSession();

        var result =
            await session.ExecuteReadAsync(
                async tx =>
                {
                    var cursor =
                        await tx.RunAsync(
                            cypher,
                            parameters ??
                            new Dictionary<string, object>());

                    var records =
                        await cursor.ToListAsync();

                    return records
                        .Select(record =>
                            record.Keys.ToDictionary(
                                key => key,
                                key => record[key]))
                        .ToList();
                });

        return result;
    }

    public async Task ExecuteWriteAsync(
        string cypher,
        IDictionary<string, object>? parameters = null)
    {
        await using var session =
            _driver.AsyncSession();

        await session.ExecuteWriteAsync(
            async tx =>
            {
                await tx.RunAsync(
                    cypher,
                    parameters ??
                    new Dictionary<string, object>());
            });
    }

    public async ValueTask DisposeAsync()
    {
        await _driver.DisposeAsync();
    }
}