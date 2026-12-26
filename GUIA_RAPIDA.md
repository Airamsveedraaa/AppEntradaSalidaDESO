# 🚀 Guía Rápida - Simulador de Planificación de Discos

## ⚡ Inicio Rápido en 4 Pasos

### 🎯 Paso 1: Algoritmo
Elige el algoritmo y, si lo usa, la **dirección inicial** (↑ pistas más altas / ↓ más bajas). Para SCAN-N y LOOK-N pon también **N**.

### 📝 Paso 2: Peticiones
```
Pistas o bloques:   215, 1055, 3620, 2840
Con llegadas:       215:0, 1055:0, 303:14, 1397:28.2
```
Marca **Son bloques** si el enunciado da bloques.

### 💾 Paso 3: Disco, geometría y tiempos
```
Primera / última pista:   1 / 128
Posición inicial:         3520   [x] es un bloque
Geometría:                16 sectores/pista · 4 caras · sector 1024 · bloque 2048
Numeración de pistas:     empieza en 1
Por pista / por petición: 0,1 / 0
```

### ▶️ Paso 4: Simular o Comparar
- **Simular** → gráfica + resumen + tabla paso a paso.
- **Comparar todos** → los 10 algoritmos ordenados por pistas recorridas.

> **💡 Atajo**: arriba a la derecha, **Ejemplo → Cargar** trae 8 ejercicios del libro ya resueltos.

---

## 📋 Ejemplos Prácticos

### Ejemplo 1: Pistas sin llegadas (Pkioto 2010)
```
Algoritmo:        SSTF
Peticiones:       45, 90, 130, 200, 223, 415, 133, 22, 50, 160
Pistas:           1 - 512        Posición inicial: 300
```
**Resultado**: 223 → 200 → 160 → 133 → 130 → 90 → 50 → 45 → 22 → 415 · **671 pistas**. Con **Comparar todos**: LOOK 508, SSTF 671, C-SCAN 945.

### Ejemplo 2: Bloques con llegadas (Diagnóstico mental)
```
Algoritmo:        SCAN ↓
Peticiones:       [x] Son bloques
                  10:0, 1418:0, 179:0, 566:9, 556:9, 185:9, 1422:28.2, 1397:28.2,
                  336:71, 359:71, 156:71, 117:71
Pistas:           1 - 360        Posición inicial: 4 [x] es un bloque
Geometría:        8 sectores/pista · 2 caras · sector 256 · bloque 1024 · empieza en 1
Tiempos:          0,2 por pista · 0 por petición
```
**Resultado**: (1) → 3 → 45 → 47 → 140 → 142 → 350 → 355 → 356 → (360) → 90 → 85 → 40 → 30 · **690 pistas · instante 138**.

### Ejemplo 3: Lotes de N (Mira quién baila, LOOK-3)
```
Algoritmo:        LOOK-N, N = 3, dirección ↓
Peticiones:       [x] Son bloques — 205:0, 1045:0, 3620:0, 2855:0, 313:1, 2600:1, 1801:1,
                  2965:1, 1215:7, 105:7, 3450:7, 243:7
Bloques/cilindro: 20 · empieza en 0      Posición inicial: 3520 [x] es un bloque
Tiempos:          0 por pista · 1 por petición
```
**Resultado**: 52 → 10 → 181 → 142 → 130 → 15 → 90 → 148 → 172 → 60 → 5 → 12 · **834 pistas**.

---

## 🧾 Equivalencias Típicas del Enunciado

| El enunciado dice… | Pones… |
|---|---|
| "se pierden 0,1 unidades de tiempo por pista" | Por pista `0,1` |
| "cada petición tarda 1 instante" | Por petición `1` |
| "la primera pista es la pista 1" | Numeración *empieza en 1* |
| "tiene 20 bloques por pista" | Bloques por cilindro `20` |
| "bloques de 2 sectores de 1 KB" | Bloque `2048`, sector `1024` |
| "tras atender al bloque 3520" | Posición inicial `3520` + *es un bloque* |
| "hacia las pistas más bajas" | Dirección ↓ |
| "LOOK-3" | LOOK-N con N = `3` |
| "gira a 1000 rpm" | Tiempo de acceso → rpm `1000` |
| "los dos sectores se leen a la vez (uno en cada cara)" | *Sectores en caras distintas, se leen a la vez* |

---

## 🎯 Comparación de Algoritmos

| Algoritmo | Idea | Usa dirección |
|---|---|---|
| **FCFS** | Por orden de llegada | No |
| **SSTF** | La más cercana | No |
| **SCAN** | Barre hasta el extremo y vuelve | Sí |
| **C-SCAN** | Barre hasta el extremo y salta al principio | Sí |
| **LOOK** | Como SCAN, pero solo hasta la última petición | Sí |
| **C-LOOK** | Como C-SCAN, pero solo hasta la última petición | Sí |
| **F-SCAN / F-LOOK** | Congela la cola; lo que llega espera al siguiente barrido | Sí |
| **SCAN-N / LOOK-N** | Atiende en grupos de N peticiones por orden de llegada | Sí |

---

## 🔍 Interpretación de Resultados

### Tabla paso a paso
`Instante · Pendientes · Actual · Siguiente · Recorridas · Acumuladas · Nota`. Las filas grises son movimientos **sin atender** (ir al extremo en SCAN/C-SCAN o el retorno de C-SCAN).

### Gráfica
**Azul**: atiende · **gris discontinuo**: al extremo · **rojo discontinuo**: retorno circular.

### Resumen
Conversión de bloques, secuencia, pistas recorridas, media por petición, instante final, pistas por unidad de tiempo y, si lo activas, el tiempo de acceso desglosado.

---

## 💡 Trucos y Consejos

1. **Guarda el ejercicio** (`.plan`) para volver a él o pasárselo a un compañero.
2. **Exportar imagen…** guarda la pestaña que estés viendo en PNG.
3. **Cambia de algoritmo** y vuelve a pulsar **Simular**: los datos se mantienen.
4. **Coma o punto** decimal valen igual en los campos de tiempo.
5. El **🛠️ Conversor** sigue disponible para preguntas de capacidad, cilindros y CHS.

---

## ❌ Errores Comunes y Soluciones

### "La petición a la pista X está fuera de los límites"
Revisa primera/última pista, o la geometría y la numeración si son bloques.

### "Para convertir bloques a pistas indica los bloques por cilindro o la geometría"
Rellena sectores/pista, caras, sector y bloque, o directamente los bloques por cilindro.

### "instante de llegada no válido"
En `valor:instante` el decimal va con punto: `1397:28.2`.

### No coincide con la solución
Comprueba dirección, numeración (0 o 1), si la posición inicial era un bloque y los tiempos.

---

## ✅ Checklist de Verificación

- [ ] Algoritmo, dirección y N
- [ ] Pistas o bloques
- [ ] Instantes de llegada
- [ ] Límites y numeración
- [ ] Posición inicial (¿bloque?)
- [ ] Tiempos por pista y por petición

---

📖 ¿Necesitas más detalle? Mira la [Guía de Usuario completa](GUIA_DE_USUARIO.md).

<div align="center">

## 🎓 ¡Éxito en tu Proyecto!

Made with ❤️ for students

</div>
