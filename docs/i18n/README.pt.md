<img align="right" src="../../assets/branding/quicktext-256.png" width="64" alt="QuickText">

# QuickText

<em>um gerenciador de snippets e expansor de texto na bandeja do Windows.</em>

[⬇ Baixar a versão mais recente (Releases)](https://github.com/rockbenben/QuickText/releases/latest) · Windows · x64 instalador · x64/ARM64 Portátil

<details>
<summary>Idiomas</summary>

[English](../../README.md) · [简体中文](../../README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · **Português** · [Français](README.fr.md) · [Deutsch](README.de.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Tiếng Việt](README.vi.md) · [ไทย](README.th.md) · [Bahasa Indonesia](README.id.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [العربية](README.ar.md) · [Türkçe](README.tr.md)

</details>

![Abra o painel sobre qualquer janela, digite algumas letras e o trecho aparece no cursor](../images/quicktext-demo.webp)

**Pare de digitar a mesma coisa duas vezes.** O QuickText fica na bandeja do Windows: armazene uma única vez o texto ao qual você recorre repetidamente — e-mails, endereços, assinaturas, modelos, respostas prontas, imagens — e depois, em **qualquer caixa de texto**, digite algumas teclas ou uma abreviação e ele aparece exatamente no cursor. Múltiplas linhas, caracteres especiais e emoji preservados caractere por caractere.

- WPF / .NET 10, executável portátil de arquivo único, **sem conta, offline por padrão** — apenas a verificação de atualizações opcional acessa o GitHub.
- Os dados são **JSON local** na sua própria pasta — coloque-os no Dropbox / OneDrive / num NAS para sincronizar.
- Temas escuro e claro (ou seguir o Windows), **18 idiomas de interface** (com espelhamento da direita para a esquerda para o árabe), configurações aplicadas instantaneamente.

## Veja funcionando em 30 segundos

Em **qualquer lugar onde você possa digitar** — digamos que você precise do seu e-mail numa caixa de chat:

1. **Invoque** — pressione `Ctrl+Shift+8`; o painel aparece sobre a janela ativa. Solte as teclas e pressione o atalho novamente para ocultar o painel.
2. **Busque** — digite algumas letras; as correspondências são destacadas. Ele busca no nome, no pinyin (completo + iniciais), na abreviação e no corpo. Quando apenas o corpo corresponde, a linha do resultado mostra a linha que correspondeu.
3. **Enter** — o e-mail é colado **exatamente onde estava o seu cursor**. Pronto.

- Não digite nada para navegar por categoria, com `Recentes` / `Favoritos` fixados no topo; os que você mais usa **sobem ao topo** automaticamente. Uma categoria vazia mostra a mensagem de estado vazio e o botão «Adicionar um excerto», que coloca o novo excerto nela; as dicas de linha no rodapé somem.
- `↑↓` movem · `←→` trocam de categoria · `Alt+1–9` seleção rápida · duplo clique num trecho para enviá-lo · `Esc` para fechar.
- Pressione `Ctrl+F` para selecionar a consulta e `Alt+↓` para abrir as categorias. A busca se limita à categoria escolhida, mesmo com espaços no nome. Sem resultados, busque os mesmos termos em todas ou pressione `Enter` para criar um trecho na categoria escolhida.
- Ao navegar pelas categorias, pressione `Ctrl+1` para ver os 9 trechos mais usados ou `Ctrl+2` para ver todos os favoritos. Clique na estrela ao lado do trecho ou pressione `Ctrl+D` para adicioná-lo aos favoritos ou removê-lo.
- Os resultados mostram o termo encontrado no texto com seu contexto. Expanda a prévia com `Ctrl+Space`, percorra textos longos com `Page Up` / `Page Down` ou abra a imagem original pela barra de prévia.
- Cada linha indica se o conteúdo será copiado, colado ou colado seguido de Enter. O rodapé mostra a ação selecionada. Sem destino, o QuickText apenas copia. O painel fixado mostra o resultado por instantes.
- Durante a composição do texto, o IME controla a tecla `Enter`. Depois de confirmar o texto, prima `Enter` para enviar o resultado selecionado.

## Download

[↓ QuickText](https://github.com/rockbenben/QuickText/releases/latest) · Windows x64 / ARM64

| Pacote | Ambiente |
| --- | --- |
| `QuickText-<tag>-setup.exe` — Instalador (x64) | incluído |
| `QuickText-<tag>-win-x64.zip` — Portátil | incluído |
| `QuickText-<tag>-win-arm64.zip` — Portátil | incluído |
| `QuickText-<tag>-win-x64-needs-dotnet10.zip` — Compacto | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64) |
| `QuickText-<tag>-win-arm64-needs-dotnet10.zip` — Compacto | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (ARM64) |

As novas instalações são para o usuário atual por padrão. A atualização mantém a instalação para o usuário atual ou para todos os usuários. [Como remover a cópia antiga se as versões 1.5.0 e 1.5.1 estiverem instaladas (em inglês)](../duplicate-install.md#english)

A desinstalação preserva seus dados e remove as entradas de inicialização do QuickText que apontam para esta cópia. Talvez seja preciso remover manualmente as entradas dos perfis de usuários que não estão conectados.

`SHA256SUMS.txt` · `certutil -hashfile <file> SHA256` · `gh attestation verify <file> -R rockbenben/QuickText`

O executável não possui assinatura de código, portanto o Windows SmartScreen avisará na primeira execução: clique em **Mais informações → Executar assim mesmo**.


## Onde você usaria

Onde quer que você **digite a mesma coisa repetidamente no Windows**. Ele fica na bandeja e funciona em todas as caixas de texto (janelas de chat, formulários do navegador, editores, clientes de e-mail — não está preso a um único aplicativo). É um **gerenciador de trechos e expansor de texto em um só**, além de busca por pinyin, modelos com variáveis e imagens.

| Quem                                          | O que armazena                                                                                                                 |
| --------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------ |
| **Suporte / e-commerce**                      | Respostas prontas, respostas padrão, textos promocionais, QR codes ou fotos de produtos                                        |
| **Vendas / negócios**                         | Modelos de e-mail, aberturas, orçamentos, despedidas                                                                           |
| **Desenvolvedores / ops**                     | Comandos, configurações, JSON, código base (`{...}` emitido literalmente, nunca interpretado)                                  |
| **Escritório / preenchimento de formulários** | E-mail, endereço, telefone, números de documentos, modelos de atas de reunião (pedem os dados a você e lembram o último valor) |
| **RH / administrativo / jurídico**            | Avisos de integração, notificações padrão, isenções de responsabilidade — local, offline, adequado para conteúdo sensível      |

> **Antes de guardar algo sensível.** Os trechos são gravados como **JSON em texto simples**, sem criptografia e de propósito: assim você pode ler, comparar e editar o arquivo por conta própria. Para modelos e textos padrão numa máquina que só você usa, tudo bem. Também significa que um número de documento ou uma senha ali dentro pode ser lido por qualquer coisa capaz de ler o arquivo — inclusive outros programas rodando na sua conta e o serviço de sincronização, se a pasta estiver no Dropbox / OneDrive. Para segredos de verdade, use um gerenciador de senhas e deixe o QuickText para o texto que você não se importaria de deixar à vista.

## Três formas de chegar até ele — escolha a que combina

A mesma biblioteca, três formas de recorrer a ela; combine-as livremente:

| Forma                       | Como acionar                                                           | Melhor para                                                 |
| --------------------------- | ---------------------------------------------------------------------- | ----------------------------------------------------------- |
| 🔍 **Busca no painel**      | `Ctrl+Shift+8` → digite → Enter                                        | Muitos trechos, uso ocasional, navegar para escolher        |
| ⌨️ **Abreviação em linha**  | Basta digitar `;sig` e depois Espaço / Tab / Enter                     | Frases fixas de alta frequência, sem precisar do painel     |
| 🧩 **Modelo com variáveis** | Recupere um trecho com `{variables}` por qualquer uma das formas acima | E-mail / formulários: um modelo, algumas palavras alteradas |

- **Imagens também**: adicione da área de transferência ou de arquivo, coladas como imagem ao enviar; imagens podem ter abreviações, então digite a abreviação e receba a imagem (QR codes, assinaturas com logotipo).
- **Saída por trecho**: frases de chat são enviadas automaticamente após colar, trechos de código nunca são — assim não atrapalham.

Todos os detalhes sobre abreviações e variáveis estão em **Em detalhe**, abaixo — as seções **Espaços reservados** e **Abreviações**.

---

**Em detalhe**

## Funciona logo de cara

Dê um duplo clique em **`QuickText.exe`**; ele fica na **bandeja do sistema** (sem botão na barra de tarefas). Na **primeira execução** ele:

- adiciona uma pequena **biblioteca inicial** (duas categorias; textos iniciais em inglês, japonês ou chinês, e os demais idiomas de interface usam inglês) para que você possa experimentar imediatamente;
- exibe um balão com a tecla de invocação — por padrão **`Ctrl+Shift+8`**.

- Os ícones no canto superior direito do painel: **＋ Novo** · **Gerenciador** (abre o editor) · **Configurações** · **📌 Fixar** (mantém o painel aberto após um envio, para disparar vários em sequência). Vá direto ao Gerenciador / Configurações sem voltar à bandeja.
- Pressione `Ctrl+P` para fixar ou desafixar o painel. Com o painel fixado, os resultados permanecem após o uso de um trecho e o texto da busca fica selecionado. Escolha outro resultado ou digite uma nova busca. `F1` mostra ou oculta os atalhos disponíveis.

## Adicione / edite seu texto

Na lixeira, `Ctrl+F` busca por nome, texto, abreviação ou categoria original. Selecione para ver texto ou imagem. Use `Ctrl` ou `Shift` para restaurar vários itens nas categorias originais. O botão de esvaziar fica oculto ao filtrar. `Esc` limpa a busca.

> Substituir ou remover imagens também exige salvar. As imagens antigas são removidas após o salvamento; descartar mantém a original.

![Gerenciador: categorias e trechos à esquerda, editor à direita](../images/quicktext-manager.webp)

> Se o salvamento falhar, o gerenciador mantém o rascunho e permanece no trecho atual. A pesquisa usa o último conteúdo salvo com sucesso. Tente novamente quando o arquivo permitir gravação. Ao desfazer uma exclusão, o trecho é salvo antes de remover a cópia da lixeira. Se falhar, tente Ctrl+Z novamente quando o arquivo permitir gravação.

- **Bandeja → Abrir Gerenciador** — o editor completo: categorias e trechos à esquerda, editor à direita. Adicione/renomeie/exclua categorias (com uma **etiqueta de cor**: 6 cores ou nenhuma), edite trechos (nome, abreviação, corpo, imagem). Arraste para reordenar ou mover entre categorias; `Ctrl+Z` desfaz uma exclusão. Renomear mantém a posição da categoria. Use ↑ / ↓ para reordenar categorias ou trechos individuais. Selecione vários com Ctrl ou Shift e escolha ou crie uma categoria no menu de movimentação.
- **Bandeja → Novo a partir da área de transferência** — cria um novo trecho a partir do conteúdo atual da área de transferência e o abre no Gerenciador para finalizar (pressione **Salvar** para gravá-lo no disco; fechar o Gerenciador pergunta se deseja salvar ou descartar).
- **Criar no painel** — digite o texto na caixa de busca e pressione `Ctrl+N` para salvá-lo como um novo snippet (esse texto vira o corpo; `@categoria …` o arquiva nessa categoria, mesmo que esteja vazia) e ir ao Gerenciador para finalizar (`Ctrl+E` edita o selecionado).

> **Texto longo / código**: o botão `⤢` acima do corpo o abre num editor quase em tela cheia (ou pressione `Ctrl+Shift+Enter` no corpo); `Esc` ou "Pronto" termina a edição; se alterou algo, pergunta primeiro se quer guardar ou descartar. Com "ativar espaços reservados {variable}" marcado, os tokens são **coloridos por tipo** — variáveis em ciano, tokens automáticos como `{date}` em âmbar, `{snippet:x}` em roxo, `{cursor}` em ciano tracejado — enquanto um nome de trecho digitado errado, um formato de data inválido ou uma chave não fechada recebem um **sublinhado ondulado vermelho** que você pode passar o mouse por cima para ver o motivo. Todos eles são colados **literalmente** no envio, algo que antes só se descobria depois de colar a coisa errada. Passar o mouse sobre um token de data também mostra uma prévia do valor resolvido. Para código, deixe a caixa desmarcada: o realce fica totalmente desativado, então um corpo cheio de `{}` permanece discreto, e a barra de status apenas informa quantos tokens serão emitidos como estão. Também incluído: **o Enter preserva a indentação** e **`Tab` recua toda uma seleção com várias linhas**.
>
> Use `Ctrl+Shift+F` no texto do gerenciador ou `Ctrl+F` no editor ampliado. `Enter` e `Shift+Enter` percorrem os resultados. `Esc` fecha primeiro a busca. Com as variáveis ativas, use a barra inferior para inserir marcadores ou ir ao próximo.
>
> Solte uma imagem no editor ou use um arquivo ou a área de transferência para adicionar ou substituir. Clique para ajustar à janela ou ver a 100%. Remover a imagem preserva o texto.
>
> A janela ampliada **sempre mostra números de linha**, e seu rodapé oferece um seletor de **formato de código** — JSON, YAML, XML, HTML, Markdown, SQL, Python, JavaScript/TypeScript, C#, Java, PowerShell, Shell e INI, 13 ao todo — que realça a sintaxe do corpo e é lembrado por trecho. **O texto armazenado permanece simples e o que é colado não muda.** O realce de espaços reservados pinta o fundo enquanto o realce de sintaxe colore os caracteres, então os dois nunca entram em conflito: um corpo JSON com `{variables}` mostra ao mesmo tempo sua estrutura e suas variáveis.

## Espaços reservados (um modelo, muitas situações) · ativados por trecho

O diálogo começa no primeiro campo vazio. `Tab` muda de campo e “Próximo vazio” pula os preenchidos. O último valor tem prioridade. Use a seta ou `Ctrl+D` para restaurar o padrão. As listas aceitam texto livre e os campos podem ficar vazios.

Pressione `Ctrl+K` para buscar uma categoria no gerenciador. `Esc`olha com ↑ / ↓, troque com `Enter` e limpe com `Esc`. A busca mantém o rascunho e a seleção. **Mover para cá** move os trechos selecionados para esse resultado. Use **…** ou o botão direito para mudar nome, cor, ordem ou excluir a categoria.

No gerenciador, pressione `Ctrl+3` para pesquisar em todas as categorias por nome, abreviação, conteúdo ou nome da categoria. Você também pode aplicar filtros avançados. Clique no resultado ou pressione `Enter` para abri-lo na categoria de origem. Os botões da linha permitem favoritar ou mover apenas esse trecho. `Ctrl+3` recupera a última pesquisa.

Em todas as categorias, agrupe os resultados por categoria para seguir a ordem da biblioteca. Selecionar tudo ao lado do título marca apenas os resultados do grupo. Clique na contagem de usos ou na data de modificação para ver primeiro os trechos mais usados ou editados recentemente. Clique novamente para inverter a ordem. Desative o agrupamento para ordenar todos os resultados sem alterar a ordem salva.

Clique no título para recolher ou expandir um grupo ou use o botão superior para todos. Recolher desmarca os resultados do grupo. Selecionar tudo inclui apenas grupos abertos. Pressione `Ctrl+G`, digite parte do nome e escolha com ↑ / ↓. `Enter` abre a categoria no primeiro resultado. `Esc` volta sem alterar a busca ou a ordem.

Clique com o botão direito em um resultado para visualizar, editar, localizar, alternar o favorito ou mover apenas esse trecho, mesmo com vários marcados. O lápis abaixo da estrela abre a edição rápida.

Arraste o título ou o texto para a categoria de destino. Arrastar um resultado marcado move todos os marcados. Caso contrário, move apenas esse resultado. A categoria destacada mostra o total antes e depois. Pressione `Esc` para cancelar.

A barra conta apenas os trechos movidos. Expanda para conferir categorias e posições originais. Use **Desfazer movimentação** ou `Ctrl+Z` nos resultados antes de fechar a barra, mover novamente, excluir, recarregar ou fechar o gerenciador. A nova categoria é mantida.

Pressione `F1` na busca ou nos resultados para ver os atalhos. `Ctrl+Shift+G` alterna o agrupamento, `Ctrl+↑ / ↓` abre o grupo vizinho e `Ctrl+Enter` alterna a marcação. `Ctrl+Shift+A` seleciona os resultados expandidos, `Ctrl+Shift+D` alterna os favoritos e `Ctrl+M` move a seleção. `F6` alterna entre busca e lista. Na lista, `Space` marca, `Ctrl+A` seleciona tudo e `Delete` abre a confirmação de exclusão. Na lista, `Shift+↑ / ↓` amplia ou reduz o intervalo marcado.

Clique no ícone de prévia ou pressione `Ctrl+Space` na busca para ver o texto completo ou a imagem. Use `F2` para editar, `Ctrl+PageUp` / `Ctrl+PageDown` para navegar pelos resultados, `Ctrl+S` para salvar e `Esc` para voltar. Trechos que deixam de corresponder saem dos resultados.

Marque resultados individuais ou selecione todos os resultados atuais. Passe o cursor sobre a contagem para ver as categorias de origem. A barra inferior permite mover a seleção, adicioná-la aos favoritos ou removê-la se todos já forem favoritos. Os resultados ocultos pelo filtro são desmarcados. A movimentação ignora trechos que já estão no destino.

Antes de excluir, confira os nomes e as quantidades por categoria. Desfazer a exclusão devolve todo o lote às categorias e posições originais. Restaurar… mostra apenas esse lote para devolver os trechos selecionados às categorias originais. Os demais ficam na lixeira.

Clique na estrela no gerenciador para alternar favoritos. Use o botão direito para adicionar a seleção ou removê-la dos favoritos se tudo estiver marcado. `Ctrl+1` mostra os nove trechos mais usados e `Ctrl+2` todos os favoritos. Pesquise por categoria, nome, abreviação ou texto e clique no resultado para abrir a categoria. `Esc` limpa a busca e depois volta às categorias.

Abra os filtros avançados com `Ctrl+Shift+L` para combinar tipo, favoritos e uso com a pesquisa. Confira a contagem e pressione `Enter` para ver os resultados ou `Esc` para cancelar. O × remove os filtros e mantém a pesquisa. Categorias, recentes e favoritos têm filtros separados nesta janela. O filtro de inatividade de 30 dias exclui trechos nunca usados.

No gerenciador, **Ordenar** vale para categorias, recentes e favoritos. Escolha usos, último uso ou modificação para ver o valor em cada linha. Reabra o menu para inverter a ordem. Só a visualização desta janela muda. Ainda é possível mover trechos entre categorias. Para ordenar manualmente, volte à ordem padrão e limpe o filtro.

No gerenciador, pressione `Ctrl+N` para criar, `Ctrl+D` para duplicar e `F2` para renomear. A cópia fica logo após o original e mantém o conteúdo e as configurações de saída, sem abreviação. Se o nome já existir, aceite a sugestão ou mantenha seu nome.

Marque vários trechos. Clique na contagem para revisar a seleção e desmarcar itens. Escolha uma categoria de destino ou confira a categoria de origem, a quantidade e os nomes antes de enviar à lixeira. O × da barra mantém selecionado apenas o trecho em edição.

Após a exclusão, confira a categoria e os nomes abaixo do editor. Clique em **Desfazer** ou pressione `Ctrl+Z` fora de um campo de texto para restaurar o último lote inteiro. Para itens mais antigos, abra a lixeira ao lado. Ao fechá-la, o primeiro trecho do último lote restaurado é selecionado.

Arraste a alça de seis pontos para a metade superior ou inferior de uma linha para inserir antes ou depois. A linha e o cabeçalho indicam a posição. Solte uma linha selecionada numa categoria destacada ou num resultado da busca de categorias para mover a seleção na ordem da lista. Limpe o filtro de trechos para reordenar.

No gerenciador, Ctrl+S salva e Ctrl+F seleciona o texto do filtro. O filtro busca apenas na categoria atual. Limpá-lo mantém a seleção múltipla e o rascunho. O aviso de alterações não salvas permanece até salvar ou descartar, mesmo se o salvamento falhar.

O cabeçalho mostra categoria, nome e posição. Use as setas ou `Ctrl+PageUp` e `Ctrl+PageDown` para percorrer os resultados filtrados. Veja os campos alterados ao lado de Salvar. Ao trocar de trecho, salve, descarte as alterações ou cancele.

A lista do gerenciador mostra a primeira linha do texto e, se definida, a abreviatura com o prefixo. Use × para limpar a busca do painel ou o filtro do gerenciador; limpar o filtro mantém o rascunho atual. As listas dividem a altura disponível e os botões de imagem quebram a linha em janelas estreitas.

Limite a busca ao nome, texto ou abreviação. A prévia mostra o trecho encontrado no texto. Você pode selecionar todos os resultados atuais ou manter apenas um. Pressione `Esc` no campo de busca para limpar a consulta.

Os espaços reservados são um **interruptor por trecho**: marque "**Ativar espaços reservados {variable}**" no editor do Gerenciador e os tokens abaixo são resolvidos no envio; **deixado desmarcado (o padrão), o corpo é enviado literalmente** — código, scripts e JSON cheios de `{...}` literais nunca são mal interpretados nem geram perguntas.

> Ao atualizar: os espaços reservados costumavam estar sempre ativos. A primeira execução após a atualização marca automaticamente o interruptor para os **trechos existentes** cujo corpo contém `{...}`, de modo que nada muda de comportamento; desmarque-o no Gerenciador para os que realmente são código.

Quando ativados, estes espaços reservados são resolvidos no envio:

| Espaço reservado               | O que faz                                                                                                                                                                                                                                                                            |
| ------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `{name}` (qualquer rótulo)     | **Pede que você o preencha** antes de colar; **lembra o seu último valor** para que as repetições não perguntem de novo                                                                                                                                                              |
| `{name:John}`                  | Variável com um **valor padrão**, já preenchido na solicitação                                                                                                                                                                                                                       |
| `{env\|dev\|test\|prod}`       | Variável com **opções** — a solicitação mostra um menu suspenso (a primeira opção também serve de padrão; digitar livremente continua permitido)                                                                                                                                     |
| `{clipboard}`                  | Insere o conteúdo atual da área de transferência                                                                                                                                                                                                                                     |
| `{cursor}`                     | Deixa o cursor neste ponto após colar (também suprime o Enter automático)                                                                                                                                                                                                            |
| `{date}` `{time}` `{datetime}` | Insere a data/hora atual; suporta deslocamentos como `{date+7}` (7 dias à frente) e formatos personalizados como `{date=yyyy-MM-dd}` / `{time=HH:mm:ss}`, combináveis com deslocamentos: `{date+7=MM-dd}`. Os apelidos em chinês `{日期}` / `{时间}` / `{日期时间}` também funcionam |
| `{uuid}` `{random}`            | Valores aleatórios: um UUID / 6 dígitos, novos a cada ocorrência                                                                                                                                                                                                                     |
| `{snippet:name}`               | **Insere o corpo de outro trecho** (até 3 níveis de profundidade, sem ciclos) — mantenha assinaturas compartilhadas num só lugar                                                                                                                                                     |

Exemplo: uma assinatura `Best regards,\n{name}` (com espaços reservados ativados) → pede o nome no envio → cola a assinatura finalizada.

## Abreviações (expandem enquanto você digita, sem painel) · opcionais

Dê a um trecho uma **abreviação** para expandi-lo diretamente em qualquer caixa de texto. O **prefixo de acionamento** é definido uma única vez em Configurações (padrão `;`):

1. No Gerenciador, digite apenas a **abreviação em si** — por exemplo `sig` para a sua assinatura. O prefixo é adicionado automaticamente (não o redigite); o campo mostra o prefixo atual `;` na frente. Veja a prévia do prefixo nas configurações. Clique no número de conflitos ao lado do filtro para localizar duplicatas em todas as categorias. Salve após aplicar uma sugestão.
2. Em qualquer caixa de texto digite **`;sig`** (= prefixo + abreviação) e depois **Espaço / Tab / Enter** → ele exclui `;sig` e expande o corpo (um `{placeholder}` pergunta primeiro quando aquele trecho tem espaços reservados ativados).
3. **Digitou errado?** Pressione **Backspace logo em seguida** à expansão para revertê-la de volta para `;sig` (mesma janela, dentro de 5 s).

Detalhes: a correspondência **não diferencia maiúsculas de minúsculas** (`;SIG` dispara com CapsLock ligado); um erro de digitação corrigido com Backspace ainda expande; dois trechos que compartilham uma abreviação recebem um **aviso em linha** no Gerenciador; e o menu da bandeja tem um interruptor de um clique **"Pausar expansão"** (para demonstrações/jogos).

> **Sobre o prefixo:** o prefixo (padrão `;`) impede que a digitação comum / o pinyin acionem por engano uma abreviação sem prefixo. Altere-o em **Configurações → Abreviações → Prefixo de acionamento** (para `,`, `:`, …) ou **deixe-o vazio**. Uma abreviação com prefixo é autodelimitada e dispara mesmo colada ao texto anterior (por exemplo `thx;sig`); sem prefixo, ela só dispara como uma palavra isolada (nunca como o final de uma palavra maior, como `graf`). Você também pode desativar as abreviações por aplicativo (uma lista de bloqueio, por exemplo `cmd.exe; putty.exe`) ou desligá-las por completo.

Com as abreviações ativadas, você pode continuar digitando normalmente caracteres acentuados com teclas mortas, como Š, Č e Ř em tcheco.

## Saída e configurações comuns (Bandeja → Configurações)

A barra lateral mostra as configurações mais usadas de cada categoria. Se a janela estiver baixa, passe o ponteiro sobre a categoria para vê-las. As alterações não salvas são mantidas ao trocar de categoria. A janela pode ser redimensionada; em telas baixas, o conteúdo rola e Salvar continua visível. Use as setas na barra lateral ou Ctrl+Tab para trocar de categoria.

> Copiar apenas para a área de transferência também se aplica às abreviações. Mudar de janela durante a saída cancela as teclas pendentes. A inicialização elevada exige uma conta de administrador. Ao ativar, pode ser necessária aprovação UAC da mesma conta. A tarefa permanece neste computador mesmo no modo portátil.

- **Saída** Escolha colar diretamente (padrão), apenas copiar (cole com `Ctrl+V`) ou colar e pressionar Enter. O Enter global só vale no painel de pesquisa. Quando definido para um trecho no gerenciador, também vale para a abreviação. Um marcador de cursor ativo impede o Enter. Clique único e restauração da área de transferência são independentes.
- **Posição do painel** — seguir a janela ativa (padrão) / seguir o cursor de texto / lembrar a última posição.
- **Método de invocação (escolha um)** — ① **combinação de teclas**: clique na caixa e pressione uma nova (teclas comuns precisam de `Ctrl`/`Alt`/`Shift`/`Win`; as teclas de função **`F1`–`F24` funcionam sozinhas**); ou ② **toque num modificador**: **toque uma ou duas vezes num modificador** (por exemplo `Ctrl` direito, `Shift` direito) para invocar (um modificador sozinho não pode ser uma tecla de atalho normal, então é detectado por toque). Escolher o toque desativa a combinação — os dois são mutuamente exclusivos, então sempre fica claro qual está ativo.
  Clique no campo para gravar e pressione `Esc` para cancelar. Restaure o atalho padrão de abertura ou limpe o de captura rápida. Em caso de conflito, tente outro atalho ou altere a atribuição atual. Salve para aplicar.
- **Tecla de captura** — segunda combinação opcional que **salva silenciosamente a área de transferência como um novo trecho** (retorno por balão, sem janela). No menu da área de notificação, escolhe **Guardar já o texto da área de transferência** para guardar de imediato ou **Novo da área de transferência…** para editar primeiro.
- **Pasta de dados** — aponte-a para um drive de sincronização; **exportar / importar backup** (zip, validado com confirmação de sobrescrita); **backup automático** diário nesta máquina (os 10 mais recentes são mantidos, acesso à pasta com um clique).
- **Idioma** — **18 idiomas**: English · 简体中文 · 繁體中文 · 日本語 · 한국어 · Español · Português · Français · Deutsch · Italiano · Русский · Tiếng Việt · ไทย · Bahasa Indonesia · हिन्दी · বাংলা · العربية (RTL) · Türkçe, trocados instantaneamente. **Iniciar com o Windows** opcional, incluindo **iniciar como administrador ao entrar** (aprovação UAC única ao ativar, sem mais avisos depois).
- **Tema** — escuro (padrão) / claro / seguir o Windows, aplicado na hora, sem reiniciar.
- **Verificar atualizações** — desativado por padrão; quando ativado, conecta-se ao GitHub ao iniciar para procurar e transferir uma versão mais recente para o disco local (não substitui o programa em execução; a única vez que acessa a internet). «Verificar agora» executa sob demanda.

## Referência rápida de teclado

O menu da área de notificação mostra os atalhos configurados. Clica com o botão direito num resultado para copiar, marcar como favorito, editar ou criar um trecho. No gestor, podes duplicar um trecho ou mover ou eliminar uma seleção com o botão direito.

| Ação                                              | Teclas                                                      |
| ------------------------------------------------- | ----------------------------------------------------------- |
| Invocar / fechar o painel                         | `Ctrl+Shift+8` (configurável) / `Esc`                       |
| Selecionar / trocar de categoria / seleção rápida | `↑↓` / `←→` / `Alt+1–9`                                     |
| Enviar                                            | `Enter` ou duplo clique num trecho (clique único opcional)             |
| Favoritar / desfavoritar                          | `Ctrl+D`                                                    |
| Criar / editar no painel                          | `Ctrl+N` / `Ctrl+E`                                         |
| Pré-visualização: expandir / recolher             | `Ctrl+Space` (se houver pré-visualização)                   |
| Desfazer exclusão (Gerenciador)                   | `Ctrl+Z`                                                    |
| Abreviação: acionar / desfazer                    | digite a abrev + Espaço·Tab·Enter / Backspace após expandir |

---

## Recursos num relance

- **Invocação**: tecla de atalho global — uma **combinação de teclas** (as teclas de função funcionam como tecla única) ou **toque simples/duplo num modificador** (por exemplo `Ctrl` direito), **escolha um**; o painel segue a janela ativa / o cursor de texto / a posição lembrada; os botões da linha superior levam a **Novo / Gerenciador / Configurações**; fixe-o para enviar vários em sequência; arraste e redimensione com o tamanho lembrado.
- **Busca**: nome / pinyin / iniciais / abreviação / corpo, com destaque; **empates resolvidos por frequência de uso (frecency)**; `@categoria palavras-chave` limita a busca a uma categoria (apenas `@categoria` navega por ela).
- **Conteúdo**: texto simples (múltiplas linhas, caracteres especiais, emoji sem perdas), espaços reservados (padrões / menus de opções / trechos aninhados / formatos de data personalizados / uuid / random — **ativados por trecho**), **imagens** (da área de transferência ou de arquivo, coladas como imagem ao enviar; **imagens também podem ter abreviações** — digite a abreviação, receba a imagem).
- **Abreviações**: acionadas por terminador, solicitação de variáveis, desfazer com uma tecla, correção de erro de digitação com Backspace, sem diferenciar maiúsculas, preservação de acentos com teclas mortas, o clique quebra o token, aviso de duplicidade, lista de bloqueio por aplicativo, **pausa na bandeja com um clique**.
- **Saída**: colar diretamente / apenas copiar; Enter automático opcional, restaurar a área de transferência, envio com clique único; **substituição de saída por trecho**; tecla de captura (área de transferência → trecho num só toque).
- **Gerenciador**: **editor de corpo espaçoso** (`⤢ Ampliar` abre-o na sua própria janela; as alterações não guardadas são sempre confirmadas: ao fechá-la e ao mudar para outro item), **realce de espaços reservados** (colorido por tipo; referências de trechos inexistentes / formatos de data inválidos / chaves não fechadas recebem um sublinhado ondulado vermelho com o motivo ao passar o mouse; nada é realçado quando os espaços reservados estão desativados — a barra de status avisa isso em vez disso), **compatível com código** (a janela ampliada sempre mostra números de linha e oferece 13 formatos de código para realce de sintaxe; o Enter preserva a indentação, `Tab` recua uma seleção com várias linhas, modo sem quebra de linha), cores de categoria (6 ou nenhuma), reordenar / mover arrastando, **seleção múltipla para mover / excluir em lote** (selecione com Ctrl / Shift e clique com o botão direito), desfazer exclusão, **lixeira (restauração por 30 dias, com prévia do corpo)**, aviso de abreviação duplicada, estatísticas de uso, retorno de salvamento.
- **Dados**: JSON local, recarga a quente (mescla automaticamente edições/sincronizações externas), aviso de conflito de sincronização, exportar / importar backup, **backup automático diário (10 mantidos)**, iniciar com o Windows (opcionalmente como administrador).
- **Localização**: **18 idiomas de interface** (chinês simplificado / tradicional, English, 日本語, 한국어, Español, Français, Deutsch, Русский, العربية …) com **espelhamento da direita para a esquerda para o árabe**, trocados ao vivo em Configurações. Temas escuro e claro (ou seguir o Windows), também na hora.
- **Robustez**: instância única (uma segunda execução invoca o painel de busca em vez de instalar hooks em duplicidade); a CI executa testes mais uma verificação de fumaça de janela a cada push e publica um instalador x64 e quatro ZIPs portáteis (x64/ARM64, com ou sem o runtime) nas tags `v*`.

## Dados e sincronização

Em Configurações → Dados escolha o backup pela data e tamanho. Para migrar, exporte o ZIP fora da biblioteca, salve a nova pasta e importe. Confira conteúdo e destino antes de sobrescrever.

> Um índice ilegível impede gravações. A importação valida categorias e imagens; uma exportação que falhar mantém o backup anterior. Se a troca de pasta falhar, o caminho anterior é mantido.

Pasta de dados (padrão `Documents\QuickText`, alterável em Configurações, pode apontar para um drive de sincronização):

```text
<data folder>/
  ├─ index.json        # category order + each category's file name and color
  ├─ <category>.json   # the snippets in that category (Snippet[])
  ├─ trash.json        # soft-deleted snippets (auto-purged after 30 days)
  └─ images/           # image files for image snippets
```

- `Snippet`: `{ Id, Name, Abbr, Body, UseVariables, OutputMode, ImagePath, CodeFormat?, UpdatedAt }` (`IsImage` é derivado de `ImagePath` e também é gravado; as chaves são lidas sem diferenciar maiúsculas de minúsculas).
- **Gravações atômicas** (`*.tmp` → `File.Replace`) para que uma sincronização nunca leia um arquivo escrito pela metade; recarga a quente com `FileSystemWatcher` (coalescida), com uma proteção contra a própria gravação.
- O estado local da máquina permanece **fora da pasta de sincronização**: configurações em `%APPDATA%\QuickText\settings.json`, contagens de uso / favoritos em `%APPDATA%\QuickText\usage.stats` (mudam a cada envio e entrariam em conflito entre máquinas), backups automáticos diários em `%APPDATA%\QuickText\backups\`.
- **Guardar os dados junto à aplicação** — **Configurações → Guardar os dados junto à aplicação** — ele deixa um marcador `QuickText.portable` ao lado de `QuickText.exe` e **passa a valer na próxima reinicialização** (a primeira execução portátil leva junto suas configurações e uso, então você não precisa reconfigurar). As configurações, o uso, os backups e a biblioteca padrão passam a ficar em `<exe folder>\Data\`. A edição instalada usa a entrada Run do usuário atual e o ZIP portátil usa um atalho na pasta Inicializar. A inicialização como administrador usa uma tarefa local de logon da mesma conta. Após mover o aplicativo, repare a inicialização nas configurações.

## Marca

Os recursos ficam em `assets/branding/`: `quicktext-mark.svg` (principal), `quicktext-mark-mono.svg` (monocromático), `quicktext.ico` (16–256, ícone do app / bandeja), `quicktext-256.png`, `quicktext-social.png` (1200×630 og:image), `quicktext-social-2x.png` (2400×1260 @2x), `brand.html` (folha de marca). O símbolo é um **cursor I-beam de texto** sobre um ladrilho de menta ao lado de um bloco âmbar de texto recém-inserido — "text▮", ou seja, colocar o seu texto no cursor. Paleta "terminal dusk": menta (o realce do app `#3DC2A0`) + âmbar `#F2B457` sobre uma tinta com viés petróleo; uma tipografia sans para o logotipo combinada com a mono Cascadia Code.

## Arquitetura

Núcleo puro (sem Win32, testável em unidade) mantido separado do Win32/UI.

| Projeto                      | Conteúdo                                                                                                                                                                                                                 |
| ---------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `src/QuickText.Core`         | `Models`, `Persistence` (`Store`, `UsageStore`, `JsonConfig`), `Search` (`SearchIndex`), `Abbr` (`AbbrMatcher`), `Snippets` (`Placeholders`), `Pinyin`, `Settings`, `Localization` (.resx, 18 idiomas)                   |
| `src/QuickText.App`          | UI em WPF (`SearchPanel` / `ManagerWindow` / `SettingsWindow` / `AppDialog` / `VariablesDialog`), `Ui/Theme.xaml` (tema escuro), `Interop` (`GlobalHotkey`, `KeyboardHook`, `PasteEngine`, `Autostart`, `NativeMethods`) |
| `tests/QuickText.Core.Tests` | Testes de unidade do núcleo (xUnit)                                                                                                                                                                                      |

**`tests/QuickText.App.Tests`** — Testes Windows/WPF isolados para salvar, restaurar, trocar bibliotecas, layout, tradução de teclado e interação com o sistema.

## Compilar e executar

```bash
dotnet build QuickText.sln -c Debug
dotnet test --project tests/QuickText.Core.Tests -c Release
dotnet test --project tests/QuickText.App.Tests -c Release
dotnet run  --project src/QuickText.App        # or run QuickText.exe under bin
```

Publique uma build portátil de arquivo único (win-x64 / win-arm64):

```bash
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64-needs-dotnet10
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64-needs-dotnet10
```

Requer o SDK do .NET 10. Apenas Windows (tecla de atalho global / hook de teclado / área de transferência do Win32).

## Sobre o Plano 365 Open Source

Projeto **#023** do [Plano 365 Open Source](https://github.com/rockbenben/365opensource) — uma pessoa + IA, mais de 300 projetos open-source em um ano.

[Envie sua ideia →](https://365.aishort.top/) · [Discord](https://discord.gg/PZTQfJ4GjX) · [Telegram](https://t.me/aishort_top)
