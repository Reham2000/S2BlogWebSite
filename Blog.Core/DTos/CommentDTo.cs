using Blog.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Core.DTos
{
    public class CommentDTo
    {

        public int Id { get; set; }
        [Required(ErrorMessage = "Comment Content Is Required")]
        [StringLength(200)] // 1 : 200 Char
        public string Content { get; set; }

        // Relations
        public int PostId { get; set; }
        public string UserId { get; set; }
    }
}
