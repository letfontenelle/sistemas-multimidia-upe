# Gelo de Feira

Uma feira de pescado em 3D para estudantes do ensino médio. Você controla a feirante em um cais de madeira. Durante 90 segundos, lanchas trazem fregueses que desembarcam, entram na fila e pedem sardinha, tainha ou robalo. Atenda pelo menos seis e continue pontuando até o fechamento.

Projeto de Sistemas Multimídia da Universidade de Pernambuco. Letícia Fontenelle, Carlson Verçosa e Vitor Roberto. ODS 7, meta 7.2.

![Desembarque dos primeiros clientes no cais](docs/capturas/barco.png)

## Jogar

Baixe [a versão 3.0 para Mac com Apple Silicon](https://github.com/letfontenelle/sistemas-multimidia-upe/releases/download/v3.0.0/Gelo-de-Feira-Porto-macOS.zip), extraia o ZIP e abra **Gelo de Feira**. O aplicativo roda localmente. O pacote acadêmico tem assinatura local e não foi notarizado pela Apple.

1. Abra a feira. Vá à **máquina** e inicie um lote de dois blocos de gelo.
2. Assim que o lote ficar pronto, pegue um bloco na **térmica**.
3. Na **peixaria**, escolha a espécie do primeiro pedido com as teclas **1, 2 ou 3**, ou clique no nome do peixe.
4. Entregue a caixa ao primeiro freguês no **balcão**. Se errar a espécie, volte à peixaria e troque o peixe na mesma caixa. Você pode iniciar outro lote enquanto tem uma entrega em andamento.

| Ação | Controle |
|---|---|
| Caminhar | WASD ou setas |
| Usar a estação próxima | E ou espaço |
| Ir até uma estação e executar a ação | Clique em sua placa |
| Dar um pique | Shift enquanto caminha |
| Pausar e continuar | Esc |
| Ligar ou desligar o áudio | M |
| Abrir a feira ou jogar novamente após o fechamento | Enter |

## As três fases da feira

| Tempo decorrido | Ritmo | Passageiros por viagem | Prazo individual | Pedidos |
|---|---|---:|---:|---|
| 0–30 s | Abertura | 2 | 28 s | Sardinha e tainha |
| 30–60 s | Movimento | 2 | 23 s | Sardinha, tainha e robalo |
| 60–90 s | Hora do rush | 3 | 18 s | As três espécies |

As oito viagens saem aos 0, 16, 30, 41, 52, 62, 70 e 78 segundos. Cada passageiro chega com um pedido próprio. O prazo começa quando ele alcança a fila. Quem expira sai, e os demais avançam. O painel mostra o primeiro e o próximo pedido. Os prazos acompanham a fase de cada embarcação. O expediente sempre termina aos 90 segundos.

## O sol e os pedidos

Nos primeiros 30 segundos, o painel fornece as duas unidades de um lote. Nos 30 segundos seguintes, fornece uma. Nos últimos 30 segundos, toda a energia de um novo lote vem da rede. Cada unidade comprada custa R$ 2 na simulação. O preço é definido quando o lote começa. O indicador do painel mede apenas a produção solar no local.

As entregas dão pontos de atendimento, gorjeta pela paciência restante e bônus por entregas consecutivas. Um cliente que vai embora interrompe a sequência. Para ganhar três estrelas, entregue pelo menos nove caixas e use no painel local metade ou mais da energia consumida. O recorde das partidas normais fica salvo no Mac.

## Abrir no Unity

Adicione a pasta clonada ao Unity Hub e abra com Unity **6000.6.4f1**. Abra **Assets/Scenes/Feira.unity** e pressione Play. A cena contém o cais, as quatro bancadas, os personagens, os barcos e a iluminação. Os materiais ficam em **Assets/Art**. O menu **Feira** oferece testes de regras e compilação do aplicativo macOS. O comando de recriar cenário substitui a cena pelas posições e materiais definidos em PierArt.cs.

**HarborSchedule.cs** programa viagens, pedidos e prazos. **HarborCrowd.cs** anima passageiros, atracação e fila. **MarketDay.cs** mantém relógios, energia, produção e pedidos. **FeiraGame.cs** controla movimento, interação, áudio e placar. **FeiraBuild.cs** configura a compilação e executa testes de regras. **FeiraReplay.cs** realiza um teste de integração opcional. Inicie o executável com `-feira-autoteste CAMINHO_DA_PASTA` para reproduzir os atendimentos, verificar pausa, reinício e expiração e salvar as capturas nessa pasta. O teste não registra recordes.

## Evidências da versão 3.0

[Assista à primeira chegada da lancha (8 s)](https://github.com/letfontenelle/sistemas-multimidia-upe/releases/download/v3.0.0/Chegada-ao-cais.mp4).

O teste na versão arm64 extraída do ZIP conferiu a pausa, o reinício e a expiração da fila. A primeira tentativa levou robalo para quem pediu sardinha. O balcão recusou a caixa, preservou o pedido e aceitou a entrega depois da troca. A partida atravessou as três fases e serviu as três espécies. Os resultados do executável constam no relatório.

- [Fila após o desembarque](docs/capturas/fila.png)
- [Escolha do peixe na peixaria](docs/capturas/especies.png)
- [Atendimento na hora do rush](docs/capturas/rush.png)
- [Fechamento da partida de teste](docs/capturas/resultado.png)

## Material da apresentação

- [Relatório completo em PDF](docs/Relatorio-Gelo-de-Feira.pdf)
- [Slides em PDF](docs/Slides-Gelo-de-Feira.pdf)
- [ONU Brasil — ODS 7](https://brasil.un.org/pt-br/sdgs/7)
- [EPE — Anuário Estatístico de Energia Elétrica 2026](https://dashboard.epe.gov.br/apps/anuario-livro/livro/pt/destaques.html)

Para uma apresentação de 12 minutos, use 3 minutos nos slides 1 a 4 para contar de onde veio a ideia, relacioná-la à meta 7.2 e mostrar o caminho de uma entrega. Dedique 2 minutos ao custo por lote e às tecnologias nos slides 5 e 6. No slide 7, reserve 4 minutos para uma pessoa da turma atender pedidos. No slide 8, compare o ritmo das três fases por 1 minuto. Feche em 2 minutos com aplicação, avaliação e continuidade no slide 9. O slide 10 reúne as fontes.

## Créditos

Modelagem da feira a partir de primitivas 3D do Unity. Áudio sintetizado em C#. As capturas da documentação foram produzidas no jogo. A fonte Geist, da Vercel, é distribuída sob a SIL Open Font License em Assets/Resources/Geist-LICENSE.txt. A edição 1.0, com a simulação 2D, encontra-se no histórico de releases.
