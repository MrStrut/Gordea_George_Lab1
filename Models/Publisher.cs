using System.Collections.Generic;

namespace Gordea_George_Lab1.Models
{
    public class Publisher
    {
        public int ID { get; set; }
        public string PublisherName { get; set; }
        public ICollection<Book>? Books { get; set; } // navigation property
    }
}