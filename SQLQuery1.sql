USE [SistemaLogin_CHAVESCAMPOSANDRES];
GO

DECLARE @ArchivoDatos nvarchar(260) = (
    SELECT physical_name
    FROM sys.database_files
    WHERE file_id = 1
);

DECLARE @Carpeta nvarchar(260) =
    LEFT(@ArchivoDatos, LEN(@ArchivoDatos) - CHARINDEX(N'\', REVERSE(@ArchivoDatos)) + 1);

DECLARE @Fecha nvarchar(19) = CONVERT(nvarchar(19), SYSDATETIME(), 120);

DECLARE @ArchivoBak nvarchar(4000) =
    @Carpeta + N'SistemaLogin_CHAVESCAMPOSANDRES_'
    + REPLACE(REPLACE(@Fecha, N' ', N'_'), N':', N'-')
    + N'.bak';

BACKUP DATABASE [SistemaLogin_CHAVESCAMPOSANDRES]
TO DISK = @ArchivoBak
WITH COPY_ONLY, CHECKSUM, STATS = 10;

RESTORE VERIFYONLY FROM DISK = @ArchivoBak WITH CHECKSUM;

SELECT @Carpeta AS CarpetaDelRespaldo, @ArchivoBak AS RutaCompleta;