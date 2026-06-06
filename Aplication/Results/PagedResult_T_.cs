using Domain.Entities;

namespace Aplication.Results;
public class PagedResult<T>
{
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public List<T>? Items { get; set; }

        public static PagedResult<Car> Ok(List<Car> items, int total, int page, int pageSize)
        {
                throw new NotImplementedException();
        }

        public static PagedResult<Dealer> Ok(List<Dealer> items, int total, int page, int pageSize)
        {
                throw new NotImplementedException();
        }
}