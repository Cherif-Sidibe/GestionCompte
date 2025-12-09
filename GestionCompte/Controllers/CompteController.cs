using Microsoft.AspNetCore.Mvc;
using Services;
using Microsoft.EntityFrameworkCore;
using Data;

namespace Controllers
{
    public class CompteController : Controller
    {
        private readonly ICompteServices _compteServices;
        private readonly GesComDbContext _context;

        public CompteController(ICompteServices compteServices, GesComDbContext context)
        {
            _compteServices = compteServices;
            _context = context;
        }

        public IActionResult Index(string? numero, string? type, int page = 1, int pageSize = 5)
        {
            var comptes = _compteServices.GetAllComptes();
            Models.Compte? compte = null;

            if (!string.IsNullOrWhiteSpace(numero))
            {
                compte = comptes.FirstOrDefault(c => c.NumeroCompte == numero);
                if (compte == null)
                {
                    ViewBag.Message = $"Le compte '{numero}' n'existe pas.";
                    ViewBag.Numero = numero;
                    return View(compte);
                }
            }
            else
            {
                compte = comptes.FirstOrDefault();
                if (compte == null)
                {
                    ViewBag.Message = "Aucun compte disponible.";
                    return View(compte);
                }
            }

            var query = _context.Transactions
                .Where(t => t.CompteId == compte.Id)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(type))
            {
                if (type.Equals("depot", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(t => t.Type == Models.TypeTransaction.Depot);
                }
                else if (type.Equals("retrait", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(t => t.Type == Models.TypeTransaction.Retrait);
                }
            }

            if (page < 1) page = 1;
            if (pageSize <= 0) pageSize = 5;

            var totalItems = query.Count();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            if (totalPages == 0) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var transactions = query
                .OrderByDescending(t => t.Date)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            compte.Transactions = transactions;

            var allTransactions = _context.Transactions
                .Where(t => t.CompteId == compte.Id)
                .ToList();

            ViewBag.Numero = numero;
            ViewBag.Type = type;
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalDepots = allTransactions.Where(t => t.Montant > 0).Sum(t => t.Montant);
            ViewBag.TotalRetraits = Math.Abs(allTransactions.Where(t => t.Montant < 0).Sum(t => t.Montant));
            ViewBag.NombreTransactions = allTransactions.Count();
            ViewBag.DerniereTransaction = allTransactions.Any() ? allTransactions.OrderByDescending(t => t.Date).First().Date : (DateTime?)null;

            return View(compte);
        }
    }
}