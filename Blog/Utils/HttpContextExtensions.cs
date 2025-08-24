namespace Blog.Utils
{
    public static class HttpContextExtensions
    {
        public static string GetReturnUrl(this HttpContext context) 
        {
            ArgumentNullException.ThrowIfNull(context);
            return context.Request.Path + context.Request.QueryString; 
        }
    }
}
