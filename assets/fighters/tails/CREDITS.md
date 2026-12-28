# Tails: origem e créditos dos sprites

O `idle`, o pulo, a queda e o pouso usam sprites **originais de Sonic Battle (Game Boy Advance)**;
as outras animações, sprites **originais de Sonic Advance (Game Boy Advance)**. Nenhum frame é fan-made ou redesenhado.

## Sonic Battle

- **Sprites originais:** SEGA / Sonic Team
- **Rip:** QuadFactor, com agradecimento a Phase (Sonic Battle Hack Suite) na própria folha
- **Arquivo usado:** https://www.sonicgalaxy.net/wp-content/img/sprites/gba/sb/tails-5.png
  (página: https://www.sonicgalaxy.net/sprites-gba-sb/), baixado em 2026-12-28
- **Condição escrita na folha:** "Credit is optional, but do not claim as your own."

Essa condição é de quem fez o rip. Personagem e sprites continuam sendo propriedade da SEGA;
este arquivo não representa uma licença da SEGA para distribuição.

Para conferência, todos os frames do `idle` também foram encontrados, pixel a pixel (cores em 5 bits, como no GBA), em outro rip:
https://www.sonicgalaxy.net/wp-content/img/sprites/gba/sb/tails-3.gif

## Sonic Advance

- **Sprites originais:** SEGA / Sonic Team / Dimps
- **Rip:** AsuharaMoon
- **Arquivo usado:** https://www.sonicgalaxy.net/wp-content/img/sprites/gba/sa/tails-4.png, baixado em 2026-12-28
- **Identificação:** a folha não dá nome às sequências; foram reconhecidas pelos desenhos e pelos dados do jogo.
- **Cores:** trocadas pelas equivalentes da paleta de Sonic Battle (diferença de até 29 em 255 por canal). O azul dos
  olhos e um cinza não têm equivalente próximo e mantiveram a cor original. Nenhum pixel foi redesenhado.

## Animações

| Animação (JSON) | Origem | Frames | Duração (ms) | Uso |
|---|---|---|---|---|
| `idle` | Sonic Battle, "Idle" | 8 | 100 cada | Parado |
| `walk` | Sonic Advance, `anim_0103` | 16 (11 diferentes) | 100 cada, a 95 px/s | Andando; o ritmo segue a velocidade |
| `run` | Sonic Advance, `anim_0104` | 16 (11 diferentes) | 40 cada, a 370 px/s | Correndo; o ritmo segue a velocidade |
| `jump` | Sonic Battle, "Jumping" | 5 | 430 | Subindo |
| `fall` | Sonic Battle, "Falling" | 4 | 90 cada | Caindo |
| `land` | Sonic Battle, "Landing" | 3 | 300 | Ao tocar o chão parado |
| `crouch` | Sonic Advance, `anim_0102` | 2 | 50 cada | Agachando |
| `crouch_loop` | Sonic Advance, `anim_0102` | 16 (11 diferentes) | 100 cada | Agachado; as caudas balançam |
| `stand_up` | Sonic Advance, frames 2 e 1 de `crouch` | 2 | 52 cada | Ao soltar a tecla de agachar |
| `brake` | Sonic Advance | 5 (3 diferentes) | 33, depois 67 cada | Derrapagem ao inverter a direção correndo |
| `brake_turn` | Sonic Advance, `anim_0106` | 4 | 42 cada | Fim da derrapagem, virando o corpo |
| `bored`, `bored_loop` | Sonic Advance, `anim_0100` | 25 diferentes | Os do jogo original | Depois de 6 s parado; só `bored_loop` se repete |

- A ordem dos frames de `walk`, `run`, `crouch_loop` e `bored`, e os tempos dos dois últimos, vêm da descompilação de
  Sonic Advance, https://github.com/SAT-R/sa1 (`src/data/animations/animations.c`; só os dados foram consultados).
- As folhas não informam os tempos; os das outras animações foram escolhidos para este projeto.
- Em `walk`, o pé apoiado recua cerca de 9 px por frame: a 95 px/s ele fica quase parado no chão.
- Quais animações tocar e em que ritmo: `src/Game/Characters/TailsMoveset.cs` e `RunnerMoveset.cs`.
- Ainda faltam golpes, `hurt`, KO e vitória; as sequências estão nas mesmas folhas.

## Formato

- Escala 2x nearest-neighbor; só a cor de fundo de cada folha virou transparência.
- Pivôs (`frame_offsets`), em pixels do atlas: no chão, a linha dos sapatos fica 34 px abaixo do pivô, e `x` é o centro
  dos sapatos. Em `walk`, `run`, `brake` e `brake-turn`, os pivôs seguem o alinhamento das células da folha.
  Em `jump` e `fall`, acompanham a cabeça e o tronco.
- `hurtboxes`: cabeça e corpo. As duas caudas ficam de fora.
