using SQLite;
using SQLiteNetExtensions.Attributes;

namespace RusuTudorLab7.Models
{
    public class ShopList
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        [MaxLength(250), Unique]
        public string Description { get; set; }

        public DateTime Date { get; set; }

        // Cheia straina catre Shop
        [ForeignKey(typeof(Shop))]
        public int ShopID { get; set; }
    }
}