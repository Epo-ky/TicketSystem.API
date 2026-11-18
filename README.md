# TicketSystem.API

API REST em **ASP.NET Core (.NET 8)** para gerenciar tickets de suporte. É o back-end do [ticket-system](https://github.com/Epo-ky/ticket-system), um quadro kanban em Angular.

## Endpoints

Base: `/api/tickets`

| Método | Rota | Descrição | Resposta |
|---|---|---|---|
| GET | `/api/tickets` | Lista todos os tickets | `200` |
| GET | `/api/tickets/{id}` | Busca um ticket | `200` |
| POST | `/api/tickets` | Cria um ticket (o `id` é gerado pela API) | `201` |
| PUT | `/api/tickets/{id}` | Atualiza título, descrição e status | `200` / `404` |
| DELETE | `/api/tickets/{id}` | Remove um ticket | `204` / `404` |

### Modelo `Ticket`

```json
{
  "id": 1,
  "titulo": "Erro no login",
  "descricao": "Usuario nao consegue logar",
  "status": "aberto",
  "criadoEm": "2026-01-01T10:00:00",
  "atualizadoEm": null
}
```

Status usados pelo front: `aberto`, `em_andamento` e `fechado`.

## Tecnologias

- .NET 8 / ASP.NET Core Web API (controllers)
- CORS configurado para o front Angular (`http://localhost:4200`)

## Como rodar

Requisito: [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run
```

A API sobe em `http://localhost:5051`. Exemplo:

```bash
curl http://localhost:5051/api/tickets
```

Para usar com o front, rode o [ticket-system](https://github.com/Epo-ky/ticket-system) (`ng serve`), que aponta para esse endereço.

## Limitações atuais

- Os tickets ficam **em memória** (lista estática iniciada com 3 tickets de exemplo): ao reiniciar a API, os dados voltam ao estado inicial.
- Sem autenticação.

## Próximos passos

- Persistir em banco de dados (Entity Framework Core)
- Validação de entrada e enum para o status
- Testes automatizados
