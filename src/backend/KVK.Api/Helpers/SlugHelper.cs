namespace KVK.Api.Helpers;

public static class SlugHelper
{
    public static string Generate(string input)
    {
        var slug = input.Trim().ToLowerInvariant();
        slug = slug.Replace(" ", "-");
        slug = string.Concat(slug.Where(c => char.IsLetterOrDigit(c) || c == '-'));
        return slug;
    }
}
