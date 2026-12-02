# Gelo de Feira

Uma feira de pescado em 3D para estudantes do ensino médio. Você controla a feirante em um cais de madeira. Durante 90 segundos, lanchas trazem fregueses que desembarcam, entram na fila e pedem sardinha, tainha ou robalo. A feira já está em movimento quando o primeiro barco chega. Quinze moradores e feirantes ocupam o cais. Cinco deles circulam com as compras e as cargas. Os passageiros das lanchas fazem os pedidos. Atenda pelo menos seis e continue pontuando até o fechamento.

Projeto de Sistemas Multimídia da Universidade de Pernambuco. Letícia Fontenelle, Carlson Verçosa e Vitor Roberto. ODS 7. A meta 7.2 orienta a escolha da fonte de energia. A comparação entre os ciclos permite discutir a eficiência energética da meta 7.3.

![Desembarque dos primeiros clientes no cais](docs/capturas/barco.png)

## Jogar

Baixe [a versão 4.0 para Mac com Apple Silicon](https://github.com/letfontenelle/sistemas-multimidia-upe/releases/download/v4.0.0/Gelo-de-Feira-4-macOS.zip), extraia o ZIP e abra **Gelo de Feira**. O aplicativo roda localmente. O pacote acadêmico tem assinatura local e não foi notarizado pela Apple.

1. Na abertura, **Como jogar** explica as estações, os controles e a conservação. Em **Jogar**, escolha **Treino** para experimentar com prazos dobrados ou **Desafio** para disputar o recorde.
2. Na **máquina**, inicie um lote de dois blocos. Use **Tab** para consultar a energia e escolher o ciclo do próximo lote. Quando o gelo estiver pronto, retire um bloco da **térmica**.
3. Na **peixaria**, escolha a espécie que o primeiro freguês pediu. Use as teclas **1, 2 ou 3** ou clique no nome do peixe. Com gelo na mão, a caixa já sai refrigerada.
4. Se buscar o peixe de mãos vazias, começa a contagem de frescor. Leve-o à térmica enquanto há estoque para ganhar um bônus na entrega. No Desafio, a sardinha dura 14 segundos (+10 pontos), a tainha dura 10 (+25) e o robalo, 6 (+45). No Treino, esses tempos dobram. Um peixe estragado vai para o **descarte** antes de buscar outro.
5. Sirva a caixa refrigerada ao primeiro cliente no **balcão**. Se errar a espécie, volte à peixaria e troque o peixe na mesma caixa. Ao andar pelo cais, contorne as redes, as caixas, os barris e o carrinho. Clicar na placa de uma estação traça o caminho até ela.

| Ação | Controle |
|---|---|
| Caminhar | WASD ou setas |
| Usar a estação próxima | E ou espaço |
| Ir até uma estação e executar a ação | Clique em sua placa |
| Dar um pique | Shift enquanto caminha |
| Abrir ou fechar o painel de energia | Tab ou botão Energia |
| Pausar e continuar | Esc |
| Ligar ou desligar o áudio | M |
| Abrir a feira ou jogar novamente após o fechamento | Enter |

## As três fases da feira

| Tempo decorrido | Ritmo | Passageiros por viagem | Prazo individual | Pedidos |
|---|---|---:|---:|---|
| 0–30 s | Abertura | 2 | 28 s | Sardinha e tainha |
| 30–60 s | Movimento | 2 | 23 s | Sardinha, tainha e robalo |
| 60–90 s | Hora do rush | 3 | 18 s | As três espécies |

As oito viagens saem aos 0, 16, 30, 41, 52, 62, 70 e 78 segundos. Cada passageiro chega com um pedido próprio. O prazo começa quando ele alcança a fila. Quem expira sai, e os demais avançam. O painel mostra o primeiro e o próximo pedido. A tabela traz os prazos do Desafio. No Treino, cada passageiro espera o dobro. O expediente sempre termina aos 90 segundos.

## O sol e os pedidos

O ciclo **Rápido** faz dois blocos em 3 segundos e exige duas unidades de energia. O **Eco** produz os mesmos blocos em 6 segundos com uma unidade. A geração local pode fornecer até duas unidades por lote na abertura, uma no período central e zero no fim do dia. A rede cobre a diferença a R$ 2 por unidade na simulação. A térmica guarda até quatro blocos.

O painel registra o horário, o ciclo, a origem da energia e o custo de cada lote. A referência para a economia em reais é produzir os mesmos lotes sempre no ciclo Rápido, comprando tudo da rede. O consumo evitado mede quantas unidades o Eco poupou para produzir a mesma quantidade de gelo. O relógio fica parado enquanto o painel está aberto.

**Experimento para a turma.** Faça um lote Eco e um Rápido na abertura. Os quatro blocos exigem três unidades solares e custam R$ 0 da rede. Repita esses ciclos no último terço do dia. Para os mesmos quatro blocos, as três unidades vêm da rede e custam R$ 6. Discuta como a térmica permite usar o gelo horas depois da geração solar no cenário representado.

As entregas dão pontos de atendimento, gorjeta pela paciência restante e bônus por entregas consecutivas. Um cliente que vai embora interrompe a sequência. Para ganhar três estrelas, entregue pelo menos nove caixas e use no painel local metade ou mais da energia consumida. O recorde do Desafio fica salvo no Mac.

## Abrir no Unity

Adicione a pasta clonada ao Unity Hub e abra com Unity **6000.6.4f1**. Abra **Assets/Scenes/Feira.unity** e pressione Play. A cena contém o cais, as cinco estações, os personagens, os barcos e a iluminação. Os materiais ficam em **Assets/Art**. O menu **Feira** oferece testes de regras e compilação do aplicativo macOS. O comando de recriar cenário substitui a cena pelas posições e materiais definidos em PierArt.cs.

**PierMap.cs** calcula os percursos ao redor dos obstáculos, e **MarketLife.cs** anima quem trabalha ou passeia no cais. **HarborSchedule.cs** programa viagens, pedidos e prazos. **HarborCrowd.cs** anima passageiros, atracação e fila. **MarketDay.cs** mantém relógios, energia, produção e pedidos. **FeiraGame.cs** controla movimento, interação, áudio e placar. **FeiraBuild.cs** configura a compilação e executa testes de regras. **FeiraReplay.cs** realiza um teste de integração opcional. Inicie o executável com `-feira-autoteste CAMINHO_DA_PASTA` para reproduzir os atendimentos, verificar pausa, reinício e expiração e salvar as capturas nessa pasta. O teste não registra recordes.

## Evidências da versão 4.0

[Assista à primeira chegada da lancha (8 s)](https://github.com/letfontenelle/sistemas-multimidia-upe/releases/download/v4.0.0/Chegada-ao-cais.mp4).

O teste na versão arm64 extraída do ZIP conferiu a pausa, o reinício e a expiração da fila. A primeira tentativa levou robalo para quem pediu sardinha. O balcão recusou a caixa, preservou o pedido e aceitou a entrega depois da troca. A partida atravessou as três fases e serviu as três espécies. Os resultados do executável constam no relatório.

- [Fila após o desembarque](docs/capturas/fila.png)
- [Prazo do robalo fora do gelo](docs/capturas/sem-gelo.png)
- [Painel de energia no fechamento](docs/capturas/painel-energia.png)
- [Instruções na abertura](docs/capturas/como-jogar.png)
- [Escolha do peixe na peixaria](docs/capturas/especies.png)
- [Atendimento na hora do rush](docs/capturas/rush.png)
- [Fechamento da partida de teste](docs/capturas/resultado.png)

## Material da apresentação

- [Relatório completo em PDF](docs/Relatorio-Gelo-de-Feira.pdf)
- [Slides em PDF](docs/Slides-Gelo-de-Feira.pdf)
- [Roteiro de fala por slide, para imprimir (PDF)](docs/Roteiro-de-Fala-Gelo-de-Feira.pdf) e [versão editável (Markdown)](docs/Roteiro-de-Fala-Gelo-de-Feira.md)
- [Jogo para Mac com Apple Silicon (ZIP)](docs/entrega/Gelo-de-Feira-4-macOS.zip) e [vídeo da chegada ao cais (MP4)](docs/entrega/Chegada-ao-cais.mp4)
- [ONU Brasil — ODS 7](https://brasil.un.org/pt-br/sdgs/7)
- [EPE — Anuário Estatístico de Energia Elétrica 2026](https://dashboard.epe.gov.br/apps/anuario-livro/livro/pt/destaques.html)

### Roteiro de 12 minutos

| Tempo | Slides | Ação da equipe |
|---|---|---|
| 0:00–3:00 | 1–4 | Apresentar os indicadores do ODS 7, a feira de pescado, o público do ensino médio e o exemplo dos quatro blocos. |
| 3:00–4:00 | 5 | Explicar por que escolhemos o Unity 3D e o C#. |
| 4:00–5:30 | 6–7 | Mostrar o percurso entre as estações e o que muda no abastecimento e na fila em cada fase. |
| 5:30–9:00 | 8 | Com o jogo já aberto no Mac, convidar alguém da turma, ouvir sua previsão, iniciar o Desafio e jogar os 90 segundos. No fechamento, comparar entregas, energia do painel e gasto na rede com a previsão. |
| 9:00–10:00 | 9 | Comparar o resultado ao vivo com os números da partida de teste, identificada no slide. |
| 10:00–12:00 | 10–12 | Carlson apresenta os trabalhos futuros. Letícia conclui com a aplicação em sala e a contribuição para a meta 7.2. Aos 11:45, Vitor mostra as fontes e os materiais e encerra. |

O slide 12 reúne as referências, o relatório, o jogo e o repositório. Antes da apresentação, extraia o ZIP no Mac e deixe o aplicativo na tela inicial. Um representante da equipe entrega o PDF dos slides e o link do projeto pelo Classroom.

## Créditos

Modelagem da feira a partir de primitivas 3D do Unity. Áudio sintetizado em C#. As capturas da documentação foram produzidas no jogo. A fonte Geist, da Vercel, é distribuída sob a SIL Open Font License em Assets/Resources/Geist-LICENSE.txt. A edição 1.0, com a simulação 2D, encontra-se no histórico de releases.
