
using System;
using System.Text.Json.Serialization;

namespace CookApp.Domain.Recipes_Data
{
    public sealed record Link
    {
        public Uri Url { get; }

        [JsonConstructor]
        public Link(Uri url)
        {
            if (url is null || !url.IsAbsoluteUri ||
                (url.Scheme != Uri.UriSchemeHttp &&
                 url.Scheme != Uri.UriSchemeHttps))
            {
                throw new ArgumentException(
                    "Ссылка должна быть абсолютной http/https",
                    nameof(url));
            }

            Url = url;
        }

        public Link(string url)
            : this(new Uri(url, UriKind.Absolute))
        {
        }
    }
}
