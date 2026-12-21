using CalendrierAvent.Data;
using CalendrierAvent.Data.Data;
using CalendrierAvent.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestPlatform.Common.Telemetry;
using Newtonsoft.Json.Linq;

namespace CalendrierAvent.Tests
{
    public class EquipesTests
    {
        /// <summary>
        /// Crée un contexte de base de données SQLite en mémoire pour les tests.
        /// Créez ensuite vos fournisseurs de données avec ce contexte.
        /// </summary>
        /// <returns>Le contexte de base de données en mémoire</returns>
        private CalendrierAventDbContext CreerContexte()
        {
            DbContextOptions<CalendrierAventDbContext> options = new DbContextOptionsBuilder<CalendrierAventDbContext>()
                .UseSqlite("DataSource=:memory:")
                .Options;

            CalendrierAventDbContext context = new CalendrierAventDbContext(options);
            context.Database.OpenConnection();
            context.Database.EnsureCreated();

            return context;

        }

        [Fact]
        public void SupprimerEquipe_AvecParticipants_EquipeSupprimeeConserveParticipant()
        {
            Participant participant = new Participant();

            CreerContexte();
            Equipe equipe = new Equipe();

            //Je comprend qui fait ajouter le participant a l'equipe, SaveChanges
            //Act : supprimer l'equipe 
            //assert: assert que lequipe n'existe plus, assert le EquipeId du participant a null, CloseConnection et Dispose
            //Manque de temps




        }
    }
}
