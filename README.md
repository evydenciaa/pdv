# Evydência PDV Live
Companion Windows local-first para seleção de fotografias. Estado: bootstrap, NÃO homologado.
## Começar no Windows
Instale Git e SDK .NET 10 x64 oficial, após verificar suporte ao Windows instalado. Clone este repositório, abra sua raiz no Antigravity e selecione pdv-engineer (ou use o agente padrão com AGENTS.md).
Execute em PowerShell:
```powershell
.\tools\diagnose.ps1
.\tools\validate.ps1
dotnet run --project src/PdvLive.App
```
O protótipo conta JPEGs da pasta escolhida e simula valores com dados manuais. Não modifica arquivos nem CRM. Nenhum valor é uma autorização de cobrança.
## Documentação
- [Plano](PLANS.md)
- [Arquitetura](docs/ARCHITECTURE.md)
- [Contrato comercial](docs/FINANCE.md)
- [Integração](docs/MCP.md)
- [Homologação](docs/QA.md)
- [Antigravity](docs/ANTIGRAVITY.md)
