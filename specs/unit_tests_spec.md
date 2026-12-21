# Especificação de Testes Unitários — SmartCommerce.Domain

Este documento define os padrões, convenções e técnicas obrigatórias para a criação de testes unitários no projeto `SmartCommerce.Domain.Tests` utilizando **xUnit**. Ele serve tanto como guia de referência quanto como especificação para geração assistida de testes.

---

## 1. Estrutura e Organização

* **Projeto de Testes:** `SmartCommerce.Domain.Tests`
* **Framework:** xUnit
* **Espelhamento de Pastas:** A estrutura de diretórios do projeto de testes deve espelhar exatamente a estrutura do `SmartCommerce.Domain`:
  * `IAM/Entities/UserTests.cs`
  * `IAM/ValueObjects/PasswordTests.cs`
  * `Shared/ValueObjects/EmailTests.cs`
  * `Shared/Results/ResultTests.cs`
* **Isolamento:** Testes unitários de domínio **não** devem acessar banco de dados, sistema de arquivos, rede, `appsettings.json` ou estado estático mutável (o xUnit executa classes de teste em paralelo por padrão).

---

## 2. Convenção de Nomenclatura e Estrutura (AAA)

### Nomenclatura de Métodos
Utilize o padrão **`MetodoTestado_ShouldComportamentoEsperado_WhenCondicao`** (em inglês, alinhado ao código):

* `Create_ShouldReturnSuccess_WhenDataIsValid`
* `Create_ShouldReturnInvalidNameError_WhenNameIsNullOrWhiteSpace`
* `Block_ShouldSetStatusToInactive_WhenUserIsActive`

### Padrão Arrange-Act-Assert (AAA)
Todo teste deve ser visualmente dividido em três blocos claros (sem necessidade de comentários `// Arrange` se o teste for trivial, mas sempre mantendo a separação por linha em branco):
1. **Arrange:** Prepara os dados de entrada, Value Objects válidos e *Test Doubles* (como `FakePasswordHasher`).
2. **Act:** Executa **uma única ação** (o método ou factory sendo testado).
3. **Assert:** Valida o retorno (`Result`), o estado final das propriedades e eventuais efeitos esperados.

---

## 3. O que Testar por Tipo de Artefato

### 3.1. Entidades (ex: `User`)
* **Static Factory Method (`Create`):**
  * **Caminho Feliz:** Retorna `IsSuccess == true`, `Data` não nulo, `Id != Guid.Empty`, propriedades preenchidas corretamente (incluindo normalizações como `Trim()`), e estado inicial correto (ex: `Status == UserStatus.Active`).
  * **Caminhos de Falha:** Cada regra de validação da factory deve ter um teste dedicado garantindo `IsFailure == true` e a presença do erro exato em `result.Errors`.
* **Métodos de Comportamento (ex: `Block()`, `Activate()`):**
  * Validar a transição de estado esperada (`Active` -> `Inactive`, `Inactive` -> `Active`).
  * Validar **idempotência** em métodos `void` (ex: chamar `Block()` em um usuário já `Inactive` mantém o estado íntegro sem lançar exceção).
  * Quando o método retornar `Result` (transição com regra de bloqueio), validar tanto o sucesso quanto o erro de domínio específico.
* **Eventos de Domínio (quando implementados):**
  * Validar se o evento esperado foi adicionado à coleção de eventos da entidade na criação ou transição de estado.

### 3.2. Value Objects (ex: `Email`, `Password`)
* **Validação de Formato e Regras:** Testar entradas válidas e todas as variações inválidas (nulo, vazio, espaços, formato fora do regex).
* **Normalização:** Garantir que o VO limpa os dados na entrada (ex: `Email` aplicando `Trim()` e `ToLowerInvariant()`).
* **Igualdade Estrutural:** Garantir que dois Value Objects criados com o mesmo valor sejam iguais (`Assert.Equal(email1, email2)` e `email1 == email2`) e que valores diferentes sejam distintos.
* **Comportamento Específico (ex: `Password`):**
  * Garantir que a senha nunca é armazenada em texto puro (o valor armazenado deve ser o retorno do `IPasswordHasher`).
  * Validar o método `Verify` para senha correta (`true`) e senha incorreta (`false`).

### 3.3. Result Pattern e Catálogo de Erros (`Result`, `Result<T>`, `Error`)
* **Nunca valide mensagens de texto (strings) nos testes de entidade.** As mensagens podem mudar por decisão de UX sem que a regra de negócio tenha mudado.
* **Valide sempre pela instância do `Error`:** Como `Error` é um `record` (igualdade por valor), compare diretamente com a classe estática de erros:
  ```csharp
  Assert.True(result.IsFailure);
  Assert.Contains(UserErrors.InvalidName, result.Errors);
  ```
