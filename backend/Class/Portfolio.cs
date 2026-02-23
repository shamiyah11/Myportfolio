using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Class



{ [Table("Contacts")]
    public class Portfolio
    {
        [Column("Description", TypeName = "varchar(100)")]
        public string? Description { get; set; } = string.Empty;

        [Column("Date&Time", TypeName = "datetime")]
        public DateTime CreatedAT { get; set; } =DateTime.Now;
    }
}