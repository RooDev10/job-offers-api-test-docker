# JobOffers API

## Descripción General

**JobOffers API** es un proyecto backend desarrollado con .NET cuyo propósito principal es gestionar ofertas de trabajo mediante una arquitectura limpia, estructurada y orientada a buenas prácticas profesionales.

Más allá de implementar operaciones CRUD, este proyecto tiene como objetivo comprender y aplicar conceptos fundamentales como:

* Domain-Driven Design (DDD)
* Arquitectura en capas
* Entity Framework Core con PostgreSQL
* Migraciones de base de datos
* Contenerización con Docker
* Orquestación con Docker Compose
* Despliegue remoto en servidor
* Fundamentos de cultura DevOps

Este proyecto representa la transición de un enfoque académico a una mentalidad más cercana a entornos reales de desarrollo backend.

---

## Propósito del Proyecto

El objetivo principal es formativo y arquitectónico. Se busca:

1. Construir una API siguiendo principios de DDD.
2. Sustituir almacenamiento en memoria por una base de datos real.
3. Comprender cómo funcionan las migraciones de esquema.
4. Contenerizar la aplicación y la base de datos.
5. Desplegar el sistema en un servidor remoto.
6. Gestionar infraestructura de forma reproducible y controlada.

El foco no está únicamente en que el sistema funcione, sino en entender cómo debe estructurarse y desplegarse correctamente una aplicación backend.

---

## Arquitectura

El proyecto sigue una estructura por capas inspirada en Domain-Driven Design:

```text
JobOffers
 ├── Domain
 ├── Application
 ├── Infrastructure
 └── Interfaces
```

### Domain

Contiene:

* Entidades principales (por ejemplo, `JobOffer`)
* Reglas de negocio
* Interfaces de repositorio
* Excepciones de dominio

Esta capa no depende de frameworks ni de detalles técnicos externos.

### Application

Contiene:

* Comandos y consultas
* Handlers
* Orquestación de casos de uso

Coordina la interacción entre la capa de interfaces y el dominio.

### Infrastructure

Contiene:

* Implementación de repositorios con EF Core
* Configuración de PostgreSQL
* DbContext
* Migraciones
* Detalles técnicos de persistencia

Aquí se materializan las dependencias tecnológicas.

### Interfaces

Contiene:

* Controladores HTTP
* Modelos de request/response
* Endpoints de la API

Es el punto de entrada del sistema.

---

## Tecnologías Utilizadas

* .NET 9
* ASP.NET Core
* Entity Framework Core
* PostgreSQL 16
* Docker
* Docker Compose
* Tailscale (red privada)
* Git y GitHub

---

## Base de Datos

El sistema utiliza PostgreSQL ejecutándose dentro de un contenedor Docker.

El esquema de base de datos se gestiona mediante **EF Core Migrations**, lo que permite:

* Versionar cambios estructurales
* Aplicar modificaciones incrementales
* Mantener consistencia entre entornos

Esto facilita la evolución del modelo sin pérdida de datos.

---

## Contenerización

La aplicación está completamente contenerizada:

* Un contenedor para PostgreSQL
* Un contenedor para la API

Docker Compose se encarga de:

* Definir servicios
* Configurar red interna
* Gestionar variables de entorno
* Mantener volúmenes persistentes
* Reiniciar servicios automáticamente

Todo el sistema puede iniciarse con:

```bash
docker compose up -d --build
```

---

## Despliegue

La aplicación se despliega en un servidor remoto.

El acceso al servidor y a la base de datos se realiza a través de una red privada mediante Tailscale, evitando la exposición directa de puertos a Internet.

Este enfoque permite:

* Acceso remoto seguro
* Separación entre entorno local y entorno servidor
* Infraestructura más cercana a escenarios reales

---

## Ejecución en Entorno Local

1. Tener Docker instalado.
2. Clonar el repositorio.
3. Configurar variables de entorno si es necesario.
4. Ejecutar:

```bash
docker compose up -d --build
```

5. Acceder a Swagger en:

```text
http://localhost:8080/swagger
```

---

## Aprendizajes Obtenidos

A lo largo del desarrollo se consolidaron conocimientos en:

* Separación de responsabilidades
* Patrón Repository
* Inyección de dependencias
* Ciclo de vida de migraciones
* Redes internas de contenedores
* Persistencia de datos con volúmenes
* Configuración basada en entorno
* Infraestructura reproducible

Este proyecto sienta una base sólida para continuar profundizando en desarrollo backend y prácticas DevOps.

---

## Mejoras Futuras

* Implementar autenticación y autorización
* Agregar pruebas automatizadas
* Configurar integración continua (CI/CD)
* Incorporar logging estructurado
* Separar configuraciones por entorno (Development, Staging, Production)

---

## Nota Final

Este proyecto forma parte de un proceso de aprendizaje continuo enfocado en ingeniería backend e infraestructura moderna.

El objetivo principal ha sido comprender cómo diseñar, estructurar y desplegar una aplicación de forma correcta, más allá de simplemente hacerla funcionar en un entorno local.

