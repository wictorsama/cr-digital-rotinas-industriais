# Arquitetura

Diagramas no modelo C4: do mais distante (quem usa o sistema) ao mais próximo (o que acontece numa requisição). Os números em amarelo correspondem às observações abaixo de cada figura.

## 1. Contexto

![C4 nível 1: contexto](arquitetura/c4-1-contexto.svg)

1. Os perfis seguem os níveis das reuniões (N1 a N5). Eles descrevem quem se interessa por cada informação: a solução **não tem autenticação nem controle de acesso**.
2. O sistema entregue é de **consulta**. Não há rotas de escrita.
3. O legado fica como referência. A nova API mantém o contrato dele; as diferenças intencionais estão em [DECISOES.md](../DECISOES.md#compatibilidade-com-o-legado).

## 2. Contêineres

![C4 nível 2: contêineres](arquitetura/c4-2-conteineres.svg)

1. A interface consome apenas a API. Em desenvolvimento, o Vite encaminha `/api` e `/health`. O mapa das unidades faz uma requisição por planta, em paralelo.
2. A API escuta somente em `localhost`. O Swagger fica ativo em qualquer ambiente; antes de expor na rede, restrinja o acesso.
3. Esquema e carga são os fornecidos; os índices acrescentados estão em `sql/indices.sql`.
4. O legado só é necessário para a comparação (`scripts/comparar.mjs`).

## 3. Componentes da API

![C4 nível 3: componentes da API](arquitetura/c4-3-componentes.svg)

1. Todo erro sai no mesmo formato, e o detalhe de uma exceção inesperada vai só para o log.
2. As regras de negócio são funções sem banco e sem web, o que permite testá-las isoladamente.
3. A API depende de interfaces. Nos testes de erro, repositórios falsos substituem o banco.
4. SQL escrito à mão, com valores sempre como parâmetros.
5. Por ser o único caminho até o banco, é ele que conta os comandos informados em `consultas_sql`.

## 4. O que acontece numa requisição

![C4 dinâmico: painel de uma planta](arquitetura/c4-4-requisicao.svg)

- Há **uma ida ao banco**, que leva cinco consultas no mesmo comando. Não há consulta dentro de laço.
- As medições de desempenho estão em [DECISOES.md](../DECISOES.md#desempenho).
- Se houver escrita simultânea no futuro, as cinco consultas podem refletir momentos diferentes; uma transação `REPEATABLE READ` resolveria.
