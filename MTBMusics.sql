CREATE DATABASE MTBMusics;
GO

USE MTBMusics;
GO

-- 1. Tabela Usuario
CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1, 1) PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    Senha VARCHAR(255) NOT NULL,
    TipoUsuario VARCHAR(20) NOT NULL,
    CHECK (TipoUsuario IN ('Admin', 'Usuario')),
    Ativo BIT NOT NULL DEFAULT 1,
    DataCadastro DATE NOT NULL DEFAULT GETDATE()
);
GO

-- 2. Tabela Musica
CREATE TABLE Musica (
    IdMusica INT IDENTITY(1, 1) PRIMARY KEY,
    Titulo VARCHAR(150) NOT NULL,
    Artista VARCHAR(150) NOT NULL,
    DataLancamento DATE NOT NULL,
    CHECK (YEAR(DataLancamento) BETWEEN 1860 AND YEAR(GETDATE())),
    DuracaoSegundos INT NOT NULL,
    CHECK (DuracaoSegundos > 0),
    Letra VARCHAR(MAX) NULL,
    CapaUrl VARCHAR(500) NULL,
    VideoUrl VARCHAR(500) NULL,
    YoutubeId VARCHAR(50) NULL,
    Reproducoes INT NOT NULL DEFAULT 0,
    DataCadastro DATE NOT NULL DEFAULT GETDATE(),
    DataAtualizacao DATE NULL
);
GO

-- 3. Tabela Genero
CREATE TABLE Genero (
    IdGenero INT IDENTITY(1, 1) PRIMARY KEY,
    Nome VARCHAR(50) NOT NULL UNIQUE,
    Descricao VARCHAR(255) NULL
);
GO

-- 4. Tabela MusicaGenero
CREATE TABLE MusicaGenero (
    IdMusica INT NOT NULL,
    IdGenero INT NOT NULL,

    CONSTRAINT PK_MusicaGenero PRIMARY KEY (IdMusica, IdGenero),
    CONSTRAINT FK_MusicaGenero_Musica FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica),
    CONSTRAINT FK_MusicaGenero_Genero FOREIGN KEY (IdGenero) REFERENCES Genero(IdGenero)
);
GO

-- 5. Tabela Comentario
CREATE TABLE Comentario (
    IdComentario INT IDENTITY(1, 1) PRIMARY KEY,
    IdMusica INT NOT NULL,
    IdUsuario INT NOT NULL,
    Texto VARCHAR(500) NOT NULL,
    DataCadastro DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Comentario_Musica FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica) ON DELETE CASCADE,
    CONSTRAINT FK_Comentario_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario)
);
GO

-- 6. Tabelas de Album Compartilhado com Amigos
CREATE TABLE AlbumCompartilhado (
    IdAlbum INT IDENTITY(1, 1) PRIMARY KEY,
    Nome VARCHAR(120) NOT NULL,
    Descricao VARCHAR(255) NULL,
    CodigoConvite VARCHAR(20) NOT NULL UNIQUE,
    IdCriador INT NOT NULL,
    DataCriacao DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_AlbumCompartilhado_Criador FOREIGN KEY (IdCriador) REFERENCES Usuario(IdUsuario)
);
GO

CREATE TABLE AlbumCompartilhadoMembro (
    IdAlbum INT NOT NULL,
    IdUsuario INT NOT NULL,
    CONSTRAINT PK_AlbumCompartilhadoMembro PRIMARY KEY (IdAlbum, IdUsuario),
    CONSTRAINT FK_AlbumMembro_Album FOREIGN KEY (IdAlbum) REFERENCES AlbumCompartilhado(IdAlbum) ON DELETE CASCADE,
    CONSTRAINT FK_AlbumMembro_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario)
);
GO

CREATE TABLE AlbumCompartilhadoMusica (
    IdAlbum INT NOT NULL,
    IdMusica INT NOT NULL,
    IdUsuarioAdicionou INT NOT NULL,
    DataAdicao DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_AlbumCompartilhadoMusica PRIMARY KEY (IdAlbum, IdMusica),
    CONSTRAINT FK_AlbumMusica_Album FOREIGN KEY (IdAlbum) REFERENCES AlbumCompartilhado(IdAlbum) ON DELETE CASCADE,
    CONSTRAINT FK_AlbumMusica_Musica FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica) ON DELETE CASCADE,
    CONSTRAINT FK_AlbumMusica_Usuario FOREIGN KEY (IdUsuarioAdicionou) REFERENCES Usuario(IdUsuario)
);
GO

-- 7. Tabela HistoricoReproducao (mais ouvidas por usuario e por grupo)
CREATE TABLE HistoricoReproducao (
    IdReproducao INT IDENTITY(1, 1) PRIMARY KEY,
    IdMusica INT NOT NULL,
    IdUsuario INT NOT NULL,
    DataReproducao DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Historico_Musica FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica) ON DELETE CASCADE,
    CONSTRAINT FK_Historico_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario)
);
GO

-- TRIGGER: Exclusao de Usuario - soft delete
CREATE TRIGGER TR_UsuarioSoftDelete
ON Usuario
INSTEAD OF DELETE
AS
BEGIN
    UPDATE Usuario
    SET Ativo = 0
    WHERE IdUsuario IN (SELECT IdUsuario FROM deleted)
END;
GO
