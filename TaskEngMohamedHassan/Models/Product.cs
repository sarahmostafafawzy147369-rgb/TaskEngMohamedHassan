using System.ComponentModel.DataAnnotations;

namespace TaskEngMohamedHassan.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public Category Category { get; set; }  
    }
   
    public enum Category
    {
        Dairy,
        Snacks
    }
}
