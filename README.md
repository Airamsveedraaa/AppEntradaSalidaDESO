# 💿 Simulador de Planificación de Discos · Disk Scheduling Simulator

[![Version](https://img.shields.io/badge/version-1.1.0-blue.svg)](https://github.com/Airamsveedraaa/AppEntradaSalidaDESO/releases)
[![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE.md)

**🇪🇸 [Español](#-español) · 🇬🇧 [English](#-english)**

![Simulación de C-SCAN · C-SCAN simulation](docs/img/01_simulacion_cuarta_dosis.png)

---

## 🇪🇸 Español

Aplicación de escritorio para Windows (.NET 8, WPF) que resuelve ejercicios de **planificación de disco** tal y como se hacen en la asignatura *Diseño y Estructura de los Sistemas Operativos* (Tema 4): orden en que se atienden las peticiones, gráfica del cabezal, **tabla paso a paso** con las columnas de las soluciones (*Instante · Pendientes · Actual · Siguiente · Recorridas*), pistas recorridas, instantes y tiempo de acceso.

### 📥 Descarga
Descarga `SimuladorDiscos_v1.1.0.zip` de [Releases](https://github.com/Airamsveedraaa/AppEntradaSalidaDESO/releases), descomprímelo y abre `SimuladorDiscos.exe`. Es un único ejecutable autocontenido para Windows 10/11 de 64 bits: **no hace falta instalar .NET**.

📚 [Guía de usuario](GUIA_DE_USUARIO.md) · 🚀 [Guía rápida](GUIA_RAPIDA.md) · 🗂️ [Índice de documentación](INDICE_DOCUMENTACION.md)

### ✨ Qué hace
- **10 algoritmos**: FCFS, SSTF, SCAN, C-SCAN, LOOK, C-LOOK, F-SCAN, F-LOOK, SCAN-N y LOOK-N.
- **Peticiones en pistas o en bloques**: con la geometría (sectores/pista, caras, sector, bloque) o los bloques por cilindro, y numeración de pistas desde 0 o desde 1. La posición inicial también puede ser un bloque.
- **Instantes de llegada**: `valor:instante` en el mismo cuadro o por grupos. Tiempo por pista y por petición, como en los enunciados.
- **Tabla paso a paso** igual que las soluciones de clase, con las idas al extremo y los retornos marcados como "sin atender".
- **Comparar todos**: los 10 algoritmos con los mismos datos, ordenados por pistas recorridas.
- **Tiempo de acceso** desglosado (búsqueda + latencia + transferencia), incluido el caso de sectores de un bloque en caras distintas que se leen a la vez.
- **8 ejercicios del libro de problemas** precargados, guardar/abrir ejercicios (`.plan`) y exportar resultados a PNG.
- **Conversor de geometría**: capacidad ↔ cilindros y bloque → pista / CHS.

### 📐 Convenciones (las de las soluciones de clase)
- Las decisiones se toman al llegar a cada pista; una petición que llega **en el mismo instante** de la decisión ya cuenta.
- **SCAN** va hasta el extremo aunque no haya peticiones; **C-SCAN** va al extremo y vuelve al principio contando el retorno como pistas recorridas (y su tiempo).
- **F-SCAN / F-LOOK** congelan la cola: lo que llega espera al siguiente lote. **SCAN-N / LOOK-N** atienden grupos de N por orden de llegada.
- Bloque → pista: `⌊bloque / bloques por cilindro⌋ + primera pista`.

### 🛠️ Desarrollo
```powershell
dotnet run --project src/AppEntradaSalidaDESO        # ejecutar
dotnet test src/AppEntradaSalidaDESO.Tests           # tests contra las soluciones oficiales
.\scripts\PackageRelease.ps1                         # .exe + ZIP de la release en Release_Build/
```
Abrir directamente un ejemplo: `SimuladorDiscos.exe --ejemplo "Cuarta dosis" [--algoritmo C-SCAN] [--comparar]`.

Los 52 tests comprueban los algoritmos, la conversión de bloques, la tabla paso a paso y el tiempo de acceso contra las soluciones de *Pkioto 2010*, *Uhutube*, *El decente*, *Miudiño*, *Mira quién baila*, *Cuarta dosis*, *Ola de sensaciones* y *Diagnóstico mental*.

---

## 🇬🇧 English

Windows desktop application (.NET 8, WPF) that solves **disk scheduling** exercises the way they are done in the *Operating Systems Design and Structure* course (Unit 4, University of Huelva): the order in which requests are served, the head-movement chart, a **step-by-step table** with the same columns as the course solutions (*Instant · Pending · Current · Next · Tracks moved*), total tracks, instants and access time.

> The user interface is in Spanish, as in the course.

### 📥 Download
Download `SimuladorDiscos_v1.1.0.zip` from [Releases](https://github.com/Airamsveedraaa/AppEntradaSalidaDESO/releases), unzip it and run `SimuladorDiscos.exe`. It is a single self-contained executable for 64-bit Windows 10/11: **no .NET installation required**.

📚 [User guide (Spanish)](GUIA_DE_USUARIO.md) · 🚀 [Quick guide (Spanish)](GUIA_RAPIDA.md)

### ✨ Features
- **10 algorithms**: FCFS, SSTF, SCAN, C-SCAN, LOOK, C-LOOK, F-SCAN, F-LOOK, SCAN-N and LOOK-N.
- **Requests as tracks or blocks**: from the geometry (sectors/track, faces, sector size, block size) or blocks per cylinder, with tracks numbered from 0 or 1. The initial head position can be a block too.
- **Arrival times**: `value:instant` in the same box or as groups. Time per track and per request, as in the exercises.
- **Step-by-step table** matching the course solutions, with moves to the edge and returns marked as "not serving".
- **Compare all**: the 10 algorithms on the same data, sorted by total tracks.
- **Access time** breakdown (seek + latency + transfer), including blocks whose sectors sit on different faces and are read at once.
- **8 exercises from the course problem book** built in, save/open exercises (`.plan`) and export results as PNG.
- **Geometry converter**: capacity ↔ cylinders and block → track / CHS.

### 📐 Conventions (as in the course solutions)
- Decisions are taken on reaching each track; a request arriving **at the same instant** as the decision is already considered.
- **SCAN** goes to the edge even with no requests left; **C-SCAN** goes to the edge and returns to the start, counting the return as tracks moved (and its time).
- **F-SCAN / F-LOOK** freeze the queue: new arrivals wait for the next batch. **SCAN-N / LOOK-N** serve groups of N in arrival order.
- Block → track: `⌊block / blocks per cylinder⌋ + first track`.

### 🛠️ Development
```powershell
dotnet run --project src/AppEntradaSalidaDESO        # run
dotnet test src/AppEntradaSalidaDESO.Tests           # tests against the official solutions
.\scripts\PackageRelease.ps1                         # .exe + release ZIP in Release_Build/
```
Open an example directly: `SimuladorDiscos.exe --ejemplo "Cuarta dosis" [--algoritmo C-SCAN] [--comparar]`.

---

## 🏗️ Arquitectura · Architecture (MVVM)

```
src/
├── AppEntradaSalidaDESO/
│   ├── Algorithms/        10 algoritmos · 10 algorithms (IDiskSchedulingAlgorithm)
│   ├── Models/            Peticiones, resultados, geometría, ejercicio · Requests, results, geometry, exercise
│   ├── Services/
│   │   ├── AlgorithmService.cs        Registro de algoritmos · Algorithm registry
│   │   ├── DiskCalculationService.cs  Bloque → pista y tiempo de acceso · Block → track, access time
│   │   ├── ExerciseService.cs         Lectura de peticiones, guardar/abrir · Input parsing, save/open
│   │   ├── TraceBuilder.cs            Tabla paso a paso · Step-by-step table
│   │   └── ExampleLibrary.cs          Ejercicios del libro · Built-in exercises
│   ├── ViewModels/        MainViewModel, GeometryCalculatorViewModel
│   ├── Views/             MainWindow, GeometryCalculatorWindow
│   ├── Controls/          Gráfica del cabezal · Head-movement chart
│   ├── Converters/        Conversores WPF (números con coma o punto…) · WPF converters
│   └── Resources/         Icono · Icon
└── AppEntradaSalidaDESO.Tests/   Tests xUnit contra las soluciones · xUnit tests against the solutions
scripts/                   PackageRelease.ps1, Setup.bat
docs/                      Apuntes, problemas, soluciones, capturas, notas de versión · Course material, screenshots, release notes
```

---

## 📝 Changelog

### v1.1.0 (2026-12-26)
- ✅ **Ejecutable autocontenido** con icono propio: ya no hace falta instalar .NET.
- ✅ **Peticiones en bloques** directamente en la ventana principal (geometría o bloques por cilindro, numeración 0/1, posición inicial como bloque).
- ✅ **Tabla paso a paso** con las columnas de las soluciones; los pendientes incluyen la petición siguiente y se marcan los movimientos sin atender.
- ✅ **Comparar todos** los algoritmos con los mismos datos.
- ✅ **Ejemplos del libro**, guardar/abrir ejercicios y exportar a PNG.
- 🐛 Corregido: "0,1" en *Tiempo por pista* se leía como 1; "28.2" en `pista:instante` se leía como 282.
- 🐛 Corregido: tiempo de transferencia cuando los sectores de un bloque están en caras distintas y se leen a la vez.
- 🐛 Corregido: la gráfica marcaba como salto cualquier movimiento largo; ahora distingue atender, ir al extremo y retorno circular.
- 🧪 52 tests contra las soluciones oficiales (sustituyen al antiguo TestRunner).

### v1.0.0 (2026-01-24) - Versión Oficial
- ✅ Corrección crítica: eliminada lógica de intercepción incorrecta
- ✅ Corrección: selección de dirección en algoritmos SCAN
- ✅ Corrección: ordenamiento por posición en lugar de distancia
- ✅ Nueva funcionalidad: modo de visualización de pistas (Académico/Técnico)
- ✅ Mejora: conversor bidireccional de geometría
- ✅ Mejora: conversión de bloques a pistas con indexación configurable

### v0.2.0-beta (2026-01-23)
- Añadidos algoritmos SCAN-N y LOOK-N
- Mejoras en el conversor de geometría

### v0.1.0-alpha (2026-01-20)
- Versión inicial con algoritmos básicos

---

## 🤝 Contribuir · Contributing

Las contribuciones son bienvenidas · Contributions are welcome:
1. Fork el repositorio · Fork the repository
2. Crea una rama (`git checkout -b feature/AmazingFeature`) · Create a branch
3. Haz commit de tus cambios · Commit your changes
4. Push a la rama · Push the branch
5. Abre un Pull Request · Open a Pull Request

---

## 📄 Licencia · License

Este proyecto está bajo la Licencia MIT. Ver [LICENSE.md](LICENSE.md). · This project is under the MIT License. See [LICENSE.md](LICENSE.md).

---

## 👨‍💻 Autor · Author

**Airam** - [@Airamsveedraaa](https://github.com/Airamsveedraaa)

### Colaboradores · Contributors

- **Sebastián** - [@sebascm-dev](https://github.com/sebascm-dev)

---

## 🙏 Agradecimientos · Acknowledgments

- Desarrollado como herramienta de estudio para la asignatura de Diseño y Estructura de Sistemas Operativos · Built as a study tool for the Operating Systems Design and Structure course
- Basado en el material académico de gestión de E/S · Based on the course's I/O management material
- Gracias a todos los que han probado y reportado issues · Thanks to everyone who tested it and reported issues

---

<div align="center">

**⭐ Si este proyecto te ha sido útil, considera darle una estrella en GitHub ⭐**

Made with ❤️ for students and educators

</div>
