using MoviesAPI.Domain.Common;

namespace MoviesAPI.Domain.Entities;

public class Country : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string EnglishName { get; set; } = string.Empty;
}
