using System.Web;

namespace TBYS_WebParts
{
    internal static class TasinmazListeGezintisi
    {
        internal static string Listeden(string url) => ParametreyiTasi(url, "Auth", "ListeAuth");

        internal static string Detaya(string url) => ParametreyiTasi(url, "ListeAuth", "ListeAuth");

        internal static string Listeye(string url) => ParametreyiTasi(url, "ListeAuth", "Auth");

        private static string ParametreyiTasi(string url, string kaynak, string hedef)
        {
            string auth = HttpContext.Current.Request.QueryString[kaynak];
            if (auth == null) return url;

            return url + (url.Contains("?") ? "&" : "?") + hedef + "=" + HttpUtility.UrlEncode(auth);
        }
    }
}
