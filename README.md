# 🔐 Cifrado Matricial en C# (Hill Cipher)

Aplicación de consola desarrollada en **C#** que implementa un sistema de encriptación y desencriptación de mensajes basado en **álgebra lineal y multiplicación de matrices**, utilizando la librería `MathNet.Numerics`.

## 🧠 ¿Cómo funciona?
1. **Codificación numérica:** Cada letra (`A-Z`) se convierte a su posición numérica (`1-26`) y los espacios se representan con `0`.
2. **Agrupación en vectores:** El mensaje se divide en bloques de 3 elementos (añadiendo relleno con `0` si es necesario).
3. **Encriptación:** Cada vector $X$ se multiplica por una matriz clave invertible $A$ ($3 \times 3$):
   $$Y = X \cdot A$$
4. **Desencriptación:** Se recupera el vector original multiplicando el criptograma por la matriz inversa $A^{-1}$:
   $$X = Y \cdot A^{-1}$$

## 🛠️ Tecnologías utilizadas
* **Lenguaje:** C# (.NET)
* **Librería matemática:** [MathNet.Numerics](https://numerics.mathdotnet.com/) (manejo de matrices, vectores e inversión matricial)

## 🚀 Ejecución del proyecto
1. Clona este repositorio:
   ```bash
   git clone [https://github.com/Toki-prog/cifrado-matricial-csharp.git](https://github.com/Toki-prog/cifrado-matricial-csharp.git)
