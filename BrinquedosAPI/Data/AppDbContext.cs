using Microsoft.EntityFrameworkCore;
using BrinquedosAPI.Models;

namespace BrinquedosAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Brinquedo> Brinquedos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Brinquedo>(entity =>
            {
                // Nome em MAIÚSCULAS para o Oracle encontrar corretamente
                entity.ToTable("TDS_TB_BRINQUEDOS");
                entity.HasKey(e => e.Id_brinquedo);

                entity.Property(e => e.Id_brinquedo)
                      .HasColumnName("ID_BRINQUEDO")
                      .HasDefaultValueSql("SEQ_BRINQUEDOS.NEXTVAL");

                entity.Property(e => e.Nome_brinquedo)
                      .HasColumnName("NOME_BRINQUEDO")
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.Tipo_brinquedo)
                      .HasColumnName("TIPO_BRINQUEDO")
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(e => e.Classificacao)
                      .HasColumnName("CLASSIFICACAO")
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(e => e.Tamanho)
                      .HasColumnName("TAMANHO")
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(e => e.Preco)
                      .HasColumnName("PRECO")
                      .IsRequired()
                      .HasColumnType("NUMBER(10,2)");
            });
        }
    }
}