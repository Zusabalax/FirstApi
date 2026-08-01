using FirstApi.Model;
using FirstApi.ViwModel;

namespace FirstApi.Infraestrutura
{
    public class AlunoRepository : IAlunoRepository
    {

        private readonly ConectionCoontext _context=new ConectionCoontext();
        public void Add(Aluno aluno)
        {
           _context.Alunos.Add(aluno);
            _context.SaveChanges();
        }

     
        public List<Aluno> Get()
        {

            return _context.Alunos.ToList();
        }
    }
}
