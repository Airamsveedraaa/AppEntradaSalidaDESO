# 📖 Guía de Usuario - Simulador de Planificación de Discos

## 🎯 ¿Qué es esta aplicación?

Este simulador resuelve ejercicios de **planificación de disco** tal y como se trabajan en el Tema 4 de *Diseño y Estructura de los Sistemas Operativos*: decide en qué orden atiende el cabezal las peticiones con cada algoritmo y te enseña el recorrido, la tabla paso a paso y los tiempos.

Le das el enunciado (peticiones en pistas o en bloques, instantes de llegada, geometría del disco, tiempos) y te devuelve:

- 📈 **La gráfica** del movimiento del cabezal.
- 📋 **La tabla paso a paso**, con las mismas columnas que las soluciones de clase: *Instante · Pendientes · Actual · Siguiente · Recorridas*.
- 🧮 **Los resultados explicados**: conversión de bloques a pistas, secuencia atendida, pistas recorridas, instante final, media por petición y tiempo de acceso (búsqueda + latencia + transferencia).
- ⚖️ **La comparativa** de todos los algoritmos con los mismos datos.

**Algoritmos**: FCFS, SSTF, SCAN, C-SCAN, LOOK, C-LOOK, F-SCAN, F-LOOK, SCAN-N y LOOK-N.

---

## 📥 Instalación y Primer Uso

### Requisitos Previos
- **Sistema Operativo**: Windows 10 o Windows 11 (64-bit)
- **Nada más**: desde la versión 1.1.0 el ejecutable lleva .NET incluido, no hay que instalar nada.

