using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskKTD.Model
{
    internal class User
    {
        [Key]
        public int userId { get; set; }
        [Required]
        public string name { get; set; }
        [Required]
        public int password { get; set; }
        public string? email { get; set; }
        public string? role { get; set; }
    }
}
