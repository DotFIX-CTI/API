-- Drop seguro derrubando conexões ativas
USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'DotFix')
BEGIN
    ALTER DATABASE DotFix SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE DotFix;
END
GO
--

CREATE DATABASE DotFix;
GO

USE DotFix;
GO

CREATE TABLE StatusEquipe(
	StatusEquipeID INT PRIMARY KEY IDENTITY,
	NomeStatus VARCHAR(50) NOT NULL
);
GO

CREATE TABLE TipoFuncionario(
	TipoFuncionarioID INT PRIMARY KEY IDENTITY,
	NomeTipo VARCHAR(30) NOT NULL
);
GO

CREATE TABLE StatusAgendamento(
	StatusAgendamentoID INT PRIMARY KEY IDENTITY,
	NomeStatus VARCHAR(50) NOT NULL
);
GO

CREATE TABLE Equipe(
	EquipeID INT PRIMARY KEY IDENTITY,
	NomeEquipe VARCHAR(100) NOT NULL,
	Latitude DECIMAL(10,8) NOT NULL,
	Longitude DECIMAL(11, 8) NOT NULL,
	Imagem VARBINARY(MAX) NULL,
	StatusEquipeID INT NOT NULL,

	CONSTRAINT FK_Equipe_StatusEquipeID FOREIGN KEY (StatusEquipeID) REFERENCES StatusEquipe(StatusEquipeID)
);
GO

CREATE TABLE Funcionario(
	FuncionarioID INT PRIMARY KEY IDENTITY,
	Nome VARCHAR(100) NOT NULL,
	Email VARCHAR(150) NOT NULL,
	Senha VARBINARY(32) NOT NULL,
	Imagem VARBINARY(MAX) NULL,
	EquipeID INT,
	TipoFuncionarioID INT NOT NULL,

	CONSTRAINT FK_Funcionario_EquipeID FOREIGN KEY (EquipeID) REFERENCES Equipe(EquipeID),
	CONSTRAINT FK_Funcionario_TipoFuncionarioID FOREIGN KEY(TipoFuncionarioID) REFERENCES TipoFuncionario(TipoFuncionarioID)
);
GO

CREATE TABLE CodigoRecuperacaoSenha(
	CodigoRecuperacaoSenhaID INT PRIMARY KEY IDENTITY,
	FuncionarioID INT NOT NULL,
	CodigoHash CHAR(64) NOT NULL,
	ExpiraEm DATETIME2 NOT NULL,
	Usado BIT NOT NULL DEFAULT 0,
	CriadoEm DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),

	CONSTRAINT FK_CodigoRecuperacaoSenha_FuncionarioID FOREIGN KEY (FuncionarioID) REFERENCES Funcionario(FuncionarioID)
);
GO

CREATE TABLE SedeDaEmpresa(
	SedeDaEmpresaID INT PRIMARY KEY IDENTITY,
	CEP VARCHAR(12) NOT NULL,
	Numero VARCHAR(10) NOT NULL,
	Logradouro NVARCHAR(200) NOT NULL,
	Bairro NVARCHAR(100) NOT NULL,
	Cidade NVARCHAR(100) NOT NULL,
	Estado NVARCHAR(50) NOT NULL,
	Latitude DECIMAL(10, 8) NOT NULL,
	Longitude DECIMAL(11, 8) NOT NULL
);
GO

CREATE TABLE Agendamento(
	AgendamentoID INT PRIMARY KEY IDENTITY,
	NomeCliente NVARCHAR(100) NOT NULL,
	EmailCliente VARCHAR(150) NOT NULL,
	TelefoneCliente VARCHAR(15) NOT NULL,
	NomeServico VARCHAR(100) NOT NULL,
	Descricao VARCHAR(MAX),
	CEP VARCHAR(12) NOT NULL,
	Logradouro NVARCHAR(100) NOT NULL,
	Bairro NVARCHAR(100) NOT NULL,
	Cidade NVARCHAR(100) NOT NULL,
	Estado NVARCHAR(50) NOT NULL,
	Complemento NVARCHAR(150),
	Numero VARCHAR(10),
	DataAgendamento DATETIME2(0) NOT NULL,
	Latitude DECIMAL(10, 8) NOT NULL,
	Longitude DECIMAL(11, 8) NOT NULL,
	JustificativaReagendamento VARCHAR(MAX) NULL,
	EquipeID INT NOT NULL,
	StatusAgendamentoID INT NOT NULL,

	CONSTRAINT FK_Agendamento_EquipeID FOREIGN KEY (EquipeID) REFERENCES Equipe(EquipeID),
	CONSTRAINT FK_Agendamento_StatusAgendamentoID FOREIGN KEY (StatusAgendamentoID) REFERENCES StatusAgendamento(StatusAgendamentoID)
);
GO

USE DotFix;
GO