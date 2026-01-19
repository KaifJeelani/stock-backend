using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.model
{
  public class Comment
  {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public int? Stock { get; set; }
        public int? StockId { get; set; }

        public  AppUser AppUser {get;set;}
        public string? AppUserId {get;set;}
    }
}
