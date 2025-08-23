# Books Scraper .NET — Desafio UneCont

Aplicação **C# (.NET 8)** que faz **scraping** do site público [books.toscrape.com](https://books.toscrape.com/), aplica **filtros configuráveis** (preço e número de estrelas), **exporta** os resultados para **JSON e XML** e **envia** os dados filtrados via **POST** para um endpoint REST simulado (ex.: [https://httpbin.org/post](https://httpbin.org/post)).  
Inclui **tratamento de erros** e **logging** mínimos.

---

## ✨ Objetivos atendidos

- Scraping de **3 categorias** (à escolha) com paginação automática.
- Para cada livro, extrai:
  - **Título**
  - **Preço**
  - **Número de estrelas** (rating **1–5**)
  - **Categoria**
  - **URL da página do livro**
- **Filtros configuráveis** (preço mínimo/máximo e rating exato 1–5), via:
  - `appsettings.json`
  - Variáveis de ambiente
  - Parâmetros de linha de comando
- **Normalização** (tipos adequados: `decimal`, `int`, etc.)
- **Exportação**: `books.json` (indentado) e `books.xml`
- **Integração REST**: envio via **POST** e exibição de **status/resumo** no console
