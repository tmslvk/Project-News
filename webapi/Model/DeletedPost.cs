using WebApp.Models;

namespace webapi.Model
{
    public class DeletedPost
    {
        public int Id { get; set; }
        public int PostId { get; set; } 
        public Post Post{ get; set; } = null!;
        public DateTime DeletionTime { get; set; } = DateTime.Now;
        public DateTime ExpiresTime { get; set; } = DateTime.Today.AddMonths(1);
    }
}
