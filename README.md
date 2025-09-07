# Account Manager API

Este proyecto es una API para la gestión de cuentas bancarias que soporta depósitos, retiros, y consultas de transacciones, implementada en .NET 8 utilizando una arquitectura por capas.

## Características principales
- Cada cuenta bancaria utiliza **UUID v4** para su número de cuenta.
- El sistema soporta **dos divisas**, pero actualmente **solo se permite enviar dinero entre cuentas de la misma divisa** (no se soportan conversiones automáticas).
- Manejo de **transacciones**: depósito, retiro y envío de dinero entre cuentas.
- Registro de **historial de transacciones** y consulta de saldo.
- Validaciones de datos usando **FluentValidation**.
- Middleware global para manejo de excepciones con mensajes estructurados y códigos de estado personalizados.
- Pruebas unitarias para verificar creación de cuentas, depósitos, retiros, aplicación de intereses y consultas de saldo.

## Limitaciones actuales
- Solo se permite transferencias entre cuentas de la misma divisa.
- No hay conversión de divisas.
- Muchas oportunidades de mejora, especialmente en:
    - Manejo de constantes (por ejemplo, tipos de transacción y códigos de error).
    - Mensajes de error y mensajes de respuesta consistentes.

## Cómo ejecutar el proyecto

### Requisitos
- .NET 8 SDK
- Editor de código (Visual Studio, Rider o VS Code)
- SQLite (opcional, ya que se puede usar InMemory para pruebas)

### Pasos para correr la API

```bash
git clone <URL_DEL_REPOSITORIO>
cd v1-account-manager-api
dotnet restore
dotnet run --project api
```

### Pasos para correr los test

```bash
cd v1-account-manager-api/test
dotnet test
```

### Probar los endpoints

Agregar el cliente y sus datos.
```bash
curl -X 'POST' \
  'http://localhost:5129/api/Customer' \
  -H 'accept: */*' \
  -H 'Content-Type: application/json' \
  -d '[
  { "InfoTypeId": 1, "Value": "Juan 4" },
  { "InfoTypeId": 2, "Value": "Carlos 4" },
  { "InfoTypeId": 3, "Value": "Pérez 4" },
  { "InfoTypeId": 4, "Value": "Gómez 4" },
  { "InfoTypeId": 5, "Value": "1990-05-12" },
  { "InfoTypeId": 6, "Value": "M" },
  { "InfoTypeId": 7, "Value": "50000" }
]
'
```
InfoType es una clase que valida dinámicamente una caracteristica del Cliente, en este caso los ingresos del cliente.
Ver catálogos.

Agregar la cuenta relacionada al cliente.
```bash
curl -X 'POST' \
  'http://localhost:5129/api/Account' \
  -H 'accept: */*' \
  -H 'Content-Type: application/json' \
  -d '{
  "customerId": 3,
  "baseAmount": 200,
  "currencyId": 1
}'
```

Consultar transacciones de la cuenta.
```bash
curl -X 'GET' \
  'http://localhost:5129/api/Transaction/{YOUR_ACCOUNT_NUMBER}' \
  -H 'accept: */*'
```

Generar una transacción.
```bash
{
  "fromAccountNumber": "{FROM_ACCOUNT_NUMBER}",
  "toAccountNumber": "{TO_ACCOUNT_NUMBER",
  "amount": 0,
  "typeId": 0
}
```
Para typId ver catálogos.

## Arquitectura

- **Infrastructure**: Acceso a datos con Entity Framework Core (SQLite por defecto)
- **Repository**: Contiene las entidades y lógica de persistencia
- **Services**: Contiene la lógica de negocio
- **Tests**: Pruebas unitarias usando xUnit y EF Core InMemory


## Estructura del proyecto

Account Manager API
- api
    - Controllers
    - DataTransferI
    - Validators
    - Middlewares
- infrastructure
    - Database
        - AccountTransaction
            - SQliteDbContext.cs
- repository
    - Entities
- services
  - DataTransferO
- test
    - TestBase.cs


Database

![Diagrama del proyecto](TestSQLite.png)




