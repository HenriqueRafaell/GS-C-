-- ============================================================
-- SpaceTech Hub - Script do Banco de Dados MySQL
-- A Nova Economia Espacial - FIAP 2025
-- ============================================================

CREATE DATABASE IF NOT EXISTS projetogs
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE projetogs;

-- Tabela: CategoriasImpacto
CREATE TABLE IF NOT EXISTS `CategoriasImpacto` (
    `Id`       INT NOT NULL AUTO_INCREMENT,
    `Nome`     VARCHAR(100) NOT NULL,
    `Descricao` VARCHAR(300) NOT NULL DEFAULT '',
    PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tabela: Tecnologias
CREATE TABLE IF NOT EXISTS `Tecnologias` (
    `Id`                INT NOT NULL AUTO_INCREMENT,
    `Nome`              VARCHAR(150) NOT NULL,
    `Descricao`         VARCHAR(500) NOT NULL DEFAULT '',
    `MissaoOrigem`      VARCHAR(200) NOT NULL DEFAULT '',
    `AnoDerivacao`      INT NOT NULL,
    `Agencia`           VARCHAR(100) NOT NULL DEFAULT '',
    `DataCadastro`      DATETIME(6) NOT NULL,
    `CategoriaImpactoId` INT NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Tecnologias_CategoriasImpacto`
        FOREIGN KEY (`CategoriaImpactoId`) REFERENCES `CategoriasImpacto`(`Id`)
        ON DELETE CASCADE ON UPDATE CASCADE,
    INDEX `IX_Tecnologias_CategoriaImpactoId` (`CategoriaImpactoId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tabela: Usuarios
CREATE TABLE IF NOT EXISTS `Usuarios` (
    `Id`          INT NOT NULL AUTO_INCREMENT,
    `Nome`        VARCHAR(100) NOT NULL,
    `Email`       VARCHAR(150) NOT NULL,
    `SenhaHash`   LONGTEXT NOT NULL,
    `Perfil`      VARCHAR(50) NOT NULL DEFAULT 'Pesquisador',
    `DataCadastro` DATETIME(6) NOT NULL,
    PRIMARY KEY (`Id`),
    UNIQUE INDEX `UX_Usuarios_Email` (`Email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tabela de controle de migrations do EF Core
CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId`    VARCHAR(150) NOT NULL,
    `ProductVersion` VARCHAR(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT IGNORE INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20240101000000_InitialCreate', '9.0.5');

-- ============================================================
-- Dados iniciais: Categorias de Impacto
-- ============================================================
INSERT IGNORE INTO `CategoriasImpacto` (`Id`, `Nome`, `Descricao`) VALUES
(1, 'Saúde',         'Tecnologias aplicadas à medicina e bem-estar'),
(2, 'Agricultura',   'Inovações no agronegócio e monitoramento de culturas'),
(3, 'Consumo',       'Produtos derivados para o mercado consumidor'),
(4, 'Meio Ambiente', 'Monitoramento climático e preservação ambiental'),
(5, 'Comunicações',  'Telecomunicações e conectividade via satélite');

-- ============================================================
-- Dados iniciais: Tecnologias
-- ============================================================
INSERT IGNORE INTO `Tecnologias`
    (`Id`, `Nome`, `Descricao`, `MissaoOrigem`, `AnoDerivacao`, `Agencia`, `DataCadastro`, `CategoriaImpactoId`)
VALUES
(1, 'Espuma Viscoelástica',
    'Desenvolvida para absorver impactos em assentos de astronautas, hoje usada em colchões e almofadas ortopédicas.',
    'Programa Apollo', 1966, 'NASA', '2024-01-01 00:00:00', 3),
(2, 'Purificador de Água',
    'Sistema de filtragem e purificação criado para garantir água potável em missões espaciais.',
    'Estação Espacial Internacional', 1972, 'NASA', '2024-01-02 00:00:00', 1),
(3, 'Sensor CMOS',
    'Sensor de imagem desenvolvido para câmeras de satélites, hoje presente em smartphones.',
    'Satélites de Observação', 1993, 'NASA/JPL', '2024-01-03 00:00:00', 3),
(4, 'Monitoramento de Plantações via Satélite',
    'Uso de imagens de satélite para análise de saúde de culturas e otimização de irrigação.',
    'Landsat', 1972, 'NASA/USGS', '2024-01-04 00:00:00', 2),
(5, 'GPS de Alta Precisão',
    'Sistema global de posicionamento por satélite com precisão centimétrica para uso agrícola e logístico.',
    'Programa NAVSTAR', 1978, 'DoD/NASA', '2024-01-05 00:00:00', 2);

-- ============================================================
-- Usuário admin padrão (senha: Admin@123 - hash BCrypt)
-- NOTA: Recrie este hash com BCrypt antes de usar em produção
-- ============================================================
INSERT IGNORE INTO `Usuarios` (`Nome`, `Email`, `SenhaHash`, `Perfil`, `DataCadastro`)
VALUES (
    'Administrador',
    'admin@spacetech.com',
    '$2a$11$rJrpijQ2WLmBdyvCVL3pRuRH2D5kcF6MRBLSQ5VZnL0PfJJ3aXuQq',
    'Administrador',
    NOW()
);

SELECT 'Script executado com sucesso!' AS Status;
