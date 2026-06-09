-- =====================================================================
-- Reentry — Catálogo da Nova Economia Espacial
-- ProjetoGS — Script de criação e carga inicial do banco (MySQL 8.x)
--
-- Observação: a API (ProjetoGS.ApiService) também cria o schema
-- automaticamente via EF Core (EnsureCreated) + seed na primeira execução.
-- Este script é o entregável de banco modelado no MySQL Workbench e
-- pode ser executado manualmente para provisionar o banco do zero.
-- =====================================================================

DROP DATABASE IF EXISTS `reentry`;
CREATE DATABASE `reentry` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE `reentry`;

-- ---------------------------------------------------------------------
-- Tabela: Categorias (Categorias de Impacto — setores da Terra)
-- ---------------------------------------------------------------------
CREATE TABLE `Categorias` (
  `Id`        INT NOT NULL AUTO_INCREMENT,
  `Nome`      VARCHAR(80)  NOT NULL,
  `Descricao` VARCHAR(255) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- ---------------------------------------------------------------------
-- Tabela: Usuarios (senha SEMPRE como hash BCrypt — nunca texto plano)
-- ---------------------------------------------------------------------
CREATE TABLE `Usuarios` (
  `Id`        INT NOT NULL AUTO_INCREMENT,
  `Nome`      VARCHAR(120) NOT NULL,
  `Email`     VARCHAR(160) NOT NULL,
  `SenhaHash` LONGTEXT NOT NULL,
  `Perfil`    VARCHAR(20)  NOT NULL,
  `CriadoEm`  DATETIME(6)  NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_Usuarios_Email` (`Email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- ---------------------------------------------------------------------
-- Tabela: Tecnologias (spinoffs espaciais catalogados)
-- ---------------------------------------------------------------------
CREATE TABLE `Tecnologias` (
  `Id`                 INT NOT NULL AUTO_INCREMENT,
  `Nome`               VARCHAR(120)  NOT NULL,
  `Descricao`          VARCHAR(1000) NOT NULL,
  `MissaoOrigem`       VARCHAR(120)  NOT NULL,
  `AnoReentrada`       INT NOT NULL,
  `NivelMaturidade`    INT NOT NULL,
  `CategoriaImpactoId` INT NOT NULL,
  `CriadoEm`           DATETIME(6) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_Tecnologias_CategoriaImpactoId` (`CategoriaImpactoId`),
  CONSTRAINT `FK_Tecnologias_Categorias_CategoriaImpactoId`
    FOREIGN KEY (`CategoriaImpactoId`) REFERENCES `Categorias` (`Id`)
    ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- =====================================================================
-- CARGA INICIAL (SEED)
-- =====================================================================

INSERT INTO `Categorias` (`Id`,`Nome`,`Descricao`) VALUES
 (1,'Saúde','Medicina, diagnósticos e equipamentos hospitalares.'),
 (2,'Agricultura','Monitoramento agrícola, sensores e precisão.'),
 (3,'Consumo','Produtos e tecnologias do dia a dia.'),
 (4,'Energia','Geração, eficiência e armazenamento de energia.'),
 (5,'Transporte','Mobilidade, segurança e logística.');

-- Usuários padrão. Hashes BCrypt válidos:
--   admin@reentry.space        -> senha: Admin@123
--   pesquisador@reentry.space  -> senha: Pesq@123
INSERT INTO `Usuarios` (`Nome`,`Email`,`SenhaHash`,`Perfil`,`CriadoEm`) VALUES
 ('Administrador Reentry','admin@reentry.space','$2a$11$H8LmwjaACYDEA3sFR1x3x.GLYPMg4TXqFdwj8SxL2QLtA9E0gSdfO','Administrador',UTC_TIMESTAMP(6)),
 ('Pesquisador Reentry','pesquisador@reentry.space','$2a$11$M7vXDjP9o3R6H5IpegS1r.2FvCNi0tQZ.NfY7InnJT.g38aaWzHtO','Pesquisador',UTC_TIMESTAMP(6));

INSERT INTO `Tecnologias`
 (`Nome`,`Descricao`,`MissaoOrigem`,`AnoReentrada`,`NivelMaturidade`,`CategoriaImpactoId`,`CriadoEm`) VALUES
 ('Espuma Viscoelástica','Material de absorção de impacto desenvolvido para assentos de astronautas, hoje em colchões e travesseiros.','Apollo',1991,9,3,UTC_TIMESTAMP(6)),
 ('Sensor CMOS de Imagem','Sensores compactos de câmera criados para sondas, base das câmeras de smartphones.','JPL Deep Space',1995,9,3,UTC_TIMESTAMP(6)),
 ('Purificador de Água Avançado','Tecnologia de filtragem da ISS aplicada a purificadores domésticos e regiões sem saneamento.','ISS',2006,8,1,UTC_TIMESTAMP(6)),
 ('Termômetro de Ouvido Infravermelho','Medição de temperatura por infravermelho derivada de sensores estelares.','Observação Astronômica',1991,9,1,UTC_TIMESTAMP(6)),
 ('Monitoramento Agrícola por Satélite','Imagens multiespectrais para precisão no agronegócio e previsão de safra.','Landsat',2000,8,2,UTC_TIMESTAMP(6)),
 ('Células Solares de Alta Eficiência','Painéis fotovoltaicos otimizados para satélites, adaptados à geração terrestre.','Satélites GEO',2003,7,4,UTC_TIMESTAMP(6)),
 ('Ferramentas Sem Fio','Ferramentas elétricas portáteis criadas para coleta de amostras lunares.','Apollo',1983,9,3,UTC_TIMESTAMP(6)),
 ('Sistema Anticolisão de Aeronaves','Algoritmos de navegação espacial aplicados à segurança do transporte aéreo.','NASA Aviation',1998,8,5,UTC_TIMESTAMP(6));
