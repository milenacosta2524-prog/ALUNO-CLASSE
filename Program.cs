 // Aluno 1 
    Aluno aluno1 = new Aluno();
    aluno1.Nome = "João";
    aluno1.Idade = 23; 
    aluno1.Curso = "Desenvolvimento de Sistemas";

    // Aluno 2
    Aluno aluno2 = new Aluno();
    aluno2.Nome = "Maria";
    aluno2.Idade = 23; 
    aluno2.Curso = "Redes de Computadores";

    string textoAluno1 = aluno1.ExibirInformacoes();
    Console.WriteLine(textoAluno1);

    string textoAluno2 = aluno2.ExibirInformacoes();
    Console.WriteLine(textoAluno2);