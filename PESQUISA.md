# Relatório Técnico: Fundamentos de Arquitetura e Engenharia de Software

Este relatório apresenta uma análise aprofundada dos pilares tecnológicos utilizados no desenvolvimento de nossa aplicação ASP.NET Core MVC com Entity Framework Core e SQLite, focando em boas práticas de design, manipulação de dados e escalabilidade do banco de dados.

---

## ⚙️ 1. O Motor do ASP.NET: Injeção de Dependência (DI)

### O que é a Injeção de Dependência (DI) e qual problema ela resolve?
A **Injeção de Dependência (Dependency Injection - DI)** é um padrão de projeto de software (design pattern) que implementa a *Inversão de Controle (IoC)*. Ela consiste em fornecer a uma classe as dependências externas que ela necessita para funcionar, em vez de permitir que a própria classe crie essas dependências internamente.

#### O Problema Resolvido:
Antes da DI, se um `BookController` precisasse se comunicar com o banco de dados via um serviço ou contexto, ele precisaria instanciar essa dependência diretamente no seu construtor utilizando a palavra-chave `new`:
```csharp
// Exemplo de Alto Acoplamento (Sem Injeção de Dependência)
public class BookController : Controller
{
    private readonly BookRepository _repository;

    public BookController()
    {
        _repository = new BookRepository(); // Acoplamento forte!
    }
}
```
Isso gera três grandes problemas de engenharia:
1. **Acoplamento Forte**: O Controller fica amarrado a uma implementação específica. Se quisermos mudar o armazenamento de memória para banco de dados real, teríamos de reescrever o Controller.
2. **Dificuldade de Testes Unitários**: Não é possível simular (mockar) o comportamento do banco de dados nos testes, pois a classe concreta é instanciada diretamente dentro do Controller.
3. **Duplicação de Gerenciamento de Recursos**: Cada classe precisa gerenciar o ciclo de vida (abertura, fechamento, destruição) de seus recursos internos, aumentando as chances de vazamento de conexões.

Com a DI, o Controller apenas declara a dependência de uma **abstração (interface)** no construtor. O framework ASP.NET Core se encarrega de fornecer uma instância ativa de forma automática:
```csharp
// Exemplo de Baixo Acoplamento (Com Injeção de Dependência)
public class BookController : Controller
{
    private readonly IBookRepository _repository;

    public BookController(IBookRepository repository)
    {
        _repository = repository; // O framework injeta a dependência de forma transparente
    }
}
```

---

### Ciclos de Vida das Dependências (Service Lifetimes)
No arquivo `Program.cs`, quando registramos serviços no contêiner de DI do ASP.NET Core, precisamos definir o seu tempo de vida. Existem três opções principais:

| Tempo de Vida | Funcionamento | Cenário Comum |
| :--- | :--- | :--- |
| **Transient** (`AddTransient`) | Uma nova instância é criada **toda vez** que o serviço é solicitado pelo contêiner de DI (mesmo dentro da mesma requisição HTTP). | Serviços leves, sem estado (*stateless*), que executam operações rápidas. |
| **Scoped** (`AddScoped`) | Uma única instância é criada **uma vez por requisição HTTP**. Todos os componentes que solicitarem essa dependência durante aquela requisição compartilharão da mesma instância. | Contextos de banco de dados (`DbContext`), onde todas as operações de uma requisição precisam compartilhar a mesma transação. |
| **Singleton** (`AddSingleton`) | Uma única instância é criada na **primeira vez** que é solicitada (ou na inicialização do app) e é **compartilhada globalmente** por toda a aplicação por tempo indefinido. | Serviços de cache em memória, repositórios de dados estáticos ou conexões de infraestrutura persistentes. |

#### ⚠️ Por que o Contexto do Banco de Dados nunca deve ser um Singleton?
Registrar o contexto do banco de dados (como o `DbContext` do Entity Framework) como **Singleton** é um erro grave de arquitetura por três razões fundamentais:
1. **Problemas de Concorrência (Thread Safety)**: O `DbContext` **não é thread-safe**. Em uma aplicação web, centenas de requisições HTTP rodam paralelamente em threads diferentes. Se todas compartilharem a mesma instância Singleton do `DbContext`, haverá colisões de escrita, corrupção de rastreamento de entidades (*entity tracking state*) e exceções internas graves.
2. **Acúmulo de Memória**: O `DbContext` mantém um cache interno de rastreamento das entidades consultadas. Sendo um Singleton, esse cache crescerá indefinidamente à medida que a aplicação roda, consumindo toda a memória RAM disponível no servidor.
3. **Conexões Bloqueadas**: A conexão ativa com o banco ficaria aberta ininterruptamente, podendo esgotar os limites do servidor de banco de dados e impedir que novos usuários acessem o sistema.

Por padrão, conexões com banco de dados no ASP.NET devem ser registradas como **Scoped**, alinhando seu ciclo de vida com a requisição HTTP e liberando a conexão de forma limpa ao final de cada requisição.

---

## 🪄 2. A Mágica do Banco de Dados: EF Core e ORM

