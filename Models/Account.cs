namespace BankAccountApp.Models
{
    // Classe représentant un compte bancaire
    public class Account
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string HolderName { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal CurrentBalance { get; set; }
        public DateTime CreationDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime UnlockDate { get; set; }
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
