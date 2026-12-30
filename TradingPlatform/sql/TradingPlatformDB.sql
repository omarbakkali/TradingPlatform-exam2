-- Exécuter APRÈS "dotnet ef database update"
USE TradingPlatformDB;
GO
INSERT INTO Assets (Symbol, Name, Price) VALUES ('BTC','Bitcoin',60000), ('AAPL','Apple',200);
GO
CREATE OR ALTER PROCEDURE RechercherUneTable @Nom sysname AS
    SELECT name, create_date FROM sys.tables WHERE name = @Nom;
GO
CREATE OR ALTER PROCEDURE AfficherOrdres @UserId INT AS
    SELECT * FROM Orders WHERE UserId = @UserId;
GO
CREATE OR ALTER FUNCTION dbo.ValeurPortefeuille (@UserId INT) RETURNS DECIMAL(18,4) AS
BEGIN
    RETURN (SELECT ISNULL(SUM(p.Quantity * a.Price), 0)
            FROM Portfolio p JOIN Assets a ON a.Id = p.AssetId WHERE p.UserId = @UserId);
END;
GO
-- Contrôle les ordres d'achat en attente (l'application débite elle-même les ordres exécutés)
CREATE OR ALTER TRIGGER TR_Orders_Solde ON Orders AFTER INSERT AS
BEGIN
    IF EXISTS (SELECT 1 FROM inserted i JOIN Wallets w ON w.UserId = i.UserId
               WHERE i.Side = 'Buy' AND i.Status = 'Pending'
               GROUP BY i.UserId, w.Balance HAVING SUM(i.Quantity * i.Price) > w.Balance)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50001, 'Solde insuffisant.', 1;
    END
END;
GO
DECLARE @Id INT, @Side NVARCHAR(10);
DECLARE curOrdres CURSOR LOCAL FAST_FORWARD FOR SELECT Id, Side FROM Orders;
OPEN curOrdres;
FETCH NEXT FROM curOrdres INTO @Id, @Side;
WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT CONCAT('Ordre ', @Id, ' : ', @Side);
    FETCH NEXT FROM curOrdres INTO @Id, @Side;
END
CLOSE curOrdres;
DEALLOCATE curOrdres;
