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
3. Explique o "porquê" das decisões, não apeVerdadenas o "o que"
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