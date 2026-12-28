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
Única exceção: `attack_chop-knuckles1`, em que faltam 3 pixels da borda do punho no outro rip.

## Animações adicionadas

| Animação (JSON) | Sequência na folha | Frames | Duração total (ms) | Uso |
|---|---|---|---|---|
| `attack_straight` | Knuckles Straight (1st attack) | 6 | 401 | P (1º do combo) |
| `attack_chop` | Knuckles Chop (2nd attack) | 7 | 532 | P de novo (2º do combo) |
| `attack_upper` | Knuckles Upper (3rd attack) | 9 | 750 | P de novo (3º do combo) |
| `attack_dash` | Double Punch (Dash attack) | 10 | 766 | P correndo |
| `attack_heavy` | Megaton Hook (Heavy Attack) | 14 | 1100 | O |
| `attack_enrage` | Enrage (Upper attack) | 10 | 816 | O agachado (S segurado) |
| `attack_air` | Knuckles Air Hook (Air attack) | 7 | 484 | P no ar, ou O após já usar a investida |
| `attack_grinder` | Grinder Attack (Air action) | 6 | 468 | O no ar, uma vez por pulo |
| `hurt` | Hit | 3 | 300 | Ao ser atingido, durante o hitstun |

A folha não tem uma sequência de agachar. A animação `crouch` alterna os dois primeiros frames de
`attack_enrage`, em que ele já está encolhido com os pés no chão; nenhum desenho novo foi criado.

P, O e S são as teclas do jogador 1; no jogador 2 são N, M e seta para baixo. A escolha dos golpes fica em
`src/Game/Characters/KnucklesMoveset.cs`. Em `attack_grinder`, os frames 3 e 4 se repetem no JSON,
porque a folha os marca como trecho em loop.

As durações foram escolhidas para este projeto; a folha não informa o tempo original.
`frame_durations_ms` (um valor por frame) substitui `frame_duration_ms` quando os frames têm tempos diferentes.

## Formato

- Escala 2x nearest-neighbor, igual aos frames já existentes; só a cor de fundo (0,112,112) virou transparência.
- Os frames novos ficam abaixo da tira original de 76 px, com 2 px de espaço. As regiões antigas não mudaram.
- `knuckles-frames.xml` foi editado à mão: reexportar pelo TexturePacker sem estes frames os remove.

## Pivôs (`frame_offsets`)

Em pixels do atlas (2x), a partir do canto superior esquerdo do frame.

- **Chão:** `y = altura - 34`, o que mantém os pés na mesma linha do `idle`.
  `x` alinha o pé de apoio com o frame anterior; os frames 7 e 8 de `attack_heavy` (giro) usam o eixo do corpo.
- **Ar:** `y` segue a linha de pivô da folha (a mesma de `fall`); `x` alinha o corpo com `jump` e `fall`.
