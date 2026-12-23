
using NovaStore.Modules.Catalog.Domain.Exceptions;

namespace NovaStore.Modules.Catalog.Domain.Entities;

public class Category
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public Guid? ParentCategoryId { get; private set; }

    public bool IsActive { get; private set; } = true;

    private Category()
    {
    }

    public Category(string name, string slug, string? description = null)
    {
        Id = Guid.NewGuid();

        SetName(name);
        SetSlug(slug);
        SetDescription(description);
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Category name is required.", nameof(name));

        var normalizedName = name.Trim();

        if (normalizedName.Length > 150)
            throw new ArgumentException(
                "Category name cannot exceed 150 characters.", nameof(name));

        Name = normalizedName;
    }

    public void SetSlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            throw new ArgumentException(
                "Category slug is required.", nameof(slug));

        var normalizedSlug = slug.Trim().ToLowerInvariant();

        if (normalizedSlug.Length > 180)
            throw new ArgumentException(
                "Category slug cannot exceed 180 characters.", nameof(slug));

        Slug = normalizedSlug;
    }

    public void SetDescription(string? description)
    {
        var normalizedDescription = description?.Trim();

        if (normalizedDescription?.Length > 1000)
            throw new ArgumentException(
                "Category description cannot exceed 1000 characters.",
                nameof(description));

        Description = string.IsNullOrEmpty(normalizedDescription)
            ? null
            : normalizedDescription;
    }

    public void SetParentCategoryId(Guid? parentCategoryId)
    {
        if (parentCategoryId == Guid.Empty)
            throw new ArgumentException(
                "Parent category ID cannot be empty.",
                nameof(parentCategoryId));

        if (parentCategoryId == Id)
            throw new DomainException(
                "A category cannot be its own parent.");

        ParentCategoryId = parentCategoryId;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
