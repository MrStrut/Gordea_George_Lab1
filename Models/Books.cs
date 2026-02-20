using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gordea_George_Lab1.Models
{
    public class Book
    {
        public int ID { get; set; }

        [Display(Name = "Book Title")]
        public string Title { get; set; }

        [Column(TypeName = "decimal(6, 2)")]
        public decimal Price { get; set; }

        [DataType(DataType.Date)]
        public DateTime PublishingDate { get; set; }

        // Cheie străină și proprietate de navigare către Publisher
        public int? PublisherID { get; set; }
        public Publisher? Publisher { get; set; }

        // Cheie străină și proprietate de navigare către Author (din sarcina finală)
        public int? AuthorID { get; set; }
        public Author? Author { get; set; }
    }
}