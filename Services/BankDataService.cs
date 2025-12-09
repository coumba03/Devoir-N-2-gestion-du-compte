using BankAccountApp.Models;

namespace BankAccountApp.Services
{
    // Service pour gérer les données bancaires
    public class BankDataService
    {
        private readonly List<Account> _accounts;

        public BankDataService()
        {
            _accounts = new List<Account>();
            CreateFakeData();
        }

        // Récupérer tous les comptes
        public List<Account> GetAllAccounts()
        {
            return _accounts;
        }

        // Rechercher un compte par numéro
        public Account? GetAccountByNumber(string accountNumber)
        {
            return _accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
        }

        // Créer les fausses données (5 comptes avec 15 transactions chacun)
        private void CreateFakeData()
        {
            string[] names = { "Amadou Diallo", "Fatou Sow", "Moussa Kone", "Aissata Ba", "Oumar Sy" };
            string[] types = { "Épargne", "Courant", "Épargne", "Courant", "Épargne" };
            string[] statuses = { "Bloqué (30j)", "Actif", "Actif", "Bloqué (15j)", "Actif" };

            for (int i = 0; i < 5; i++)
            {
                Account account = new Account
                {
                    AccountNumber = $"C0012345{i + 6}",
                    HolderName = names[i],
                    Type = types[i],
                    CreationDate = DateTime.Now.AddMonths(-6).AddDays(i * 10),
                    Status = statuses[i],
                    UnlockDate = DateTime.Now.AddDays(30 - i * 5),
                    Transactions = new List<Transaction>()
                };

                // Créer 15 transactions pour chaque compte
                decimal balance = 0;
                Random random = new Random(i * 1000);

                for (int j = 0; j < 15; j++)
                {
                    bool isDeposit = random.Next(0, 2) == 0;
                    decimal amount = random.Next(50000, 500000);
                    
                    if (isDeposit)
                    {
                        balance += amount;
                    }
                    else
                    {
                        if (balance >= amount)
                        {
                            balance -= amount;
                        }
                        else
                        {
                            balance += amount;
                            isDeposit = true;
                        }
                    }

                    string[] depositDescriptions = { "Dépôt mensuel", "Virement salaire", "Dépôt initial", "Transfert reçu", "Remboursement" };
                    string[] withdrawalDescriptions = { "Retrait guichet", "Paiement loyer", "Achat marchandise", "Paiement facture", "Retrait DAB" };

                    Transaction transaction = new Transaction
                    {
                        Id = $"T{(i * 15 + j + 100):D5}",
                        Date = DateTime.Now.AddMonths(-5).AddDays(j * 10 + i * 2),
                        Type = isDeposit ? "Dépôt" : "Retrait",
                        Amount = amount,
                        BalanceAfter = balance,
                        Description = isDeposit 
                            ? depositDescriptions[random.Next(depositDescriptions.Length)]
                            : withdrawalDescriptions[random.Next(withdrawalDescriptions.Length)]
                    };

                    account.Transactions.Add(transaction);
                }

                account.Transactions = account.Transactions.OrderByDescending(t => t.Date).ToList();
                account.CurrentBalance = balance;

                _accounts.Add(account);
            }
        }
    }
}
