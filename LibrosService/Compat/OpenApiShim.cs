using System;
using System.Collections.Generic;

namespace Microsoft.OpenApi.Models
{
    public class OpenApiInfo
    {
        public string? Title { get; set; }
        public string? Version { get; set; }
    }

    public enum SecuritySchemeType
    {
        Http,
        ApiKey,
        OAuth2,
        OpenIdConnect
    }

    public enum ParameterLocation
    {
        Query,
        Header,
        Path,
        Cookie
    }

    public enum ReferenceType
    {
        SecurityScheme
    }

    public class OpenApiReference
    {
        public ReferenceType Type { get; set; }
        public string? Id { get; set; }
    }

    public class OpenApiSecurityScheme
    {
        public string? Name { get; set; }
        public SecuritySchemeType Type { get; set; }
        public string? Scheme { get; set; }
        public string? BearerFormat { get; set; }
        public ParameterLocation In { get; set; }
        public string? Description { get; set; }
        public OpenApiReference? Reference { get; set; }
    }

    public class OpenApiSecurityRequirement : Dictionary<OpenApiSecurityScheme, IList<string>>
    {
        public OpenApiSecurityRequirement() : base(new OpenApiSecuritySchemeComparer()) { }
    }

    internal class OpenApiSecuritySchemeComparer : IEqualityComparer<OpenApiSecurityScheme>
    {
        public bool Equals(OpenApiSecurityScheme? x, OpenApiSecurityScheme? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null || y is null) return false;
            if (x.Reference is null || y.Reference is null) return false;
            return x.Reference.Type == y.Reference.Type && string.Equals(x.Reference.Id, y.Reference.Id, StringComparison.Ordinal);
        }

        public int GetHashCode(OpenApiSecurityScheme obj)
        {
            var key = obj.Reference?.Type.ToString() + ":" + (obj.Reference?.Id ?? string.Empty);
            return key.GetHashCode();
        }
    }
}
