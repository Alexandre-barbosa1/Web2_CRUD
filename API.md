# Documentação da API — Web2_CRUD

API REST para gerenciamento de Clientes e Pedidos (1 Cliente : N Pedidos), construída em
ASP.NET Core 8 + Entity Framework Core (Npgsql/PostgreSQL), seguindo Onion Architecture
(Domain / Application / Infrastructure / Presentation).

Base URL (dev local): `http://localhost:8080`
Swagger UI (ambiente Development): `http://localhost:8080/swagger`

Formato de erro padrão (todas as respostas de erro abaixo): `{ "erro": "mensagem" }`

Códigos HTTP usados em toda a API:
- 200 OK — leitura ou atualização bem-sucedida
- 201 Created — criação bem-sucedida
- 204 No Content — exclusão bem-sucedida
- 400 Bad Request — dado de entrada inválido (ex.: email sem '@', valor <= 0, cliente referenciado não existe)
- 404 Not Found — recurso (cliente ou pedido) não encontrado
- 409 Conflict — operação bloqueada por regra de negócio (cascade sem confirmação, limite de valor excedido)

---

## Clientes

### POST /api/clientes
Cria um cliente.

Corpo da requisição (JSON):
```json
{ "nome": "Fulano", "email": "fulano@teste.com" }
```

Resposta 201 Created:
```json
{ "id": 1, "nome": "Fulano", "email": "fulano@teste.com" }
```

Erros:
- 400 — `nome` vazio/ausente: `{ "erro": "Nome é obrigatório." }`
- 400 — `email` vazio ou sem '@': `{ "erro": "Email inválido." }`

Exemplo:
```bash
curl -X POST http://localhost:8080/api/clientes \
  -H "Content-Type: application/json" \
  -d '{"nome":"Fulano","email":"fulano@teste.com"}'
```

---

### GET /api/clientes
Lista todos os clientes.

Resposta 200 OK:
```json
[
  { "id": 1, "nome": "Fulano", "email": "fulano@teste.com" }
]
```

Exemplo:
```bash
curl http://localhost:8080/api/clientes
```

---

### GET /api/clientes/{id}
Busca um cliente pelo Id.

Parâmetros: `id` (int, rota) — Id do cliente.

Resposta 200 OK:
```json
{ "id": 1, "nome": "Fulano", "email": "fulano@teste.com" }
```

Erros:
- 404 — `{ "erro": "Cliente não encontrado." }`

Exemplo:
```bash
curl http://localhost:8080/api/clientes/1
```

---

### GET /api/clientes/{id}/pedidos
Lista todos os pedidos de um cliente.

Parâmetros: `id` (int, rota) — Id do cliente.

Resposta 200 OK:
```json
[
  { "id": 1, "produto": "Notebook", "valor": 3500.00, "clienteId": 1, "clienteNome": "Fulano" }
]
```

Erros:
- 400 — cliente inexistente: `{ "erro": "Cliente com Id 99 não encontrado." }`

Exemplo:
```bash
curl http://localhost:8080/api/clientes/1/pedidos
```

---

### PUT /api/clientes/{id}
Atualiza nome e/ou email de um cliente. Campos omitidos/vazios no corpo mantêm o valor atual.

Parâmetros: `id` (int, rota).

Corpo da requisição (JSON, ambos opcionais):
```json
{ "nome": "Novo Nome", "email": "novo@teste.com" }
```

Resposta 200 OK: cliente atualizado, mesmo formato do POST.

Erros:
- 404 — `{ "erro": "Cliente não encontrado." }`
- 400 — email informado sem '@': `{ "erro": "Email inválido." }`

Exemplo:
```bash
curl -X PUT http://localhost:8080/api/clientes/1 \
  -H "Content-Type: application/json" \
  -d '{"nome":"Novo Nome"}'
```

---

### DELETE /api/clientes/{id}
Exclui um cliente.

Parâmetros:
- `id` (int, rota).
- `confirmarCascade` (bool, query string, opcional, default `false`) — necessário como `true`
  quando o cliente possui pedidos, pois a exclusão apaga os pedidos em cascata.

