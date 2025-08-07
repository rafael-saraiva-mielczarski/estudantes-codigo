namespace estudantes_codigo
{
	public class Estudante
	{
		public Estudante(string nome, string curso, int numeroMatricula)
		{
			Nome = nome;
			Curso = curso;
			NumeroMatricula = numeroMatricula;
		}

		public string Nome { get; set; }
		public string Curso { get; set; }
		public int NumeroMatricula { get; set; }

        public void ExibirInfo()
        {
            Console.WriteLine($"Nome: {Nome}, Curso: {Curso}, Número de Matricula: {NumeroMatricula}");
        }
    }
}

