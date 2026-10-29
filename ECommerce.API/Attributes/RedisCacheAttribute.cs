using Azure.Core;
using ECommerce.Application.Contract;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using System.Text;

namespace ECommerce.API.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int durationInSec;
        public RedisCacheAttribute( int durationInSec=60)
        {
            this.durationInSec = durationInSec;

        }
        // this method is called before the action method is executed. You can implement caching logic here.
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //get the cache service from the dependency injection container
            var cacheservice = context.HttpContext.RequestServices.GetRequiredService<IcacheService>();

            // create a cache key based on the request path and query string
            var cacheKay = CreateCacheKey(context.HttpContext.Request); 

            var data = await cacheservice.GetDataAsync(cacheKay);
            //if data exists in cache =>
            if (!string.IsNullOrEmpty(data))
            {
                context.Result = new ContentResult()
                {
                    Content = data,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;

            }
            var executedConnntext = await next.Invoke();
            if (executedConnntext.Result is OkObjectResult { Value: not null } ok)
            {
                await cacheservice.SetDataAsync(cacheKay, ok.Value, TimeSpan.FromSeconds(80));


            }
           
        }
        private static string CreateCacheKey(HttpRequest request)
        {
            var key = new StringBuilder();
            key.Append(request.Path);
            if (request.Query.Any())
            {
                key.Append("?");
                //https://localhost:7215/api/products?
                foreach (var (k, v) in request.Query.OrderBy(x => x.Key))
                {
                    key.Append(k).Append("=").Append(v).Append("&");
                    //https://localhost:7215/api/products?TypeId=1&BrandId=2
                    //https://localhost:7215/api/products?BrandId=2&TypeId=1
                }

            }
            return key.ToString();
        }
       
    }
}

  
