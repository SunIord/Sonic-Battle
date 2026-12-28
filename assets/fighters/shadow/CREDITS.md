# Shadow: origem e créditos dos sprites

Todos os frames são sprites **originais de Sonic Battle (Game Boy Advance)**. Nenhum é fan-made ou redesenhado.

- **Sprites originais:** SEGA / Sonic Team
- **Rip:** QuadFactor, com agradecimento a Phase (Sonic Battle Hack Suite) na própria folha
- **Arquivo usado:** https://www.sonicgalaxy.net/wp-content/img/sprites/gba/sb/shadow-4.png
  (página: https://www.sonicgalaxy.net/sprites-gba-sb/), baixado em 2026-12-28
- **Condição escrita na folha:** "Credit is optional, but do not claim as your own."

Essa condição é de quem fez o rip. Personagem e sprites continuam sendo propriedade da SEGA;
este arquivo não representa uma licença da SEGA para distribuição.

Para conferência, todos os frames também foram encontrados, pixel a pixel (cores em 5 bits, como no GBA), em outro rip:
https://www.sonicgalaxy.net/wp-content/img/sprites/gba/sb/shadow-3.gif

## Animações

| Animação (JSON) | Sequência na folha | Frames | Duração total (ms) |
|---|---|---|---|
| `idle` | Idle | 6 | 600 |

É a única por enquanto; as demais sequências do jogo estão na mesma folha. A folha não informa os tempos:
100 ms por frame é a mesma escolha feita para o Knuckles.

## Formato

- Escala 2x nearest-neighbor; só a cor de fundo (0,112,112) virou transparência.
- Pivôs (`frame_offsets`), em pixels do atlas: `y = altura - 34` mantém os sapatos na linha do chão;
  `x` é o centro dos sapatos, que não se movem durante a sequência.
- `hurtboxes`: cabeça e corpo. Luvas e pontas dos espinhos ficam de fora.
