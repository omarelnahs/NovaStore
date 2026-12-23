using NovaStore.Modules.Catalog.Application.DTOs.Products;
using NovaStore.Modules.Catalog.Application.Exceptions;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.ActivateProduct;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.AddProductImage;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.AddProductVariant;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.ChangeProductVariantStatus;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.CreateProduct;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.DeleteProductVariant;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.MoveProductToDraft;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.SetPrimaryProductImage;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProduct;
using NovaStore.Modules.Catalog.Application.Features.Products.Commands.UpdateProductVariant;
using NovaStore.Modules.Catalog.Application.Features.Products.Queries.GetAllProducts;
using NovaStore.Modules.Catalog.Domain.Entities;
using NovaStore.Modules.Catalog.Domain.Enums;
using NovaStore.Modules.Catalog.Domain.Exceptions;
using NovaStore.Modules.Catalog.UnitTests.Fakes;

namespace NovaStore.Modules.Catalog.UnitTests.Application;

public sealed class ProductHandlersTests
{
    [Fact]
    public async Task CreateAndUpdateProduct_ValidAndFailureCases()
    {
        var categoryRepo = new FakeCategoryRepository();
        var category = new Category("Phones", "phones");
        categoryRepo.Categories.Add(category);
        var productRepo = new FakeProductRepository();
        var uow = new FakeUnitOfWork();

        var createHandler = new CreateProductHandler(productRepo, categoryRepo, uow);
        var created = await createHandler.HandleAsync(new CreateProductCommand(
            new CreateProductRequest(category.Id, "Phone 1", "phone-1", "Desc")));

        Assert.Equal("Phone 1", created.Name);
        Assert.Equal(ProductStatus.Draft, created.Status);

        await Assert.ThrowsAsync<ValidationException>(() =>
            createHandler.HandleAsync(new CreateProductCommand(
                new CreateProductRequest(Guid.Empty, "P", "p", null))));

        await Assert.ThrowsAsync<NotFoundException>(() =>
            createHandler.HandleAsync(new CreateProductCommand(
                new CreateProductRequest(Guid.NewGuid(), "P", "p", null))));

        await Assert.ThrowsAsync<ConflictException>(() =>
            createHandler.HandleAsync(new CreateProductCommand(
                new CreateProductRequest(category.Id, "Phone 2", "phone-1", null))));

        var updateHandler = new UpdateProductHandler(productRepo, categoryRepo, uow);
        var updated = await updateHandler.HandleAsync(new UpdateProductCommand(
            created.Id,
            new UpdateProductRequest(category.Id, "Phone 1 Pro", "phone-1-pro", "Updated")));

        Assert.NotNull(updated);
        Assert.Equal("Phone 1 Pro", updated!.Name);
    }

    [Fact]
    public async Task LifecycleHandlers_ActivateAndMoveToDraft()
    {
        var repo = new FakeProductRepository();
        var uow = new FakeUnitOfWork();
        var product = new Product(Guid.NewGuid(), "Phone", "phone");
        repo.Products.Add(product);

        var activate = new ActivateProductHandler(repo, uow);
        var moveToDraft = new MoveProductToDraftHandler(repo, uow);

        Assert.False(await activate.HandleAsync(new ActivateProductCommand(Guid.NewGuid())));
        Assert.False(await moveToDraft.HandleAsync(new MoveProductToDraftCommand(Guid.NewGuid())));
        await Assert.ThrowsAsync<DomainException>(() => activate.HandleAsync(new ActivateProductCommand(product.Id)));

        product.AddVariant(new ProductVariant("SKU-1", 100m));
        Assert.True(await activate.HandleAsync(new ActivateProductCommand(product.Id)));
        Assert.Equal(ProductStatus.Active, product.Status);

        Assert.True(await moveToDraft.HandleAsync(new MoveProductToDraftCommand(product.Id)));
        Assert.Equal(ProductStatus.Draft, product.Status);
    }

    [Fact]
    public async Task AddAndUpdateVariant_ChecksGlobalSkuAndPricing()
    {
        var repo = new FakeProductRepository();
        var uow = new FakeUnitOfWork();
        var p1 = new Product(Guid.NewGuid(), "Phone 1", "phone-1");
        var p2 = new Product(Guid.NewGuid(), "Phone 2", "phone-2");
        p2.AddVariant(new ProductVariant("TAKEN-SKU", 200m));
        repo.Products.AddRange([p1, p2]);

        var addHandler = new AddProductVariantHandler(repo, uow);
        var updateHandler = new UpdateProductVariantHandler(repo, uow);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            addHandler.HandleAsync(new AddProductVariantCommand(
                Guid.NewGuid(),
                new CreateProductVariantRequest("NEW-SKU", 100m, null, null))));

        await Assert.ThrowsAsync<ConflictException>(() =>
            addHandler.HandleAsync(new AddProductVariantCommand(
                p1.Id,
                new CreateProductVariantRequest("taken-sku", 100m, null, null))));

        await Assert.ThrowsAsync<DomainException>(() =>
            addHandler.HandleAsync(new AddProductVariantCommand(
                p1.Id,
                new CreateProductVariantRequest("NEW-SKU", 100m, 90m, null))));

        var added = await addHandler.HandleAsync(new AddProductVariantCommand(
            p1.Id,
            new CreateProductVariantRequest(
                "p1-blk",
                100m,
                150m,
                [new ProductVariantOptionRequest("Color", "Black")])));

