
using System;
using System.Text.Json.Serialization;

namespace CookApp.Domain.Recipes_Data
{
    public sealed record Photo
    {
        public Uri Url { get; }

        [JsonConstructor]
        public Photo(Uri url)
        {
            if (url is null || !url.IsAbsoluteUri ||
                (url.Scheme != Uri.UriSchemeHttp &&
                 url.Scheme != Uri.UriSchemeHttps))
            {
                throw new ArgumentException(
                    "Ссылка на фото должна быть абсолютной http/https",
                    nameof(url));
            }

            Url = url;
        }

        public Photo(string url)
            : this(new Uri(url, UriKind.Absolute))
        {
        }
    }
}
