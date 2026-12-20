-- Borra TODAS las ventas (con sus pagos y detalles) de la base Biju2026DB.
-- Usalo solo para limpiar datos de prueba: no se puede deshacer.
-- Los clientes y productos NO se tocan, y el stock NO se restituye
-- (si querés, corregilo a mano desde la pantalla Productos).
--
-- Cómo usarlo: abrí este archivo en Visual Studio (o SSMS), conectate a
-- .\SQLEXPRESS / Biju2026DB y ejecutalo.

USE Biju2026DB;
GO

BEGIN TRANSACTION;

DELETE FROM PagosVentas;
DELETE FROM DetallesVentas;
DELETE FROM Ventas;

COMMIT TRANSACTION;
GO

SELECT (SELECT COUNT(*) FROM Ventas)         AS Ventas,
       (SELECT COUNT(*) FROM DetallesVentas) AS Detalles,
       (SELECT COUNT(*) FROM PagosVentas)    AS Pagos;
GO
