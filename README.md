Criado graças a ajuda de IA

# API de Gestão de Usuários

Projeto final da disciplina **Programação Web II**, desenvolvido com **ASP.NET Core Minimal APIs e .NET 10**.

## 1. Objetivo

API HTTP para cadastro, consulta, listagem, atualização e desativação lógica de usuários. Não há interface web, autenticação ou autorização, conforme o escopo do desafio.

## 2. Pré-requisitos

- .NET SDK 10.0 instalado.
- Visual Studio 2026, Visual Studio Code com extensão C# ou outro editor.
- Opcional: Postman ou cliente HTTP integrado ao editor.

Confira a instalação:

```bash
dotnet --version
```

## 3. Como executar

Na pasta que contém `ApiUsuarios.csproj`:

```bash
dotnet restore
dotnet run --urls http://localhost:5000
```

A API ficará disponível em `http://localhost:5000`. Para encerrar, pressione `Ctrl+C`.

## 4. Endpoints

Prefixo: `/api/v1/usuarios`

| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/v1/usuarios` | Cadastra usuário |
| GET | `/api/v1/usuarios` | Lista todos, inclusive inativos |
| GET | `/api/v1/usuarios/{id:guid}` | Consulta por ID |
| PUT | `/api/v1/usuarios/{id:guid}` | Atualiza nome, e-mail e cargo |
| PATCH | `/api/v1/usuarios/{id:guid}/desativacao` | Desativa sem excluir |

### Exemplo de cadastro

```http
POST /api/v1/usuarios
Content-Type: application/json

