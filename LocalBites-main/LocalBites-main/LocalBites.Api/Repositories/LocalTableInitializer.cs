using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

namespace LocalBites.Api.Repositories;

public static class LocalTableInitializer
{
    public static async Task EnsureCreatedAsync(IAmazonDynamoDB client, string name)
    {
        try
        {
            await client.DescribeTableAsync(new DescribeTableRequest { TableName = name });
        }
        catch (ResourceNotFoundException)
        {
            await client.CreateTableAsync(new CreateTableRequest
            {
                TableName = name,
                BillingMode = BillingMode.PAY_PER_REQUEST,
                KeySchema = new()
                {
                    new() { AttributeName = "ResourceType", KeyType = KeyType.HASH },
                    new() { AttributeName = "Id", KeyType = KeyType.RANGE }
                },
                AttributeDefinitions = new()
                {
                    new() { AttributeName = "ResourceType", AttributeType = ScalarAttributeType.S },
                    new() { AttributeName = "Id", AttributeType = ScalarAttributeType.S }
                }
            });
        }
    }
}
