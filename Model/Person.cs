using System.ComponentModel.DataAnnotations;

namespace Sample.Model
{
    public class Person
    {
        [Key]
        public string Name { get; set; } = "";
        public short Age { get; set; }
        public string City { get; set; } = "";
    }

}
