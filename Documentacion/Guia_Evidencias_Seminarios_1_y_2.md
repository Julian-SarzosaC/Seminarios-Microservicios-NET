# Memoria de evidencias — Seminarios 1 y 2

Autor: Óscar Julián Sarzosa Cerón  
Asignatura: Programación Avanzada en Entornos de Escritorio  
Proyecto: Catálogo de libros y carrito de compras con microservicios


Repositorio GitHub: https://github.com/Julian-SarzosaC/Seminarios-Microservicios-NET


## Introducción

En estos seminarios trabajé con dos servicios desarrollados en .NET, uno para administrar un catálogo de libros y otro para gestionar un carrito de compras. Primero comprobé las operaciones del catálogo desde Swagger. Después utilicé Postman para probar la comunicación entre ambos servicios y verificar que un cambio de precio se reflejara en el carrito mediante RabbitMQ.

## Seminario 1 — Pruebas de Catalog.API con Swagger

### Creación de un libro

Utilicé el endpoint "POST /api/catalog" para registrar el libro "Introducción a la programación en C#", con una descripción introductoria sobre programación orientada a objetos y desarrollo con .NET. La petición incluyó un precio de 39,90 €, la editorial con identificador '2' y el tipo de libro con identificador '2'.

El servicio respondió "201 Created" y asignó el identificador '1' al libro.

### Consulta por identificador

Ejecuté "GET /api/catalog/1" y obtuve una respuesta "200 OK". Comprobé que el registro correspondía al libro creado y que sus relaciones indicaban "Editorial universitaria" y "Tecnología".

### Actualización del libro

Probé "PUT /api/catalog/1" para modificar la información del registro. En una prueba posterior, con RabbitMQ disponible, la actualización del precio a 52,48 € devolvió "204 No Content". Esta respuesta indica que la solicitud se procesó sin devolver un cuerpo de respuesta.

Estas pruebas permitieron comprobar las operaciones básicas del catálogo. Las capturas de Swagger conservadas durante la ejecución sirven como evidencia visual de las solicitudes y sus respuestas.

## Seminario 2 — Integración de Catalog.API y ShoppingCart.API con Postman

Para esta parte utilicé una colección de Postman con cuatro solicitudes. Las peticiones se realizaron sobre las APIs ejecutadas localmente: "https://localhost:64491" para el catálogo y "https://localhost:64492" para el carrito.

### 1. Registrar un libro en el catálogo

Petición: POST https://localhost:64491/api/catalog

json
{
  "name": "El jardín de las historias",
  "description": "Novela de edición independiente",
  "price": 24.9,
  "catalogBrandId": 1,
  "catalogTypeId": 1
}


La respuesta fue "201 Created". El libro quedó registrado con el identificador '2' y un precio inicial de 24,90 €.

### 2. Agregar el libro al carrito

Petición: POST https://localhost:64492/api/shoppingcart

json
{
  "buyerId": "oscar-demo",
  "productId": 2,
  "productName": "El jardín de las historias",
  "unitPrice": 24.9,
  "quantity": 1
}


El servicio respondió "200 OK" y confirmó que el libro se agregó al carrito del comprador 'oscar-demo' con el precio inicial de 24,90 €.

### 3. Actualizar el precio desde el catálogo

Petición: PUT https://localhost:64491/api/catalog/2

json
{
  "name": "El jardín de las historias",
  "description": "Novela de edición independiente",
  "price": 19.95,
  "catalogBrandId": 1,
  "catalogTypeId": 1
}


La API respondió "204 No Content", por lo que la actualización se completó sin contenido adicional en la respuesta.

### 4. Consultar el carrito y comprobar el nuevo precio

Petición: GET https://localhost:64492/api/shoppingcart/oscar-demo

La respuesta fue "200 OK". El carrito contenía el libro con identificador '2', cantidad '1', precio unitario 19,95 € y total 19,95 €.

Este resultado es importante porque no realicé una petición para modificar el carrito. El cambio se originó en el catálogo y llegó al servicio del carrito mediante la comunicación por eventos con RabbitMQ.

## Comprobación de la integración

Durante las pruebas confirmé que RabbitMQ estaba disponible en el puerto 5672. Con el servicio de mensajería activo, Catalog.API pudo publicar la actualización y ShoppingCart.API reflejó el nuevo precio al consultar el carrito.

La secuencia comprobada fue la siguiente:

1. Registré el libro con un precio de 24,90 €.
2. Lo agregué al carrito del comprador 'oscar-demo'.
3. Cambié su precio a 19,95 € desde el catálogo.
4. Consulté nuevamente el carrito y comprobé que el precio y el total se habían actualizado.

En la configuración del proyecto se utilizan el exchange 'catalogitems', la cola 'itemspricechanged' y la clave de enrutamiento 'myRoutingKey'. La existencia y los enlaces de estos elementos en el panel de RabbitMQ deben documentarse con una captura específica si se exige esa evidencia visual.

## Archivos de apoyo

La carpeta `Pruebas` contiene los cinco cuerpos JSON preparados para las peticiones y la colección exportada de Postman. Las capturas de las respuestas de Swagger y Postman se obtuvieron durante la ejecución y deben incorporarse a la versión final de la memoria que se entregue al profesor.

## Conclusión

Las pruebas del primer seminario me permitieron comprobar las operaciones del catálogo mediante Swagger. En el segundo seminario verifiqué desde Postman que los dos servicios podían trabajar de manera coordinada. El resultado principal fue observar que el precio actualizado en el catálogo también aparecía en el carrito, sin realizar un cambio manual en este último. Con ello pude comprobar el funcionamiento de la comunicación por eventos planteada en la práctica.

## Evidencias de las pruebas

### Seminario 1 – Pruebas con Swagger

![Creación del libro](Capturas/Capturas_Swagger_Seminario_1/05_Swagger_Crear_Libro.png)

![Consulta del libro](Capturas/Capturas_Swagger_Seminario_1/06_Swagger_Consultar_Libro.png)

![Listado de libros](Capturas/Capturas_Swagger_Seminario_1/07_Swagger_Listar_Libros.png)

![Actualización del libro](Capturas/Capturas_Swagger_Seminario_1/08_Swagger_Actualizar_Libro.png)

### Seminario 2 – Pruebas con Postman

![Creación del libro](Capturas/Capturas_Postman_Seminario_2/01_Postman_Crear_Libro.png)

![Libro agregado al carrito](Capturas/Capturas_Postman_Seminario_2/02_Postman_Agregar_Carrito.png)

![Actualización del precio](Capturas/Capturas_Postman_Seminario_2/03_Postman_Actualizar_Precio.png)

![Verificación del carrito](Capturas/Capturas_Postman_Seminario_2/04_Postman_Verificar_Carrito.png)

### Comprobación de RabbitMQ

Además de las pruebas realizadas en Postman, revisé la configuración de RabbitMQ. Comprobé que el exchange `catalogitems` estaba vinculado a la cola `itemspricechanged` mediante la clave `myRoutingKey` y que la cola tenía un consumidor conectado.

![Cola y consumidor de RabbitMQ](Capturas/Capturas_Postman_Seminario_2/RabbitMQ_Cola_Consumidor.png)

![Exchange y binding de RabbitMQ](Capturas/Capturas_Postman_Seminario_2/RabbitMQ_Exchange_Binding.png)

