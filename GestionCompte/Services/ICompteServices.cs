using Models;

namespace Services
{
    public interface ICompteServices
    {
        IEnumerable<Compte> GetAllComptes();
        IEnumerable<Compte> GetCompteByNumero(string numero);

        void InitializeComptes();
    }
}