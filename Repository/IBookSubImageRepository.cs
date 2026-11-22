using APIFirstTask.Models;

namespace APIFirstTask.Repository
{
    public interface IBookSubImageRepository : IRepository<BookSubImage>
    {
        void RemoveRange(IEnumerable<BookSubImage> BookSubImages);
    }
}
