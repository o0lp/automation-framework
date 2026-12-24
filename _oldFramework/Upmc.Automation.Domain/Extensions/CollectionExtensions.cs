using System.Collections.Specialized;
using System.Web;

namespace Upmc.Automation.Domain.Extensions;

/// <summary>
/// Provides extension methods for working with collections in the 
/// <c>Upmc.Automation.Domain.Extensions</c> namespace.
/// </summary>
public static class CollectionExtensions
{
    extension(NameValueCollection nvc)
    {
        /// <summary>
        /// Converts a <paramref name="nvc">NameValueCollection</paramref>/> to a query string
        /// </summary>
        /// <returns>A static string of characters</returns>
        public string ToQueryString()
        {
            var array = (
                from key in nvc.AllKeys
                from value in nvc.GetValues(key)
                select $"{HttpUtility.UrlEncode(key)}={HttpUtility.UrlEncode(value)}"
            ).ToArray();
            return $"/?{string.Join("&", array)}";
        }

        /// <summary>
        /// Converts a <paramref name="nvc">NameValueCollection</paramref>/> to a query string
        /// </summary>
        /// <param name="prefix"></param>
        /// <returns>A static string of characters</returns>
        public string ToQueryStringWithPrefix(string prefix = "?")
        {
            var array = (from key in nvc.AllKeys
                         let value = nvc[key]
                         let encoded = $"{HttpUtility.UrlEncode(key, Encoding.UTF8)}={HttpUtility.UrlEncode(value, Encoding.UTF8)}"
                         select true switch
                         {
                             { } when value.HasValue(" ") => encoded.Replace("+", "%20"),
                             _ => encoded
                         }).ToArray();
            return $"{prefix}{string.Join("&", array)}";
        }
    }
}