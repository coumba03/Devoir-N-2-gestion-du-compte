using Microsoft.AspNetCore.Mvc;
using BankAccountApp.Services;
using System.Linq;
using System;

namespace BankAccountApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly BankDataService _bankDataService;

        public HomeController(BankDataService bankDataService)
        {
            _bankDataService = bankDataService;
        }

        // Page de recherche (page d'accueil)
        public IActionResult Index()
        {
            return View();
        }

        // Recherche de compte (POST)
        [HttpPost]
        public IActionResult Search(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                ViewBag.Error = "Veuillez entrer un numéro de compte";
                return View("Index");
            }

            var account = _bankDataService.GetAccountByNumber(accountNumber);

            if (account == null)
            {
                ViewBag.Error = "Compte introuvable";
                ViewBag.AvailableAccounts = "C00123456, C00123457, C00123458, C00123459, C00123460";
                return View("Index");
            }

            return RedirectToAction("Details", new { accountNumber = accountNumber });
        }

        // Page de détails du compte
        public IActionResult Details(string accountNumber, string filterType = "all", int page = 1)
        {
            var account = _bankDataService.GetAccountByNumber(accountNumber);

            if (account == null)
            {
                return RedirectToAction("Index");
            }

            var filteredTransactions = account.Transactions.AsQueryable();
            
            if (filterType == "Dépôt")
            {
                filteredTransactions = filteredTransactions.Where(t => t.Type == "Dépôt");
            }
            else if (filterType == "Retrait")
            {
                filteredTransactions = filteredTransactions.Where(t => t.Type == "Retrait");
            }
            
            int pageSize = 5;
            var totalTransactions = filteredTransactions.Count();
            var totalPages = (int)Math.Ceiling(totalTransactions / (double)pageSize);
            
            // S'assurer que la page est dans les limites valides
            page = Math.Max(1, Math.Min(page, totalPages));
            
            var pagedTransactions = filteredTransactions
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            
            // Store pagination data for the view
            ViewBag.FilteredTransactions = pagedTransactions;
            ViewBag.CurrentFilter = filterType;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            // Calculer les statistiques
            ViewBag.TotalDeposits = account.Transactions.Where(t => t.Type == "Dépôt").Sum(t => t.Amount);
            ViewBag.TotalWithdrawals = account.Transactions.Where(t => t.Type == "Retrait").Sum(t => t.Amount);
            ViewBag.TransactionCount = account.Transactions.Count;
            ViewBag.LastTransactionDate = account.Transactions.Any() ? account.Transactions.Max(t => t.Date) : account.CreationDate;

            return View(account);
        }
    }
}
