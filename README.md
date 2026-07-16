# ServiceControl *(Nome Provisório)*

> Sistema de gestão empresarial (ERP) moderno para pequenas e médias empresas, desenvolvido em ASP.NET Core com foco em arquitetura limpa, domínio rico e evolução contínua.

> **⚠️ O nome "ServiceControl" é provisório e será alterado antes da primeira versão pública.**

---

## 📖 Sobre o projeto

O ServiceControl nasceu inicialmente como um projeto de estudos, mas evoluiu para o desenvolvimento de um produto real.

O objetivo é criar um ERP SaaS voltado para pequenas e médias empresas, priorizando simplicidade, performance e facilidade de uso.

O primeiro cenário de utilização será uma loja de roupas, permitindo validar o produto em um ambiente real antes da expansão para outros segmentos.

---

## 🎯 Objetivos

- Construir um ERP moderno utilizando ASP.NET Core.
- Aplicar boas práticas de arquitetura de software.
- Evoluir continuamente conforme novos conhecimentos são adquiridos.
- Manter o projeto simples, evitando complexidade desnecessária.
- Desenvolver um produto preparado para crescimento futuro.

---

## 🏗 Arquitetura

O projeto utiliza uma arquitetura baseada em **Monólito Modular**, separando responsabilidades por módulos de negócio.

```
src/

ServiceControl.Web

Modules/

    Products/
        Application/
        Domain/
        Infrastructure/

    Customers/
        Application/
        Domain/
        Infrastructure/

    Inventory/
        Application/
        Domain/
        Infrastructure/

Shared/
```

Cada módulo é independente e contém suas próprias camadas de:

- Application
- Domain
- Infrastructure

A camada **Web (MVC)** atua apenas como apresentação, mantendo as regras de negócio isoladas no domínio.

---

## 🛠 Tecnologias

- ASP.NET Core
- ASP.NET Core MVC
- Entity Framework Core
- PostgreSQL
- FluentValidation
- AutoMapper *(quando necessário)*
- Docker *(planejado)*
- xUnit *(planejado)*

---

## 📚 Princípios adotados

- Domain-Driven Design (DDD)
- SOLID
- Clean Code
- Separation of Concerns
- Modular Monolith
- Result Pattern
- Value Objects
- Rich Domain Model

---

## 🚀 Roadmap Inicial

### MVP

- [ ] Autenticação
- [ ] Cadastro de Produtos
- [ ] Cadastro de Clientes
- [ ] Controle de Estoque
- [ ] Vendas
- [ ] Caixa
- [ ] Financeiro

---

## 🎓 Objetivo de aprendizado

Este projeto também faz parte da minha evolução profissional em desenvolvimento .NET.

Durante o desenvolvimento serão aplicados conhecimentos adquiridos através de estudos contínuos sobre:

- ASP.NET Core
- Arquitetura de Software
- DDD
- Clean Code
- Testes Automatizados
- Design Patterns

A arquitetura será aprimorada continuamente sem perder o foco principal: entregar valor ao usuário.

---

## 💡 Filosofia do projeto

Alguns princípios guiam todas as decisões de desenvolvimento:

- Resolver problemas reais antes de adicionar novas tecnologias.
- Implementar apenas o necessário para o estágio atual do produto.
- Priorizar legibilidade e manutenção do código.
- Evoluir a arquitetura conforme a necessidade do negócio.

---

## 📈 Status

🚧 Em desenvolvimento

Primeira etapa:
Estruturação da solução e definição da arquitetura inicial.

---

## 📄 Licença

Este projeto está licenciado sob a licença MIT.