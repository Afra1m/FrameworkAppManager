using Task1Framework.Models;

namespace Task1Framework.Validators;

public static class ItemValidator
{
    public static List<string> Validate(CreateItemRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Name))
            errors.Add("Name is required.");
        else if (request.Name.Length > 100)
            errors.Add("Name must not exceed 100 characters.");

        if (request.Price < 0)
            errors.Add("Price must be non-negative.");
        else if (request.Price > 1_000_000)
            errors.Add("Price must not exceed 1,000,000.");

        if (request.Description?.Length > 500)
            errors.Add("Description must not exceed 500 characters.");

        return errors;
    }
}