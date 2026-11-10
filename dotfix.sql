CREATE DATABASE DotFix
USE DotFix

CREATE TABLE StatusEquipe(
	StatusEquipeID INT PRIMARY KEY IDENTITY,
	NomeStatus VARCHAR(50) NOT NULL
);
GO

CREATE TABLE TipoFuncionario(
	TipoFuncionarioID INT PRIMARY KEY IDENTITY,
	NomeTipo VARCHAR(50) NOT NULL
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
	StatusEquipeID INT NOT NULL,

	CONSTRAINT FK_Equipe_StatusEquipeID FOREIGN KEY (StatusEquipeID) REFERENCES StatusEquipe(StatusEquipeID)
);
GO

CREATE TABLE Funcionario(
	FuncionarioID INT PRIMARY KEY IDENTITY,
	Nome VARCHAR(100) NOT NULL,
	Email VARCHAR(150) NOT NULL,
	Senha VARBINARY(32) NOT NULL,
	EquipeID INT,
	TipoFuncionarioID INT NOT NULL,

	CONSTRAINT FK_Funcionario_EquipeID FOREIGN KEY (EquipeID) REFERENCES Equipe(EquipeID),
	CONSTRAINT FK_Funcionario_TipoFuncionarioID FOREIGN KEY(TipoFuncionarioID) REFERENCES TipoFuncionario(TipoFuncionarioID)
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
	EquipeID INT NOT NULL,
	StatusAgendamentoID INT NOT NULL,

	CONSTRAINT FK_Agendamento_EquipeID FOREIGN KEY (EquipeID) REFERENCES Equipe(EquipeID),
	CONSTRAINT FK_Agendamento_StatusAgendamentoID FOREIGN KEY (StatusAgendamentoID) REFERENCES StatusAgendamento(StatusAgendamentoID)
);
GO

INSERT INTO StatusEquipe(NomeStatus) VALUES
('Livre'),
('Ocupado')
GO

INSERT INTO TipoFuncionario(NomeTipo) VALUES
('Tecnico'),
('Colaborador')
GO

INSERT INTO StatusAgendamento(NomeStatus) VALUES
('Pendente'),
('Concluido'),
('Atrasado'),
('Cancelado')
GO

INSERT INTO Equipe(NomeEquipe, Latitude, Longitude, StatusEquipeID) VALUES
('Alpha', -23.68395, -46.61802, 1)
GO

INSERT INTO Funcionario(Nome, Email, Senha, EquipeID, TipoFuncionarioID) VALUES
('Diego', 'diego@email.com', HASHBYTES('SHA2_256', '123'), 1, 1),
('Guilherme', 'guimolina@email.com', HASHBYTES('SHA2_256', '123'), 1, 2)
GO

INSERT INTO SedeDaEmpresa(CEP, Numero, Logradouro, Bairro, Cidade, Estado, Latitude, Longitude) VALUES
('09920-690', '46', 'Rua Salgado de Castro', 'Centro', 'Diadema', 'São Paulo', -23.68395, -46.61802)
GO