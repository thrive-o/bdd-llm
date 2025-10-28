# Cake orders

Il software che si vuole realizzare è un software per effettuare ordini personalizzati di torte, che verranno inviate tramite delivery il giorno e l'ora indicate in fase di prenotazione.

## Setup iniziale

Il setup iniziale è stato effettuato eseguendo i seguenti comandi

- Backend, folder `backend`
  - `dotnet new install Reqnroll.Templates.DotNet`
  - `dotnet new webapi -n Cake.Gateway`
  - `dotnet new editorconfig`
  - `dotnet new gitignore`
  - `mkdir Cake.Gateway.Specs && cd Cake.Gateway.Specs && dotnet new reqnroll-project -n Cake.Gateway.Specs && cd ..`
  - `mkdir Order && mkdir Production && mkdir Delivery`
  - folder `Order`
    - `dotnet new classlib -n Cake.Order.Domain`
    - `dotnet new classlib -n Cake.Order.Ports`
    - `dotnet new classlib -n Cake.Order.Repositories`
    - `mkdir Cake.Order.Specs && cd Cake.Order.Specs && dotnet new reqnroll-project -n Cake.Order.Specs && cd ..`

- Frontend, folder `frontend`
  - `bun create vite`
  - `bun add -D vitest`
  - `bun add @mantine/core @mantine/hooks @mantine/form @mantine/modals @mantine/dates dayjs`
