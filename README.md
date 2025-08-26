# QueryRunner

**QueryRunner** é uma aplicação desenvolvida em **.NET** para execução de consultas SQL em múltiplos bancos de dados de forma simultânea e eficiente. O projeto permite cadastrar conexões com bancos de dados, salvar queries e executá-las em várias conexões ao mesmo tempo, retornando os resultados de forma separada por banco.

Atualmente, o sistema suporta **PostgreSQL** e **SQL Server**.

O sistema utiliza **RabbitMQ** para processamento assíncrono e envio dos resultados das execuções por e-mail, garantindo maior agilidade e escalabilidade no processamento.

---

## Funcionalidades Implementadas

- **Login com autenticação** (usuário acessa apenas seus próprios dados — conexões e queries).
- **Cadastro de conexões com bancos de dados** (PostgreSQL e SQL Server).
- **Criação e salvamento de queries personalizadas.**
- **Execução de uma query salva em múltiplas conexões simultaneamente.**
- **Processamento assíncrono utilizando RabbitMQ.**
- **Envio de e-mail automático com o status da execução** (atualmente para o e-mail do usuário logado).
- **Geração de arquivos CSV com os resultados das consultas** (armazenados localmente, por enquanto).
- **Histórico de execuções, incluindo data, query executada, conexões utilizadas, sucesso ou erro.**
- **Controle de acesso às queries e conexões vinculado ao usuário logado.**


---

## Estrutura Geral do Projeto

- **Autenticação de Usuário:** Controle de acesso individualizado.
- **Gerenciamento de Conexões:** Cadastro e armazenamento seguro de strings de conexão.
- **Gerenciamento de Queries:** Criação, edição e exclusão de consultas SQL.
- **Execução Simultânea:** Execução de uma mesma query em N conexões diferentes, de forma paralela.
- **Persistência de Resultados:** Salvamento dos resultados em arquivos CSV (localmente).
- **Mensageria:** Uso do RabbitMQ para envio assíncrono do status de execução por e-mail.
- **Histórico de Execuções:** Consulta detalhada de execuções anteriores, com status de sucesso ou erro por conexão.
