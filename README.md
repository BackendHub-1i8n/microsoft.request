# ⚡ Pokemon CLI DataBank

<img src="img.webp" alt="Pokemon CLI DataBank" width="100%" style="border-radius: 8px; margin-top: 16px; height: 40vh;">

Una potente y visualmente atractiva interfaz de línea de comandos (CLI) construida en **C#** y **.NET**. Esta herramienta permite a los usuarios consultar y explorar datos de la [PokeAPI](https://pokeapi.co/) directamente desde la terminal, presentando la información a través de una interfaz de estilo *Cyberpunk/Futurista* de alta fidelidad.

## ✨ Características Principales

* **🔍 Búsqueda Detallada:** Consulta estadísticas avanzadas, tipos, habilidades (incluyendo pasivas ocultas), experiencia base y dimensiones de cualquier Pokémon por su nombre o ID.
* **📜 Listado de Movimientos:** Obtén los protocolos de combate (movimientos) asociados a un Pokémon de forma estructurada.
* **📖 Paginación y Exploración:** Explora el directorio completo de Pokémon utilizando límites y desplazamientos (*offsets*) personalizados.
* **🎨 UI Futurista:** Renderizado de terminal avanzado utilizando `Spectre.Console`, con tablas personalizadas, barras de estadísticas simulando luces LED, y códigos de colores neón.
* **🏗️ Arquitectura Limpia:** Implementado usando el patrón de Comandos, Inyección de Dependencias (DI) nativa de Microsoft, y un cliente HTTP fuertemente tipado.

## 🛠️ Tecnologías Utilizadas

* **Lenguaje:** C# / .NET (Compatible con entornos multiplataforma como Windows, Linux y macOS)
* **CLI Framework:** [Spectre.Console](https://spectreconsole.net/)
* **Consumo de API:** `HttpClient` con deserialización `System.Text.Json` (Snake Case Lower)
* **Fuente de Datos:** [PokeAPI v2](https://pokeapi.co/)

## 🚀 Instalación y Uso

### Prerrequisitos
Asegúrate de tener instalado el [SDK de .NET](https://dotnet.microsoft.com/download) (versión 8.0 o superior recomendada) en tu sistema operativo.

### Ejecución local
Clona el repositorio, navega a la carpeta del proyecto y ejecuta los comandos utilizando `dotnet CLI`:


# Búsqueda por nombre o ID exacto
```bash
dotnet run -- get pikachu
dotnet run -- get 25
```

# Listar los primeros movimientos de un Pokémon
```bash
dotnet run -- moves mewtwo
```

# Explorar la lista general (por defecto trae 20)
```bash
dotnet run -- search
```

# Explorar la lista general con paginación personalizada (ej. 10 resultados saltando los primeros 50)
```bash
dotnet run -- search --limit 10 --offset 50
```



## 🏗️ Estructura del Proyecto

El proyecto sigue principios de diseño modular para mantener el código limpio y escalable:

* **`/Commands`**: Contiene la lógica aislada para cada acción de la CLI (`GetPokemonCommand`, `SearchCommand`, `ListMovesCommand`).
* **`/Services`**: Clientes HTTP (`ApiClient`) y servicios de dominio (`PokemonService`) responsables de interactuar con la PokeAPI.
* **`/Models & /Types`**: Definición de contratos, interfaces y modelos de datos fuertemente tipados.
* **`/Display`**: Aislamiento de toda la lógica de presentación visual (`PokemonRenderer`), manteniendo los comandos libres de código de UI.
* **`/Infrastructure`**: Adaptadores para integrar el sistema de Inyección de Dependencias de Microsoft Extensions con Spectre.Console.

## 🤝 Contribución

¡Las contribuciones son bienvenidas! Siéntete libre de abrir un *Issue* para reportar errores o proponer nuevas funcionalidades, o enviar un *Pull Request* con tus mejoras.

1. Haz un Fork del proyecto.
2. Crea tu rama de características (`git checkout -b feature/AmazingFeature`).
3. Haz Commit de tus cambios (`git commit -m 'Add some AmazingFeature'`).
4. Haz Push a la rama (`git push origin feature/AmazingFeature`).
5. Abre un Pull Request.