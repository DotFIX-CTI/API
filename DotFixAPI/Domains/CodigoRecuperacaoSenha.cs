namespace DotFixAPI.Domains
{
	public partial class CodigoRecuperacaoSenha
	{
		public int CodigoRecuperacaoSenhaID { get; set; }

		public int FuncionarioID { get; set; }

		public string CodigoHash { get; set; } = null!;

		public DateTime ExpiraEm { get; set; }

		public bool Usado { get; set; }

		public DateTime CriadoEm { get; set; }

		public virtual Funcionario Funcionario { get; set; } = null!;
	}
}
