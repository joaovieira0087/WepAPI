using System.ComponentModel.DataAnnotations;

namespace webAPI.model
{
    public class Employee
    {
        [Key]

        public int id { get; private set; }
        public string name { get; private set; }
        public int age { get; private set; }
        public string photo { get; private set; }
    }
}
