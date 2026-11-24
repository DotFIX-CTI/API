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
-- AGENDAMENTOS (60 chamados variados) --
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
),
(
    'Lucas Barbosa', 'lucas.barbosa@gmail.com', '11981239876',
    'Substituição de Fonte ATX e Limpeza', 'Troca de fonte queimada por modelo 650W 80 Plus Bronze e limpeza interna.',
    '09911-160', 'Rua Manoel da Nóbrega', 'Centro', 'Diadema', 'São Paulo',
    'Apto 22', '540', '2026-11-24 08:30:00', -23.68520000, -46.62140000, 1, 1
),
(
    'Mariana Albuquerque', 'mariana.alb@escritorioabc.com.br', '11992348765',
    'Configuração de Rede VLAN', 'Segmentação de rede administrativa, financeira e visitantes em switch L2.',
    '09015-010', 'Rua Coronel Alfredo Flaquer', 'Centro', 'Santo André', 'São Paulo',
    '3º andar', '215', '2026-11-24 14:00:00', -23.65840000, -46.53320000, 2, 1
),
(
    'João Pedro Silveira', 'jp.silveira@outlook.com', '11973457654',
    'Instalação de Interfone IP', 'Instalação de porteiro eletrônico IP integrado ao aplicativo móvel.',
    '09530-210', 'Rua Tiradentes', 'Santa Paula', 'São Caetano do Sul', 'São Paulo',
    NULL, '890', '2026-11-25 09:00:00', -23.62110000, -46.56120000, 3, 1
),
(
    'Camila Rocha', 'camila.rocha@clinicaestetica.com.br', '11984566543',
    'Manutenção de Servidor de Arquivos', 'Verificação de saúde dos discos SAS e otimização de permissões SMB.',
    '09750-001', 'Avenida Lucas Nogueira Garcez', 'Centro', 'São Bernardo do Campo', 'São Paulo',
    'Sala 81', '410', '2026-11-25 13:30:00', -23.69980000, -46.55150000, 4, 1
),
(
    'Thiago Azevedo', 'thiago.azevedo@gmail.com', '11995675432',
    'Passagem de Cabo Óptico Interno', 'Lançamento de fibra óptica monomodo entre o térreo e o 4º andar.',
    '04045-002', 'Avenida Jabaquara', 'Mirandópolis', 'São Paulo', 'São Paulo',
    'Subsolo', '1420', '2026-11-26 10:00:00', -23.61450000, -46.63890000, 5, 1
),
(
    'Beatriz Nogueira', 'beatriz.nogueira@industriaquimica.com', '11976784321',
    'Auditoria de Cabeamento de Rede', 'Certificação de 24 pontos Cat6 com analisador Fluke.',
    '09220-300', 'Rua das Monções', 'Vila Alpina', 'Santo André', 'São Paulo',
    'Bloco Administrativo', '670', '2026-11-26 15:00:00', -23.64620000, -46.54180000, 6, 1
),
(
    'Rafael Guimarães', 'rafael.guimaraes@yahoo.com.br', '11987893210',
    'Troca de Bateria de No-Break', 'Substituição de banco de baterias estacionárias 12V 7Ah em nobreak 3kVA.',
    '09961-350', 'Avenida Casa Grande', 'Casa Grande', 'Diadema', 'São Paulo',
    'Galpão B', '1180', '2026-11-27 09:30:00', -23.70420000, -46.58850000, 7, 1
),
(
    'Juliana Ferraz', 'juliana.ferraz@agenciamkt.com.br', '11998902109',
    'Implantação de NAS Corporativo', 'Configuração de storage Synology 4 baias com sincronização em nuvem.',
    '01310-200', 'Avenida Paulista', 'Bela Vista', 'São Paulo', 'São Paulo',
    'Conjunto 1502', '1578', '2026-11-27 14:30:00', -23.56180000, -46.65620000, 8, 1
),
(
    'Diego Santana', 'diego.santana@mercadomaua.com.br', '11979011098',
    'Reparo em Balança e Terminal PDV', 'Configuração de comunicação serial/USB e atualização de tabela de preços.',
    '09370-000', 'Avenida Capitão João', 'Matriz', 'Mauá', 'São Paulo',
    NULL, '950', '2026-11-28 08:30:00', -23.66980000, -46.46350000, 9, 1
),
(
    'Vanessa Teixeira', 'vanessa.teixeira@gmail.com', '11980120987',
    'Configuração de Automação Residencial', 'Integração de interruptores inteligentes, hub Zigbee e assistente de voz.',
    '03316-000', 'Rua Itapura', 'Vila Gomes Cardim', 'São Paulo', 'São Paulo',
    'Apto 112', '740', '2026-11-28 11:00:00', -23.54520000, -46.56410000, 10, 1
),
(
    'gustavo.moraes@hotmail.com', 'gustavo.moraes@hotmail.com', '11991234501',
    'Formatação e Otimização de PC', 'Instalação limpa do Windows 11 Pro, pacote Office e drivers atualizados.',
    '09930-210', 'Rua Oriente', 'Conceição', 'Diadema', 'São Paulo',
    'Casa 4', '210', '2026-11-12 09:00:00', -23.68850000, -46.61220000, 1, 2
),
(
    'Aline Cardoso', 'aline.cardoso@contabilidade.com.br', '11982345612',
    'Instalação de Certificado Digital e Token', 'Configuração de certificados A1 e A3 em 5 estações do setor fiscal.',
    '09080-500', 'Avenida Industrial', 'Campestre', 'Santo André', 'São Paulo',
    'Sala 44', '1680', '2026-11-14 14:00:00', -23.64510000, -46.54890000, 2, 2
),
(
    'Pedro Henrique Alves', 'pedro.alves@gmail.com', '11973456723',
    'Expansão de Rede Wi-Fi', 'Instalação de repetidor cabeado via PLC para cobertura no quintal e edícula.',
    '09550-050', 'Rua Amazonas', 'Centro', 'São Caetano do Sul', 'São Paulo',
    NULL, '920', '2026-11-15 16:00:00', -23.61950000, -46.56380000, 3, 2
),
(
    'Sandra Regina Costa', 'sandra.costa@escolatec.com.br', '11994567834',
    'Manutenção em Laboratório de Informática', 'Revisão de 15 computadores, troca de cabos VGA/HDMI e limpeza de teclados.',
    '09770-420', 'Rua Jurubatuba', 'Centro', 'São Bernardo do Campo', 'São Paulo',
    '2º piso', '1150', '2026-11-16 10:00:00', -23.70250000, -46.55020000, 4, 2
),
(
    'Felipe Macedo', 'felipe.macedo@consultoria.com', '11985678945',
    'Substituição de Roteador Principal', 'Migração de configurações PPPoE, redirecionamento de portas e DDNS.',
    '04140-000', 'Avenida Bosque da Saúde', 'Saúde', 'São Paulo', 'São Paulo',
    'Conjunto 31', '512', '2026-11-17 09:30:00', -23.61680000, -46.63150000, 5, 2
),
(
    'Tatiana Figueiredo', 'tatiana.fig@transportadora.com.br', '11976789056',
    'Reparo em Sistema CFTV', 'Troca de fonte colmeia 12V 20A e conectores BNC com mau contato.',
    '09230-700', 'Rua Oratório', 'Parque das Nações', 'Santo André', 'São Paulo',
    'Portaria 2', '2340', '2026-11-18 11:00:00', -23.63890000, -46.52450000, 6, 2
),
(
    'Bruno Cesar Lima', 'bruno.cesar@gmail.com', '11997890167',
    'Montagem de Rack de Parede 12U', 'Fixação de rack, organização com guia de cabos e instalação de régua de tomadas.',
    '09980-000', 'Avenida Nossa Senhora dos Navegantes', 'Eldorado', 'Diadema', 'São Paulo',
    'Loja 3', '880', '2026-11-13 15:30:00', -23.72150000, -46.61500000, 7, 2
),
(
    'Helena Bittencourt', 'helena.b@galeriadearte.com.br', '11988901278',
    'Instalação de Câmeras Discretas Dome', 'Instalação de 3 câmeras dome Full HD internas com acesso remoto via celular.',
    '01420-001', 'Alameda Lorena', 'Jardim Paulista', 'São Paulo', 'São Paulo',
    'Térreo', '1240', '2026-11-16 14:00:00', -23.56650000, -46.66480000, 8, 2
),
(
    'Igor Vasconcelos', 'igor.vasconcelos@oficinamecanica.com', '11979012389',
    'Troca de Placa de Rede e Cabo', 'Instalação de placa PCIe Gigabit e passagem de cabo blindado na oficina.',
    '09320-130', 'Avenida Barão de Mauá', 'Jardim Pilar', 'Mauá', 'São Paulo',
    NULL, '1560', '2026-11-17 08:30:00', -23.66120000, -46.45820000, 9, 2
),
(
    'Débora Assis', 'debora.assis@petshopzl.com.br', '11990123490',
    'Configuração de Impressora Térmica', 'Instalação de impressora não fiscal USB para emissão de recibos no caixa.',
    '03071-000', 'Rua Melo Freire', 'Tatuapé', 'São Paulo', 'São Paulo',
    'Box 14', '630', '2026-11-19 10:00:00', -23.53820000, -46.57850000, 10, 2
),
(
    'Rodrigo Nascimento', 'rodrigo.nasc@metalurgica.com.br', '11981230011',
    'Reparo Emergencial em Link de Dados', 'Diagnóstico de perda de pacotes entre o servidor central e o setor de expedição.',
    '09951-200', 'Rua Álvares Cabral', 'Serraria', 'Diadema', 'São Paulo',
    'Galpão 5', '430', '2026-11-19 14:00:00', -23.69210000, -46.60980000, 1, 3
),
(
    'Simone Oliveira', 'simone.oliveira@clinica.com.br', '11992340022',
    'Atualização de Software de Prontuário', 'Backup do banco de dados SQL e atualização do sistema em 6 estações.',
    '09040-160', 'Rua Catequese', 'Vila Guiomar', 'Santo André', 'São Paulo',
    '2º andar', '715', '2026-11-20 08:30:00', -23.66350000, -46.54010000, 2, 3
),
(
    'Marcelo Henrique Dias', 'marcelo.dias@gmail.com', '11973450033',
    'Remoção de Malware e Ransomware', 'Isolamento de máquina infectada, limpeza profunda e restauração de arquivos.',
    '09560-500', 'Avenida Tijucussu', 'Olímpico', 'São Caetano do Sul', 'São Paulo',
    'Apto 54', '390', '2026-11-20 11:30:00', -23.62850000, -46.56250000, 3, 3
),
(
    'Patrícia Rezende', 'patricia.rezende@autopecas.com.br', '11984560044',
    'Instalação de Leitor Biométrico', 'Configuração de relógio de ponto eletrônico e integração com rede local.',
    '09810-300', 'Avenida Capitão Casa', 'Dos Casa', 'São Bernardo do Campo', 'São Paulo',
    'Recepção', '1090', '2026-11-21 09:00:00', -23.71920000, -46.56880000, 4, 3
),
(
    'Andréia Souza', 'andreia.souza@gmail.com', '11995670055',
    'Troca de Tela e Teclado de Notebook', 'Substituição de display Full HD 15.6" e teclado ABNT2 retroiluminado.',
    '04082-003', 'Alameda dos Maracatins', 'Indianópolis', 'São Paulo', 'São Paulo',
    'Apto 91', '1180', '2026-11-21 14:00:00', -23.60850000, -46.65820000, 5, 3
),
(
    'caio.ferreira@outlook.com', 'caio.ferreira@outlook.com', '11976780066',
    'Configuração de DVR e Acesso Remoto', 'Atualização de firmware do DVR Intelbras e liberação de visualização via Cloud.',
    '09270-400', 'Avenida Sorocaba', 'Parque João Ramalho', 'Santo André', 'São Paulo',
    NULL, '510', '2026-11-22 10:30:00', -23.65820000, -46.50950000, 6, 3
),
(
    'Luciana Martins', 'luciana.martins@gmail.com', '11987890077',
    'Instalação de Antena Externa 4G/5G', 'Instalação de roteador rural/corporativo com antena externa de alto ganho.',
    '09990-080', 'Rua das Ameixeiras', 'Eldorado', 'Diadema', 'São Paulo',
    'Chácara 2', '150', '2026-11-16 13:00:00', -23.73100000, -46.62150000, 7, 4
),
(
    'Fernando Cunha', 'fernando.cunha@investimentos.com', '11998900088',
    'Montagem de Setup Multi-Monitor', 'Instalação de suporte articulado triplo, docking station Thunderbolt e calibração.',
    '01451-001', 'Avenida Brigadeiro Faria Lima', 'Jardim Paulistano', 'São Paulo', 'São Paulo',
    '18º andar', '2277', '2026-11-19 09:00:00', -23.57580000, -46.68650000, 8, 4
),
(
    'Sônia Maria Pereira', 'sonia.pereira@hotmail.com', '11979010099',
    'Diagnóstico de Placa-Mãe', 'Teste de bancada em desktop que não liga, verificação de capacitores e BIOS.',
    '09340-220', 'Rua Ribeirão Pires', 'Jardim Zaíra', 'Mauá', 'São Paulo',
    'Casa 1', '820', '2026-11-20 15:30:00', -23.65480000, -46.44120000, 9, 4
),
(
    'Victor Hugo Andrade', 'victor.andrade@gmail.com', '11980120010',
    'Crimpagem e Identificação de Pontos', 'Refazer 12 conectores RJ45 blindados e etiquetar patch panel.',
    '03320-000', 'Rua Apucarana', 'Tatuapé', 'São Paulo', 'São Paulo',
    'Sobreloja', '455', '2026-11-21 16:00:00', -23.54950000, -46.56620000, 10, 4
),
(
    'Elaine Cristina Santos', 'elaine.santos@farmaciaabc.com.br', '11991112200',
    'Instalação de Terminal de Consulta', 'Fixação e configuração de leitor de preços conectado via Wi-Fi ao servidor.',
    '09910-470', 'Avenida Fábio Eduardo Ramos Esquivel', 'Centro', 'Diadema', 'São Paulo',
    'Loja 1', '1200', '2026-11-26 09:00:00', -23.68750000, -46.61920000, 1, 1
),
(
    'Maurício Tavares', 'mauricio.tavares@engenharia.com', '11982223311',
    'Configuração de Firewall Sophos', 'Criação de políticas de bloqueio web, QoS e failover entre dois links de internet.',
    '09030-320', 'Rua Senador Fláquer', 'Centro', 'Santo André', 'São Paulo',
    'Sala 105', '340', '2026-11-27 10:00:00', -23.65620000, -46.53180000, 2, 1
),
(
    'Renato Barros', 'renato.barros@gmail.com', '11973334422',
    'Upgrade de SSD em MacBook Pro', 'Clonagem de sistema macOS e instalação de SSD NVMe de 1TB com adaptador.',
    '09521-310', 'Rua Alegre', 'Barcelona', 'São Caetano do Sul', 'São Paulo',
    'Apto 72', '680', '2026-11-28 14:30:00', -23.61890000, -46.54950000, 3, 1
),
(
    'Kátia Regina Moreira', 'katia.moreira@logistica.com.br', '11994445533',
    'Manutenção em Coletores Honeywell', 'Atualização de sistema operacional Android industrial e pareamento Wi-Fi.',
    '09840-000', 'Estrada dos Alvarengas', 'Assunção', 'São Bernardo do Campo', 'São Paulo',
    'Doca 1', '3100', '2026-11-29 08:30:00', -23.73850000, -46.58120000, 4, 1
),
(
    'Guilherme Monteiro', 'guilherme.mont@startup.io', '11985556644',
    'Infraestrutura de Rede para Coworking', 'Instalação de 4 access points Ubiquiti UniFi gerenciados via Cloud Key.',
    '04011-060', 'Rua Joaquim Távora', 'Vila Mariana', 'São Paulo', 'São Paulo',
    'Casa Comercial', '1020', '2026-11-29 13:30:00', -23.58620000, -46.63950000, 5, 1
),
(
    'Daniela Vasques', 'daniela.vasques@gmail.com', '11976667755',
    'Configuração de Impressora Wi-Fi', 'Compartilhamento de multifuncional Epson EcoTank em 4 notebooks da residência.',
    '09240-000', 'Avenida Utinga', 'Utinga', 'Santo André', 'São Paulo',
    'Casa 3', '490', '2026-11-30 09:30:00', -23.63120000, -46.54320000, 6, 1
),
(
    'Otávio Augusto Silva', 'otavio.silva@supermercado.com.br', '11997778866',
    'Revisão de Cabeamento de Caixas', 'Substituição de patch cords danificados em 8 checkouts e organização sob balcão.',
    '09941-100', 'Avenida Antônio Piranga', 'Centro', 'Diadema', 'São Paulo',
    NULL, '750', '2026-11-30 14:00:00', -23.68150000, -46.61450000, 7, 1
),
(
    'Carolina Mendes', 'carolina.mendes@escritoriojuridico.com', '11988889977',
    'Implementação de Backup Offline', 'Configuração de rotina semanal automatizada para HD externo criptografado com BitLocker.',
    '01305-000', 'Rua Augusta', 'Consolação', 'São Paulo', 'São Paulo',
    'Conjunto 88', '1490', '2026-11-30 16:30:00', -23.55680000, -46.65890000, 8, 1
);
GO