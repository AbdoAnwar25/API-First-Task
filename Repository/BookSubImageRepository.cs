using APIFirstTask.Data;
using APIFirstTask.Models;

namespace APIFirstTask.Repository
{
    public class BookSubImageRepository : Repository<BookSubImage> , IBookSubImageRepository
    {
        public BookSubImageRepository(ApplicationDbContext context) : base(context)
        {
        }

        public void RemoveRange(IEnumerable<BookSubImage> BookSubImages )
        {
            _Context.RemoveRange(BookSubImages);
        }
    }
}
