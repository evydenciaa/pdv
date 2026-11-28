---
name: pdv-mcp
description: Integra pedidos pelo MCP ou API existente com autenticação própria e somente leitura.
---
Leia docs/MCP.md. Valide schema, transporte e autorização antes de rede real. Use fixtures sintéticas; nunca tokens no Git. Normalize saldo, cota, provenance e stale. Não chamar pagamentos, WhatsApp ou ferramentas de escrita. Teste cancelamento, timeout e respostas incompletas.
