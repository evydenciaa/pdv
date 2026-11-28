# Plano incremental
Estado inicial: fonte criada, compilação e QA Windows pendentes.
| ID | Entrega | Gate |
|---|---|---|
| 001 | Bootstrap e agente | Revisar estrutura |
| 002 | Diagnóstico Windows/EDUP | build, GPU, DPI, viewer identificados |
| 003 | DWM/WGC PoC | 100 ciclos foco intacto, fullscreen/zoom/delete |
| 004 | Scanner robusto | exclusão/restauração/overflow/desconexão |
| 005 | Financeiro | testes centavos, cotas e preço validado |
| 006 | OAuth MCP | autorização individual read-only |
| 007 | Sessão | revision monotônica, cancelamento, recuperação |
| 008 | UX | painel passivo, overlay sem foco, atalhos |
| 009 | Pedido | busca e confirmação vínculo pasta/pedido |
| 010 | Conferência | snapshot recente, relatório local, sem baixa |
| 011 | Mobile | HTTPS, pareamento, SignalR, reconexão |
| 012 | Preview | WGC sob demanda, latest frame only |
| 013 | Distribuição | QA físico, instalador, rollback |
| 014 | MCP compacto opcional | autorização separada, sem Laravel deploy |
Próxima ação: executar diagnose e validate no Windows; corrigir falhas reais; então PoC de captura e watcher. Não pular gates. Não depender de CRM para testar.
