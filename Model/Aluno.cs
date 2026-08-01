using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("aluno")]
public class Aluno
{
    [Key]  // <-- ESSENCIAL
    public int codigoaluno { get;  set; }
    public string? nome { get;  set; }
    public char sexo { get;  set; }
    public DateOnly dtnascimento { get;  set; } // corrigi o nome do campo
    public string? email { get;  set; }

    // Construtor vazio necessário para o EF
   

    public Aluno(int codigoaluno, string? nome, char sexo, DateOnly dtnascimento, string? email)
    {
        this.codigoaluno = codigoaluno;
        this.nome = nome;
        this.sexo = sexo;
        this.dtnascimento = dtnascimento;
        this.email = email;
    }
}