* **Testes da própria classe `Result`:**
  * Garantir que acessar `result.Data` em um `Result<T>` com falha lança `InvalidOperationException`.
  * Garantir que `Result.Combine(...)` agrega os erros de múltiplos `Result`s falhos em uma única lista.
  * Garantir que `Error` gera o `Code` no formato esperado (`"NomeDaClasse.NomeDoMembro"`) e atribui o `ErrorType` correto.

---

## 4. Padrões Avançados de Testes Unitários

Aplique os seguintes padrões para manter a suíte limpa, rápida e fácil de manter:

### 4.1. Testes Parametrizados (`[Theory]` + `[InlineData]` / `[MemberData]`)
Evite copiar e colar o mesmo teste mudando apenas a string de entrada. Use `[Theory]` para validar múltiplos casos de borda de uma vez:
```csharp
[Theory]
[InlineData(null)]
[InlineData("")]
[InlineData("   ")]
public void Create_ShouldReturnInvalidNameError_WhenNameIsNullOrWhiteSpace(string? invalidName)
```

### 4.2. Análise de Valor Limite (Boundary Value Analysis)
Bugs quase sempre moram exatamente nas fronteiras das regras. Sempre teste o limite exato e os valores imediatamente vizinhos:
* Se uma senha exige mínimo de **8 caracteres**, teste explicitamente com **7 caracteres** (falha) e **8 caracteres** (sucesso).
* Se um nome tem máximo de **100 caracteres**, teste com **100** (sucesso) e **101** (falha).

### 4.3. Particionamento de Equivalência
Agrupe entradas que exercitam a mesma regra em uma única classe de equivalência para não inflar a suíte com testes redundantes. Para uma senha que exige maiúscula, minúscula, número e caractere especial, crie um caso de teste para a falta de **cada** requisito isoladamente, em vez de dezenas de combinações aleatórias.

### 4.4. Fakes em vez de Mocks para Serviços de Infraestrutura (*Test Doubles*)
Para interfaces como `IPasswordHasher`, prefira criar um **Fake** simples e determinístico dentro do projeto de testes (ex: `Fakes/FakePasswordHasher.cs`) em vez de usar o PBKDF2 real (lento) ou configurações verbosas de Moq/NSubstitute:
```csharp
public sealed class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string plainTextPassword) => $"HASHED_{plainTextPassword}";
    public bool Verify(string plainTextPassword, string passwordHash) =>
        passwordHash == $"HASHED_{plainTextPassword}";
}
```

### 4.5. Object Mother / Test Data Builders
Quando criar uma entidade exigir vários Value Objects válidos (ex: `User` precisa de `Name`, `Email` e `Password`), crie uma classe auxiliar (ex: `UserBuilder` ou `UserMother`) para evitar repetir o setup de objetos válidos em todos os testes:
* O Builder já nasce com dados válidos por padrão (`UserBuilder.Valid().Build()`).
* Cada teste sobrescreve apenas o campo que está testando (`UserBuilder.Valid().WithName("").Build()`).

### 4.6. Controle Determinístico de Tempo (`FakeTimeProvider`)
Para qualquer regra futura que envolva expiração (ex: `RefreshToken`, `PasswordResetToken`, `LockoutEnd`), nunca use `Task.Delay` ou `DateTimeOffset.UtcNow`. Injete `TimeProvider` no domínio e utilize `FakeTimeProvider` (pacote `Microsoft.Extensions.TimeProvider.Testing`) nos testes para avançar o relógio instantaneamente (`fakeTime.Advance(TimeSpan.FromHours(1))`).

---

## 5. Anti-Padrões (O que Evitar)

* **Testar texto de mensagem de erro:** `Assert.Equal("O nome é obrigatório.", ...)` torna a suíte frágil. Use `UserErrors.InvalidName`.
* **Lógica condicional dentro do teste:** Nunca coloque `if`, `for` ou `switch` dentro de um método de teste. Se precisar de variações, use `[Theory]`.
* **Múltiplos *Acts* no mesmo teste:** Cada teste deve verificar um único comportamento. Se precisar testar `Block()` e depois `Activate()`, escreva dois testes independentes.
* **Testar detalhes internos privados:** Teste apenas a API pública da entidade/VO. Se a implementação interna mudar sem alterar o comportamento, os testes devem continuar passando.

---

## 6. Checklist para Geração de Novos Testes

Ao gerar testes para qualquer nova Entidade ou Value Object, verifique:
- [ ] Caminho feliz da factory `Create` (verificando `IsSuccess`, `Data` e estado inicial de todas as propriedades).
- [ ] Todos os erros mapeados na classe `*Errors` correspondente possuem pelo menos um teste garantindo `IsFailure` e `Assert.Contains(EntityErrors.X, result.Errors)`.
- [ ] Entradas nulas, vazias e com espaços testadas via `[Theory]` / `[InlineData]`.
- [ ] Valores limite testados nas fronteiras exatas.
- [ ] Todos os métodos de comportamento e transições de estado cobertos (incluindo idempotência).
- [ ] Dependências de infraestrutura (`IPasswordHasher`, `TimeProvider`) substituídas por Fakes rápidos e determinísticos.