# SisPadoca 🥖

Sistema desktop de cadastro de clientes de uma padaria, em **C# + Windows Forms**, com arquitetura **MVC** e banco **SQLite**.

## Como rodar
1. Instale o [.NET 10 SDK](https://dotnet.microsoft.com/download).
2. Na pasta do projeto, rode:
   ```
   dotnet run --project SisPadoca
   ```
   Ou abra `SisPadoca.slnx` no Visual Studio e aperte F5.

O banco (`sispadoca.db`) é criado sozinho na primeira vez. Não precisa instalar MySQL nem configurar senha.

## Como usar (CRUD)
Menu **Cadastros > Clientes**:
- **Incluir:** preencha os campos e clique em **Salvar**.
- **Consultar:** clique em **Listar**. Digite um nome para filtrar.
- **Alterar:** na lista, dê duplo clique no cliente, mude os dados e clique em **Editar**.
- **Excluir:** na lista, dê duplo clique no cliente e clique em **Excluir**.

## Estrutura MVC
- `Model/`: `Cliente` (dados), `ClienteDAO` (SQL) e `Conexao` (banco).
- `Controller/`: `ClienteController` (validações e regras).
- `View/`: as telas (formulários).

## Melhorias feitas
- Troquei o MySQL pelo SQLite: o programa roda em qualquer PC sem instalar servidor e sem senha no código.
- **Alterar** passou a funcionar. Antes o SQL estava quebrado e o botão chamava o Salvar.
- **Consultar** com busca por nome enquanto digita e total de clientes no título.
- Duplo clique na lista carrega o cliente para editar ou excluir.
- Validações: CPF com 11 dígitos, CEP com 8, e-mail com @ e data de nascimento que não pode estar no futuro. O CPF repetido também é bloqueado.
- Sem internet, a lista de estados (UFs) continua funcionando.
- Removi o código morto e os arquivos de build (`bin/`, `obj/`, `.vs/`) do repositório.

## Toque criativo 🎂
Ao abrir o sistema, ele mostra os clientes que **fazem aniversário hoje** e sugere oferecer um bolo da casa.
