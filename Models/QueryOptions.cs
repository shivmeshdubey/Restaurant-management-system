using System.Linq.Expressions;

namespace TequilasRestaurant.Models
{
    public class QueryOptions<T> where T : class
    {
        public Expression<Func<T, Object>> OrderBy { get; set; } = null!;
        public Expression<Func<T, bool>> Where { get; set; } = null!;

        public string [] includes { get; set; } = Array.Empty<string>();
        public string Includes
        {
            get => string.Join(",", includes);
            set => includes = value.Split(',', StringSplitOptions.RemoveEmptyEntries);
        }
        public string[] getIncludes()
        {
            return includes;
        }
        public bool HasWhere => Where != null && !string.IsNullOrEmpty(Where.ToString());
        public bool HasOrderBy => OrderBy != null && !string.IsNullOrEmpty(OrderBy.ToString());

    }
}