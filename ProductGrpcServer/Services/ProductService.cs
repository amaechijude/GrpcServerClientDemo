using Grpc.Core;

namespace ProductGrpcServer.Services;

public class ProductService : ProductRpc.ProductRpcBase
{
    public override async Task<ProductGrpcResponse> CreateProductGrpc(
        CreateProductGrpcRequest request,
        ServerCallContext context
    )
    {
        var (valid, error) = Validate(request);
        if (valid == false)
        {
            return new ProductGrpcResponse { Success = false, Error = error };
        }
        var id = ProductDbList.Database.Count + 1;

        var newProduct = new ProductDb
        {
            Id = id,
            Name = request.Name,
            Price = request.Price,
            CreatedAt = DateTimeOffset.UtcNow,
        };
        ProductDbList.Database.Add(newProduct);
        return MapResponses(newProduct);
    }

    public override async Task<ProductGrpcResponse> GetProductByIdGrpc(
        GetProductByIdGrpcRequest request,
        ServerCallContext context
    )
    {
        var product = ProductDbList.Database.FirstOrDefault(p => p.Id == request.Id);
        return MapResponses(product);
    }

    public override async Task<ListProductGrpcResponse> ListGetProductGrpc(
        ListProductGrpcRequest request,
        ServerCallContext context
    )
    {
        var products = ProductDbList.Database.Select(p => MapResponses(p)).ToList();

        return products.Count == 0
            ? new ListProductGrpcResponse { Success = false, Error = "Product list empt" }
            : new ListProductGrpcResponse { Success = true, Products = { products } };
    }

    public override async Task<ProductGrpcResponse> UpdateProductGrpc(
        UpdateProductGrpcRequest request,
        ServerCallContext context
    )
    {
        var product = ProductDbList.Database.FirstOrDefault(p => p.Id == request.Id);

        product?.Price = request.Price;
        return MapResponses(product);
    }

    public override async Task<ProductGrpcResponse> DeleteProductGrpc(
        GetProductByIdGrpcRequest request,
        ServerCallContext context
    )
    {
        var product = ProductDbList.Database.FirstOrDefault(p => p.Id == request.Id);
        ProductDbList.Database.Remove(product!);
        return MapResponses(product);
    }

    private static ProductGrpcResponse MapResponses(ProductDb? db)
    {
        return db is null
            ? new ProductGrpcResponse { Success = false, Error = "Product not found" }
            : new ProductGrpcResponse
            {
                Id = db.Id,
                Name = db.Name,
                Price = db.Price,
                CreatedAt = db.CreatedAt.ToString(),
                Success = true,
            };
    }

    private static (bool succes, string error) Validate(CreateProductGrpcRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return (false, $"{nameof(request.Name)} cannont be empty");
        if (request.Name.Length < 3)
            return (false, $"{nameof(request.Name)}  should be more at least 3 characters");

        if (request.Price < 100)
            return (false, $"{nameof(request.Price)} should not be less than 100");

        return (true, "");
    }
}

public class ProductDb
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public required double Price { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
}

public static class ProductDbList
{
    public static readonly List<ProductDb> Database = [];
}
