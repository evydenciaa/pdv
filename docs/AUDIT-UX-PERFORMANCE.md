# Auditoria incremental — UX, pasta e captura
Base auditada: acb81667cb749b849dfe3bb81f64e3d86461a1da. Revisão de fonte, sem executar Windows.
## Evidências externas
- OnTopReplica README (blob 5b6b30ab5e1679e917ed0bf1f7d163ebe6efeece): DWM thumbnails, click-through/forwarding. Usar somente miniatura, nunca encaminhar input. https://github.com/LorenzCK/OnTopReplica
- PowerToys CropAndLock (doc blob 434f0ff24c66a946bc8d6bf027bdb832c2a4abf8): ThumbnailCropAndLockWindow separado de Reparent; limitações UWP/fullscreen no reparent. https://github.com/microsoft/PowerToys/blob/main/doc/devdocs/modules/cropandlock.md
- Microsoft WPF ScreenCapture (README blob 5c35707cade3a027a99119c962bef018d1c77c69): picker e WGC por HWND, janela minimizada não capturada. WGC pendente. https://github.com/microsoft/Windows.UI.Composition-Win32-Samples/tree/master/dotnet/WPF/ScreenCapture
- RustDesk video_qos.rs (blob 96ffa6315d20fc37b15f4299e42ad06b3f644a4e): FPS e bitrate adaptativos. Referência conceitual futura, sem cópia de código AGPL. https://github.com/rustdesk/rustdesk/blob/master/src/server/video_qos.rs
- FileSystemWatcher.Error: overflow/perda de monitoramento. https://learn.microsoft.com/dotnet/api/system.io.filesystemwatcher.error
## Mudanças
Painel em duas colunas, contagem e redução líquida, presets, campos em reais, parcela exata e Pix misto. Preço/saldo sem default. Sem autorização automática de parcelamento. Estado stale oculta orçamento e encerra prévia. Troca/encerramento limpa dados financeiros. Monitor por sessão: um worker, sinal limitado, debounce fixo 120ms, scan periódico 3s, recuperação de watcher, sem leitura de pixels. Timer UI lê snapshot imutável a cada 100ms, só recalcula quando muda. Se scan travar, após 7s bloqueia valores; não mata thread de I/O. Evitar criar novas sessões enquanto leitura aposentada não conclui.
DWM experimental: seleção explícita de janela provável de Fotos, thumbnail local no painel, proporção preservada, valida HWND/PID/visibilidade e libera handle ao encerrar. Não garante detecção de frame congelado ou troca de conteúdo dentro da mesma janela. Operador deve interromper captura antes de abrir conteúdo diferente. Sem WGC, overlay, PWA ou controle de foco nesta etapa.
## Gates pendentes
Build .NET 10 e smoke, DPI 100/125/150%, EDUP, Fotos Store e clássico, minimização, troca de foto/pasta, foco real, erros de watcher, sessão encerrada, restauração. Testar com cópias sintéticas; registrar tempos P95 e CPU. Não confundir fonte publicada com homologação.
