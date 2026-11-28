# Evydência PDV Live
Companion Windows local-first para seleção de fotografias. Estado: dashboard local + watcher + DWM experimental, NÃO homologado.
## Começar no Windows
Instale Git e SDK .NET 10 x64 oficial, após verificar suporte ao Windows instalado. Clone este repositório, abra sua raiz no Antigravity e selecione pdv-engineer (ou use o agente padrão com AGENTS.md).
Execute em PowerShell:
```powershell
.\tools\diagnose.ps1
.\tools\validate.ps1
dotnet run --project src/PdvLive.App
```
O painel acompanha JPEGs da pasta de trabalho por eventos e reconciliação, permite selecionar um pacote, preencher valores em reais, simular pagamento misto e espelhar explicitamente uma janela provável de Fotos via DWM experimental. Clique em Buscar e escolha a janela, depois retorne o foco ao visualizador. Não garante suporte a todo viewer ou detecção de frame congelado. Não modifica arquivos nem CRM. Nenhum valor é uma autorização de cobrança.
## Documentação
- [Auditoria UX e performance](docs/AUDIT-UX-PERFORMANCE.md)
- [Plano](PLANS.md)
- [Arquitetura](docs/ARCHITECTURE.md)
- [Contrato comercial](docs/FINANCE.md)
- [Integração](docs/MCP.md)
- [Homologação](docs/QA.md)
- [Antigravity](docs/ANTIGRAVITY.md)
