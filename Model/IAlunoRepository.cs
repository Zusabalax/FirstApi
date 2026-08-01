using FirstApi.ViwModel;

namespace FirstApi.Model
{
    public interface IAlunoRepository
    {
        void Add(Aluno aluno);

        List<Aluno> Get();
    }
}
