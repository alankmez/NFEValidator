# NFE Validator

Um sistema de validação de Notas Fiscais Eletrônicas (NFE) desenvolvido em .NET que processa lotes de documentos NFE, valida suas informações e gera relatórios de conformidade.

## 📋Contexto

O NFE Validator é uma aplicação que automatiza o processo de validação de Notas Fiscais Eletrônicas. O sistema:

- Monitora uma pasta de entrada para arquivos JSON contendo lotes de documentos NFE
- Valida cada documento quanto à conformidade das informações obrigatórias
- Gera relatórios detalhados com o status de validação de cada documento
- Mantém logs detalhados do processo

### Regras de Validação

O sistema valida os seguintes campos:

| Campo | Validação |
|-------|-----------|
| `tipo` | Deve ser "NFE" |
| `numero` | Não pode ser vazio |
| `serie` | Não pode ser vazia |
| `valor` | Deve ser maior que zero |
| `cnpjEmitente` | Deve ter 14 dígitos numéricos |
| `cnpjDestinatario` | Se informado, deve ter 14 dígitos numéricos |
| `dataEmissao` | Deve ser uma data válida |

E a seguinte regra de negócio:

| Regra | Descrição |
|-------|-----------|
| Duplicidade | Documentos com mesmo `tipo`+`cnpj`+`serie`+`numero` são marcados como duplicados |


## 🚀 Stack Tecnológica

- **.NET 10.0** - Framework principal
- **C# 14** com nullable reference types habilitado

### Bibliotecas Utilizadas

#### Aplicação
| Biblioteca | Versão | Descrição |
|-----------|---------|-----------|
| FluentValidation | 12.1.1 | Validação fluente de objetos |
| Serilog | 4.3.1 | Logging estruturado |

#### Testes
| Biblioteca | Versão | Descrição |
|-----------|---------|-----------|
| xUnit | 2.9.3 | Framework de testes |
| coverlet.collector | 10.0.0 | Cobertura de código |
| FluentAssertions | 8.9.0 | Assertions fluentes |
| Moq | 4.20.72 | Mocking de dependências |
| AutoFixture | 4.18.1 | Geração automática de dados de teste |
| NetArchTest.Rules | 1.3.2 | Testes de arquitetura |

## ✅ Pré-requisitos

### Ferramentas
- .NET 10.0 SDK instalado
- Visual Studio 2026 ou VS Code

### Estrutura de Pastas do Worker

- `input/` - Pasta para arquivos JSON de entrada com lotes NFE
- `output/` - Relatórios de validação gerados
- `logs/` - Arquivos de log do sistema

**Configuração:** Os caminhos das pastas de entrada e saída podem ser configurados no arquivo `appsettings.json`:

```json
{
  "FilesPaths": {
    "Input": "input",
    "Output": "output"
  }
}
```

### Formato dos Arquivos

#### Arquivo de Entrada

Coloque arquivos JSON na pasta `input/` com o seguinte formato:

**Exemplo:** `input/lote-001.json`
```json
{
  "loteId": "LOTE-001",
  "documentos": [
    {
      "id": "DOC-001",
      "tipo": "NFE",
      "numero": "12345",
      "serie": "1",
      "valor": 1500.50,
      "cnpjEmitente": "12345678000195",
      "cnpjDestinatario": "98765432000110",
      "dataEmissao": "2026-04-10"
    },
    {
      "id": "DOC-002",
      "tipo": "NFE",
      "numero": "",
      "serie": "1",
      "valor": -10,
      "cnpjEmitente": "111",
      "cnpjDestinatario": "222",
      "dataEmissao": "2026-04-10"
    }
  ]
}
```

#### Arquivo de Saída

O sistema gera relatórios na pasta `output/` com o resultado da validação:

**Exemplo:** `output/lote-001.json`
```json
{
  "loteId": "LOTE-001",
  "totalDocumentos": 2,
  "validos": 1,
  "invalidos": 1,
  "documentos": [
    {
      "id": "DOC-001",
      "status": "VALIDO",
      "erros": []
    },
    {
      "id": "DOC-002",
      "status": "INVALIDO",
      "erros": [
        "numero nao informado",
        "valor deve ser maior que zero",
        "cnpjEmitente invalido",
        "cnpjDestinatario invalido"
      ]
    }
  ]
}
```

## 🏃‍♂️ Como Executar o Projeto

### Executando o Worker Service

**Restaure as dependências:**
   ```bash
   dotnet restore
   ```

**Execute o projeto:**
   ```bash
   cd src/NFEValidator.Worker
   dotnet run
   ```

### Executando os Testes

#### Todos os Testes
```bash
dotnet test
```

**Testes Unitários:**
```bash
dotnet test tests/NFEValidator.UnitTests/
```

**Testes de Integração:**
```bash
dotnet test tests/NFEValidator.IntegrationTests/
```