### Pasos de Instalación
1. Descarga el archivo `SimuladorDiscos_v1.1.0.zip` desde la sección de [Releases](https://github.com/Airamsveedraaa/AppEntradaSalidaDESO/releases)
2. Extrae el contenido del ZIP en una carpeta de tu elección (por ejemplo: `C:\Programas\SimuladorDiscos`)
3. Haz doble clic en `SimuladorDiscos.exe`
4. *(Opcional)* Ejecuta `INSTALAR (Crear Acceso Directo).bat` para tener el icono en el escritorio

> **💡 Consejo**: Si Windows muestra una advertencia de seguridad (SmartScreen), haz clic en "Más información" y luego en "Ejecutar de todas formas". Es normal en aplicaciones descargadas de Internet que no están firmadas.

---

## 🖥️ La Ventana Principal

![Ventana principal con C-SCAN](docs/img/01_simulacion_cuarta_dosis.png)

### Barra Superior
- **Título**: el nombre del ejercicio (sale en los resultados y al guardar).
- **Ejemplo + Cargar**: carga uno de los ejercicios resueltos del libro de problemas y lo simula.
- **Nuevo / Abrir… / Guardar…**: empezar de cero, abrir o guardar un ejercicio (ficheros `.plan`).
- **Exportar imagen…**: guarda como PNG la pestaña de resultados que estés viendo (simulación o comparativa).
- **🛠️ Conversor**: la calculadora de geometría del disco (ver más abajo).

### Panel Izquierdo - Los Datos
De arriba abajo: **Algoritmo**, **Peticiones**, **Disco**, **Geometría** (solo aparece si trabajas con bloques o con tiempo de acceso) y **Tiempos**. Abajo están **Simular** y **Comparar todos**.

### Panel Derecho - Los Resultados
- **Simulación**: gráfica, resumen y tabla paso a paso del algoritmo elegido.
- **Comparativa**: todos los algoritmos ordenados por pistas recorridas, con el mejor resaltado.

Si falta algún dato o hay una petición fuera de los límites, sale un **aviso naranja** encima explicando qué pasa.

---

## 🚀 Cómo Usar la Aplicación - Paso a Paso

Vamos a meter el ejercicio *Cuarta dosis* del libro:

> *Disco de 8 Mbytes, 16 sectores por pista y 4 caras. Sector de 1 Kbyte y bloques de 2 sectores. La primera pista es la 1. El cabezal está en reposo tras atender al bloque 3520 y va hacia pistas más altas. C-SCAN, se pierden 0,1 unidades de tiempo por pista recorrida. Peticiones: bloque 215 (instante 0), 1055 (0), 3620 (0), 2840 (0), 303 (14), 2600 (17)…*

#### **Paso 1: El Algoritmo**
1. Elige **C-SCAN**.
2. Marca **Hacia pistas más altas ↑**.

#### **Paso 2: Las Peticiones**
1. Marca **Son bloques (se pasan a pistas)**.
2. Escribe cada bloque con su instante de llegada como `bloque:instante`:
   ```
   215:0, 1055:0, 3620:0, 2840:0, 303:14, 2600:17, 1819:23, 2961:23, 1201:23, 101:38, 3445:38, 259:42
   ```
   Si todas llegan a la vez basta con `215, 1055, 3620…`.

#### **Paso 3: El Disco**
1. **Primera pista**: `1` · **Última pista**: `128`.
2. **Posición inicial**: `3520` y marca **es un bloque**.

#### **Paso 4: La Geometría**
1. **Sectores por pista**: `16` · **Caras**: `4` · **Tamaño de sector**: `1024` · **Tamaño de bloque**: `2048`.
2. Deja **Bloques por cilindro** a `0`: se calculan solos (16 × 4 × 1024 / 2048 = 32).
3. **Numeración de pistas**: *Empieza en 1*.

#### **Paso 5: Los Tiempos**
1. **Por pista recorrida**: `0,1` · **Por petición atendida**: `0`.

#### **Paso 6: Simular**
Pulsa **Simular**. Verás:
- La conversión: *Pista = ⌊bloque / 32⌋ + 1*, bloque 3520 → pista 111, 215 → 7…
- La secuencia: 114 → 7 → 10 → 33 → 82 → 89 → 93 → 4 → 38 → 57 → 108 → 9.
- **660 pistas recorridas** e **instante final 66**, igual que la solución.
- La tabla con las idas al extremo y los retornos en gris ("sin atender").

> **💡 Atajo**: todo esto lo tienes ya hecho en **Ejemplo → Cuarta dosis → Cargar**.

---

## 📝 Las Peticiones en Detalle

### Pistas o Bloques
- **Son pistas**: los números son pistas (cilindros) directamente.
- **Son bloques**: se pasan a pistas con *pista = ⌊bloque / bloques por cilindro⌋ + primera pista*. La conversión aparece en el resumen.

### Instantes de Llegada
Hay dos formas; usa la que te resulte más cómoda:
- **En el mismo cuadro**, `valor:instante`: `215:0, 303:14, 1397:28.2`. Como las peticiones se separan por comas, aquí el decimal del instante va con **punto** (`28.2`).
- **Por grupos**: marca *Llegan por grupos*, escribe el instante y las peticiones de ese instante y pulsa **+ Añadir grupo**. Aquí el instante acepta coma (`28,2`).

> **📌 Regla de las soluciones**: una petición que llega en el mismo instante en que se decide la siguiente pista **ya cuenta** para esa decisión.

---

## 📐 La Geometría y la Conversión de Bloques

| El enunciado dice… | Pones… |
|---|---|
| "16 sectores por pista y 4 caras" | Sectores por pista `16`, Caras `4` |
| "sector de 1 Kbyte, bloques de 2 sectores" | Sector `1024`, Bloque `2048` |
| "tiene 20 bloques por pista" | Bloques por cilindro `20` (la geometría da igual) |
| "la primera pista es la pista 1" | Numeración: *Empieza en 1* |
| "la pista 0 es la pista central" | Numeración: *Empieza en 0* |
| "tras atender al bloque 3520" | Posición inicial `3520` + *es un bloque* |

---

## ⏱️ Los Tiempos

### Tiempo por pista y por petición
Deciden **en qué instante** llega el cabezal a cada pista, y por tanto qué peticiones han llegado ya:
- "se pierden 0,1 unidades por pista recorrida" → **Por pista** `0,1`.
- "cada petición tarda 1 instante en ser atendida" → **Por petición** `1` (y por pista `0` si no dice nada).

Los números aceptan **coma o punto** decimal (`0,1` y `0.1` valen igual).

### Tiempo de Acceso
Marca **Calcular tiempo de acceso** y rellena las **rpm** (y la geometría):
- **Búsqueda** = pistas recorridas × tiempo por pista (ms).
- **Latencia** = media vuelta × nº de peticiones.
- **Transferencia** = (sectores leídos por bloque / sectores por pista) × tiempo de una vuelta × nº de peticiones.

Marca **Los sectores de un bloque están en caras distintas y se leen a la vez** cuando el bloque son sectores con el mismo número en caras distintas (como en *El decente*): entonces cada bloque tarda lo que un solo sector.

![Tiempo de acceso de El decente](docs/img/04_tiempo_acceso_el_decente.png)

---

## ⚖️ Comparar Algoritmos

Pulsa **Comparar todos**: ejecuta los 10 algoritmos con los mismos datos y los ordena por pistas recorridas, resaltando el mejor. Es la forma rápida de responder a *"¿qué algoritmo es mejor para esta secuencia?"*.

![Comparativa de Pkioto 2010](docs/img/02_comparativa_pkioto.png)

---

## 📋 Leer la Tabla Paso a Paso

| Columna | Significado |
|---|---|
| **Instante** | Momento en que se decide a qué pista ir |
| **Pendientes** | Peticiones que han llegado y no se han atendido (incluida la siguiente), en orden de llegada |
| **Actual** | Pista donde está el cabezal |
| **Siguiente** | Pista a la que va |
| **Recorridas** | Pistas que se mueve en ese paso |
| **Acumuladas** | Total recorrido hasta ese momento |
| **Nota** | "sin atender" cuando va a un extremo (SCAN, C-SCAN) o vuelve al principio (C-SCAN) |

En la gráfica: **azul** = atiende una petición, **gris discontinuo** = va al extremo sin atender, **rojo discontinuo** = retorno circular (C-SCAN / C-LOOK).

![SCAN de Diagnóstico mental](docs/img/05_scan_diagnostico_mental.png)

---

## 📚 Ejemplos Incluidos

| Ejemplo | Qué enseña | Solución |
|---|---|---|
| **Pkioto 2010** | SSTF, C-SCAN y LOOK con pistas | 671, 945 y 508 pistas |
| **Uhutube** | LOOK y F-LOOK con llegadas, 5 instantes por petición | 25 y 34 pistas |
| **El decente** | Bloques → pistas, SSTF/SCAN/LOOK y tiempo de acceso | 98, 131 y 97 pistas · 314 ms |
| **Miudiño** | Bloques → pistas, SSTF y F-LOOK | 14 y 26 pistas |
| **Mira quién baila** | F-LOOK y LOOK-3 con bloques y llegadas | 680 y 834 pistas |
| **Cuarta dosis** | C-SCAN, pistas desde la 1, 0,1 por pista | 660 pistas · instante 66 |
| **Ola de sensaciones** | C-SCAN, pistas desde la 1, 0,1 por pista | 550 pistas · instante 55 |
| **Diagnóstico mental** | SCAN, pistas desde la 1, 0,2 por pista | 690 pistas · instante 138 |

Cada ejemplo viene con un algoritmo; cambia el desplegable (y N para LOOK-3) para ver los demás apartados.

> **📝 Nota sobre *El decente***: la solución oficial da 316 ms, pero sus propios sumandos (98 + 6 × 30 + 6 × 6) dan **314 ms**, que es lo que calcula la aplicación.

![Mira quién baila con bloques](docs/img/03_bloques_mira_quien_baila.png)

---

## 🧮 Conversor de Geometría de Disco

El botón **🛠️ Conversor** abre una calculadora aparte para las preguntas de geometría.

### Modo 1: Tengo la Capacidad del Disco
**Ejemplo**: ¿cuántos cilindros tiene un disco de 4 MB con 8 sectores por pista, 4 caras, sectores de 512 B y bloques de 2048 B?
- Rellena capacidad, sectores por pista, caras, tamaño de sector y de bloque.
- **Resultado**: 1024 cilindros, 2 bloques por pista, 4096 pistas.

### Modo 2: Tengo el Número de Cilindros
Con los cilindros y el resto de la geometría calcula la capacidad total.

### Conversión de Bloques
Convierte una lista de bloques a pistas (con primera pista 0 o 1) y a coordenadas CHS (cilindro, cara, sector). Para los ejercicios de planificación ya no hace falta pasar por aquí: la ventana principal convierte los bloques sola.

---

## ❓ Preguntas Frecuentes (FAQ)

### ¿Qué algoritmo es el más rápido?
Depende de la secuencia: pulsa **Comparar todos**. En general SSTF y LOOK recorren poco, pero SSTF puede dejar peticiones esperando mucho tiempo (inanición).

### ¿Qué significa "Dirección inicial"?
Hacia dónde se mueve el cabezal al empezar (pistas más altas o más bajas). La usan SCAN, C-SCAN, LOOK, C-LOOK, F-SCAN, F-LOOK, SCAN-N y LOOK-N.

### ¿Puedo guardar o exportar los resultados?
Sí: **Guardar…** guarda el ejercicio (`.plan`) para abrirlo luego, y **Exportar imagen…** guarda la gráfica, el resumen y la tabla en PNG.

### ¿Los resultados son correctos?
La aplicación se comprueba con tests automáticos contra las soluciones oficiales de 8 ejercicios del libro (orden de pistas, pistas recorridas, instantes, tabla paso a paso y tiempo de acceso). Aun así, revisa que has metido bien los datos.

---

## 🔧 Solución de Problemas

### "Los resultados no coinciden con la solución"
- ¿Las peticiones son **bloques** y has marcado *Son bloques*?
- ¿La **numeración de pistas** empieza en 0 o en 1?
- ¿La **posición inicial** es un bloque?
- ¿Los **tiempos** por pista y por petición son los del enunciado?
- ¿La **dirección inicial** es la correcta?

### "La petición a la pista X está fuera de los límites"
Revisa la primera y la última pista, o la conversión de bloques (geometría y numeración).

### "El botón Simular está desactivado"
Falta escribir peticiones (o añadir al menos un grupo si usas *Llegan por grupos*).

---

## 📞 Soporte y Contacto

1. **Revisa esta guía** y la [Guía Rápida](GUIA_RAPIDA.md).
2. **Consulta el [README](README.md)** para la información técnica.
3. **Reporta un problema**: [GitHub Issues](https://github.com/Airamsveedraaa/AppEntradaSalidaDESO/issues)

---

## 📚 Glosario de Términos

- **Cabezal**: componente que lee/escribe datos en el disco.
- **Pista / Cilindro**: círculo concéntrico del disco; el cilindro agrupa la misma pista de todas las caras.
- **Bloque**: unidad lógica de lectura; puede ocupar uno o varios sectores.
- **Petición**: solicitud de lectura/escritura en una pista (o bloque).
- **Pistas recorridas**: suma de los desplazamientos del cabezal.
- **Tiempo de búsqueda**: lo que tarda el cabezal en moverse a la pista.
- **Latencia rotacional**: espera hasta que el sector pasa bajo el cabezal (de media, media vuelta).
- **Transferencia**: lo que tarda en pasar el bloque por debajo del cabezal.
- **Sector**: subdivisión de una pista.
- **Cara / Cabeza**: superficie del plato del disco.

---

## ✅ Lista de Verificación Antes de Entregar

- [ ] Peticiones en **pistas o bloques** según el enunciado
- [ ] **Instantes de llegada** bien puestos
- [ ] **Primera y última pista**, y numeración desde 0 o 1
- [ ] **Posición inicial** (¿era un bloque?) y **dirección**
- [ ] **Tiempos** por pista y por petición
- [ ] Algoritmo (y **N** en SCAN-N / LOOK-N) correctos
- [ ] Resultado exportado o anotado

---

<div align="center">

## 🎓 ¡Buena Suerte con tus Estudios!

Esta aplicación fue desarrollada para ayudarte a entender mejor los algoritmos de planificación de discos.

**Si tienes dudas, no dudes en preguntar a tu profesor o compañeros.**

Made with ❤️ for students

</div>
