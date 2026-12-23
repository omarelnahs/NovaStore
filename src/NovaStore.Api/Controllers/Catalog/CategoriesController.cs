using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovaStore.BuildingBlocks.Authorization;
using NovaStore.Modules.Catalog.Application.DTOs.Categories;
using NovaStore.BuildingBlocks.Pagination;
using NovaStore.Modules.Catalog.Application.Features.Categories.Commands.CreateCategory;
using NovaStore.Modules.Catalog.Application.Features.Categories.Commands.UpdateCategory;
using NovaStore.Modules.Catalog.Application.Features.Categories.Commands.ChangeCategoryStatus;
using NovaStore.Modules.Catalog.Application.Features.Categories.Commands.DeleteCategory;
using NovaStore.Modules.Catalog.Application.Features.Categories.Queries.GetAllCategories;
using NovaStore.Modules.Catalog.Application.Features.Categories.Queries.GetCategoryById;
using NovaStore.Modules.Catalog.Application.Features.Categories.Queries.GetCategoryBySlug;

namespace NovaStore.Api.Controllers.Catalog;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController : ControllerBase
{
    private readonly CreateCategoryHandler _createCategoryHandler;
    private readonly GetAllCategoriesHandler _getAllCategoriesHandler;
    private readonly GetCategoryByIdHandler _getCategoryByIdHandler;
    private readonly GetCategoryBySlugHandler _getCategoryBySlugHandler;
    private readonly UpdateCategoryHandler _updateCategoryHandler;
    private readonly ChangeCategoryStatusHandler _changeCategoryStatusHandler;
    private readonly DeleteCategoryHandler _deleteCategoryHandler;

    public CategoriesController(
        CreateCategoryHandler createCategoryHandler,
        GetAllCategoriesHandler getAllCategoriesHandler,
        GetCategoryByIdHandler getCategoryByIdHandler,
        GetCategoryBySlugHandler getCategoryBySlugHandler,
        UpdateCategoryHandler updateCategoryHandler,
        ChangeCategoryStatusHandler changeCategoryStatusHandler,
        DeleteCategoryHandler deleteCategoryHandler)
    {
        _createCategoryHandler = createCategoryHandler;
        _getAllCategoriesHandler = getAllCategoriesHandler;
        _getCategoryByIdHandler = getCategoryByIdHandler;
        _getCategoryBySlugHandler = getCategoryBySlugHandler;
        _updateCategoryHandler = updateCategoryHandler;
        _changeCategoryStatusHandler = changeCategoryStatusHandler;
        _deleteCategoryHandler = deleteCategoryHandler;
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCategoryCommand(request);

        var category = await _createCategoryHandler.HandleAsync(
            command,
            cancellationToken);

        return Created(
            $"/api/categories/{category.Id}",
            category);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<CategoryDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] Guid? parentCategoryId = null,
        [FromQuery] bool rootOnly = false,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? search = null,
        [FromQuery] string? sortDirection = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllCategoriesQuery(
            page,
            pageSize,
            parentCategoryId,
            rootOnly,
            isActive,
            search,
            sortDirection);

        var categories = await _getAllCategoriesHandler.HandleAsync(
            query,
            cancellationToken);

        return Ok(categories);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CategoryDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetCategoryByIdQuery(id);

        var category = await _getCategoryByIdHandler.HandleAsync(
            query,
            cancellationToken);

        if (category is null)
            return NotFound();

        return Ok(category);
    }
    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetBySlug(
        string slug,
        CancellationToken cancellationToken)
    {
        var category = await _getCategoryBySlugHandler.HandleAsync(
            new GetCategoryBySlugQuery(slug),
            cancellationToken);

        if (category is null)
            return NotFound();

        return Ok(category);
    }
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
       Guid id,
        [FromBody] UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var category = await _updateCategoryHandler.HandleAsync(
            new UpdateCategoryCommand(id, request),
            cancellationToken);

        if (category is null)
            return NotFound();

        return Ok(category);
    }
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [FromBody] ChangeCategoryStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _changeCategoryStatusHandler.HandleAsync(
            new ChangeCategoryStatusCommand(id, request.IsActive),
            cancellationToken);

        if (!result)
            return NotFound();

        return NoContent();
    }
    [Authorize(Roles = RoleNames.Admin)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await _deleteCategoryHandler.HandleAsync(
            new DeleteCategoryCommand(id),
            cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}