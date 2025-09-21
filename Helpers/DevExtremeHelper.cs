using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;

namespace AngularDemoAPI.Helpers
{
    public static class DevExtremeHelper
    {
        public static async Task<LoadResult> ApplyLoadOptionsAsync<T>(
            IQueryable<T> query,
            DataSourceLoadOptionsBase loadOptions)
        {
            return await DataSourceLoader.LoadAsync(query, loadOptions);
        }
    }
}
