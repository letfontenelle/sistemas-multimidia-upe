# Gelo de Feira

Uma feira de pescado em 3D para estudantes do ensino médio. Você controla a feirante em um cais de madeira. Tem 90 segundos para servir seis fregueses. A máquina leva três segundos para produzir gelo, a térmica tem espaço para quatro blocos e cada cliente espera até 23 segundos.

Projeto de Sistemas Multimídia da Universidade de Pernambuco. Letícia Fontenelle, Carlson Verçosa e Vitor Roberto. ODS 7, meta 7.2.

![Feirante preparando a entrega na barraca 3D](docs/capturas/embalagem.png)

## Jogar

Baixe [a versão 2.0 para Mac com Apple Silicon](https://github.com/letfontenelle/sistemas-multimidia-upe/releases/download/v2.0.0/Gelo-de-Feira-3D-macOS.zip), extraia o ZIP e abra **Gelo de Feira**. O aplicativo roda localmente. O pacote acadêmico tem assinatura local e não foi notarizado pela Apple.

1. Abra a feira. Vá à **máquina** e inicie um lote de dois blocos de gelo.
2. Assim que o lote ficar pronto, pegue um bloco na **térmica**.
3. Leve o gelo à **peixaria** para embalar o pescado.
4. Entregue a caixa no **balcão**. Você pode iniciar outro lote enquanto tem uma entrega em andamento.

| Ação | Controle |
|---|---|
| Caminhar | WASD ou setas |
| Usar a estação próxima | E ou espaço |
| Ir até uma estação e executar a ação | Clique em sua placa |
| Dar um pique | Shift enquanto caminha |
| Pausar e continuar | Esc |
| Ligar ou desligar o áudio | M |
| Abrir a feira ou jogar novamente após o fechamento | Enter |

## O sol e os pedidos

Nos primeiros 30 segundos, o painel fornece as duas unidades de um lote. Nos 30 segundos seguintes, fornece uma. Nos últimos 30 segundos, toda a energia de um novo lote vem da rede. Cada unidade comprada custa R$ 2 na simulação. O preço é definido quando o lote começa. O indicador do painel mede apenas a produção solar no local.

As entregas dão pontos de atendimento, gorjeta pela paciência restante e bônus por entregas consecutivas. Um cliente que vai embora interrompe a sequência. Para ganhar três estrelas, entregue seis caixas, mantenha todos os pedidos dentro do prazo e use até uma unidade da rede. O recorde das partidas normais fica salvo no Mac.

## Abrir no Unity

Adicione a pasta clonada ao Unity Hub e abra com Unity **6000.6.4f1**. Abra **Assets/Scenes/Feira.unity** e pressione Play. A cena contém o cais, as quatro bancadas, os personagens, os barcos e a iluminação. Os materiais ficam em **Assets/Art**. O menu **Feira** oferece testes de regras e compilação do aplicativo macOS. O comando de recriar cenário substitui a cena pelas posições e materiais definidos em PierArt.cs.

**MarketDay.cs** mantém relógios, energia, produção e pedidos. **FeiraGame.cs** controla movimento, interação, áudio e placar. **FeiraBuild.cs** configura a compilação e executa testes de regras. **FeiraReplay.cs** realiza um teste de integração opcional. Inicie o executável com `-feira-autoteste CAMINHO_DA_PASTA` para reproduzir as estratégias, verificar pausa, reinício e expiração e salvar as capturas nessa pasta. O teste não registra recordes.

## Evidências da versão 2.0

| Teste no executável extraído do ZIP | Entregas | Painel | Rede | Gasto | Estrelas |
|---|---:|---:|---:|---:|---:|
| [Produção com sol forte](docs/capturas/resultado.png) | 6 | 6 un. | 0 un. | R$ 0 | 3 |
| [Produção no fim de tarde](docs/capturas/tardia.png) | 6 | 0 un. | 6 un. | R$ 12 | 2 |
| Esperar até o fim do expediente | 0 | 0 un. | 0 un. | R$ 0 | 0 |

Os testes também verificaram capacidade da térmica, bloqueio de interação distante, transporte de um item, congelamento da contagem durante a pausa e recomposição do estado inicial. As fases de espera no teste automatizado foram aceleradas. O trajeto de atendimento usa a velocidade normal.

## Material da apresentação

- [Relatório completo em PDF](docs/Relatorio-Gelo-de-Feira.pdf)
- [Slides em PDF](docs/Slides-Gelo-de-Feira.pdf)
- [ONU Brasil — ODS 7](https://brasil.un.org/pt-br/sdgs/7)
- [EPE — Anuário Estatístico de Energia Elétrica 2026](https://dashboard.epe.gov.br/apps/anuario-livro/livro/pt/destaques.html)

Para uma apresentação de 12 minutos, use 3 minutos para situar o problema, o público e o percurso nos slides 1 a 3. Dedique 2 minutos ao custo por lote e às tecnologias nos slides 4 e 5. No slide 6, reserve 4 minutos para uma pessoa da turma atender pedidos. No slide 7, compare as duas partidas por 1 minuto. Feche em 2 minutos com aplicação, avaliação e continuidade. O slide 9 reúne as fontes.

## Créditos

Modelagem da feira a partir de primitivas 3D do Unity. Áudio sintetizado em C#. As capturas da documentação foram produzidas no jogo. A fonte Geist, da Vercel, é distribuída sob a SIL Open Font License em Assets/Resources/Geist-LICENSE.txt. A edição 1.0, com a simulação 2D, encontra-se no histórico de releases.
