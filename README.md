# Winning Eleven — Nombres Largos

🔤 *Herramienta para editar y extender los nombres de los equipos en el menú de selección de Winning Eleven 2002 (PC), permitiendo hasta 11 caracteres.*

En la versión original de *Winning Eleven 2002*, los nombres de los equipos en el menú de selección están limitados a **8 caracteres**. Esta herramienta rompe esa barrera, permitiendo usar **hasta 11 caracteres** sin corromper el juego, ideal para nombres reales como *"Argentina"*, *"Barcelona"* o *"River Plate"*.

Desarrollada como parte de mi suite de modding bajo el pseudónimo **CARP**, esta utilidad resuelve una de las limitaciones más frustrantes para los fanáticos que quieren una experiencia lo más fiel posible.

---

## 🛠️ ¿Qué hace exactamente?

- Localiza y edita la sección del archivo ejecutable (`WE2002.exe`) o del archivo de datos donde se almacenan los nombres de los equipos.
- Reemplaza los nombres originales (limitados a 8 chars) por versiones extendidas (hasta 11 chars).
- Ajusta internamente los offsets o buffers necesarios para evitar desbordamientos visuales.
- Preserva la estabilidad del juego durante la carga del menú.

> ⚠️ **Nota**: El límite de 11 caracteres está determinado por el espacio disponible en la interfaz del juego. Más allá de eso, el texto se corta o desborda.

---

## 💻 Tecnología

- **Lenguaje**: C#  
- **Framework**: .NET (Windows Forms o consola)  
- **Tipo**: Utilidad de patcheo binario / editor de strings

---

## 🧪 Uso recomendado

1. Hacer una copia de seguridad de tu `WE2002.exe` o archivo de datos.
2. Ejecutar la herramienta y cargar el archivo objetivo.
3. Ingresar los nuevos nombres (máx. 11 caracteres).
4. Guardar los cambios y probar en el juego.

---

## 🧠 Contexto

> *"¿Por qué 'Man United' si podés tener 'Man City'? ¿Y por qué no 'Boca Juniors' completo?"*

Esta herramienta nace de la obsesión por los detalles. No basta con cambiar jugadores: **el nombre del equipo también debe sentirse real**.

---

## 📜 Licencia

Uso permitido con fines **no comerciales**. Si reutilizás el código o la idea, citá a **Maximiliano Ducoli (CARP)** como autor original.

---

⚽ ¡Dale a tus equipos el nombre que merecen!
