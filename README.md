# Gelo de Feira

Uma feira de pescado recebe quatro caixas ao meio-dia e duas às 16h. O painel solar produz mais energia às 8h. Quem cuida da banca escolhe quando fazer gelo para conservar as seis caixas e gastar até R$ 4 com eletricidade comprada da rede.

Jogo educativo 2D para estudantes do ensino médio, desenvolvido para Sistemas Multimídia da Universidade de Pernambuco. Equipe: Letícia Fontenelle, Carlson Verçosa e Vitor Roberto. ODS 7, meta 7.2.

![Banca durante a escolha da manhã](docs/capturas/manha.png)

## Jogar no Mac

Baixe [Gelo de Feira para macOS com Apple Silicon](https://github.com/letfontenelle/sistemas-multimidia-upe/releases/download/v1.0.0/Gelo-de-Feira-macOS.zip), extraia o ZIP e abra o aplicativo. A partida roda localmente. O pacote acadêmico tem assinatura local e não foi notarizado pela Apple.

Clique em **Abrir a banca**, escolha uma quantidade com **+** ou **−** e confirme cada turno. As setas esquerda/direita também ajustam a quantidade. **Enter** confirma, **M** alterna o áudio e **Command + Q** encerra. O fechamento permite repetir o mesmo cenário e comparar com a partida anterior na mesma sessão.

## Abrir e compilar no Unity

1. No Unity Hub, adicione a pasta clonada que contém Assets, Packages e ProjectSettings. Abra com o Unity 6000.6.4f1.
2. Abra a cena **Assets/Scenes/Feira.unity** e pressione Play.
3. No menu **Feira**, use **Verificar regras** para executar os testes e **Gerar aplicativo macOS** para produzir o pacote em **Build/Gelo de Feira.app**.

As regras estão em MarketDay.cs. FeiraGame.cs desenha a interface, toca o áudio e encaminha as decisões. FeiraBuild.cs monta a cena e verifica os resultados antes de compilar. FeiraPlayCheck.cs reproduz duas partidas pelo teclado no Game View e registra as telas. Para executá-lo, inicie o editor com o projeto fechado, passando `-projectPath CAMINHO_DO_PROJETO -executeMethod FeiraPlayCheck.Run -feiraEvidence PASTA_DE_CAPTURAS`.

## Regras e testes

Uma unidade de energia produz um bloco, um bloco atende uma caixa e a caixa térmica comporta cinco blocos. A produção vem antes da entrega de cada turno. O painel oferece 4, 1 e 0 unidades nos três horários. Cada unidade adicional custa R$ 2 na rede. São parâmetros didáticos. O percentual solar mede a parcela de energia da máquina fornecida pelo painel local.

| Produção às 8h / 12h / 16h | Caixas | Gasto | Painel local | Resultado |
|---|---:|---:|---:|---|
| 4 / 1 / 1 | 6 | R$ 2 | 83% | Meta cumprida |
| 0 / 4 / 2 | 6 | R$ 10 | 17% | Orçamento excedido |
| 5 / 0 / 1 | 6 | R$ 4 | 67% | Meta cumprida |
| 0 / 0 / 0 | 0 | R$ 0 | 0% | Entregas sem gelo |

Os dois primeiros casos foram jogados no Game View do Unity. A estratégia 5 / 0 / 1 também foi reproduzida no executável extraído do ZIP, em Mac com Apple Silicon. O teste de capacidade verifica que uma tentativa de produzir seis blocos com a caixa vazia é rejeitada e preserva o turno.

## Materiais e créditos

- [Relatório em PDF](docs/Relatorio-Gelo-de-Feira.pdf)
- [Apresentação em PDF](docs/Slides-Gelo-de-Feira.pdf)
- [ONU Brasil — ODS 7 e metas](https://brasil.un.org/pt-br/sdgs/7)
- [EPE — Anuário Estatístico de Energia Elétrica 2026, destaques de 2025](https://dashboard.epe.gov.br/apps/anuario-livro/livro/pt/destaques.html)
- Ilustração da banca gerada para o projeto com assistência de IA, em estilo inspirado em xilogravura. Sons sintetizados em C#. A tipografia Geist, da Vercel, acompanha a licença SIL Open Font License em Assets/Resources/Geist-LICENSE.txt.

## Demonstração em 12 minutos

Reserve 3 minutos aos slides 1 a 3 para apresentar a feira, o público e a meta 7.2. Use 1 minuto no slide 4 para explicar as tecnologias. No slide 5, abra o aplicativo e dedique 5 minutos à previsão da turma e às duas partidas. Use o slide 6 para comparar os resultados em 1 minuto. Encerre com 2 minutos sobre aplicação em sala, continuidade e conclusão nos slides 7 e 8. O slide 9 reúne os links.
