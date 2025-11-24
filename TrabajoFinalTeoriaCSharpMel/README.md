# NominaConsole Servicios Corporativos Caribe SRL (.NET Framework 4.8) - Prototipo

## Requerimientos
- Visual Studio 2019/2022 (con .NET Framework 4.8)
- SQL Server Express (instancia .\SQLEXPRESS)

## Pasos para preparar la BD
1. Abrir SQL Server Management Studio o Visual Studio -> Conexiones de datos (conectarse a .\SQLEXPRESS).
2. Ejecutar `CreateNominaDB.sql` para crear la base NominaDB y tablas.
3. Confirmar que la cadena de conexión en App.config apunta a: Data Source=.\SQLEXPRESS;Initial Catalog=NominaDB;Integrated Security=True

## Ejecutar la aplicación
1. Abrir el proyecto en Visual Studio.
2. Compilar.
3. Ejecutar (F5) — se abrirá consola con el menú CRUD y nómina.

## Notas
- ISR que implementé: si el salario base es menor de RD$ 34,685 no aplica ISR. Si es mayor aplica un 10%. 
- Repositorio ADO.NET para compatibilidad con .NET Framework 4.8.
