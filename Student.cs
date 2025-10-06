namespace Buoi6
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Student")]
    public partial class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int st_id { get; set; }

        [Column(TypeName = "text")]
        public string st_name { get; set; }

        public double? st_point { get; set; }

        public int fa_id { get; set; }

        public virtual Faculty Faculty { get; set; }
    }
}
