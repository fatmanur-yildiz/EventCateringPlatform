namespace Catering.Mvc.Models.ViewModels
{
    public class PaginatedList<T>
    {
        public List<T> Items { get; set; } = new List<T>();

        public int PageIndex { get; set; }

        public int TotalPages { get; set; }

        public int TotalItems { get; set; }

        public bool HasPreviousPage
        {
            get
            {
                return PageIndex > 1;
            }
        }

        public bool HasNextPage
        {
            get
            {
                return PageIndex < TotalPages;
            }
        }

        public static PaginatedList<T> Create(IEnumerable<T> source, int pageIndex, int pageSize)
        {
            var list = source.ToList();
            var count = list.Count;

            if (pageIndex < 1)
            {
                pageIndex = 1;
            }

            var totalPages = (int)Math.Ceiling(count / (double)pageSize);

            var items = list
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PaginatedList<T>
            {
                Items = items,
                PageIndex = pageIndex,
                TotalPages = totalPages == 0 ? 1 : totalPages,
                TotalItems = count
            };
        }
    }
}