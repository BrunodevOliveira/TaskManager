**TAREFA:**
Analise os últimos commits do Git e gere uma entrada de documentação técnica para o arquivo `document.md`:

**ÚLTIMOS COMMITS:**
!{git log --oneline -10}

**ARQUIVOS MODIFICADOS RECENTEMENTE:**
!{git diff --name-only HEAD~5 HEAD}

**DIFERENÇAS DETALHADAS DOS ÚLTIMOS 3 COMMITS:**
!{git log -3 --stat --pretty=format:"%h - %an (%ar): %s"}

**FORMATO DE SAÍDA:**
Gere uma entrada no seguinte formato markdown:

## [Data: YYYY-MM-DD] [Hash: <hashCommit>] - [Resumo da Feature/Funcionalidade]

### 📝 **Resumo das Alterações**
- Lista concisa do que foi implementado/modificado

### 🏗️ **Decisões Técnicas**
- Explique as escolhas arquiteturais e o porquê
- Mencione padrões utilizados (Repository, Unit of Work, etc.)

### 💻 **Exemplos de Código**
// Inclua trechos relevantes do código implementado
// Sempre com comentários explicativos em português


### 🔄 **Impacto no Projeto**
- Como essa mudança afeta outras camadas
- Dependências criadas ou modificadas

### 📋 **Próximos Passos Sugeridos**
- Melhorias ou implementações futuras relacionadas

---

**INSTRUÇÕES ESPECIAIS:**
1. Use linguagem técnica mas didática para desenvolvedores júnior
2. Sempre inclua comentários em português nos exemplos de código
3. Explique o "porquê" das decisões, não apenas o "o que"
4. Se não houver mudanças significativas, apenas indique "Sem alterações relevantes para documentar"
5. Mantenha consistência com a arquitetura do projeto
6. Foque em mudanças nas camadas Domain, Application, Infrastructure, API, Communication e Exception

IMPORTANTE: Apenas gere conteúdo se houver commits recentes com alterações significativas no código.

---

## [Data: 2025-08-31] [Hash: c7531d4] - Criação da Camada de Domínio

### 📝 **Resumo das Alterações**
- Criação da classe `BaseEntity` para servir como alicerce para todas as entidades, contendo campos comuns como `Id`, `CreatedAt` e `UpdatedAt`.
- Definição das entidades principais da aplicação: `User`, `Project`, `Task` e `Comment`.
- Estabelecimento dos relacionamentos (um-para-muitos e muitos-para-muitos) entre as entidades através de propriedades de navegação.
- Criação dos enums `PriorityType` e `StatusType` para padronizar os valores de prioridade e status das tarefas.
- Definição das interfaces para os padrões **Repository** (`IUserRepository`, `IProjectRepository`, etc.) e **Unit of Work** (`IUnitOfWork`).

