using DotFixAPI.Interfaces;

namespace DotFixAPI.Applications.Services
{
    public class EquipeService
    {
        private readonly IEquipeRepository _repository;

        public EquipeService(IEquipeRepository repository)
        { 
            _repository = repository;
        }


    }
}
