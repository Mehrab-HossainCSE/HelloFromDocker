using System.ComponentModel.DataAnnotations.Schema;

namespace HelloFromDocker.Domain
{
    [Table("students")]
    public class Student
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("age")]
        public int Age { get; set; }
    }
}
