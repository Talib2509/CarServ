using Castle.DynamicProxy;
using App.CORE.CrossCuttingconcerns.Caching;
using App.CORE.Utilities.Interceptors;
using App.CORE.Utilities.IoC;
using Microsoft.Extensions.DependencyInjection;


namespace App.CORE.Aspects.Autofac.Caching
{
    public class CacheRemoveAspect : MethodInterception
    {
        private string _pattern;
        private ICacheManager _cacheManager;

        public CacheRemoveAspect(string pattern)
        {
            _pattern = pattern;
            _cacheManager = ServiceTool.ServiceProvider.GetService<ICacheManager>();
        }

        protected override void OnSuccess(IInvocation invocation)
        {
            _cacheManager.RemoveByPattern(_pattern);
        }
    }
}
