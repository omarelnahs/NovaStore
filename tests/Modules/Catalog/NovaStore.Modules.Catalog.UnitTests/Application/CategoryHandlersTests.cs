using NovaStore.Modules.Catalog.Application.DTOs.Categories;
using NovaStore.Modules.Catalog.Application.Exceptions;
using NovaStore.Modules.Catalog.Application.Features.Categories.Commands.CreateCategory;
using NovaStore.Modules.Catalog.Application.Features.Categories.Commands.DeleteCategory;
using NovaStore.Modules.Catalog.Application.Features.Categories.Commands.UpdateCategory;
using NovaStore.Modules.Catalog.Application.Features.Categories.Queries.GetAllCategories;
using NovaStore.Modules.Catalog.Domain.Entities;
using NovaStore.Modules.Catalog.UnitTests.Fakes;

namespace NovaStore.Modules.Catalog.UnitTests.Application;

public sealed class CategoryHandlersTests
{
    [Fact]
    public async Task CreateCategory_HappyPath_SavesAndReturnsDto()
    {
        var repo = new FakeCategoryRepository();
        var uow = new FakeUnitOfWork();
        var handler = new CreateCategoryHandler(repo, uow);

        var dto = await handler.HandleAsync(
            new CreateCategoryCommand(new CreateCategoryRequest("Phones", "phones", "Smartphones", null)));

        Assert.Equal("Phones", dto.Name);
        Assert.Equal("phones", dto.Slug);
        Assert.Equal(1, uow.SaveChangesCalls);
        Assert.Single(repo.Categories);
    }