### 🏗️ **Decisões Técnicas**
- **Padrão Repository**: Foi utilizado para desacoplar a lógica de negócio das tecnologias de acesso a dados. As interfaces (ex: `IUserRepository`) foram colocadas na camada de Domínio para seguir o **Princípio da Inversão de Dependência**, onde as camadas externas (como a Infraestrutura) dependem dos contratos definidos pelo núcleo do negócio.
- **Padrão Unit of Work**: A interface `IUnitOfWork` foi criada para garantir a atomicidade das operações. Ela permitirá que múltiplas alterações sejam salvas no banco de dados em uma única transação, mantendo a consistência dos dados.
- **BaseEntity**: A criação de uma classe base para as entidades segue o princípio **DRY (Don't Repeat Yourself)**, centralizando os campos de auditoria e o `Id` em um único local.
- **Id como `Guid`**: Optou-se por usar `Guid` como tipo para os Ids para garantir unicidade global, o que é uma vantagem em sistemas distribuídos e evita a exposição da contagem de registros da API.

### 💻 **Exemplos de Código**
```csharp
// A entidade Project demonstra como as propriedades de dados
// e as propriedades de navegação (relacionamentos) coexistem.
public class Project : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Propriedade de navegação para o relacionamento 1-para-N com Task.
    // O 'virtual' permite o Lazy Loading do Entity Framework.
    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();

    // Propriedade de navegação para o relacionamento N-para-N com User.
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
```
```csharp
// A interface ITaskRepository mostra um método de listagem específico
// para o caso de uso, em vez de um GetAll() genérico.
public interface ITaskRepository
{
    // Adiciona uma nova tarefa
    System.Threading.Tasks.Task Add( Task task);

    // Retorna todas as tarefas de um projeto específico
    System.Threading.Tasks.Task<List<Task>> GetAllForProject(Guid projectId);
}
```

### 🔄 **Impacto no Projeto**
- A camada de `Domain` está agora completa e serve como a fundação para todas as outras camadas (`Application`, `Infrastructure`, etc.).
- As futuras camadas dependerão das entidades e, principalmente, das interfaces de repositório aqui definidas.
- O projeto `Base.Domain` foi mantido "puro", sem nenhuma dependência de pacotes externos ou outras camadas do projeto.

### 📋 **Próximos Passos Sugeridos**
- Implementar as classes concretas dos repositórios e do `UnitOfWork` na camada de `Infrastructure`.
- Criar os DTOs (Data Transfer Objects) na camada de `Communication` para definir os contratos da API, evitando a exposição direta das entidades de domínio.
---

## [Data: 2025-09-01] [Hash: 1a2e4a8] - Criação da Camada de Comunicação (DTOs)

### 📝 **Resumo das Alterações**
- Criação de DTOs (Data Transfer Objects) para as requisições de criação de cada entidade: `RequestRegisterUserJson`, `RequestCreateProjectJson`, `RequestAddTaskJson`, e `RequestAddCommentJson`.
- Definição dos DTOs de resposta correspondentes para confirmar as operações: `ResponseRegisteredUserJson`, `ResponseProjectJson`, `ResponseTaskJson`, e `ResponseCommentJson`.
- Implementação de um DTO padronizado para respostas de erro, `ResponseErrorJson`, para garantir consistência na comunicação de falhas da API.
- Duplicação dos enums (`PriorityType`, `StatusType`) na camada de Comunicação para manter o projeto desacoplado da camada de Domínio.

### 🏗️ **Decisões Técnicas**
- **Padrão DTO (Data Transfer Object)**: Adotado para criar um "contrato" de API estável e seguro. Isso desacopla a representação externa dos dados (o que o cliente vê) das nossas entidades de domínio internas, evitando a exposição de campos sensíveis e nos dando flexibilidade para evoluir o domínio sem quebrar a API.
- **Contrato de Erro Padronizado**: O `ResponseErrorJson`, com sua `List<string>`, foi criado para que a API sempre retorne erros de forma previsível. Isso facilita o tratamento de erros no frontend e permite o retorno de múltiplos erros de validação de uma só vez.
- **Independência da Camada**: A duplicação dos enums foi uma decisão arquitetural deliberada para garantir que o projeto `Base.Communication` seja autossuficiente e não tenha nenhuma dependência ou referência ao projeto `Base.Domain`, fortalecendo o desacoplamento entre as camadas.

### 💻 **Exemplos de Código**
```csharp
// RequestAddTaskJson mostra um DTO de requisição complexo.
// Note que ele pede o ProjectId, pois uma tarefa precisa pertencer a um projeto,
// mas não pede o Status, pois isso é definido pela lógica de negócio no servidor.
public class RequestAddTaskJson
{
    public string Title { get; set; } =  string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public PriorityType Priority { get; set; }
    public Guid ProjectId { get; set; }
}
```
```csharp
// ResponseErrorJson define um contrato padrão para todas as falhas da API,
// permitindo a comunicação de um ou múltiplos erros.
public class ResponseErrorJson
{
    public List<string> ErrorMessages { get; set; }

    public ResponseErrorJson(string errorMessage)
    {
        ErrorMessages = new List<string> { errorMessage };
    }

    public ResponseErrorJson(List<string> errorMessages)
    {
        ErrorMessages = errorMessages;
    }
}
```

### 🔄 **Impacto no Projeto**
- A camada de `Communication` agora define formalmente como os clientes interagirão com a API para as operações de criação.
- A próxima camada a ser desenvolvida, `Application`, usará esses DTOs como parâmetros de entrada e tipos de retorno para seus casos de uso.
- O projeto `Base.Communication` foi mantido "puro", sem dependências de outros projetos da solução.

### 📋 **Próximos Passos Sugeridos**
- Iniciar a camada de `Exception`, criando um `ExceptionFilter` global que utilize o `ResponseErrorJson` para padronizar todas as respostas de erro da API.
- Iniciar a camada de `Application`, criando os Casos de Uso que receberão os `Request` DTOs e orquestrarão a lógica de negócio.
---

## [Data: 2025-09-01] [Hash: 54a72fd] - Criação da Camada de Exceções e Mensagens de Erro

### 📝 **Resumo das Alterações**
- Criação de uma classe base abstrata para exceções do projeto: `BaseException`.
- Implementação de uma exceção específica para erros de validação, `ErrorOnValidationException`, que é capaz de carregar uma lista de mensagens de erro.
- Criação de arquivos de recurso (`.resx`) para armazenar as mensagens de erro de forma centralizada e permitir internacionalização (i18n).
- Adição de um conjunto abrangente de mensagens de erro (em inglês e português) para os cenários de validação das entidades `User`, `Project`, `Task`, e `Comment`.

### 🏗️ **Decisões Técnicas**
- **Exceções Customizadas**: A criação de uma hierarquia de exceções (`BaseException` -> `ErrorOnValidationException`) permite que a API capture e trate os erros da nossa aplicação de forma diferenciada de erros inesperados do sistema. Isso possibilita o retorno de status codes HTTP específicos (como `400 Bad Request` para validação) e respostas bem formatadas.
- **Internacionalização (i18n) com `.resx`**: O uso de arquivos de recurso (`ResourceErrorMessages.resx` e `ResourceErrorMessages.pt-BR.resx`) desacopla as mensagens de erro do código-fonte. Isso facilita a manutenção, a adição de novos idiomas e permite que a API responda no idioma solicitado pelo cliente.
- **`ErrorOnValidationException` com Lista**: A decisão de incluir uma `List<string>` nesta exceção é crucial para a experiência do usuário, pois permite que a API retorne todos os erros de validação de um formulário de uma só vez, em vez de forçar o usuário a corrigir um erro de cada vez.

### 💻 **Exemplos de Código**
```csharp
// Exceção customizada para carregar múltiplos erros de validação.
public class ErrorOnValidationException : BaseException
{
    public List<string> Errors { get; set; }

    public ErrorOnValidationException(List<string> errorMessages)
    {
        Errors = errorMessages;
    }
}
```
```xml
<!-- Exemplo de como uma mensagem de erro é armazenada no arquivo .resx -->
<data name="USER_PASSWORD_MIN_LENGTH" xml:space="preserve">
    <value>Password must be at least 8 characters long</value>
</data>

<!-- E sua correspondente tradução no arquivo .pt-BR.resx -->
<data name="USER_PASSWORD_MIN_LENGTH" xml:space="preserve">
    <value>A senha deve ter pelo menos 8 caracteres</value>
</data>
```

### 🔄 **Impacto no Projeto**
- O projeto agora tem um sistema robusto e centralizado para gerenciar e reportar erros de negócio e validação.
- A camada de `Application` usará a `ErrorOnValidationException` para sinalizar falhas de validação.
- A camada de `API` (futuramente) conterá um `ExceptionFilter` que interceptará essas exceções e usará o `ResponseErrorJson` para construir a resposta de erro padronizada.

### 📋 **Próximos Passos Sugeridos**
- Implementar os validadores na camada de `Application` que irão popular e lançar a `ErrorOnValidationException`.
- Criar o `ExceptionFilter` na camada de `API` para conectar o sistema de exceções com as respostas HTTP.
---

## [Data: 2025-09-01] [Hash: 4f130f1] - Criação da Camada de Aplicação (Casos de Uso)

### 📝 **Resumo das Alterações**
- Implementação dos Casos de Uso (Use Cases) para as funcionalidades principais: `RegisterUser`, `GetAllUsers`, `CreateProject`, `GetAllProjects`, `AddTask`, `GetAllTasksForProject`, e `AddComment`.
- Criação de Validadores com `FluentValidation` para cada operação de escrita, garantindo a integridade dos dados de entrada.
- Separação da lógica de validação em `ValidateFormat` (regras de formato) e `ValidateBusiness` (regras de negócio, como checar se um email já existe).
- Configuração do `AutoMapper` para mapear DTOs para Entidades e vice-versa.
- Definição da interface `IPasswordEncrypter` para abstrair a lógica de criptografia de senha, seguindo o Princípio da Inversão de Dependência.
- Criação de um método de extensão `AddApplication` para registrar todos os serviços da camada (Use Cases e AutoMapper) no container de injeção de dependência.

### 🏗️ **Decisões Técnicas**
- **Padrão Use Case**: Cada funcionalidade foi encapsulada em sua própria classe, tornando a lógica de negócio explícita, organizada e fácil de testar.
- **Injeção de Dependência**: Os Casos de Uso recebem suas dependências (`IRepository`, `IMapper`, `IUnitOfWork`, `IPasswordEncrypter`) via construtor, o que promove o baixo acoplamento e alta testabilidade.
- **Validação em Duas Etapas**: A separação entre validação de formato e de negócio permite otimizações. A validação de formato é rápida e não acessa o banco, enquanto a de negócio, que é mais custosa, só é executada se a primeira passar.
- **Contrato de Criptografia**: Ao definir a `IPasswordEncrypter` na `Application`, a camada de negócio dita suas necessidades de segurança sem se acoplar a uma tecnologia específica (como o BCrypt), deixando essa decisão para a camada de `Infrastructure`.

### 💻 **Exemplos de Código**
```csharp
// O RegisterUserUseCase demonstra a orquestração completa de um caso de uso.
public class RegisterUserUseCase : IRegisterUserUseCase
{
    // ... injeção de dependências ...

    public async Task<ResponseRegisterUserJson> Execute(RequestRegisterUserJson request)
    {
        // 1. Valida o formato e as regras de negócio
        await Validate(request);

        // 2. Mapeia o DTO para a entidade
        var entity = _mapper.Map<User>(request);

        // 3. Usa o serviço de criptografia para proteger a senha
        entity.Password = _passwordEncrypter.Encrypt(request.Password);
        
        // 4. Persiste no banco de dados
        await _repository.Add(entity);
        await _unitOfWork.Commit();
        
        // 5. Mapeia a entidade para a resposta
        return _mapper.Map<ResponseRegisterUserJson>(entity);
    }

    // ... métodos de validação ...
}
```

### 🔄 **Impacto no Projeto**
- A camada de `Application` está completa e funcional, contendo toda a lógica de negócio da API.
- O projeto **não compila** neste momento, o que é esperado. A `Application` definiu um contrato (`IPasswordEncrypter`) que ainda não possui uma implementação concreta na camada de `Infrastructure`.
- A camada de `Infrastructure` agora tem a responsabilidade de implementar as interfaces de repositório (`IUserRepository`, etc.) e a nova interface de criptografia.

### 📋 **Próximos Passos Sugeridos**
- Iniciar a **Etapa 6: Infrastructure**, começando pela instalação dos pacotes do Entity Framework e pela implementação da `IPasswordEncrypter` para fazer o projeto compilar novamente.
- Implementar as classes concretas dos repositórios (`UserRepository`, `ProjectRepository`, etc.).
- Criar o `DbContext` da aplicação.
---

## [Data: 2025-09-19] [Hash: 903689c] - Implementação da Camada de Infraestrutura

### 📝 **Resumo das Alterações**
- Implementação das classes concretas para todos os repositórios: `UserRepository`, `ProjectRepository`, `TaskRepository`, e `CommentRepository`.
- Implementação da classe `UnitOfWork`, que encapsula a chamada `SaveChangesAsync` do DbContext.
- Criação da classe `BaseDbContext`, que define os `DbSet`s para todas as entidades e representa a sessão com o banco de dados.
- Implementação da `BCryptPasswordEncrypter` como a solução concreta para a interface `IPasswordEncrypter`, utilizando a biblioteca `BCrypt.Net-Next`.
- Configuração da injeção de dependência para a camada de `Infrastructure`, registrando o `DbContext`, todos os repositórios, o `UnitOfWork` e o serviço de criptografia.
- Criação e aplicação da primeira migration do Entity Framework (`InitialModel`), gerando o esquema completo do banco de dados, incluindo a tabela de junção `ProjectUser` para o relacionamento N-para-N.

### 🏗️ **Decisões Técnicas**
- **Padrão Repository (Implementação)**: As classes de repositório utilizam o `DbContext` injetado para traduzir os métodos das interfaces (`Add`, `GetAll`, etc.) em comandos do Entity Framework (`AddAsync`, `ToListAsync`, `AnyAsync`).
- **Otimização de Leitura com `AsNoTracking()`**: As consultas que são apenas para leitura (como `GetAll`) utilizam o método `AsNoTracking()` para desligar o rastreador de mudanças do EF, resultando em uma performance significativamente melhor.
- **BCrypt.Net-Next para Hashing**: Foi escolhida a biblioteca `BCrypt.Net-Next` para a implementação da criptografia de senhas por ser um padrão de mercado, robusto e seguro, que lida automaticamente com a geração de `salt` para cada hash.
- **Migrations do EF Core**: O sistema de migrations foi utilizado para versionar o esquema do banco de dados, permitindo que as alterações no modelo de entidades sejam aplicadas ao banco de forma controlada e rastreável.

### 💻 **Exemplos de Código**
```csharp
// A implementação do UserRepository mostra o uso do DbContext e dos métodos do EF.
public class UserRepository : IUserRepository
{
    private readonly BaseDbContext _context;

    public UserRepository(BaseDbContext context)
    {
        _context = context;
    }

    public async Task Add(User user)
    {
        await _context.Users.AddAsync(user);
    }

    public async Task<bool> DoesEmailExist(string email)
    {
        // AnyAsync é a forma mais performática de checar a existência.
        return await _context.Users.AnyAsync(user => user.Email == email);
    }
    // ...
}
```
```csharp
// O método AddDbContext configura o EF para usar o MySQL com a connection string do appsettings.
private static void AddDbContext(IServiceCollection services, IConfiguration configuration)
{
    var connectionString = configuration.GetConnectionString("Connection");
    var version = new Version(8,0,37);
    var serverVersion = new MySqlServerVersion(version);
    
    services.AddDbContext<BaseDbContext>(config => config.UseMySql(connectionString, serverVersion));
}
```

### 🔄 **Impacto no Projeto**
- A camada de `Infrastructure` está completa, fornecendo todas as implementações concretas para os contratos definidos nas camadas de `Domain` e `Application`.
- O projeto agora **compila com sucesso**, pois a dependência `IPasswordEncrypter` foi resolvida.
- A aplicação está pronta para se conectar a um banco de dados MySQL e persistir dados reais.
- O esquema do banco de dados foi criado e está sincronizado com o modelo de entidades.

### 📋 **Próximos Passos Sugeridos**
- Iniciar a **Etapa 7: API**, que envolve a criação dos `Controllers` para expor os casos de uso como endpoints HTTP.
- Implementar o `ExceptionFilter` global na camada de API para tratar as exceções customizadas e retornar respostas de erro padronizadas.
- Configurar o `CultureMiddleware` para habilitar a internacionalização das mensagens de erro.