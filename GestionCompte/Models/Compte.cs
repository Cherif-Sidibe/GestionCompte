using System.ComponentModel.DataAnnotations;

namespace Models
{
    public enum TypeCompte
    {
        Epargne,
        Courant
    }
    public class Compte
    {
        public int Id { get; set; }
        public string NumeroCompte { get; set; }

        [Required(ErrorMessage = "Le Nom Complet du compte est requis.")]
        [StringLength(100, ErrorMessage = "Le Nom Complet ne peut pas dépasser 100 caractères.")]
        public string NomComplet { get; set; }
        public TypeCompte Type { get; set; }
        public decimal SoldeActuel { get; set; }= 0;
        public DateTime DateCreation { get; set; }= DateTime.Now;
        public Boolean IsActive { get; set; }
        public DateTime? DateDeblocage { get; set; }

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    }

}