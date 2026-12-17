# AuraSpa – Módulo de Caja

Aplicación de escritorio de punto de venta para un salón de uñas con varias sucursales. Es el módulo de **caja** del sistema AuraSpa, desarrollado en la asignatura **Desarrollo de Software III** (INTEC, 2026).

El sistema se dividió en cuatro bloques: core, web, caja e integración. Este repositorio contiene únicamente el bloque de caja, que desarrollé yo.

## Funcionalidades

- Inicio de sesión de cajeros.
- Registro de ventas de productos y servicios, con emisión de facturas.
- Cotizaciones.
- Cuentas por cobrar e historial de pagos.
- Movimientos y balance de caja.
- Reportes imprimibles de facturas y cotizaciones.
- Modo sin conexión: si el sistema central no está disponible, las ventas se guardan en una base de datos local (SQLite) y se sincronizan después.

## Tecnologías

- C# / .NET 9, Windows Forms
- SQL Server (LocalDB) y SQLite, con Dapper
- ReportViewer (reportes RDLC)
- Comunicación con el sistema central mediante una API HTTP

## Estructura

| Proyecto | Responsabilidad |
| --- | --- |
| `Caja.App.WinForms` | Interfaz de usuario (formularios y reportes) |
| `Caja.Core` | Entidades, DTOs e interfaces |
| `Caja.Services` | Lógica de negocio: caja, facturas, autenticación, modo sin conexión y sincronización |
| `Caja.Data.SqlServer` | Acceso a datos |
| `Caja.Integracion` | Cliente HTTP para la API del sistema central |

## Cómo ejecutarlo

1. Abrir `Caja.NailsCenter.sln` en Visual Studio 2022 (requiere .NET 9 y Windows).
2. Establecer `Caja.App.WinForms` como proyecto de inicio y ejecutar.
3. Sin el sistema central en marcha, la caja funciona en modo de contingencia con un usuario de prueba definido en `AuthService.cs`.

## Limitaciones conocidas

- El usuario de prueba está escrito directamente en el código. Es solo para demostración; en un entorno real se eliminaría y la autenticación dependería únicamente del sistema central.
- La sincronización completa requiere los demás bloques de AuraSpa (core e integración), que no forman parte de este repositorio.

## Capturas

<!-- Añadir 2 o 3 capturas: inicio de sesión, ventas y factura -->

## Créditos

Proyecto académico en equipo. Módulo de caja desarrollado por Diana Ferreras.
La segunda fase del sistema, trabajada en la asignatura Aseguramiento de la Calidad, está en el repositorio del equipo: https://github.com/Gabrielabdp/AuraSpa
