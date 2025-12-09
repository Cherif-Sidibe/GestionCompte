namespace Models
{
    public enum TypeTransaction
    {
        Depot,
        Retrait
    }
    public class Transaction
    {
        public string Id { get; set; }
        public DateTime Date { get; set; }
        public TypeTransaction Type { get; set; }
        public decimal Montant { get; set; }
        public decimal SoldeApres { get; set; }
        public string Description { get; set; }

        public int CompteId { get; set; }
        public virtual Compte Compte { get; set; }
    }
}