### O que é uma ferramenta ORM e suas vantagens?
Um **ORM (Object-Relational Mapper)** é uma ferramenta de mapeamento objeto-relacional. Ele funciona como uma ponte entre o paradigma de Orientação a Objetos (usado no C#) e o paradigma Relacional (usado no banco de dados SQL).

```mermaid
graph LR
    C[Código C# - Classes] <--> |Mapeamento ORM - EF Core| DB[(Banco de Dados Relacional - Tabelas)]
```

#### Vantagens para o Desenvolvimento:
- **Abstração do SQL**: A equipe não precisa digitar queries manuais como `SELECT * FROM Books` em strings vulneráveis. Em vez disso, consultas são feitas diretamente em C# através de expressões LINQ (`_context.Books.Where(b => b.Year > 2000).ToList()`).
- **Segurança Nativa (Prevenção de SQL Injection)**: O ORM parametriza automaticamente todas as consultas enviadas ao banco, anulando falhas de injeção de código.
- **Portabilidade**: Se o projeto precisar migrar do SQLite para o SQL Server ou PostgreSQL, não é necessário reescrever o código de acesso a dados; apenas a configuração do provedor do banco de dados no `Program.cs` é alterada.

---

### O que significa a abordagem Code-First?
Na abordagem **Code-First (Código Primeiro)**, o desenvolvedor cria o modelo de dados declarando **classes e propriedades comuns em C# (POCOs)**. O banco de dados e suas tabelas são gerados automaticamente a partir dessas definições de código. O fluxo de desenvolvimento flui do código em C# para o SQL, e não o oposto (Database-First).

---

### Como funcionam as Migrations nos bastidores?
As **Migrations** controlam o histórico de evolução do esquema do banco de dados. À medida que adicionamos novas tabelas, alteramos colunas ou inserimos restrições nas nossas classes do C#, criamos novas Migrations para aplicar essas mudanças de forma incremental no banco.

#### Como o EF Core sabe o que é novo e o que já foi criado?
Quando executamos o comando `dotnet ef database update` no terminal, o EF Core executa os seguintes passos nos bastidores:
1. **Tabela de Metadados (`__EFMigrationsHistory`)**: O Entity Framework cria automaticamente uma tabela especial no banco de dados chamada `__EFMigrationsHistory`. Cada linha desta tabela registra o nome exato de cada migration que já foi executada no banco.
2. **Comparação de Histórico**: O EF Core consulta a tabela `__EFMigrationsHistory` e compara as migrations listadas lá com as classes de migração geradas no código do seu projeto.
3. **Identificação e Execução**: 
   - Se uma migration do código **não estiver** registrada na tabela `__EFMigrationsHistory` do banco, o EF Core gera e executa o script SQL equivalente para atualizar o esquema.
   - Após aplicar com sucesso, ele insere uma nova linha na tabela `__EFMigrationsHistory` com o identificador da migração para garantir que ela não seja reexecutada no futuro.

---

## 🗄️ 3. O Limite do nosso SQLite

### Vantagens do SQLite no Desenvolvimento
O **SQLite** é um banco de dados relacional embarcado (não requer um processo servidor rodando em segundo plano). Suas vantagens iniciais são enormes:
- **Zero Configuração**: Não requer instalação de serviços locais pesados (como instâncias do SQL Server ou servidores locais de PostgreSQL).
- **Portabilidade**: Todo o banco de dados reside em um único arquivo `.db`. Fazer backup, compartilhar o banco com outros desenvolvedores ou limpar os dados consiste apenas em copiar ou excluir esse arquivo físico.
- **Leveza**: Consome praticamente zero recursos do computador de desenvolvimento, acelerando o ciclo de testes locais.

---

### O ponto fraco do SQLite: Concorrência de Escrita
Apesar de ser excelente para desenvolvimento ou aplicações de baixo tráfego, o SQLite possui uma limitação severa de concorrência:

> [!WARNING]
> **Bloqueio de Arquivo (Database Locking)**: 
> O SQLite gerencia escritas bloqueando o arquivo de banco de dados por inteiro durante a operação. Quando uma thread/usuário está executando um comando de inserção ou atualização (`INSERT`/`UPDATE`), o arquivo `.db` é trancado. Se outra requisição tentar gravar dados simultaneamente, ela receberá um erro de bloqueio (`SQLite Error 5: database is locked`) ou precisará aguardar em uma fila até a primeira transação encerrar.

Para **leitura**, o SQLite suporta múltiplos acessos paralelos sem problemas. Contudo, em cenários com grande volume de escritas simultâneas, ele torna-se um gargalo de desempenho severo.

---

### Quando migrar para o PostgreSQL ou SQL Server?
A migração deve ser planejada quando o sistema atingir um ou mais dos seguintes marcos:
1. **Necessidade de Concorrência de Escrita**: Quando houver múltiplas gravações simultâneas em frações de segundo (como centenas de usuários comprando ou cadastrando itens ao mesmo tempo).
2. **Necessidade de Alta Disponibilidade**: Bancos de dados como PostgreSQL e SQL Server rodam em servidores dedicados e independentes. Isso permite fazer backups em tempo real sem pausar a aplicação e criar réplicas de leitura.
3. **Volume de Dados Elevado**: Embora o SQLite suporte arquivos teoricamente grandes, a performance de busca e indexação decai em grandes volumes quando comparado a motores de banco de dados robustos.
4. **Recursos Avançados**: Necessidade de procedimentos armazenados (Stored Procedures), triggers complexos, índices avançados ou ferramentas avançadas de análise e auditoria de consultas.
