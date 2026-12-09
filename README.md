# 🔐 Cifrado Matricial en C# (Hill Cipher)

Aplicación de consola desarrollada en **C#** que implementa un sistema de encriptación y desencriptación de mensajes basado en **álgebra lineal y multiplicación de matrices**, utilizando la librería [MathNet.Numerics](https://numerics.mathdotnet.com/).

## 🧠 ¿Cómo funciona?

El algoritmo transforma texto plano en vectores numéricos y aplica operaciones matriciales para cifrar y recuperar el mensaje original:

1. **Codificación numérica:** Cada letra (`A-Z`) se convierte a su posición numérica (`1-26`) y los espacios en blanco se representan con `0`.
2. **Agrupación en vectores:** El mensaje se divide en bloques de 3 elementos ($1 \times 3$), rellenando con `0` al final si la longitud total no es múltiplo de 3.
3. **Encriptación:** Cada vector $X$ se multiplica por una matriz clave invertible $A$ de dimensión $3 \times 3$:
   $$Y = X \cdot A$$
   Donde la matriz clave utilizada es:
   $$A = \begin{pmatrix} 1 & -2 & 2 \\ -1 & 1 & 3 \\ 1 & -1 & -4 \end{pmatrix}$$
4. **Desencriptación:** Se recupera el vector original multiplicando el criptograma por la matriz inversa $A^{-1}$:
   $$X = Y \cdot A^{-1}$$

## ✨ Características

* **Encriptar mensajes:** Convierte texto (`A-Z` y espacios) en una secuencia numérica cifrada.
* **Desencriptar criptogramas:** Reconstruye el mensaje original a partir de la secuencia de números.
* **Modo de prueba integral:** Encripta y desencripta un mensaje en un solo paso para verificar la integridad del algoritmo.
* **Validación de entradas:** Detecta mensajes vacíos, caracteres no soportados y secuencias numéricas incompletas.

## 🛠️ Tecnologías utilizadas

* **Lenguaje:** C# (.NET)
* **Librería matemática:** [MathNet.Numerics](https://numerics.mathdotnet.com/) (manejo de vectores, matrices e inversión matricial)

## 🚀 Ejecución del proyecto

1. **Clona este repositorio:**
   ```bash
   git clone [https://github.com/Toki-prog/cifrado-matricial-csharp.git](https://github.com/Toki-prog/cifrado-matricial-csharp.git)
