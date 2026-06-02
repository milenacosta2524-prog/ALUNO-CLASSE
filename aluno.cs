public class Aluno
{
    public string Nome;
    public int Idade;
    public string Curso;

    public void ExibirInformacoes()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Idade: {Idade}");
        Console.WriteLine($"Curso: {Curso}");
    }
    
}