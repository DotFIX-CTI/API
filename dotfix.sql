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

-- =========================== --
-- TABELAS DE DOMÍNIO / STATUS --
-- =========================== --

INSERT INTO StatusEquipe(NomeStatus) VALUES
('Livre'),   -- 1
('Ocupado'); -- 2
GO

INSERT INTO TipoFuncionario(NomeTipo) VALUES
('Tecnico'),     -- 1
('Colaborador'); -- 2
GO

INSERT INTO StatusAgendamento(NomeStatus) VALUES
('Pendente'),  -- 1
('Concluido'), -- 2
('Atrasado'),  -- 3
('Cancelado'); -- 4
GO

-- =============================== --
-- SEDE ÚNICA DA EMPRESA (DIADEMA) --
-- =============================== --

INSERT INTO SedeDaEmpresa(CEP, Numero, Logradouro, Bairro, Cidade, Estado, Latitude, Longitude) VALUES
('09920-690', '46', 'Rua Salgado de Castro', 'Centro', 'Diadema', 'São Paulo', -23.68395000, -46.61802000);
GO

-- ============================= --
-- EQUIPES (10 equipes no total) --
-- ============================= --

INSERT INTO Equipe(NomeEquipe, Latitude, Longitude, StatusEquipeID) VALUES
('Alpha',   -23.68395000, -46.61802000, 1), -- 1 (Diadema)
('Bravo',   -23.66810000, -46.56120000, 1), -- 2 (Santo André)
('Charlie', -23.61840000, -46.55680000, 2), -- 3 (São Caetano do Sul)
('Delta',   -23.71520000, -46.55190000, 1), -- 4 (São Bernardo do Campo)
('Echo',    -23.60250000, -46.63410000, 2), -- 5 (Zona Sul SP - Saúde/Vila Mariana)
('Foxtrot', -23.65280000, -46.52740000, 1), -- 6 (Santo André - Utinga/Camila)
('Golf',    -23.67950000, -46.59120000, 2), -- 7 (Diadema / Divisa SBC)
('Hotel',   -23.56140000, -46.65590000, 1), -- 8 (Paulista / Bela Vista SP)
('India',   -23.66320000, -46.46180000, 1), -- 9 (Mauá)
('Juliet',  -23.54180000, -46.57420000, 2); -- 10 (Tatuapé / Zona Leste SP)
GO

-- ======================================================== --
-- FUNCIONÁRIOS (2 por equipe + 4 sem equipe = 24 no total) --
-- ======================================================== --

