# Knuckles: origem e créditos dos sprites

Todos os frames são sprites **originais de Sonic Battle (Game Boy Advance)**.
Nenhum frame é fan-made, redesenhado ou de outro jogo da série.

- **Sprites originais:** SEGA / Sonic Team
- **Rip:** QuadFactor, com agradecimento a Phase (Sonic Battle Hack Suite) na própria folha
- **Arquivo usado:** https://www.sonicgalaxy.net/wp-content/img/sprites/gba/sb/knuckles-3.png
  (página: https://www.sonicgalaxy.net/sprites-gba-sb/), baixado em 2026-12-26
- **The Spriters Resource:** https://www.spriters-resource.com/game_boy_advance/sonicbattle/asset/10041/
  (listada como a folha de QuadFactor; o site bloqueia acesso automático, então não foi comparada)
- **Condição escrita na folha:** "Credit is optional, but do not claim as your own."

Essa condição é de quem fez o rip. Personagem e sprites continuam sendo propriedade da SEGA;
este arquivo não representa uma licença da SEGA para distribuição.

Para conferência, cada frame novo também foi encontrado, pixel a pixel, em outro rip:
https://www.sonicgalaxy.net/wp-content/img/sprites/gba/sb/knuckles.png (autor não informado).

## Animações adicionadas

| Animação (JSON) | Sequência na folha | Frames | ms/frame | Uso |
|---|---|---|---|---|
| `attack_straight` | Knuckles Straight (1st attack) | 6 | 50 | AttackP no chão |
| `attack_heavy` | Megaton Hook (Heavy Attack) | 14 | 40 | AttackO no chão |
| `attack_air` | Knuckles Air Hook (Air attack) | 7 | 45 | AttackP/AttackO no ar |
| `hurt` | Hit | 3 | 100 | Ainda sem uso no código |

As durações foram escolhidas para este projeto; a folha não informa o tempo original.

## Formato

- Escala 2x nearest-neighbor, igual aos frames já existentes; só a cor de fundo (0,112,112) virou transparência.
- Os frames novos ficam abaixo da tira original de 76 px, com 2 px de espaço. As regiões antigas não mudaram.
- `knuckles-frames.xml` foi editado à mão: reexportar pelo TexturePacker sem estes frames os remove.

## Pivôs (`frame_offsets`)

Em pixels do atlas (2x), a partir do canto superior esquerdo do frame.

- **Chão:** `y = altura - 34`, o que mantém os pés na mesma linha do `idle`.
  `x` alinha o pé de apoio com o frame anterior; os frames 7 e 8 de `attack_heavy` (giro) usam o eixo do corpo.
- **Ar:** `y` segue a linha de pivô da folha (a mesma de `fall`); `x` alinha o corpo com `jump` e `fall`.
