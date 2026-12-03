using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FutApi.Models;
using FutApi.Models.Enuns;
using Microsoft.EntityFrameworkCore;

namespace FutApi.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
            
        }
        public DbSet<Jogadores> TB_JOGADORES {get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Jogadores>().ToTable("TB_JOGADORES");

            modelBuilder.Entity<Jogadores>().HasData
            (
                //inserir linhas new jogador() { id ....}
                new Jogadores(){Id=1 , Nome = "Yuri Ferreirinha",Velocidade = 100, Idade = 19, classe=ClasseEnum.SaoPaulo },
                new Jogadores(){Id=2 , Nome = "Matheus Sorriso",Velocidade = 98, Idade = 20, classe=ClasseEnum.Cortinas },
                new Jogadores(){Id=3 , Nome = "Guilherme Arroganthi",Velocidade = 10, Idade = 19, classe=ClasseEnum.SaoPaulo }
            );


        }


         protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<string>().HaveColumnType("varchar").HaveMaxLength(200);      
            
        }
     }
}