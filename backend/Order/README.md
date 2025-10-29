# Cake.Order - Modulo Ordini

## Panoramica

Il modulo Order gestisce il recupero e la gestione degli ordini nel sistema Cake Orders, seguendo i principi CQRS (Command Query Responsibility Segregation) e Domain-Driven Design.

## Struttura del Progetto

### Cake.Order.Domain
Contiene la logica di dominio, comandi ed eventi:

#### Commands
- `GetUserOrdersCommand`: Comando per recuperare gli ordini di un utente specifico
- `GetAllOrdersCommand`: Comando per recuperare tutti gli ordini (admin)

#### Events
- `OrdersRetrievedEvent`: Evento sollevato quando gli ordini di un utente vengono recuperati
- `AllOrdersRetrievedEvent`: Evento sollevato quando tutti gli ordini vengono recuperati

#### Services
- `OrderService`: Service layer che gestisce i comandi e interagisce con il repository

#### Models
- `Order`: Entità di dominio che rappresenta un ordine

### Cake.Order.Ports
Definisce le interfacce (porte) per l'accesso ai dati:

- `IOrderRepo`: Interfaccia per operazioni di scrittura (pattern CQRS)
- `IOrderProjection`: Interfaccia per operazioni di lettura ottimizzate (pattern CQRS)
- `OrderEntity`: DTO per il repository
- `OrderListItem`: DTO per la proiezione utente
- `AdminOrderListItem`: DTO per la proiezione admin

### Cake.Order.Repositories
Implementazioni concrete delle porte:

- `OrderRepo`: Repository in-memory per gestione ordini (scrittura)
- `OrderProjection`: Proiezione in-memory per query ottimizzate (lettura)

### Cake.Order.Specs
Test BDD per il modulo ordini (da implementare).

## Pattern CQRS

Il sistema utilizza il pattern CQRS per separare le operazioni di lettura e scrittura:

- **Scrittura**: Utilizza `IOrderRepo` e `OrderService` per modificare lo stato
- **Lettura**: Utilizza `IOrderProjection` per query ottimizzate

Le proiezioni sono ottimizzate per casi d'uso specifici:
- Lettura ordini per utente singolo
- Lettura di tutti gli ordini (vista admin)

## Utilizzo

### Recuperare ordini utente

```csharp
var orderService = new OrderService(orderRepo);
var command = new GetUserOrdersCommand("user123");
var result = await orderService.HandleAsync(command);
```

### Recuperare tutti gli ordini (admin)

```csharp
var orderService = new OrderService(orderRepo);
var command = new GetAllOrdersCommand("admin123");
var result = await orderService.HandleAsync(command);
```

## Integrazione con Gateway

Il modulo viene utilizzato dal Gateway API tramite:
- `IOrderProjection` per endpoint GET (lettura diretta dal controller)
- `OrderService` per operazioni di comando (quando necessario)

## Note di Implementazione

- Le implementazioni attuali utilizzano storage in-memory per semplicità
- Per produzione, implementare persistence con MongoDB per le proiezioni
- Seguire le istruzioni in `.github/instructions/csharp.instructions.md` per modifiche al codice