Regras de negócio:
1. Se o valor total dos pedidos do cliente exceder o limite configurado em `VALOR_NAO_EXCLUSAO`
   (variável de ambiente/.env, default 1000000), a exclusão é sempre bloqueada (409), mesmo com
   `confirmarCascade=true`.
2. Se o cliente tiver pedidos e `confirmarCascade` não for `true`, a exclusão é bloqueada (409)
   informando a quantidade de pedidos.
3. Caso contrário, cliente e seus pedidos (cascade) são excluídos.

Resposta: 204 No Content (sem corpo).

Erros:
- 404 — cliente não existe: `{ "erro": "Cliente não encontrado." }`
- 409 — limite de valor excedido: `{ "erro": "Não é possível excluir o cliente, pois o valor total dos pedidos (R$ X,XX) excede o limite permitido." }`
- 409 — tem pedidos e não confirmou: `{ "erro": "Cliente possui N pedido(s). Repita a exclusão com confirmarCascade=true para excluir o cliente e seus pedidos (cascade)." }`

Exemplo:
```bash
curl -X DELETE "http://localhost:8080/api/clientes/1?confirmarCascade=true"
```

---

## Pedidos

### POST /api/pedidos
Cria um pedido vinculado a um cliente existente.

Corpo da requisição (JSON):
```json
{ "clienteId": 1, "produto": "Notebook", "valor": 3500.00 }
```

Resposta 201 Created:
```json
{ "id": 1, "produto": "Notebook", "valor": 3500.00, "clienteId": 1, "clienteNome": "Fulano" }
```

Erros:
- 400 — cliente inexistente: `{ "erro": "Cliente com Id 1 não encontrado." }`
- 400 — `produto` vazio: `{ "erro": "Produto é obrigatório." }`
- 400 — `valor` <= 0: `{ "erro": "Valor deve ser maior que zero." }`

Exemplo:
```bash
curl -X POST http://localhost:8080/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{"clienteId":1,"produto":"Notebook","valor":3500}'
```

---

### GET /api/pedidos
Lista todos os pedidos (com nome do cliente vinculado).

Resposta 200 OK:
```json
[
  { "id": 1, "produto": "Notebook", "valor": 3500.00, "clienteId": 1, "clienteNome": "Fulano" }
]
```

Exemplo:
```bash
curl http://localhost:8080/api/pedidos
```

---

### GET /api/pedidos/{id}
Busca um pedido pelo Id.

Parâmetros: `id` (int, rota).

Resposta 200 OK: mesmo formato acima.

Erros:
- 404 — `{ "erro": "Pedido não encontrado." }`

Exemplo:
```bash
curl http://localhost:8080/api/pedidos/1
```

---

### PUT /api/pedidos/{id}
Atualiza produto, valor e/ou cliente de um pedido. Campos omitidos/nulos mantêm o valor atual.

Parâmetros: `id` (int, rota).

Corpo da requisição (JSON, todos opcionais):
```json
{ "produto": "Notebook Gamer", "valor": 4200.00, "clienteId": 2 }
```

Resposta 200 OK: pedido atualizado.

Erros:
- 404 — pedido não existe: `{ "erro": "Pedido não encontrado." }`
- 400 — `valor` <= 0: `{ "erro": "Valor deve ser maior que zero." }`
- 400 — novo `clienteId` inexistente: `{ "erro": "Cliente com Id 2 não encontrado." }`

Exemplo:
```bash
curl -X PUT http://localhost:8080/api/pedidos/1 \
  -H "Content-Type: application/json" \
  -d '{"valor":4200.00}'
```

---

### DELETE /api/pedidos/{id}
Exclui um pedido.

Parâmetros: `id` (int, rota).

Resposta: 204 No Content (sem corpo).

Erros:
- 404 — `{ "erro": "Pedido não encontrado." }`

Exemplo:
```bash
curl -X DELETE http://localhost:8080/api/pedidos/1
```

---

## Como rodar localmente

```bash
cp .env.example .env   # preencher POSTGRES_USER/PASSWORD/DB, POSTGRES_PORT=5433
docker compose up -d   # sobe postgres + api (container), api em http://localhost:8080
```

O schema do banco (tabelas `Cliente`/`Pedido`, FK com `ON DELETE CASCADE`) é criado
automaticamente no startup da aplicação (`AppDbContext` via `EnsureCreated`).
