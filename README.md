<p align="center"><img src="icon.png" width="128" alt="CorrenteRapida"></p>

# CorrenteRapida

Mod de cliente (BepInEx) para o servidor **Sangria Falls** de V Rising. Adiciona uma barra com as seis **Correntes** do Draekhar ao lado do botão "Trocar de Corrente": **um clique troca de elemento, sem abrir a janela.**

<p align="center"><img src="docs/lendaria.gif" alt="As seis Correntes no nível Lendário"></p>

## Novidades da 2.8.1

- **Desempenho**: a detecção de abates lê os inimigos próximos de uma vez só, e o anel de progresso das joias só é redesenhado quando muda.

## Novidades da 2.8.0

- **Sangue, Corrompida e Gelo redesenhados**: eclipse de sangue com morcegos, planeta infestado em erupção e cristal de gelo com satélites.
- **Engrenagem ao lado da barra**: troca o tamanho das joias, a disposição (fila ou grade 3×2) e a animação de abate do Sangue (eclipse total, chuva em gotas ou em filetes) e da Corrompida (micélio ou impacto).
- **Cache**: as artes mais pesadas são geradas uma vez, em segundo plano, e ficam salvas em `BepInEx/cache/CorrenteRapida`. A primeira abertura depois de atualizar demora um pouco mais para mostrar a barra.
- **Correções**: o Caos voltou a ser animado e perdeu o quadrado em volta, as joias ficaram do mesmo tamanho, a grade não cobre mais o HUD e trocar o tamanho não deixa mais uma cópia parada atrás da joia.
- **Desempenho**: menos trabalho por quadro e quase nada rodando quando você está com outra classe.

## Novidades da 2.7.0

- **Troca sem abrir a janela**: a barra usa o comando do próprio servidor (`.classe corrente ...`), enviado sem aparecer no chat. O servidor continua validando classe, recarga e bloqueios.

## Novidades da 2.6.0

- **Joias em 3D**: as seis Correntes foram refeitas do zero, com joias lapidadas, encaixes esculpidos na pedra e um efeito Lendário permanente em cada uma.
- **Animação de abate**: o sangue ou a energia do inimigo que você abateu vai até a joia ativa, com uma animação diferente em cada elemento.
- **V Blood**: o abate de um V Blood absorve três vezes mais e termina numa explosão na joia.

## Recursos

- **Troca com um clique** (botão esquerdo ou direito).
- **Sem abrir a janela**: a troca é feita pelo comando do próprio servidor (`.classe corrente ...`), enviado sem aparecer no chat. O servidor continua validando classe, recarga e bloqueios.
- **Detecta trocas manuais** feitas pela janela original.
- **Lembra a Corrente ativa** entre as sessões.
- **Prévia do Lendário**: segure **Alt** com o mouse sobre uma bola para vê-la no nível máximo, com uma legenda do tempo de uso.
- **Joias em 3D**: cada Corrente tem uma joia lapidada e renderizada em 3D, animada com ritmo próprio, assentada num encaixe esculpido na pedra. Quando ativa, a joia se solta do encaixe, solta um estouro do elemento e surge a aura.
- **Animação de abate**: quando você abate um inimigo que acertou, o sangue ou a energia dele voa até a joia ativa e é absorvido, de um jeito diferente em cada elemento. Abates de **V Blood** absorvem três vezes mais e terminam numa explosão na joia.
- **Leve**: cada joia é desenhada a partir de um único atlas, num Canvas próprio, com limite de quadros (a ativa a 40 fps, as encaixadas a 15 fps).
- **Espaço automático**: a barra abre o espaço necessário para a aura de uma joia nunca ficar em cima da vizinha.

| Corrente | Joia | Ritmo e aura | Lendária | Abate |
|---|---|---|---|---|
| Glacial | cristal octaédrico de gelo girando, com um cristal menor dentro, fraturas acesas, geada e arestas de prisma | gaiola de luz girando ao contrário, anel de poeira de gelo e três satélites em órbita | quatro satélites | estilhaçar: o cristal se parte em oito pedaços que se afastam girando, voltam e se encaixam num pulso |
| Caos | singularidade: buraco negro com disco de energia roxa girando e fiapos em espiral | o disco gira e ferve; faíscas e fendas no espaço | buraco negro com disco de acreção sempre ativo | espaguetificação: a essência vira uma fita roxa que espirala e some no buraco; uma onda de lente se fecha nele |
| Tempestade | globo de plasma com tentáculos de energia e um pulsar no centro (núcleo, disco e dois jatos) | anel elétrico, raios escapando, descargas | estrelas binárias orbitando, soltando raios no anel | um feixe de energia despenca acelerando no pulsar; clarão e ondas de choque |
| Corrompida | planeta infestado: crosta escura tomada por micélio verde, com regiões roxas em erupção (placas erguidas vazando líquido lilás) | névoa de esporos, esporos verdes subindo e respingos lilás | mais esporos e erupções | micélio: filamentos verdes agarram a essência e a puxam para o planeta, que pisca verde (ou impacto: um meteoro lilás ergue placas e espalha uma onda verde) |
| Luminosa | buraco branco: centro ofuscante expelindo luz, disco em espiral para fora, erupções e faíscas | halo, raios de luz, brilhos | coroa, mandala de diamantes e esferas de luz | o alvo implode num ponto que cai como estrela cadente no buraco branco, que devolve um clarão em anéis |
| Sanguínea | eclipse de sangue: lua escura com coroa vermelha em raios e anel de diamante; encaixada, vira lua cheia vermelha | halo vermelho pulsando com o coração e cinco morcegos voando em volta | estrelas em volta | eclipse total: a gota some atrás da lua e a coroa explode (ou chuva de sangue: gotas grandes ou filetes caindo na coroa) |

