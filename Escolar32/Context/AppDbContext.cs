using Escolar32.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Escolar32.Context
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }
        public DbSet<Aluno> Alunos { get; set; }

        public DbSet<Escola> Escolas { get; set; }

        public DbSet<Bairro> Bairros { get; set; }

        public DbSet<Receita> Receitas { get; set; }

        public DbSet<Despesa> Despesas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar nomes de tabelas em minúsculas (sem snake_case)
            modelBuilder.Entity<Aluno>().ToTable("alunos");
            modelBuilder.Entity<Escola>().ToTable("escolas");
            modelBuilder.Entity<Bairro>().ToTable("bairros");
            modelBuilder.Entity<Receita>().ToTable("receitas");
            modelBuilder.Entity<Despesa>().ToTable("despesas");
            modelBuilder.Entity<Relatorio>().ToTable("relatorio");

            // Configurar nomes de tabelas do Identity em minúsculas
            modelBuilder.Entity<IdentityUser>(b =>
            {
                b.ToTable("aspnetusers");
            });

            modelBuilder.Entity<IdentityRole>(b =>
            {
                b.ToTable("aspnetroles");
            });

            modelBuilder.Entity<IdentityUserRole<string>>(b =>
            {
                b.ToTable("aspnetuserroles");
            });

            modelBuilder.Entity<IdentityUserClaim<string>>(b =>
            {
                b.ToTable("aspnetuserclaims");
            });

            modelBuilder.Entity<IdentityUserLogin<string>>(b =>
            {
                b.ToTable("aspnetuserlogins");
            });

            modelBuilder.Entity<IdentityUserToken<string>>(b =>
            {
                b.ToTable("aspnetusertokens");
            });

            modelBuilder.Entity<IdentityRoleClaim<string>>(b =>
            {
                b.ToTable("aspnetroleclaims");
            });

            // Configurar todos os nomes de propriedades em minúsculas
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entity.GetProperties())
                {
                    property.SetColumnName(property.Name.ToLower());
                }

                foreach (var key in entity.GetKeys())
                {
                    var keyName = key.GetName();
                    if (keyName != null)
                    {
                        key.SetName(keyName.ToLower());
                    }
                }

                foreach (var fk in entity.GetForeignKeys())
                {
                    var fkName = fk.GetConstraintName();
                    if (fkName != null)
                    {
                        fk.SetConstraintName(fkName.ToLower());
                    }
                }

                foreach (var index in entity.GetIndexes())
                {
                    var indexName = index.GetDatabaseName();
                    if (indexName != null)
                    {
                        index.SetDatabaseName(indexName.ToLower());
                    }
                }
            }

            // Configuração de relacionamento
            modelBuilder.Entity<Aluno>()
                .HasOne(a => a.Escola)
                .WithMany(e => e.Alunos)
                .HasForeignKey(a => a.EscolaId)
                .IsRequired(false);

            // Configuração da data

            modelBuilder.Entity<Aluno>(entity =>
            {
                entity.Property(e => e.DataNasc)
                    .HasColumnType("timestamp without time zone");

                entity.Property(e => e.InicioPgto)
                    .HasColumnType("timestamp without time zone");

                entity.Property(e => e.FimPgto)
                    .HasColumnType("timestamp without time zone");

                entity.Property(e => e.DataInicio)
                    .HasColumnType("timestamp without time zone");

                entity.Property(e => e.DataFim)
                    .HasColumnType("timestamp without time zone");

                entity.Property(e => e.DataContrato)
                    .HasColumnType("timestamp without time zone");

                entity.Property(e => e.DataCadastro)
                    .HasColumnType("timestamp without time zone");
            });
        }
        public DbSet<Relatorio> Relatorio { get; set; }
    }
}