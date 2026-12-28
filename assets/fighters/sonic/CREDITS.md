# Sonic: origem e créditos dos sprites

O `idle`, os golpes (menos o Spin Dash), `hurt` e o KO usam sprites **originais de Sonic Battle (Game Boy Advance)**;
as outras animações, sprites **originais de Sonic Advance (Game Boy Advance)**. Nenhum frame é fan-made ou redesenhado.

## Sonic Battle

- **Sprites originais:** SEGA / Sonic Team
- **Rip:** QuadFactor, com agradecimento a Phase (Sonic Battle Hack Suite) na própria folha
- **Arquivo usado:** https://www.sonicgalaxy.net/wp-content/img/sprites/gba/sb/sonic-4.png
  (página: https://www.sonicgalaxy.net/sprites-gba-sb/), baixado em 2026-12-28
- **Condição escrita na folha:** "Credit is optional, but do not claim as your own."

Essa condição é de quem fez o rip. Personagem e sprites continuam sendo propriedade da SEGA;
este arquivo não representa uma licença da SEGA para distribuição.

Para conferência, todos os frames do `idle` também foram encontrados, pixel a pixel (cores em 5 bits, como no GBA), em outro rip:
https://www.sonicgalaxy.net/wp-content/img/sprites/gba/sb/sonic-2.gif

## Sonic Advance

- **Sprites originais:** SEGA / Sonic Team / Dimps
- **Rip:** AsuharaMoon
- **Arquivo usado:** https://www.sonicgalaxy.net/wp-content/img/sprites/gba/sa/sonic-5.png, baixado em 2026-12-28
- **Identificação:** a folha não dá nome às sequências; foram reconhecidas pelos desenhos.
- **Cores:** as 14 cores foram trocadas, uma a uma, pelas equivalentes da paleta de Sonic Battle (diferença de até
  13 em 255 por canal). O reflexo azul-claro da bola do Spin Dash não tem equivalente e manteve a cor original.
  Nenhum pixel foi redesenhado.

## Animações

| Animação (JSON) | Origem | Frames | Duração (ms) | Uso |
|---|---|---|---|---|
| `idle` | Sonic Battle, "Idle" | 6 | 100 cada | Parado |
| `walk` | Sonic Advance | 8 | 100 cada, a 140 px/s | Andando; o ritmo segue a velocidade |
| `run` | Sonic Advance, pernas em roda | 4 | 40 cada, a 440 px/s | Correndo; o ritmo segue a velocidade |
| `jump`, `fall` | Sonic Advance, bola | 4 | 36 cada | No ar |
| `land` | Sonic Advance, frames 2 e 1 de `crouch` | 2 | 300 | Ao tocar o chão parado |
| `crouch` | Sonic Advance | 4 | 35 cada | Agachado; o último frame fica |
| `stand_up` | Sonic Advance, frames 2 e 1 de `crouch` | 2 | 52 cada | Ao soltar a tecla de agachar |
| `brake` | Sonic Advance | 3 | 33, depois 67 cada | Derrapagem ao inverter a direção correndo |
| `brake_turn` | Sonic Advance | 4 | 45 cada | Fim da derrapagem, virando o corpo |
| `bored`, `bored_loop` | Sonic Advance | 18 | Os do jogo original | Depois de 6 s parado; só `bored_loop` se repete |
| `attack_punch` | Sonic Battle, "Sonic Punch (1st attack)" | 6 | 320 | P |
| `attack_kick` | Sonic Battle, "Sonic Kick (2nd attack)" | 6 | 370 | P de novo |
| `attack_top_kick` | Sonic Battle, "Top Kick (3rd attack)" | 8 | 600 | P de novo |
| `attack_windmill` | Sonic Battle, "Windmill (Dash attack)" | 10 | 520 | P correndo |
| `attack_updraft` | Sonic Battle, "Sonic Updraft (Upper attack)" | 9 | 600 | P agachado |
| `attack_flare` | Sonic Battle, "Sonic Flare (Heavy attack)" | 16 | 900 | O |
| `attack_rocket` | Sonic Battle, "Sonic Rocket (Air attack)" | 7 | 410 | P no ar |
| `attack_eagle` | Sonic Battle, "Sonic Eagle (Aim attack)" | 9 | 460 | O no ar |
| `hurt` | Sonic Battle, "Hit" | 3 | 300 | Ao ser atingido |
| `ko_fall` | Sonic Battle, "Hit" 1 e 2 + "Hitting wall" 4 a 6 | 5 | 370 | KO: caindo |
| `defeated` | Sonic Battle, "Hitting ground" | 6 | 570 | KO: no chão; o último frame fica |
| `victory` | Sonic Advance, `anim_0023` | 17 | Os do jogo original | Vencedor do round |
| `spin_rev` | Sonic Advance, frames de `spin_charge_full` | 4 | 33 cada | Cada toque em O durante a carga |
| `spin_charge` | Sonic Advance, bola achatada | 4 | 36 cada | Spin Dash carregando; acelera com a carga |
| `spin_charge_full` | Sonic Advance, bola esticada | 4 | 36 cada | Spin Dash com a carga completa |
| `spin_dash` | Sonic Advance, frames de `jump` | 4 | 36 cada | Rolando no chão; o ritmo segue o impulso |

- Conferido na descompilação de Sonic Advance, https://github.com/SAT-R/sa1 (`src/data/animations/animations.c` e
  `src/game/stage/player.c`; só os dados foram consultados):
  - `crouch` e `stand_up` (`anim_0003`): a ordem é a original. Lá é 1/60 s por frame; aqui é mais lento, por escolha.
  - `bored` (`anim_0001`): ordem, tempos e espera de 6 s originais.
  - `victory` (`anim_0023`): as 18 células da folha repetem um frame exatamente onde os dados do jogo repetem.
  - `brake` e `brake_turn` (`anim_0009` e `anim_0007`): frames, ordem e limites de velocidade originais; os tempos da
    virada foram ajustados à duração da derrapagem daqui. A tabela que liga o estado de freada à primeira animação não está
    legível na descompilação: `anim_0009` foi reconhecida pelos desenhos e pela sequência da folha.
- As folhas não informam os tempos originais; os das outras animações foram escolhidos para este projeto.
- Em `walk`, o pé apoiado recua cerca de 14 px por frame: a 140 px/s ele fica parado no chão.
- `fall` repete os frames de `jump`. Com 36 ms por frame, um giro completo termina quando a queda começa,
  então a troca de animação não aparece.
- No jogo original, a bola esticada aparece a cada aperto do botão; aqui, também se repete com a carga completa.
- `roll-sonic` usa no atlas as mesmas regiões de `jump-sonic`; só o pivô muda, para a bola encostar no chão.
- Quais animações tocar e em que ritmo: `src/Game/Characters/SonicMoveset.cs`.

## Formato

- Escala 2x nearest-neighbor; só a cor de fundo de cada folha virou transparência.
- Pivôs (`frame_offsets`), em pixels do atlas: `y = altura - 34` mantém os sapatos na linha do chão;
  `x` é o centro dos sapatos no `idle` e no `crouch`. Em `walk`, `run`, `jump`, `brake` e `brake-turn`, os pivôs seguem
  o alinhamento das células da folha, o mesmo para todos os frames da sequência.
- `defeated` fica 6 px abaixo da regra do chão: quem toca a linha é o tênis, não as costas.
- `hurtboxes`: cabeça e corpo. Luvas e pontas dos espinhos ficam de fora.
- `hitboxes` de `spin_dash`: passam dos lados da bola, porque os corpos se separam antes de ela encostar no oponente.
