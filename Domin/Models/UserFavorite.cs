using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domin.Models
{
    public class UserFavorite
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int BookId { get; set; }
        [ForeignKey("UserId")]
        public AppUser User { get; set; }
        [ForeignKey("BookId")]
        public Book Book { get; set; }
    }
}
