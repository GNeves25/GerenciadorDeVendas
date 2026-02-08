# Gerenciador de Vendas - Sistema Corporativo de Gestão

Este repositório contém o código-fonte de uma solução robusta para **Gerenciamento de Vendas**, projetada seguindo as melhores práticas de Engenharia de Software. O sistema é composto por uma **API RESTful** escalável no Backend e uma **Single Page Application (SPA)** moderna e responsiva no Frontend.

A arquitetura foi desenhada focando em manutenibilidade, escalabilidade e performance, utilizando padrões de projeto consagrados e tecnologias de ponta.

---

## 🏗 Arquitetura e Tecnologias

A solução adota uma arquitetura em camadas (Layered Architecture) para promover a separação de responsabilidades (SoC) e facilitar testes automatizados.

### 🔧 Backend (.NET Core 5.0+)
![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=c-sharp&logoColor=white)
![.Net](https://img.shields.io/badge/.NET_5-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)

O núcleo da aplicação foi desenvolvido em **C#** utilizando o framework **.NET Core**, garantindo alta performance e cross-platform.
- **ORM (Object-Relational Mapping)**: Utilização do **NHibernate** para persistência de dados eficiente e mapeamento objeto-relacional agnóstico ao banco de dados.
- **Validação**: Implementação de regras de negócios complexas e validação de input via **FluentValidation**, garantindo a integridade dos dados antes da persistência.
- **Design Patterns**: Aplicação de padrões como **Repository Pattern** para abstração de acesso a dados e **Dependency Injection (DI)** para desacoplamento de componentes.
- **Testabilidade**: Cobertura de testes unitários com **NUnit**, assegurando a qualidade e estabilidade do código.
- **Banco de Dados**: Modelagem relacional em **SQL Server**.

### 💻 Frontend (Angular 12)
![Angular](https://img.shields.io/badge/angular-%23DD0031.svg?style=for-the-badge&logo=angular&logoColor=white)
![TypeScript](https://img.shields.io/badge/typescript-%23007ACC.svg?style=for-the-badge&logo=typescript&logoColor=white)
![Angular Material](https://img.shields.io/badge/Angular_Material-3f51b5?style=for-the-badge&logo=angular&logoColor=white)
![Chart.js](https://img.shields.io/badge/Chart.js-FF6384?style=for-the-badge&logo=chartdotjs&logoColor=white)

A interface do usuário foi construída com **Angular**, proporcionando uma experiência rica e interativa (SPA).
- **Componentização**: Estrutura modular baseada em componentes reutilizáveis.
- **UI/UX**: Design System implementado com **Angular Material**, oferecendo componentes acessíveis e esteticamente agradáveis, com layout responsivo (Flexbox/Grid).
- **Gestão de Estado**: Utilização de **Observables (RxJS)** para gestão reativa de eventos e comunicação assíncrona com a API.
- **Relatórios**: Geração de relatórios dinâmicos no _client-side_ com **jsPDF** e exportação de dados em formatos estruturados (**XML**, CSV).
- **Dashboard**: Visualização de dados analíticos com **Chart.js**.

---

## ✨ Funcionalidades Principais

### 📊 Dashboard Analítico
Visão gerencial consolidada com KPIs e gráficos de tendências de vendas, permitindo tomada de decisão baseada em dados.
![Dashboard](assets/home_dashboard.png)

### 📦 Gestão de Catálogo (Produtos e Categorias)
CRUD completo (Create, Read, Update, Delete) otimizado.
- **Paginação Server-side/Client-side**: Desempenho otimizado para grandes volumes de dados.
- **Feedback Visual**: Snackbars para notificações de sucesso/erro e diálogos de confirmação para ações destrutivas.
![Produtos](assets/products_list.png)
![Categorias](assets/categories_list.png)

### 📑 Módulo de Relatórios e Exportação
Funcionalidade avançada para extração de dados do sistema.
- **Formatos Suportados**: PDF (layout customizado) e XML (estruturado para integração).
![Relatórios](assets/reports_view.png)

---

## � Guia de Execução (Getting Started)

### Pré-requisitos
Certifique-se de ter o ambiente configurado com:
- **Node.js** (v14+) e **NPM**
- **.NET SDK** (5.0 ou superior)
- **SQL Server** (LocalDB ou instância dedicada)

### Passos para Execução

#### 1. Backend (API)
```bash
# Navegue até o diretório da API
cd BackEnd/ProjetoGerenciadorDeVendas.Api

# Restaure as dependências e execute
dotnet restore
dotnet run
```
_A API estará disponível em `https://localhost:5001`. O Swagger UI pode ser acessado para documentação dos endpoints._

#### 2. Frontend (Aplicação Web)
```bash
# Navegue até o diretório do Frontend
cd FrontEnd

# Instale as dependências do projeto
npm install

# Inicie o servidor de desenvolvimento
npm start
```
_A aplicação será aberta automaticamente em `http://localhost:4200/`._

---

## 🤝 Contribuição
Este projeto segue padrões rigorosos de **Clean Code** e **SOLID**. Pull Requests são bem-vindos, desde que incluam testes unitários para novas funcionalidades.

---
**Desenvolvido por Guilherme Neves** | *Software Engineer*

<br>

---

<br>

# Sales Manager - Corporate Management System

This repository contains the source code for a robust **Sales Management** solution, designed following Software Engineering best practices. The system consists of a scalable **RESTful API** in the Backend and a modern, responsive **Single Page Application (SPA)** in the Frontend.

The architecture was designed focusing on maintainability, scalability, and performance, using established design patterns and cutting-edge technologies.

---

## 🏗 Architecture and Technologies

The solution adopts a Layered Architecture to promote Separation of Concerns (SoC) and facilitate automated testing.

### 🔧 Backend (.NET Core 5.0+)
![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=c-sharp&logoColor=white)
![.Net](https://img.shields.io/badge/.NET_5-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)

The application core was developed in **C#** using the **.NET Core** framework, ensuring high performance and cross-platform compatibility.
- **ORM (Object-Relational Mapping)**: Uses **NHibernate** for efficient data persistence and database-agnostic object-relational mapping.
- **Validation**: Implementation of complex business rules and input validation via **FluentValidation**, ensuring data integrity before persistence.
- **Design Patterns**: Application of patterns such as **Repository Pattern** for data access abstraction and **Dependency Injection (DI)** for component decoupling.
- **Testability**: Unit test coverage with **NUnit**, ensuring code quality and stability.
- **Database**: Relational modeling in **SQL Server**.

### 💻 Frontend (Angular 12)
![Angular](https://img.shields.io/badge/angular-%23DD0031.svg?style=for-the-badge&logo=angular&logoColor=white)
![TypeScript](https://img.shields.io/badge/typescript-%23007ACC.svg?style=for-the-badge&logo=typescript&logoColor=white)
![Angular Material](https://img.shields.io/badge/Angular_Material-3f51b5?style=for-the-badge&logo=angular&logoColor=white)
![Chart.js](https://img.shields.io/badge/Chart.js-FF6384?style=for-the-badge&logo=chartdotjs&logoColor=white)

The user interface was built with **Angular**, providing a rich and interactive experience (SPA).
- **Componentization**: Modular structure based on reusable components.
- **UI/UX**: Design System implemented with **Angular Material**, offering accessible and aesthetically pleasing components with responsive layout (Flexbox/Grid).
- **State Management**: Use of **Observables (RxJS)** for reactive event management and asynchronous communication with the API.
- **Reports**: Dynamic client-side report generation with **jsPDF** and data export in structured formats (**XML**, CSV).
- **Dashboard**: Analytical data visualization with **Chart.js**.

---

## ✨ Main Features

### 📊 Analytical Dashboard
Consolidated managerial view with KPIs and sales trend charts, enabling data-driven decision making.
![Dashboard](assets/home_dashboard.png)

### 📦 Catalog Management (Products and Categories)
Optimized full CRUD (Create, Read, Update, Delete).
- **Server-side/Client-side Pagination**: Optimized performance for large data volumes.
- **Visual Feedback**: Snackbars for success/error notifications and confirmation dialogs for destructive actions.
![Products](assets/products_list.png)
![Categories](assets/categories_list.png)

### 📑 Reports and Export Module
Advanced functionality for system data extraction.
- **Supported Formats**: PDF (custom layout) and XML (structured for integration).
![Reports](assets/reports_view.png)

---

## 🚀 Execution Guide (Getting Started)

### Prerequisites
Ensure your environment is configured with:
- **Node.js** (v14+) and **NPM**
- **.NET SDK** (5.0 or higher)
- **SQL Server** (LocalDB or dedicated instance)

### Steps to Run

#### 1. Backend (API)
```bash
# Navigate to the API directory
cd BackEnd/ProjetoGerenciadorDeVendas.Api

# Restore dependencies and run
dotnet restore
dotnet run
```
_The API will be available at `https://localhost:5001`. Swagger UI can be accessed for endpoint documentation._

#### 2. Frontend (Web Application)
```bash
# Navigate to the Frontend directory
cd FrontEnd

# Install project dependencies
npm install

# Start the development server
npm start
```
_The application will automatically open at `http://localhost:4200/`._

---

## 🤝 Contribution
This project follows strict **Clean Code** and **SOLID** standards. Pull Requests are welcome, provided they include unit tests for new features.

---
**Developed by Guilherme Neves** | *Software Engineer*