    [Fact]
    public async Task CreateCategory_DuplicateSlug_ThrowsConflictException()
    {
        var repo = new FakeCategoryRepository();
        repo.Categories.Add(new Category("Phones", "phones"));
        var handler = new CreateCategoryHandler(repo, new FakeUnitOfWork());

        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.HandleAsync(new CreateCategoryCommand(
                new CreateCategoryRequest("Mobile", "PHONES", null, null))));
    }

    [Fact]
    public async Task CreateCategory_MissingParent_ThrowsNotFoundException()
    {
        var handler = new CreateCategoryHandler(new FakeCategoryRepository(), new FakeUnitOfWork());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new CreateCategoryCommand(
                new CreateCategoryRequest("Phones", "phones", null, Guid.NewGuid()))));
    }

    [Fact]
    public async Task CreateCategory_EmptyParentGuid_ThrowsValidationException()
    {
        var handler = new CreateCategoryHandler(new FakeCategoryRepository(), new FakeUnitOfWork());

        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new CreateCategoryCommand(
                new CreateCategoryRequest("Phones", "phones", null, Guid.Empty))));
    }

    [Fact]
    public async Task UpdateCategory_NotFound_ReturnsNull()
    {
        var handler = new UpdateCategoryHandler(new FakeCategoryRepository(), new FakeUnitOfWork());

        var result = await handler.HandleAsync(new UpdateCategoryCommand(
            Guid.NewGuid(),
            new UpdateCategoryRequest("Phones", "phones", null, null)));

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateCategory_DuplicateSlug_ThrowsConflictException()
    {
        var repo = new FakeCategoryRepository();
        var catA = new Category("A", "slug-a");
        var catB = new Category("B", "slug-b");
        repo.Categories.AddRange([catA, catB]);
        var handler = new UpdateCategoryHandler(repo, new FakeUnitOfWork());

        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.HandleAsync(new UpdateCategoryCommand(
                catB.Id,
                new UpdateCategoryRequest("B", "slug-a", null, null))));
    }

    [Fact]
    public async Task UpdateCategory_SelfParent_ThrowsValidationException()
    {
        var repo = new FakeCategoryRepository();
        var cat = new Category("A", "slug-a");
        repo.Categories.Add(cat);
        var handler = new UpdateCategoryHandler(repo, new FakeUnitOfWork());

        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new UpdateCategoryCommand(
                cat.Id,
                new UpdateCategoryRequest("A", "slug-a", null, cat.Id))));
    }

    [Fact]
    public async Task UpdateCategory_CircularHierarchy_ThrowsConflictException()
    {
        var repo = new FakeCategoryRepository();
        var a = new Category("A", "a");
        var b = new Category("B", "b");
        b.SetParentCategoryId(a.Id);
        var c = new Category("C", "c");
        c.SetParentCategoryId(b.Id);
        repo.Categories.AddRange([a, b, c]);

        var handler = new UpdateCategoryHandler(repo, new FakeUnitOfWork());

        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.HandleAsync(new UpdateCategoryCommand(
                a.Id,
                new UpdateCategoryRequest("A", "a", null, c.Id))));
    }

    [Fact]
    public async Task DeleteCategory_HappyPath_AndFailureCases()
    {
        var repo = new FakeCategoryRepository();
        var uow = new FakeUnitOfWork();
        var handler = new DeleteCategoryHandler(repo, uow);

        Assert.False(await handler.HandleAsync(new DeleteCategoryCommand(Guid.NewGuid())));

        var withProducts = new Category("WithProducts", "with-products");
        repo.Categories.Add(withProducts);
        repo.ProductsCategoryIds.Add(withProducts.Id);
        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.HandleAsync(new DeleteCategoryCommand(withProducts.Id)));

        var parent = new Category("Parent", "parent");
        var child = new Category("Child", "child");
        child.SetParentCategoryId(parent.Id);
        repo.Categories.AddRange([parent, child]);
        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.HandleAsync(new DeleteCategoryCommand(parent.Id)));

        Assert.True(await handler.HandleAsync(new DeleteCategoryCommand(child.Id)));
        Assert.Equal(1, uow.SaveChangesCalls);
    }

    [Fact]
    public async Task GetAllCategories_FiltersAndPaginatesCorrectly()
    {
        var repo = new FakeCategoryRepository();
        var root1 = new Category("Electronics", "electronics");
        var root2 = new Category("Apparel", "apparel");
        root2.Deactivate();
        var child1 = new Category("Phones", "phones");
        child1.SetParentCategoryId(root1.Id);
        var child2 = new Category("Laptops", "laptops");
        child2.SetParentCategoryId(root1.Id);
        repo.Categories.AddRange([root1, root2, child1, child2]);

        var handler = new GetAllCategoriesHandler(repo);

        var roots = await handler.HandleAsync(new GetAllCategoriesQuery(RootOnly: true, PageSize: 10));
        Assert.Equal(2, roots.TotalCount);
        Assert.Equal(1, roots.TotalPages);

        var activeChildren = await handler.HandleAsync(
            new GetAllCategoriesQuery(Page: 1, PageSize: 1, ParentCategoryId: root1.Id, IsActive: true));
        Assert.Equal(2, activeChildren.TotalCount);
        Assert.Equal(2, activeChildren.TotalPages);
        Assert.True(activeChildren.HasNextPage);
        Assert.False(activeChildren.HasPreviousPage);
        Assert.Single(activeChildren.Items);

        var searched = await handler.HandleAsync(new GetAllCategoriesQuery(Search: "lap"));
        Assert.Single(searched.Items);
        Assert.Equal("Laptops", searched.Items[0].Name);
    }

    [Fact]
    public async Task GetAllCategories_InvalidParameters_ThrowsValidationException()
    {
        var handler = new GetAllCategoriesHandler(new FakeCategoryRepository());

        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new GetAllCategoriesQuery(Page: 0)));
        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new GetAllCategoriesQuery(PageSize: 101)));
        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new GetAllCategoriesQuery(ParentCategoryId: Guid.Empty)));
        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new GetAllCategoriesQuery(ParentCategoryId: Guid.NewGuid(), RootOnly: true)));
        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new GetAllCategoriesQuery(SortDirection: "invalid")));
    }
}
