using Baker.WebApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace Baker.WebApi.Context
{
    public class BakerContext :DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=LAPTOP-STV56C8K\\SQLEXPRESS;initial catalog=DbBakerAkademiq ;integrated Security = true ; trustservercertificate=true");
            //bağlantı adresini tutuyor
        }

        public DbSet <Chef> Chefs { get; set; }
        public DbSet <Feature> Features { get; set; }

        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet <Category> Categories { get; set; }
        public DbSet <Product> Products { get; set; }               //tekil olan şu an oluşan entitie adı çoğul olan sql e nasıl aktarılacağı


    }
}
