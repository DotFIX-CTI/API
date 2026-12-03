-- Cria a tabela de códigos de recuperação de senha em um banco DotFix já existente.
-- Seguro para executar mais de uma vez (não recria a tabela se ela já existir).
USE DotFix;
GO

IF OBJECT_ID(N'dbo.CodigoRecuperacaoSenha', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.CodigoRecuperacaoSenha(
		CodigoRecuperacaoSenhaID INT PRIMARY KEY IDENTITY,
		FuncionarioID INT NOT NULL,
		CodigoHash CHAR(64) NOT NULL,
		ExpiraEm DATETIME2 NOT NULL,
		Usado BIT NOT NULL DEFAULT 0,
		CriadoEm DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),

		CONSTRAINT FK_CodigoRecuperacaoSenha_FuncionarioID FOREIGN KEY (FuncionarioID) REFERENCES dbo.Funcionario(FuncionarioID)
	);
END
GO
