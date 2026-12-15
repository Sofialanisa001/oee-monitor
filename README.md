# OEE Monitor

API en .NET 10 que recibe eventos de las máquinas de una planta (arranques, paros, piezas producidas y rechazadas) y calcula el OEE por máquina, por día y por turno. La hice como proyecto de portafolio para practicar backend con ASP.NET Core, EF Core y PostgreSQL sobre un problema con reglas de negocio de verdad: turnos que cruzan medianoche, descansos, microparos y zonas horarias.

[![CI](https://github.com/Sofialanisa001/oee-monitor/actions/workflows/dotnet.yml/badge.svg)](https://github.com/Sofialanisa001/oee-monitor/actions/workflows/dotnet.yml)

**Demo en vivo:** https://oee-monitor-sofia-dpeddcdrbed5d5f6.westus-01.azurewebsites.net

Corre en planes gratuitos: la app y la base se duermen cuando nadie las usa, así que la primera petición puede tardar 20–30 segundos.

## Qué hace

- **Ingesta de eventos por lotes** (`POST /api/events/batch`). Es idempotente: si una máquina reenvía un lote, no se duplica nada.
- **Paros:** un proceso en segundo plano los deriva de los eventos `Stopped` / `Started` y descarta los microparos (menos de 2 minutos; el umbral se configura por línea).
- **Agregados por hora:** tiempo planificado, tiempo en paro, piezas totales y piezas malas, respetando turnos y descansos.
- **Reportes:** OEE por día y por turno, y Pareto de causas de paro.
- **Clasificación de paros** con login (JWT) y roles: el operador clasifica un paro nuevo y solo el supervisor puede cambiar una clasificación.
- **OEE en vivo** (`GET /api/reports/oee/live?minutes=`): el OEE de los últimos minutos, calculado al momento con la misma lógica que los reportes.
- **Tablero web** en la raíz de la URL para ver todo lo anterior sin usar `curl`.

## Sobre el tablero

El backend es el centro del proyecto: el modelo de datos, las reglas de OEE, la API, las pruebas y el despliegue. El tablero (`src/OeeMonitor.Api/wwwroot`) lo generé con ayuda de IA para poder mostrar la API funcionando; es HTML, CSS y JavaScript sin frameworks que solo consume los endpoints públicos y el login. Lo revisé y lo ajusté, pero no es la parte del proyecto que vengo a demostrar.

## Probarlo en un minuto

La forma más rápida es abrir la [demo](https://oee-monitor-sofia-dpeddcdrbed5d5f6.westus-01.azurewebsites.net), dar clic en **Arrancar demo** y esperar un par de minutos. Para clasificar paros, entra con una de las cuentas de abajo.

Desde la terminal:

```bash
URL=https://oee-monitor-sofia-dpeddcdrbed5d5f6.westus-01.azurewebsites.net
HOY=$(date +%F)

# 10 minutos de producción simulada en 5 máquinas
curl -X POST $URL/api/demo/start

# después de un par de minutos
curl "$URL/api/reports/oee/daily?date=$HOY"
curl "$URL/api/downtimes?date=$HOY&unclassifiedOnly=true"
```

Para clasificar un paro hace falta un token:

```bash
TOKEN=$(curl -s -X POST $URL/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"operador","password":"operador-demo-2026"}' | jq -r .token)

curl -X PATCH $URL/api/downtimes/<id>/reason \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"reasonCode":"AVR-MEC"}'
```

| Usuario | Contraseña | Rol |
|---|---|---|
| `operador` | `operador-demo-2026` | Operator |
| `supervisor` | `supervisor-demo-2026` | Supervisor |

Estas cuentas son de demostración y sus contraseñas son públicas a propósito.

Causas de paro disponibles: `AVR-MEC` (falla mecánica), `AVR-ELE` (falla eléctrica), `CAM-MOL` (cambio de molde, planeado), `SIN-MAT` (falta de material) y `BLQ-SIG` (bloqueo por el proceso siguiente).

## Cómo está organizado

```
src/
  OeeMonitor.Domain          reglas puras: OEE, derivación de paros, turnos, agregación por minuto
  OeeMonitor.Application     casos de uso y las interfaces que necesitan
  OeeMonitor.Infrastructure  EF Core + PostgreSQL, JWT, hash de contraseñas
  OeeMonitor.Api             controllers, workers en segundo plano, configuración
    wwwroot/                 tablero web (hecho con ayuda de IA)
  OeeMonitor.Simulator       se comporta como las máquinas y manda eventos por HTTP
tests/
  OeeMonitor.Domain.Tests           unitarias
  OeeMonitor.Application.Tests      unitarias, con stores falsos
  OeeMonitor.Api.IntegrationTests   la API completa contra PostgreSQL real (Testcontainers)
```

Las dependencias van hacia adentro: Domain no referencia nada y Application solo conoce Domain. El Simulador no referencia ningún proyecto; habla con la API por HTTP, igual que lo haría un dispositivo real.

El flujo de datos es:

```
evento → machine_events → paros (downtimes) → agregados por hora → reportes
                          └──── worker cada 30 s ────┘
```

## Decisiones y por qué

**Los eventos son la fuente de verdad; paros y agregados se derivan.** Si cambia una regla, por ejemplo el umbral de microparo, se puede recalcular sin perder información. Los derivados se recalculan en una ventana (24 h para paros; 3 h para agregados, 24 h al arrancar la app) y se guardan por llave única, así que correr el proceso dos veces da el mismo resultado.

**Idempotencia con `SourceEventId`.** Cada evento trae un GUID que genera la máquina, con índice único en la base. Un reintento por un error de red no duplica piezas.

**Guardo sumas, no porcentajes.** Los agregados por hora guardan segundos y piezas, y el OEE se calcula al final. Promediar porcentajes de horas con distinto tiempo planificado da un resultado incorrecto.

**Turnos que cruzan la medianoche.** El turno 3 (22:00–06:00) pertenece a la *fecha de turno* del día en que empieza. Los eventos se guardan en UTC y solo se convierten a la hora de la planta (`America/Monterrey`) para asignar turno y fecha. El tiempo planificado descuenta los descansos.

**OEE = piezas buenas × ciclo ideal ÷ tiempo planificado.** Es lo mismo que disponibilidad × rendimiento × calidad, pero sin multiplicar tres números ya redondeados. Si el rendimiento pasa de 100 % (por ejemplo, por un ciclo ideal mal capturado), el reporte lo marca con `isSuspicious` en vez de recortarlo a 100 %.

**Concurrencia optimista con `xmin`.** El worker y las personas escriben en la misma tabla de paros. EF actualiza con `WHERE xmin = <versión leída>`; si alguien cambió la fila mientras tanto, el usuario recibe un 409 y el worker reintenta en la siguiente vuelta.

**Errores en formato ProblemDetails** (RFC 9457) en toda la API, y un `/health` que también revisa la conexión a la base.

**Secretos fuera del repo:** user-secrets en desarrollo y variables de entorno en Azure.

## Despliegue

- **Azure App Service** (Linux, plan F1 gratuito). Cada push a `main` dispara un workflow de GitHub Actions que corre todas las pruebas, publica solo el proyecto de la API y la despliega. Se autentica con OpenID Connect, así que no hay credenciales de Azure guardadas en GitHub.
- **Neon** como PostgreSQL (plan gratuito).
- El plan F1 no tiene *Always On* y Neon apaga la base tras 5 minutos sin uso. Dejar un simulador prendido 24/7 consumiría las horas gratis de los dos, así que en su lugar hay un **modo demo**: `POST /api/demo/start` genera 10 minutos de producción dentro de la misma API y se detiene solo. Solo puede haber una demo a la vez.
- Las migraciones se aplican a mano antes del push que las necesita; el deploy no las corre.
- El comando de inicio (`dotnet OeeMonitor.Api.dll`) está configurado en Azure. Sin él, Azure no siempre sabe qué ensamblado arrancar.

## Correrlo en local

Necesitas el SDK de .NET 10, Docker y `dotnet-ef` (`dotnet tool install --global dotnet-ef`).

```bash
cp .env.example .env              # cambia los valores
docker compose up -d db

dotnet user-secrets set "ConnectionStrings:Oee" \
  "Host=localhost;Port=5432;Database=<db>;Username=<usuario>;Password=<contraseña>" \
  --project src/OeeMonitor.Api
dotnet user-secrets set "Jwt:SigningKey" "<llave aleatoria de al menos 32 caracteres>" \
  --project src/OeeMonitor.Api

dotnet ef database update --project src/OeeMonitor.Infrastructure --startup-project src/OeeMonitor.Api

dotnet run --project src/OeeMonitor.Api          # http://localhost:5083
dotnet run --project src/OeeMonitor.Simulator    # en otra terminal
```

Pruebas:

```bash
dotnet test
```

Las de integración levantan su propio PostgreSQL con Testcontainers; solo necesitan que Docker esté corriendo.

## Endpoints

| Método | Ruta | Acceso |
|---|---|---|
| `GET` | `/` | tablero web |
| `POST` | `/api/events/batch` | público |
| `GET` | `/api/reports/oee/daily?date=` | público |
| `GET` | `/api/reports/oee/shifts?date=` | público |
| `GET` | `/api/reports/oee/live?minutes=` | público (1 a 60) |
| `GET` | `/api/reports/downtimes/pareto?from=&to=` | público |
| `GET` | `/api/downtimes?date=&unclassifiedOnly=` | público |
| `GET` | `/api/downtimes/reasons` | público |
| `PATCH` | `/api/downtimes/{id}/reason` | Operator o Supervisor |
| `POST` | `/api/auth/login` | público |
| `GET` | `/api/auth/me` | con token |
| `POST` | `/api/demo/start` | público |
| `GET` | `/api/demo` | público |
| `GET` | `/health` | público |

## Lo que todavía le falta

- Fuera de la demo no llegan eventos, así que el reporte del día muestra un rendimiento muy bajo: divide unos minutos de producción entre todas las horas planificadas. El cálculo está bien; es que fuera de esos 10 minutos la planta "no existe". Por eso, durante la demo, el tablero abre en la vista **Ahora** (OEE en vivo).
- La ingesta y la demo no tienen límite de peticiones (rate limiting), y la ingesta no pide autenticación.
- `machine_events` crece sin límite; falta una política de retención.
- El turno de cada agregado se toma de la hora en que empieza. Funciona porque los turnos cambian en horas exactas; un turno que empezara a las 06:30 quedaría mal repartido.
- Si dos lotes con el mismo evento llegan exactamente al mismo tiempo, el segundo falla con un 500 por el índice único en vez de contarse como duplicado.
- Los workers y la sesión de demo viven en la memoria de un solo proceso. Con varias instancias habría que coordinarlos.
