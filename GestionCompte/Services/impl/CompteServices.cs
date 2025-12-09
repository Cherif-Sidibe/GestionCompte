using Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Services
{
    public class CompteServices : ICompteServices
    {
        private readonly GesComDbContext _context;
        private readonly ILogger<CompteServices> _logger;
        public CompteServices(GesComDbContext context, ILogger<CompteServices> logger)
        {
            _context = context;
            _logger = logger;
        }
        public IEnumerable<Compte> GetAllComptes()
        {
            try
            {
                return _context.Comptes
                    .Include(c => c.Transactions)
                    .Where(d => d.IsActive)
                    .OrderByDescending(c => c.DateCreation)
                    .ToList();
            }
            catch (Exception)
            {
                _logger.LogError("Erreur lors de la récupération des départements.");
                throw;
            }
        }

        public IEnumerable<Compte> GetCompteByNumero(string numero)
        {
            try
            {
                return _context.Comptes
                    .Include(c => c.Transactions)
                    .Where(c => c.NumeroCompte == numero && c.IsActive)
                    .ToList();
            }
            catch (Exception)
            {
                _logger.LogError("Erreur lors de la récupération du compte par numéro.");
                throw;
            }
        }

        public void InitializeComptes()
        {
            if (!_context.Comptes.Any())
            {
                var rnd = new Random();
                var comptes = new List<Compte>();
                for (int i = 1; i <= 10; i++)
                {
                    var compte = new Compte
                    {
                        NumeroCompte = $"C000{i:000}",
                        NomComplet = $"Client {i}",
                        Type = TypeCompte.Epargne,
                        DateCreation = DateTime.Now.AddMonths(-rnd.Next(1, 12)),
                        IsActive = true,
                        SoldeActuel = 0
                    };

                    decimal solde = 0;

                    // Générer 15 transactions
                    for (int t = 1; t <= 15; t++)
                    {
                        bool isDepot = rnd.Next(0, 2) == 0;
                        decimal montant = rnd.Next(20_000, 200_000);
                        var transaction = new Transaction
                        {
                            Id = $"T{i:000}{t:00}",
                            Date = DateTime.Now.AddDays(-rnd.Next(1, 90)),
                            Type = isDepot ? TypeTransaction.Depot : TypeTransaction.Retrait,
                            Montant = isDepot ? montant : -montant,
                            Description = isDepot ? "Dépôt aléatoire" : "Retrait aléatoire"
                        };
                        solde += transaction.Montant;
                        transaction.SoldeApres = solde;
                        compte.Transactions.Add(transaction);
                    }

                    compte.SoldeActuel = solde;

                    comptes.Add(compte);
                }
                _context.Comptes.AddRange(comptes);
                _context.SaveChanges();
            }
        }

    }
}