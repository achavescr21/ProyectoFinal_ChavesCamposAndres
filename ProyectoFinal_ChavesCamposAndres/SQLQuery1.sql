USE [ProyectoFinal_ChavesCamposAndres];

SELECT
    u.NombreCompleto,
    u.Email AS Correo,
    COALESCE(r.Name, 'Sin rol') AS Rol
FROM dbo.AspNetUsers AS u
LEFT JOIN dbo.AspNetUserRoles AS ur
    ON ur.UserId = u.Id
LEFT JOIN dbo.AspNetRoles AS r
    ON r.Id = ur.RoleId
ORDER BY u.Email, r.Name;