        Assert.Equal("P1-BLK", added.SKU);
        Assert.Single(added.Options);

        await Assert.ThrowsAsync<ConflictException>(() =>
            updateHandler.HandleAsync(new UpdateProductVariantCommand(
                p1.Id,
                added.Id,
                new UpdateProductVariantRequest("TAKEN-SKU", 100m, null, null))));

        var updated = await updateHandler.HandleAsync(new UpdateProductVariantCommand(
            p1.Id,
            added.Id,
            new UpdateProductVariantRequest(
                "p1-red",
                120m,
                160m,
                [new ProductVariantOptionRequest("Color", "Red")])));

        Assert.Equal("P1-RED", updated.SKU);
        Assert.Equal("Red", updated.Options[0].Value);
    }

    [Fact]
    public async Task ChangeStatusAndDeleteVariant_EnforcesLastActiveVariantRule()
    {
        var repo = new FakeProductRepository();
        var uow = new FakeUnitOfWork();
        var product = new Product(Guid.NewGuid(), "Phone", "phone");
        var v1 = new ProductVariant("SKU-1", 100m);
        product.AddVariant(v1);
        product.Activate();
        repo.Products.Add(product);

        var statusHandler = new ChangeProductVariantStatusHandler(repo, uow);
        var deleteHandler = new DeleteProductVariantHandler(repo, uow);

        await Assert.ThrowsAsync<DomainException>(() =>
            statusHandler.HandleAsync(new ChangeProductVariantStatusCommand(product.Id, v1.Id, false)));
        await Assert.ThrowsAsync<DomainException>(() =>
            deleteHandler.HandleAsync(new DeleteProductVariantCommand(product.Id, v1.Id)));

        var v2 = new ProductVariant("SKU-2", 120m);
        product.AddVariant(v2);

        await statusHandler.HandleAsync(new ChangeProductVariantStatusCommand(product.Id, v1.Id, false));
        Assert.False(v1.IsActive);

        await deleteHandler.HandleAsync(new DeleteProductVariantCommand(product.Id, v1.Id));
        Assert.Single(product.Variants);
    }

    [Fact]
    public async Task PrimaryImageSwap_UsesTransactionAndTwoSaves()
    {
        var repo = new FakeProductRepository();
        var uow = new FakeUnitOfWork();
        var product = new Product(Guid.NewGuid(), "Phone", "phone");
        repo.Products.Add(product);

        var addHandler = new AddProductImageHandler(repo, uow);
        var setPrimaryHandler = new SetPrimaryProductImageHandler(repo, uow);

        var first = await addHandler.HandleAsync(new AddProductImageCommand(
            product.Id,
            new AddProductImageRequest("https://cdn.example.com/1.jpg", 0, true)));

        Assert.Equal(0, uow.TransactionCalls);
        Assert.Equal(1, uow.SaveChangesCalls);
        Assert.True(first.IsPrimary);

        var second = await addHandler.HandleAsync(new AddProductImageCommand(
            product.Id,
            new AddProductImageRequest("https://cdn.example.com/2.jpg", 1, true)));

        Assert.Equal(1, uow.TransactionCalls);
        Assert.Equal(3, uow.SaveChangesCalls);
        Assert.Single(product.Images, i => i.IsPrimary);
        Assert.True(product.Images.Single(i => i.Id == second.Id).IsPrimary);

        await setPrimaryHandler.HandleAsync(new SetPrimaryProductImageCommand(product.Id, first.Id));
        Assert.Equal(2, uow.TransactionCalls);
        Assert.Equal(5, uow.SaveChangesCalls);
        Assert.True(product.Images.Single(i => i.Id == first.Id).IsPrimary);
        Assert.False(product.Images.Single(i => i.Id == second.Id).IsPrimary);
    }

    [Fact]
    public async Task GetAllProducts_FiltersSortsPaginatesAndValidates()
    {
        var repo = new FakeProductRepository();
        var catA = Guid.NewGuid();
        var catB = Guid.NewGuid();
        var p1 = new Product(catA, "Alpha", "alpha");
        var p2 = new Product(catA, "Gamma", "gamma");
        p2.AddVariant(new ProductVariant("SKU-G", 100m));
        p2.Activate();
        var p3 = new Product(catB, "Beta", "beta");
        repo.Products.AddRange([p1, p2, p3]);

        var handler = new GetAllProductsHandler(repo);

        var byCategory = await handler.HandleAsync(new GetAllProductsQuery(
            CategoryId: catA,
            SortBy: "name",
            SortDirection: "desc"));
        Assert.Equal(2, byCategory.TotalCount);
        Assert.Equal("Gamma", byCategory.Items[0].Name);

        var byStatus = await handler.HandleAsync(new GetAllProductsQuery(Status: ProductStatus.Active));
        Assert.Single(byStatus.Items);
        Assert.Equal("Gamma", byStatus.Items[0].Name);

        var bySearch = await handler.HandleAsync(new GetAllProductsQuery(Search: "bet"));
        Assert.Single(bySearch.Items);
        Assert.Equal("Beta", bySearch.Items[0].Name);

        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new GetAllProductsQuery(Page: 0)));
        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new GetAllProductsQuery(PageSize: 0)));
        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new GetAllProductsQuery(CategoryId: Guid.Empty)));
        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new GetAllProductsQuery(SortBy: "price")));
        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new GetAllProductsQuery(SortDirection: "up")));
    }
}