**Testes de Arquitetura:**
```bash
dotnet test tests/NFEValidator.ArchitectureTests/
```

#### Coverage de Testes
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## 🏗️ Arquitetura

O projeto segue os princípios da **Clean Architecture** com separação clara de responsabilidades em 4 camadas:

### Estrutura de Projetos

```
src/
├── NFEValidator.Domain/          # Camada de Domínio
├── NFEValidator.Application/     # Camada de Aplicação  
├── NFEValidator.Infrastructure/  # Camada de Infraestrutura
└── NFEValidator.Worker/          # Camada de Apresentação
```

### NFEValidator.Domain
**Responsabilidade:** Entidades de negócio e regras de domínio

- **Entidades:**
  - `Document`: Representa um documento NFE com propriedades (Id, Tipo, Numero, Serie, Valor, CnpjEmitente, CnpjDestinatario, DataEmissao)
  - `Batch`: Agrupa documentos em lotes para processamento (LoteId, Documentos)
- **Características:**
  - Sem dependências externas (núcleo isolado)
  - Classes com propriedades `init`-only (imutabilidade)
  - Representa o modelo de negócio puro

### NFEValidator.Application  
**Responsabilidade:** Casos de uso e lógica de aplicação

- **Abstrações (Interfaces):**
  - `ICommandHandler<TCommand>`: Padrão para handlers de comandos
  - `ICommand`: Marcador para comandos
  - `IBatchProcessor`: Interface para processamento de lotes
  - `IFileReaderAdapter`: Leitura de arquivos
  - `IFileWriterAdapter`: Escrita de arquivos
- **Caso de Uso - ProcessBatch:**
  - `ProcessBatchCommand`: Comando com caminhos de input/output
  - `ProcessBatchCommandHandler`: Orquestra leitura → validação → escrita
  - `BatchProcessor`: Processa lote, valida documentos e detecta duplicados
- **Validação:**
  - `DocumentValidator`: Implementa validações com FluentValidation
- **DTOs:**
  - `BatchDto`: Resultado do processamento (LoteId, TotalDocumentos, Validos, Invalidos, Documentos)
  - `DocumentDto`: Status individual (Id, Status, Erros)
- **DependencyInjection:**
  - Registro de serviços da camada de aplicação (handlers, processors, validators)
- **Características:**
  - Não depende de Infrastructure ou Worker
  - Define contratos para camadas externas
  - Contém regras de negócio da aplicação

### NFEValidator.Infrastructure
**Responsabilidade:** Implementações concretas de IO e persistência

- **FileSystem:**
  - `FileReaderAdapter`: Lê arquivos JSON e deserializa lotes
  - `FileWriterAdapter`: Serializa e escreve resultados em JSON
  - **DTOs internos:** Estruturas específicas para JSON (diferentes dos DTOs de Application)
  - **Mappers:**
    - `LoteMapper`: Mapeia entre DTOs de infraestrutura e entidades de Domain
    - `DocumentoMapper`: Mapeia documentos entre camadas
- **DependencyInjection:**
  - Registro de adapters e serviços de infraestrutura
- **Características:**
  - Implementa interfaces definidas na Application
  - Isolamento de detalhes técnicos (serialização, filesystem)
  - DTOs internos para evitar vazamento de estrutura de dados

### NFEValidator.Worker
**Responsabilidade:** Ponto de entrada e configuração da aplicação

- **Worker Service:**
  - `Worker`: Serviço em background que monitora pasta de entrada
  - Processa arquivos `.json` automaticamente
- **Configuração:**
  - `Program.cs`: Configuração de hosting, Serilog e injeção de dependências
  - `PathOptions`: Bind de configurações do `appsettings.json`
- **DependencyInjection:**
  - Registro de serviços do Worker
- **Características:**
  - Camada mais externa (orquestração)
  - Configuração centralizada de logging (Serilog)
  - Hospedagem como Worker Service (.NET Generic Host)

### Fluxo de Dados

```mermaid
graph LR
    A[Arquivo JSON] --> B[Worker Service]
    B --> C[ProcessBatchHandler]
    C --> D[FileReader]
    C --> E[BatchProcessor]
    C --> F[FileWriter]
    D --> G[Entidades Domain]
    E --> H[Validação]
    F --> I[Arquivo Resultado]
```

### Princípios Arquiteturais

- **Inversão de Dependência:** Camadas internas não conhecem externas
- **Separação de Responsabilidades:** Cada camada tem responsabilidade única  
- **Testabilidade:** Abstrações permitem mock e testes isolados
- **SOLID:** Aplicação dos princípios SOLID
- **Clean Code:** Código limpo, expressivo e bem estruturado

Os testes arquiteturais garantem que essas regras sejam respeitadas, verificando que:
- Domain não depende de Application, Infrastructure ou Worker
- Application não depende de Infrastructure ou Worker  
- A arquitetura permanece íntegra durante a evolução do código