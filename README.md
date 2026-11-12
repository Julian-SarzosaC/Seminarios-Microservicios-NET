# Seminarios 1 y 2 — Microservicios con .NET

Proyecto desarrollado para la asignatura Programación Avanzada en Entornos de Escritorio, del máster de la Universidad de Alicante.

La práctica consiste en gestionar un catálogo de libros y un carrito de compras mediante dos APIs independientes. En el segundo seminario se incorpora RabbitMQ para comunicar un cambio de precio del catálogo al carrito sin actualizarlo manualmente.

## Repositorio de GitHub

El código fuente y la documentación correspondientes a los seminarios 1 y 2 están disponibles en el siguiente repositorio:

https://github.com/Julian-SarzosaC/Seminarios-Microservicios-NET

## Tecnologías

- C# y ASP.NET Core (.NET 10).
- Entity Framework Core y SQL Server para persistencia.
- Swagger para probar las operaciones del catálogo.
- Postman para comprobar la integración entre servicios.
- RabbitMQ para el envío y consumo de eventos.
- Docker Compose para ejecutar los servicios en contenedores.

## Estructura del proyecto

- 'src/Services/Catalog.API': API del catálogo de libros.
- 'src/Services/ShoppingCart.API': API del carrito de compras.
- 'Pruebas/': cuerpos JSON utilizados en las peticiones y colección exportada de Postman.
- 'Documentacion/Guia_Evidencias.md': descripción de las pruebas realizadas y sus resultados.
- 'docker-compose.yml': configuración de los servicios para Docker.

## Ejecución

Para trabajar con Docker se necesita Docker Desktop en funcionamiento. La contraseña de SQL Server se configura localmente en un archivo '.env', que no se incluye en el repositorio:

dotenv

MSSQL_SA_PASSWORD=ESTABLECER_CONTRASENA_LOCAL


Desde la carpeta principal del proyecto:

powershell

docker compose up --build -d
docker compose ps


La configuración de Docker Compose expone Swagger del catálogo en 'http://localhost:8080/swagger', Swagger del carrito en 'http://localhost:8081/swagger' y el panel de RabbitMQ en 'http://localhost:15672'.

También se pueden ejecutar las APIs directamente desde Visual Studio o con "dotnet run", utilizando las configuraciones locales correspondientes. Durante las pruebas realizadas en Windows se utilizaron 'https://localhost:64491' para el catálogo y 'https://localhost:64492' para el carrito. Estos puertos corresponden a la ejecución local, no a Docker Compose.

Nota: La ejecución completa de todos los servicios mediante "docker compose up" debe verificarse por separado; las pruebas documentadas se realizaron con las APIs locales y RabbitMQ disponible en Docker.

## Seminario 1: catálogo de libros

Se probaron las operaciones de creación, consulta y actualización de libros mediante Swagger. La API permitió registrar un libro, recuperarlo por su identificador y modificar sus datos. Las respuestas obtenidas se documentan en 'Documentacion/Guia_Evidencias.md'.

## Seminario 2: integración del catálogo y el carrito

Las peticiones se realizaron desde Postman. Se creó el libro "El jardín de las historias" con un precio inicial de **24,90 €** y se agregó al carrito del comprador 'oscar-demo'. Después se actualizó su precio a 19,95 € desde 'Catalog.API'.

La operación de actualización respondió "204 No Content". Al consultar nuevamente el carrito mediante 'ShoppingCart.API', el precio figuraba como 19,95 €, sin necesidad de modificarlo directamente en el carrito. Esto permitió comprobar el intercambio de información mediante RabbitMQ.

La colección exportada de Postman se encuentra en la carpeta 'Pruebas'.

## Consideraciones

Las configuraciones locales 'appsettings.json' y el archivo `.env` se excluyen del repositorio para evitar publicar credenciales. Antes de ejecutar el proyecto en otro equipo es necesario configurar las conexiones a SQL Server y RabbitMQ.

La actualización del precio se comunica mediante un evento después de guardar el cambio en el catálogo. En un entorno de producción sería conveniente estudiar mecanismos adicionales de consistencia ante fallos de mensajería; no forman parte de las pruebas realizadas en estos seminarios.
