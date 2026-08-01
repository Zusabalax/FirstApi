using Microsoft.EntityFrameworkCore;


namespace FirstApi.Infraestrutura
{
    public class ConectionCoontext : DbContext
    {
        public DbSet<Aluno> Alunos { get; set; }


      protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        
        => optionsBuilder.UseNpgsql("Host=localhost;" +
                                    "Port=5432; " +
                                    "Database=teste;" +
                                    "Username=postgres;" +
                                    "Password=zusabalax123");

    }
        
}