<p align="center"><img src="docs/abates.gif" alt="Animações de abate das seis Correntes"></p>

### Animação de abate

No Sangue e na Corrompida dá para escolher a animação pela engrenagem ao lado da barra (ou por `AbateSangue` e `AbateCorrompida` no config).

Conta como seu o inimigo que você acertou e que morre até 12 s depois (40 s para V Blood), mesmo que o último golpe seja de um pet ou de outro jogador. Precisa haver uma Corrente ativa: a energia vai para a joia dela. Para desligar, use `AnimacaoAbate = false`.

## Evolução por tempo de uso

Cada Corrente evolui conforme o tempo que você passa com ela ativa (pausa após 5 min sem mexer o mouse/teclado):

| Nível | Tempo | Visual |
|---|---|---|
| Bruta | 0 h | joia lapidada no encaixe da pedra |
| Lapidada | 1 h | lapidação fina, mais brilho |
| Brônzea | 2 h | aro de bronze |
| Prateada | 3 h | aro de prata |
| Dourada | 4 h | aro de ouro com gemas |
| Lustrosa | 5 h | aura mais intensa, mais partículas |
| Radiante | 20 h | luz interna pulsando e fragmentos orbitando |
| Lendária | 50 h | efeito lendário permanente do elemento (veja a tabela acima) |

<p align="center"><img src="docs/niveis.png" alt="Os oito níveis de cada Corrente"></p>

Um anel fino em volta de cada bola mostra o progresso até o próximo nível. O tempo fica salvo só no seu PC, em `BepInEx/config/CorrenteRapida_tempo.txt`.

## Instalação

1. Tenha o **BepInEx 6 (IL2CPP)** e o **ScarletInterface** (já vêm com o launcher do Sangria Falls).
2. Baixe o `CorrenteRapida.dll` na página de [Releases](../../releases) e coloque em `BepInEx/plugins`.
3. Entre no servidor e abra a janela "Trocar de Corrente" uma vez pelo botão normal: o mod aprende onde ele fica e a barra aparece.

## Atualização automática

O mod consulta a última Release deste repositório ao abrir o jogo. Em `[Atualizacao] Modo`:

- **Automatico** (padrão a partir da 2.5.2): baixa a DLL nova, confere o SHA-256 publicado na Release e a instala; ela passa a valer na próxima vez que o jogo abrir.
- **Avisar**: mostra um aviso embaixo da barra quando há versão nova; clicando no aviso, ela é baixada e instalada.
- **Desligado**: não consulta nada.

O mod só baixa deste repositório, e tudo o que faz fica registrado no `LogOutput.log`.

## Configuração

Arquivo `BepInEx/config/sangria.correnterapida.cfg` (criado na primeira execução). Destaques:

| Opção | Padrão | O que faz |
|---|---|---|
| `Modo` (Atualizacao) | `Automatico` | `Automatico`, `Avisar` ou `Desligado` |
| `IntervaloMinimo` | `1.2` | segundos mínimos entre duas trocas |
| `BotaoDireito` | `true` | permite trocar com o botão direito |
| `DeslocamentoX` / `DeslocamentoY` | `8` / `42` | posição da barra em relação ao botão original |
| `TamanhoBotao` | `44` | tamanho de cada bola |
| `EspacoAutomatico` | `true` | abre espaço para as auras não se sobreporem (`false` usa só o `Espacamento`) |
| `QuadrosJoiaAtiva` / `QuadrosJoiasEncaixadas` | `40` / `15` | limite de quadros das animações (`0` = sem limite) |
| `ForcarNivel` | `-1` | `0`–`7` força um nível para ver o visual (`-1` = tempo real) |
| `HorasNiveis` | `1,2,3,4,5,20,50` | horas para cada um dos 7 níveis |
| `MostrarProgresso` | `true` | anel de progresso em volta das bolas |
| `AnimacaoAbate` | `true` | animação de abate (sangue/energia do alvo indo para a joia) |
| `Disposicao` | `Linha` | `Linha` (as seis numa fila) ou `Grade` (três em cima, três embaixo); também pela engrenagem |
| `AbateSangue` | `EclipseTotal` | `EclipseTotal`, `ChuvaGotas` ou `ChuvaFluxo` |
| `AbateCorrompida` | `Micelio` | `Micelio` ou `Impacto` |

## Compilando

```bash
dotnet build -c Release
```

Por padrão as referências vêm do NuGet (`BepInEx.Unity.IL2CPP`, `VRising.Unhollowed.Client`). Para compilar contra as DLLs do seu próprio jogo, crie `libs/core` (cópia de `BepInEx/core`) e `libs/interop` (cópia de `BepInEx/interop`). A pasta `libs/` nunca deve ir para o repositório.

Toda a arte é gerada por código: `src/GemArt.cs` (camadas e animações) e `src/Gem3D.cs` (renderizador 3D em software das joias, metais e pedras). O projeto em `tools/preview` roda o mesmo código fora do jogo para gerar as prévias.

## Licença

[MIT](LICENSE). Mod feito por jogador, sem vínculo oficial com a Stunlock Studios ou com a equipe do Sangria Falls.
