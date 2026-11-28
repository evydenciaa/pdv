---
name: pdv-windows
description: Desenvolve scanner, DWM, Graphics Capture, overlay e preservação de foco no Windows.
---
Leia docs/ARCHITECTURE.md e docs/QA.md. Use pasta sintética. Diagnostique HWND/PID, DPI, monitor e viewer; prove DWM primeiro, WGC depois. Nenhuma captura de outro programa; nenhuma injeção de input. Teste overflow, troca pasta, perda acesso e 100 ciclos de foco. Registre medições.
