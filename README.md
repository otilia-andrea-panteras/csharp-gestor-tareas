# Gestor de Tareas
[![Unlicense](https://img.shields.io/badge/license-Unlicense-blue.svg)](https://unlicense.org)   

Aplicación de consola en C# para gestionar una lista de tareas.

## Caracteristicas
- Agregar tarea a la lista y ver lista.
- Menú interactivo en consola.
- Manejo de errores

## Ejecutar proyecto

```bash
dotnet run
```
## Ejecutar tests
```bash
dotnet test
```
## Ejemplo
```bash
1. Agregar Tarea | 2. Listar | 3. Salir
1
Descripción: Cortar el pasto
1. Agregar Tarea | 2. Listar | 3. Salir
1
Descripción: Hacer la tarta
1. Agregar Tarea | 2. Listar | 3. Salir
1
Descripción: Limpiar el baño
1. Agregar Tarea | 2. Listar | 3. Salir
2
- [ ] Cortar el pasto
- [ ] Hacer la tarta
- [ ] Limpiar el baño
1. Agregar Tarea | 2. Listar | 3. Salir
```
## Estructura del proyecto
```bash
csharp-gestor-tareas/
├── GestorTareas.slnx
├── GestorTareas.Tests/
│   ├── GestorTareas.Tests.cs
│   └── GestorTareas.Tests.csproj
└── src/
    └── GestorTareas/
        ├── GestorTareas.cs
        └── csharp-gestor-tareas.csproj
```