INSERT INTO Funcionario(Nome, Email, Senha, EquipeID, TipoFuncionarioID) VALUES
-- Equipe 1 (Alpha)
('Diego',            'diego@email.com',                  HASHBYTES('SHA2_256', '123'),      1, 1),
('Guilherme',        'guimolina@email.com',              HASHBYTES('SHA2_256', '123'),      1, 2),
-- Equipe 2 (Bravo)
('Lucas Silva',      'lucas.silva@dotfix.com.br',        HASHBYTES('SHA2_256', 'senha123'), 2, 1),
('Mariana Costa',    'mariana.costa@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 2, 2),
-- Equipe 3 (Charlie)
('Rafael Souza',     'rafael.souza@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 3, 1),
('Camila Oliveira',  'camila.oliveira@dotfix.com.br',    HASHBYTES('SHA2_256', 'senha123'), 3, 2),
-- Equipe 4 (Delta)
('Bruno Ferreira',   'bruno.ferreira@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 4, 1),
('Beatriz Almeida',  'beatriz.almeida@dotfix.com.br',    HASHBYTES('SHA2_256', 'senha123'), 4, 2),
-- Equipe 5 (Echo)
('Thiago Santos',    'thiago.santos@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 5, 1),
('Renata Lima',      'renata.lima@dotfix.com.br',        HASHBYTES('SHA2_256', 'senha123'), 5, 2),
-- Equipe 6 (Foxtrot)
('Gabriel Pereira',  'gabriel.pereira@dotfix.com.br',    HASHBYTES('SHA2_256', 'senha123'), 6, 1),
('Amanda Ribeiro',   'amanda.ribeiro@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 6, 2),
-- Equipe 7 (Golf)
('Felipe Carvalho',  'felipe.carvalho@dotfix.com.br',    HASHBYTES('SHA2_256', 'senha123'), 7, 1),
('Larissa Gomes',    'larissa.gomes@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 7, 2),
-- Equipe 8 (Hotel)
('Rodrigo Martins',  'rodrigo.martins@dotfix.com.br',    HASHBYTES('SHA2_256', 'senha123'), 8, 1),
('Vanessa Araújo',   'vanessa.araujo@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 8, 2),
-- Equipe 9 (India)
('Matheus Barbosa',  'matheus.barbosa@dotfix.com.br',    HASHBYTES('SHA2_256', 'senha123'), 9, 1),
('Tatiane Rocha',    'tatiane.rocha@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 9, 2),
-- Equipe 10 (Juliet)
('André Cardoso',    'andre.cardoso@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 10, 1),
('Letícia Dias',     'leticia.dias@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 10, 2),
-- Sem equipe (reserva / disponíveis)
('Gustavo Teixeira', 'gustavo.teixeira@dotfix.com.br',   HASHBYTES('SHA2_256', 'senha123'), NULL, 1),
('Natália Freitas',  'natalia.freitas@dotfix.com.br',    HASHBYTES('SHA2_256', 'senha123'), NULL, 1),
('Juliana Rocha',    'juliana.rocha@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), NULL, 2),
('Vinícius Mendes',  'vinicius.mendes@dotfix.com.br',    HASHBYTES('SHA2_256', 'senha123'), NULL, 1);
GO

-- =================================== --
-- AGENDAMENTOS (22 chamados variados) --
-- =================================== --

INSERT INTO Agendamento (
    NomeCliente, EmailCliente, TelefoneCliente, NomeServico, Descricao,
    CEP, Logradouro, Bairro, Cidade, Estado, Complemento, Numero,
    DataAgendamento, Latitude, Longitude, EquipeID, StatusAgendamentoID
) VALUES
(
    'Ana Paula Mendes', 'ana.mendes@gmail.com', '11987654321',
    'Manutenção Preventiva de Rede', 'Revisão de switch gerenciável, patch panel e organização de rack.',
    '09520-120', 'Avenida Goiás', 'Centro', 'São Caetano do Sul', 'São Paulo',
    'Conjunto 402', '480', '2026-11-20 09:00:00', -23.61750000, -46.55820000, 3, 1
),
(
    'Carlos Eduardo Lima', 'carlos.lima@outlook.com', '11991223344',
    'Instalação de Câmeras IP', 'Instalação e configuração de 4 câmeras externas com gravação em NVR.',
    '09020-000', 'Rua das Figueiras', 'Jardim', 'Santo André', 'São Paulo',
    'Casa dos fundos', '1125', '2026-11-18 14:30:00', -23.66290000, -46.54480000, 2, 2
),
(
    'Fernanda Ribeiro', 'fernanda.ribeiro@yahoo.com.br', '11976540987',
    'Troca de Cabeamento Estruturado', 'Substituição de cabos Cat5e danificados por Cat6 em 6 pontos de rede.',
    '09720-000', 'Avenida Kennedy', 'Jardim do Mar', 'São Bernardo do Campo', 'São Paulo',
    'Sala 12, 1º andar', '790', '2026-11-17 10:00:00', -23.69420000, -46.56210000, 4, 3
),
(
    'Ricardo Tavares', 'ricardo.tavares@empresa.com', '11985432109',
    'Configuração de Wi-Fi Corporativo', 'Instalação de 2 access points em malha com roaming e rede de visitantes.',
    '09910-060', 'Avenida Rotary', 'Centro', 'Diadema', 'São Paulo',
    NULL, '320', '2026-11-21 15:00:00', -23.68610000, -46.62050000, 1, 1
),
(
    'Patrícia Gomes', 'patricia.gomes@gmail.com', '11994567812',
    'Diagnóstico de Queda de Internet', 'Verificação de sinal óptico, roteador e estabilidade da conexão.',
    '04101-300', 'Rua Vergueiro', 'Vila Mariana', 'São Paulo', 'São Paulo',
    'Apto 84, Torre B', '2150', '2026-11-19 11:00:00', -23.58890000, -46.63820000, 5, 2
),
(
    'Marcelo Nogueira', 'marcelo.nogueira@gmail.com', '11981112233',
    'Montagem de Estação de Trabalho', 'Montagem de 3 desktops, instalação de sistema e configuração de periféricos.',
    '09210-580', 'Avenida dos Estados', 'Utinga', 'Santo André', 'São Paulo',
    'Galpão 2', '1890', '2026-11-16 08:30:00', -23.63540000, -46.54910000, 6, 4
),
(
    'Larissa Carvalho', 'larissa.carvalho@hotmail.com', '11977889900',
    'Instalação de No-Break e Aterramento', 'Instalação de no-break senoidal de 2200VA e medição de tensão.',
    '09890-000', 'Avenida Piraporinha', 'Piraporinha', 'Diadema', 'São Paulo',
    NULL, '945', '2026-11-22 13:00:00', -23.70180000, -46.59840000, 7, 1
),
(
    'Eduardo Martins', 'eduardo.martins@gmail.com', '11996338520',
    'Atualização de Firmware e Firewall', 'Atualização de segurança em gateway corporativo e regras de acesso.',
    '04013-002', 'Avenida Bernardino de Campos', 'Paraíso', 'São Paulo', 'São Paulo',
    '9º andar', '98', '2026-11-19 16:30:00', -23.57120000, -46.64280000, 8, 1
),
(
    'Sérgio Monteiro', 'sergio.monteiro@clinicasaude.com.br', '11982221144',
    'Implantação de Servidor Local', 'Configuração de servidor torre com RAID 1, Active Directory e backup diário.',
    '09540-000', 'Avenida Presidente Kennedy', 'Santa Paula', 'São Caetano do Sul', 'São Paulo',
    'Bloco A - Subsolo', '1350', '2026-11-23 08:00:00', -23.62480000, -46.56540000, 3, 1
),
(
    'Renata Vasconcelos', 'renata.v@escritoriocontabil.com', '11993334455',
    'Reparo em Impressora Fiscal e Rede', 'Correção de fila de impressão e IP fixo para impressora multifuncional.',
    '09070-220', 'Avenida Dom Pedro II', 'Campestre', 'Santo André', 'São Paulo',
    'Sala 23', '610', '2026-11-15 10:30:00', -23.64950000, -46.55100000, 2, 2
),
(
    'Henrique Batista', 'henrique.batista@logisticaabc.com.br', '11984445566',
    'Cobertura Wi-Fi em Galpão', 'Site survey e instalação de 4 antenas direcionais para coletores de dados.',
    '09850-550', 'Estrada Galvão Bueno', 'Batistini', 'São Bernardo do Campo', 'São Paulo',
    'Doca 4', '4200', '2026-11-18 09:00:00', -23.76810000, -46.58320000, 4, 3
),
(
    'Cláudia Nascimento', 'claudia.nascimento@gmail.com', '11975556677',
    'Formatação e Backup de Notebook', 'Backup completo de 350GB, troca de HD por SSD NVMe e reinstalação do sistema.',
    '09940-310', 'Rua Prudente de Moraes', 'Vila Nogueira', 'Diadema', 'São Paulo',
    'Casa 2', '184', '2026-11-14 15:00:00', -23.67900000, -46.60520000, 1, 2
),
(
    'Fábio Peixoto', 'fabio.peixoto@padariacentral.com.br', '11996667788',
    'Manutenção em Sistema PDV', 'Substituição de cabo serial do leitor de código de barras e teste de frente de caixa.',
    '09310-010', 'Rua Boa Vista', 'Centro', 'Mauá', 'São Paulo',
    'Loja térrea', '312', '2026-11-20 14:00:00', -23.66850000, -46.46110000, 9, 1
),
(
    'Daniela Moreira', 'daniela.moreira@advocacia.com', '11987778899',
    'Configuração de VPN Corporativa', 'Criação de túneis VPN IPsec para 12 colaboradores em regime híbrido.',
    '01414-001', 'Rua Haddock Lobo', 'Cerqueira César', 'São Paulo', 'São Paulo',
    'Conjunto 1104', '595', '2026-11-24 10:00:00', -23.55820000, -46.66250000, 8, 1
),
(
    'Leandro Pires', 'leandro.pires@metalurgicaabc.com', '11998889900',
    'Troca de Switch Core', 'Substituição de switch 24 portas queimado por modelo Gigabit PoE+ gerenciável.',
    '09950-000', 'Avenida Fagundes de Oliveira', 'Piraporinha', 'Diadema', 'São Paulo',
    'Portaria Industrial', '1510', '2026-11-19 08:30:00', -23.69640000, -46.59180000, 7, 2
),
(
    'Mônica Siqueira', 'monica.siqueira@gmail.com', '11971234567',
    'Instalação de Roteador Mesh', 'Configuração de kit Mesh 3 nós em sobrado de 3 andares.',
    '03306-000', 'Rua Serra de Bragança', 'Vila Gomes Cardim', 'São Paulo', 'São Paulo',
    NULL, '1040', '2026-11-21 10:30:00', -23.54680000, -46.56890000, 10, 1
),
(
    'Alexandre Farias', 'alexandre.farias@autocenter.com.br', '11982345678',
    'Instalação de Controle de Acesso', 'Instalação de leitor biométrico e fechadura eletromagnética na recepção.',
    '09190-640', 'Avenida Pereira Barreto', 'Paraíso', 'Santo André', 'São Paulo',
    NULL, '1780', '2026-11-17 16:00:00', -23.67880000, -46.54200000, 6, 3
),
(
    'Priscila Rezende', 'priscila.rezende@estudioarq.com', '11993456789',
    'Upgrade de Memória e GPU', 'Instalação de 64GB RAM DDR5 e placa de vídeo dedicada em 2 estações CAD.',
    '04538-132', 'Avenida Brigadeiro Faria Lima', 'Itaim Bibi', 'São Paulo', 'São Paulo',
    '14º andar, Sala 142', '3477', '2026-11-25 11:00:00', -23.58650000, -46.68210000, 5, 1
),
(
    'Wagner Souza', 'wagner.souza@hotmail.com', '11974567890',
    'Limpeza Interna e Troca de Pasta Térmica', 'Manutenção preventiva completa em 2 computadores gamer com superaquecimento.',
    '09618-010', 'Rua Javaés', 'Rudge Ramos', 'São Bernardo do Campo', 'São Paulo',
    'Bloco 3, Apto 31', '420', '2026-11-13 13:30:00', -23.65510000, -46.57440000, 4, 2
),
(
    'Cristina Andrade', 'cristina.andrade@escolainfantil.com.br', '11985678901',
    'Revisão de CFTV e Alarme', 'Ajuste de foco em 6 câmeras internas e teste de bateria da central de alarme.',
    '09360-120', 'Rua Prefeito Américo Perrella', 'Vila Bocaina', 'Mauá', 'São Paulo',
    NULL, '275', '2026-11-18 11:00:00', -23.67120000, -46.45590000, 9, 4
),
(
    'Roberto Cunha', 'roberto.cunha@imobiliariaabc.com', '11996789012',
    'Cabeamento de Telefonia VoIP', 'Instalação de 8 ramais IP e configuração de PABX em nuvem.',
    '09510-200', 'Rua Manoel Coelho', 'Centro', 'São Caetano do Sul', 'São Paulo',
    'Sobreloja', '500', '2026-11-22 09:30:00', -23.61520000, -46.56980000, 3, 1
),
(
    'Tatiana Lopes', 'tatiana.lopes@clinicaodonto.com.br', '11977890123',
    'Configuração de Backup em Nuvem', 'Automação de backup criptografado do software odontológico e exames.',
    '03063-000', 'Rua Tuiuti', 'Tatuapé', 'São Paulo', 'São Paulo',
    'Sala 55', '1920', '2026-11-20 16:00:00', -23.53950000, -46.57610000, 10, 1
);
GO