{
  "nome": "Maria Silva",
  "email": "maria.teste@example.com",
  "senha": "SenhaForte123",
  "cargo": "Analista"
}
```

O cadastro retorna `201 Created` e o cabeçalho `Location` com a URL de consulta do novo usuário.

### Códigos HTTP

- `200 OK`: consulta, listagem, atualização ou desativação concluída.
- `201 Created`: usuário cadastrado.
- `400 Bad Request`: dados inválidos.
- `404 Not Found`: usuário inexistente.
- `409 Conflict`: e-mail já utilizado.
- `500 Internal Server Error`: falha inesperada, sem detalhes internos expostos.

## 5. Testes

Abra `ApiUsuarios.http` no Visual Studio ou VS Code com suporte a arquivos HTTP.

1. Execute o cadastro válido.
2. Copie o `id` da resposta e substitua `COLE_AQUI_O_GUID_RETORNADO_NO_CADASTRO` na variável `@usuarioId`.
3. Execute consulta e listagem.
4. Execute a atualização.
5. Desative e consulte novamente: a resposta deverá apresentar `ativo: false`.
6. Execute os cenários de ID inexistente, e-mail duplicado e entrada inválida.
7. Confirme que nenhuma resposta contém `senha` ou `senha_hash`.

O e-mail usado nos exemplos é fictício. Para repetir o teste de cadastro, reinicie a aplicação (os dados estão em memória) ou use outro e-mail.

## 6. Contrato JSON

Todas as respostas com corpo seguem o envelope:

```json
{
  "dados_resposta": {
    "id": "guid",
    "nome": "Maria Silva",
    "email": "maria.teste@example.com",
    "ativo": true,
    "criado_em": "30/11/2026 10:00:00"
  },
  "timestamp_resposta": "30/11/2026 10:00:00",
  "tempo_da_resposta": "2 ms"
}
```

Em erros, `dados_resposta` contém `codigo` e `mensagem`. Os nomes JSON usam `snake_case`; propriedades nulas são omitidas. Datas são exibidas em UTC no formato `dd/MM/yyyy HH:mm:ss`. O horário armazenado internamente é `DateTime.UtcNow`.

`tempo_da_resposta` é uma medida aproximada do tempo de processamento no servidor, calculada com `Stopwatch` desde o início do middleware até a construção da resposta. Não inclui o tempo de transmissão pela rede.

## 7. Segurança de senhas

A senha recebida no cadastro é processada por `PasswordHasher<Usuario>`, que utiliza hashing de senha com salt e mecanismo apropriado do ecossistema ASP.NET Core. Apenas o resultado do hash é guardado na propriedade `SenhaHash`.

Hashing é diferente de criptografia: hashing é uma transformação unidirecional, projetada para não permitir recuperar a senha original; criptografia é reversível mediante uma chave. Por isso, senhas devem ser armazenadas como hash, nunca em texto puro ou com criptografia reversível.

O hash e a senha não fazem parte de nenhum DTO de resposta. Também não são incluídos nos logs.

## 8. Organização

```text
ApiUsuarios/
├── Program.cs
├── Endpoints/
│   └── UsuariosEndpoints.cs
├── DTOs/
│   ├── ApiEnvelope.cs
│   ├── AtualizarUsuarioDto.cs
│   ├── CriarUsuarioDto.cs
│   └── UsuarioRespostaDto.cs
├── Filters/
│   └── ValidationFilter.cs
├── Middlewares/
│   ├── ExceptionHandlingMiddleware.cs
│   └── RequestTimingMiddleware.cs
├── Models/
│   └── Usuario.cs
├── Services/
│   ├── IUsuarioService.cs
│   └── UsuarioService.cs
├── appsettings.json
├── ApiUsuarios.http
└── README.md
```

## 9. Middleware, Endpoint Filter e logging

- **RequestTimingMiddleware:** inicia um `Stopwatch`, disponibiliza a medição durante a requisição e registra método, caminho, status HTTP e duração. Não registra corpo, senha ou hash.
- **ExceptionHandlingMiddleware:** converte conflitos conhecidos em `409` e erros inesperados em `500`, com mensagem segura para o cliente.
- **ValidationFilter:** valida os DTOs de cadastro e atualização com Data Annotations antes de executar os endpoints. Para reproduzir, envie nome vazio, e-mail inválido ou senha curta no arquivo `.http`; o filtro retorna `400`.
- **ILogger:** o middleware registra cada requisição e o tratamento de exceções registra falhas. Ao iniciar a API, também é registrado o ambiente de execução.

Os logs aparecem no terminal em que `dotnet run` foi executado.

## 10. CORS

A política `FrontendPermitido` permite chamadas originadas de `https://brunotrbr.github.io`. A origem é lida de `Cors:AllowedOrigins` no `appsettings.json`, não está fixa no código e não utiliza `AllowAnyOrigin()`.

Para testar CORS, execute a API e faça uma chamada a partir de uma página hospedada em `https://brunotrbr.github.io` (ou de uma página de teste servida por essa origem). No navegador, abra as ferramentas de desenvolvedor e confira a aba **Network** e os cabeçalhos CORS da resposta. Postman e clientes `.http` não aplicam a política de mesma origem do navegador; portanto, uma chamada bem-sucedida neles não comprova o funcionamento do CORS.

Para adicionar outra origem, edite `Cors:AllowedOrigins` no `appsettings.json` e reinicie a aplicação. Não inclua barra final na origem.

## 11. Armazenamento e concorrência

O armazenamento mínimo solicitado foi implementado com `ConcurrentDictionary<Guid, Usuario>`. As operações de cadastro e atualização são protegidas por uma seção crítica compartilhada para garantir a regra de e-mail único mesmo com requisições concorrentes.

Os dados ficam somente na memória do processo e serão perdidos quando a aplicação reiniciar. Não há banco de dados nesta versão.

## 12. Decisões e limitações

- A API usa Minimal APIs e `MapGroup`, sem Controllers.
- O identificador é `Guid` gerado no cadastro.
- A desativação é lógica e idempotente; o registro permanece consultável.
- A listagem e a consulta incluem usuários inativos.
- O DTO de atualização não permite modificar ID, hash de senha ou data de criação.
- Não foram implementados login, JWT, autorização ou persistência em banco, pois não fazem parte dos requisitos obrigatórios.
