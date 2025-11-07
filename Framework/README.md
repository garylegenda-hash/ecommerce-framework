# Comercio Electrónico

Proyecto de página de inicio de e-commerce desarrollado con ASP.NET Core MVC.

## Estructura del Proyecto

El proyecto sigue una arquitectura MVC estándar con las siguientes carpetas principales:

- **Controllers**: Contiene los controladores que manejan las peticiones HTTP
- **Models**: Modelos de datos (Product, Category)
- **Services**: Servicios de negocio para manejo de productos
- **Views**: Vistas Razor para la interfaz de usuario
- **wwwroot**: Archivos estáticos (CSS, JavaScript, imágenes)
  - **wwwroot/images/productos**: Carpeta para imágenes de productos

## Características

- **Header**: Navegación principal con logo, menú y utilidades
- **Sección Hero**: Banner promocional con diseño visual
- **Filtrado por Categorías**: Sistema de filtrado para productos por categoría
- **Grid de Productos**: Visualización de productos en cuadrícula responsiva
- **Diseño Responsivo**: Adaptación a diferentes tamaños de pantalla
- **Precios en Pesos Colombianos (COP)**: Todos los precios están en moneda colombiana
- **Interfaz en Español**: Toda la interfaz está traducida al español

## Requisitos

- .NET 8.0 SDK o superior

## Ejecución

1. Abrir una terminal en la carpeta del proyecto
2. Ejecutar el comando: `dotnet restore` (si es la primera vez)
3. Ejecutar el comando: `dotnet run`
4. Abrir el navegador en: `http://localhost:5000` o `https://localhost:5001`

## Agregar Imágenes de Productos

Las imágenes de los productos deben colocarse en la carpeta:
```
wwwroot/images/productos/
```

Consulta el archivo `wwwroot/images/productos/README.md` para ver la lista completa de nombres de archivos requeridos.

**Nota**: Si no subes las imágenes, el sistema mostrará un placeholder con el color del producto.

## Estructura de Categorías

- **Hombres**: Productos para hombres (Camisetas esenciales)
- **Mujeres**: Productos para mujeres (Camisetas esenciales)
- **Objetos**: Objetos y accesorios (Tazas, organizadores, cuadernos, etc.)

## Tecnologías Utilizadas

- ASP.NET Core 8.0
- MVC Pattern
- Razor Pages
- CSS3 (Responsive Design)
- JavaScript (Vanilla)

