/* =====================================================================
   Audit propreté - création de la base AUDIT (production)

   AVANT DE LANCER : renseigner les 4 valeurs de la partie 0.
   Le script s'arrête tout seul si une valeur n'est pas renseignée
   ou si la base contient déjà les tables.
   Durée normale : quelques secondes.
   ===================================================================== */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
GO

/* ---------- 0. Valeurs à renseigner ---------- */
-- Compte SQL utilisé par l'application (chaîne de connexion du conteneur Docker)
IF OBJECT_ID('tempdb..#parametres') IS NOT NULL DROP TABLE #parametres;
CREATE TABLE #parametres (cle sysname PRIMARY KEY, valeur nvarchar(255) NOT NULL);
INSERT INTO #parametres (cle, valeur) VALUES
    (N'login_appli',    N'audit_app'),
    (N'mdp_appli',      N'A_REMPLACER'),
    -- Premier administrateur : adresse EXACTE de son compte Microsoft
    (N'admin_nom',      N'A_REMPLACER'),
    (N'admin_email',    N'A_REMPLACER');

IF EXISTS (SELECT 1 FROM #parametres WHERE valeur = N'A_REMPLACER')
BEGIN
    RAISERROR(N'Renseignez les valeurs de la partie 0 avant de lancer le script.', 16, 1);
    SET NOEXEC ON;
END
GO

/* ---------- 1. Base ---------- */
-- Fichiers dans le dossier par défaut du serveur SQL
USE [master];
IF DB_ID(N'AUDIT') IS NULL
    CREATE DATABASE [AUDIT];
GO

ALTER DATABASE [AUDIT] SET RECOVERY FULL;   -- prod : prévoir des sauvegardes du journal (sinon SIMPLE)
ALTER DATABASE [AUDIT] SET PAGE_VERIFY CHECKSUM;
ALTER DATABASE [AUDIT] SET AUTO_CLOSE OFF;
ALTER DATABASE [AUDIT] SET AUTO_SHRINK OFF;
GO

USE [AUDIT];
GO

IF OBJECT_ID(N'dbo.utilisateur', N'U') IS NOT NULL
BEGIN
    RAISERROR(N'Les tables existent déjà : script arrêté, rien n''a été modifié.', 16, 1);
    SET NOEXEC ON;
END
GO

/* ---------- 2. Tables (tout ou rien) ---------- */
BEGIN TRANSACTION;

CREATE TABLE dbo.quartier (
    id   uniqueidentifier NOT NULL CONSTRAINT df_quartier_id DEFAULT (newsequentialid()),
    nom  nvarchar(255)    NOT NULL,
    CONSTRAINT pk_quartier PRIMARY KEY CLUSTERED (id),
    CONSTRAINT uq_quartier_nom UNIQUE (nom)
);

CREATE TABLE dbo.rue (
    id   uniqueidentifier NOT NULL CONSTRAINT df_rue_id DEFAULT (newsequentialid()),
    nom  nvarchar(255)    NOT NULL,
    CONSTRAINT pk_rue PRIMARY KEY CLUSTERED (id),
    CONSTRAINT uq_rue_nom UNIQUE (nom)
);

CREATE TABLE dbo.utilisateur (
    id               uniqueidentifier NOT NULL CONSTRAINT df_utilisateur_id DEFAULT (newsequentialid()),
    nom              nvarchar(255)    NOT NULL,
    prenom           nvarchar(255)    NULL,
    email            nvarchar(255)    NULL,
    entra_object_id  uniqueidentifier NULL,
    actif            bit              NOT NULL CONSTRAINT df_utilisateur_actif DEFAULT ((1)),
    role             nvarchar(20)     NOT NULL CONSTRAINT df_utilisateur_role DEFAULT ('Auditeur'),
    CONSTRAINT pk_utilisateur PRIMARY KEY CLUSTERED (id),
    CONSTRAINT ck_utilisateur_role CHECK (role IN ('Admin', 'Auditeur', 'Agent'))
);

CREATE TABLE dbo.entree (
    id           uniqueidentifier NOT NULL CONSTRAINT df_entree_id DEFAULT (newsequentialid()),
    numero       nvarchar(20)     NOT NULL,
    id_rue       uniqueidentifier NOT NULL,
    id_quartier  uniqueidentifier NOT NULL,
    actif        bit              NOT NULL CONSTRAINT df_entree_actif DEFAULT ((1)),
    id_cdq       uniqueidentifier NULL,
    CONSTRAINT pk_entree PRIMARY KEY CLUSTERED (id),
    CONSTRAINT uq_entree_adresse UNIQUE (id_rue, numero),
    CONSTRAINT fk_entree_rue      FOREIGN KEY (id_rue)      REFERENCES dbo.rue (id),
    CONSTRAINT fk_entree_quartier FOREIGN KEY (id_quartier) REFERENCES dbo.quartier (id),
    CONSTRAINT fk_entree_cdq      FOREIGN KEY (id_cdq)      REFERENCES dbo.utilisateur (id)
);

CREATE TABLE dbo.partie (
    id     uniqueidentifier NOT NULL CONSTRAINT df_partie_id DEFAULT (newsequentialid()),
    nom    nvarchar(255)    NOT NULL,
    ordre  int              NOT NULL CONSTRAINT df_partie_ordre DEFAULT ((0)),
    actif  bit              NOT NULL CONSTRAINT df_partie_actif DEFAULT ((1)),
    CONSTRAINT pk_partie PRIMARY KEY CLUSTERED (id),
    CONSTRAINT uq_partie_nom UNIQUE (nom)
);

CREATE TABLE dbo.sous_partie (
    id         uniqueidentifier NOT NULL CONSTRAINT df_sous_partie_id DEFAULT (newsequentialid()),
    nom        nvarchar(255)    NOT NULL,
    id_partie  uniqueidentifier NOT NULL,
    ordre      int              NOT NULL CONSTRAINT df_sous_partie_ordre DEFAULT ((0)),
    actif      bit              NOT NULL CONSTRAINT df_sous_partie_actif DEFAULT ((1)),
    CONSTRAINT pk_sous_partie PRIMARY KEY CLUSTERED (id),
    CONSTRAINT uq_sous_partie UNIQUE (id_partie, nom),
    CONSTRAINT fk_sous_partie_partie FOREIGN KEY (id_partie) REFERENCES dbo.partie (id)
);

CREATE TABLE dbo.campagne (
    id      uniqueidentifier NOT NULL CONSTRAINT df_campagne_id DEFAULT (newsequentialid()),
    annee   int              NOT NULL,
    numero  int              NOT NULL,
    CONSTRAINT pk_campagne PRIMARY KEY CLUSTERED (id),
    CONSTRAINT uq_campagne UNIQUE (annee, numero),
    CONSTRAINT chk_campagne_numero CHECK (numero BETWEEN 1 AND 4)
);

CREATE TABLE dbo.audit_entree (
    id            uniqueidentifier NOT NULL CONSTRAINT df_audit_id DEFAULT (newid()),
    date_audit    date             NOT NULL,
    est_signe     bit              NOT NULL CONSTRAINT df_audit_est_signe DEFAULT ((0)),
    infos         bit              NULL,
    vitres        bit              NULL,
    commentaires  nvarchar(1000)   NULL,
    id_auditeur   uniqueidentifier NOT NULL,
    id_cdq        uniqueidentifier NOT NULL,
    id_entree     uniqueidentifier NOT NULL,
    id_campagne   uniqueidentifier NOT NULL,
    prestation    nvarchar(30)     NULL,
    CONSTRAINT pk_audit PRIMARY KEY CLUSTERED (id),
    CONSTRAINT uq_audit_entree_campagne UNIQUE (id_entree, id_campagne),
    CONSTRAINT fk_audit_auditeur FOREIGN KEY (id_auditeur) REFERENCES dbo.utilisateur (id),
    CONSTRAINT fk_audit_cdq      FOREIGN KEY (id_cdq)      REFERENCES dbo.utilisateur (id),
    CONSTRAINT fk_audit_entree   FOREIGN KEY (id_entree)   REFERENCES dbo.entree (id),
    CONSTRAINT fk_audit_campagne FOREIGN KEY (id_campagne) REFERENCES dbo.campagne (id)
);

CREATE TABLE dbo.audit_sous_partie (
    id_audit        uniqueidentifier NOT NULL,
    id_sous_partie  uniqueidentifier NOT NULL,
    note            int              NULL,
    CONSTRAINT pk_audit_sous_partie PRIMARY KEY CLUSTERED (id_audit, id_sous_partie),
    CONSTRAINT fk_asp_audit       FOREIGN KEY (id_audit)       REFERENCES dbo.audit_entree (id) ON DELETE CASCADE,
    CONSTRAINT fk_asp_sous_partie FOREIGN KEY (id_sous_partie) REFERENCES dbo.sous_partie (id),
    CONSTRAINT ck_audit_sous_partie_note CHECK (note IS NULL OR note IN (0, 1, 2))
);

/* ---------- 3. Index ---------- */
CREATE INDEX ix_audit_id_auditeur     ON dbo.audit_entree (id_auditeur);
CREATE INDEX ix_audit_id_campagne     ON dbo.audit_entree (id_campagne);
CREATE INDEX ix_audit_id_cdq          ON dbo.audit_entree (id_cdq);
CREATE INDEX ix_audit_sous_partie_sp  ON dbo.audit_sous_partie (id_sous_partie);
CREATE INDEX ix_entree_id_cdq         ON dbo.entree (id_cdq);
CREATE INDEX ix_entree_id_quartier    ON dbo.entree (id_quartier);
CREATE INDEX ix_sous_partie_id_partie ON dbo.sous_partie (id_partie);
CREATE UNIQUE INDEX uq_utilisateur_email ON dbo.utilisateur (email)           WHERE email IS NOT NULL;
CREATE UNIQUE INDEX uq_utilisateur_entra ON dbo.utilisateur (entra_object_id) WHERE entra_object_id IS NOT NULL;

/* ---------- 4. Premier administrateur ---------- */
INSERT INTO dbo.utilisateur (nom, email, role)
SELECT (SELECT valeur FROM #parametres WHERE cle = N'admin_nom'),
       (SELECT valeur FROM #parametres WHERE cle = N'admin_email'),
       'Admin';

COMMIT TRANSACTION;
GO

/* ---------- 5. Compte SQL de l'application (droits limités aux données) ---------- */
DECLARE @login sysname       = (SELECT valeur FROM #parametres WHERE cle = N'login_appli');
DECLARE @mdp   nvarchar(255) = (SELECT valeur FROM #parametres WHERE cle = N'mdp_appli');
DECLARE @sql   nvarchar(max);

IF SUSER_ID(@login) IS NULL
BEGIN
    SET @sql = N'CREATE LOGIN ' + QUOTENAME(@login) + N' WITH PASSWORD = ' + QUOTENAME(@mdp, '''')
             + N', DEFAULT_DATABASE = [AUDIT], CHECK_POLICY = ON;';
    EXEC (@sql);
END

IF USER_ID(@login) IS NULL
BEGIN
    SET @sql = N'CREATE USER ' + QUOTENAME(@login) + N' FOR LOGIN ' + QUOTENAME(@login) + N';';
    EXEC (@sql);
END

EXEC sp_addrolemember N'db_datareader', @login;
EXEC sp_addrolemember N'db_datawriter', @login;
GO

/* ---------- 6. Vérification ---------- */
SELECT name AS table_creee FROM sys.tables ORDER BY name;              -- 9 tables attendues
SELECT nom, email, role FROM dbo.utilisateur;                          -- l'administrateur
DROP TABLE #parametres;
SET NOEXEC OFF;
GO
