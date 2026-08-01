using FirstApi.Model;
using FirstApi.ViwModel;
using Microsoft.AspNetCore.Mvc;

namespace FirstApi.Controllers
{
    [ApiController]
    [Route("api/v1/aluno")]
    public class AlunoControler : ControllerBase
    {
        private readonly IAlunoRepository _alunoRepository;

        public AlunoControler(IAlunoRepository alunoRepository)
        {
            _alunoRepository = alunoRepository?? throw new ArgumentException(nameof(alunoRepository));
        }

        [HttpPost]
        public IActionResult Add(AlunoViwModel alunoView)
        {
            var aluno = new Aluno(alunoView.Codigoaluno,alunoView.Nome,alunoView.Sexo,alunoView.Dtascimento,alunoView.Email);

            _alunoRepository.Add(aluno);
            return Ok();
        }
        [HttpGet]
        public IActionResult Get()
        {
            var alunos = _alunoRepository.Get();
            return Ok(alunos);
        }
    }
}
