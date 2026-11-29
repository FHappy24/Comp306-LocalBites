using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using LocalBites.Api.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LocalBites.Api.Repositories;

public sealed class DynamoRepository<T>(IAmazonDynamoDB client, IConfiguration config)
    : IRepository<T> where T : Resource
{
    private readonly string _table = config["DynamoDB:TableName"] ?? "LocalBites";
    private static string ResourceType => typeof(T).Name;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private static Dictionary<string, AttributeValue> Key(string id) => new()
    {
        ["ResourceType"] = new() { S = ResourceType },
        ["Id"] = new() { S = id }
    };

    private static Dictionary<string, AttributeValue> ToItem(T item)
    {
        var attributes = Document.FromJson(JsonSerializer.Serialize(item, JsonOptions))
            .ToAttributeMap();
        attributes["ResourceType"] = new AttributeValue { S = ResourceType };
        attributes["Id"] = new AttributeValue { S = item.Id };
        return attributes;
    }

    private static T FromItem(Dictionary<string, AttributeValue> item) =>
        JsonSerializer.Deserialize<T>(Document.FromAttributeMap(item).ToJson(), JsonOptions)
        ?? throw new InvalidOperationException("Invalid stored resource.");

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
    {
        var results = new List<T>();
        var request = new QueryRequest
        {
            TableName = _table,
            KeyConditionExpression = "#type = :type",
            ExpressionAttributeNames = new() { ["#type"] = "ResourceType" },
            ExpressionAttributeValues = new() { [":type"] = new() { S = ResourceType } },
            ConsistentRead = true
        };

        QueryResponse response;
        do
        {
            response = await client.QueryAsync(request, ct);
            if (response.Items is not null)
                results.AddRange(response.Items.Select(FromItem));
            request.ExclusiveStartKey = response.LastEvaluatedKey;
        } while (response.LastEvaluatedKey is { Count: > 0 });

        return results;
    }

    public async Task<T?> GetAsync(string id, CancellationToken ct = default)
    {
        var response = await client.GetItemAsync(new GetItemRequest
        {
            TableName = _table, Key = Key(id), ConsistentRead = true
        }, ct);
        return response.Item is { Count: > 0 } ? FromItem(response.Item) : null;
    }

    public Task<bool> CreateAsync(T item, CancellationToken ct = default) =>
        PutAsync(item, "attribute_not_exists(#id)", ct);

    public Task<bool> ReplaceAsync(T item, CancellationToken ct = default) =>
        PutAsync(item, "attribute_exists(#id)", ct);

    private async Task<bool> PutAsync(T item, string condition, CancellationToken ct)
    {
        try
        {
            await client.PutItemAsync(new PutItemRequest
            {
                TableName = _table,
                Item = ToItem(item),
                ConditionExpression = condition,
                ExpressionAttributeNames = new() { ["#id"] = "Id" }
            }, ct);
            return true;
        }
        catch (ConditionalCheckFailedException) { return false; }
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
    {
        try
        {
            await client.DeleteItemAsync(new DeleteItemRequest
            {
                TableName = _table,
                Key = Key(id),
                ConditionExpression = "attribute_exists(#id)",
                ExpressionAttributeNames = new() { ["#id"] = "Id" }
            }, ct);
            return true;
        }
        catch (ConditionalCheckFailedException) { return false; }
    }
}
