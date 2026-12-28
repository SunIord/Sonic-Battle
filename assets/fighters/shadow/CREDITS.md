# Shadow: origem e créditos dos sprites

Todos os frames são sprites **originais de Sonic Battle (Game Boy Advance)**. Nenhum é fan-made ou redesenhado.

- **Sprites originais:** SEGA / Sonic Team
- **Rip:** QuadFactor, com agradecimento a Phase (Sonic Battle Hack Suite) na própria folha
- **Arquivo usado:** https://www.sonicgalaxy.net/wp-content/img/sprites/gba/sb/shadow-4.png
  (página: https://www.sonicgalaxy.net/sprites-gba-sb/), baixado em 2026-12-28
- **Condição escrita na folha:** "Credit is optional, but do not claim as your own."

Essa condição é de quem fez o rip. Personagem e sprites continuam sendo propriedade da SEGA;
este arquivo não representa uma licença da SEGA para distribuição.

Para conferência, todos os frames do `idle` também foram encontrados, pixel a pixel (cores em 5 bits, como no GBA), em outro rip:
https://www.sonicgalaxy.net/wp-content/img/sprites/gba/sb/shadow-3.gif

## Animações

| Animação (JSON) | Sequência na folha | Frames | Duração (ms) | Uso |
|---|---|---|---|---|
| `idle` | Idle | 6 | 100 cada | Parado |
| `walk` | Running, 2 frames iniciais | 2 | 60 cada | Impulso, antes de os jatos acenderem |
| `run` | Running, os 28 do ciclo | 28 | 35 cada, a 420 px/s | Patinando; o ritmo segue a velocidade |
| `stop` | Stopping | 11 | 29 cada | Deslizando até parar |
| `brake` | Turning around while running, 1 a 4 | 4 | 60 cada | Derrapagem ao inverter a direção correndo |
| `brake_turn` | Turning around while running, 5 a 9 | 5 | 34 cada | Fim da derrapagem, virando o corpo |
| `jump` | Jumping | 6 | 430 | Subindo, com a cambalhota |
| `fall` | Falling | 5 | 370 | Caindo |
| `land` | Landing | 3 | 300 | Ao tocar o chão parado |
| `crouch` | Landing, 1 e 2 | 2 | 50 cada | Agachado; o último frame fica |
| `stand_up` | Landing, 1 e 3 | 2 | 52 cada | Ao soltar a tecla de agachar |
| `attack_chop` | Shadow Chop (1st attack) | 6 | 330 | P |
| `attack_kick` | Shadow Kick (2nd attack) | 8 | 410 | P de novo |
| `attack_back_kick` | Shadow Back Kick (3rd attack) | 9 | 560 | P de novo |
| `attack_nightmare` | Chaos Nightmare (Heavy attack) | 22 (16 diferentes) | 930 | O |
| `attack_slider` | Shadow Slider (Dash attack) | 15 | 590 | P correndo |
| `attack_upper` | Chaos Upper (Upper attack) | 15 | 620 | P agachado |
| `attack_rocket` | Shadow Rocket (Air attack) | 7 | 350 | P no ar |
| `attack_eagle` | Dashing toward opponent, último frame + Shadow Eagle (Aim attack) | 15 (3 diferentes) | 650, ou até pousar | O no ar |
| `teleport`, `teleport_appear` | Shadow Dash, na ordem e depois ao contrário | 6 + 5 | 280 + 220 | Teleporte no chão |
| `teleport_air`, `teleport_air_appear` | Shadow Teleport (Air action), ao contrário e depois na ordem | 6 + 5 | 280 + 220 | Teleporte no ar |
| `hurt` | Hit | 3 | 300 | Ao ser atingido |
| `ko_fall` | Hit 1 + Knocked backward | 10 (9 diferentes) | 480 | KO: caindo |
| `defeated` | Hitting ground | 6 | 570 | KO: no chão; o último frame fica |
| `victory` | Healing | 8 (4 diferentes) | 1620 | Vencedor do round; o último frame fica |

## Efeitos e montagens

- Em `attack_nightmare`, `attack_upper` e `attack_slider`, a energia vem das faixas de efeitos da mesma folha, desenhada
  sobre o corpo. As posições foram medidas em outro rip, que traz os golpes já montados (Bonzai, "Give credit if used"):
  https://www.sonicgalaxy.net/wp-content/img/sprites/gba/sb/shadow-3.gif. As dos dois primeiros frames do Slider e a do
  fim dele não aparecem lá e foram estimadas pela linha do chão.
- Em `attack_eagle`, o frame rosa ("afterimage" na folha) fica atrás do corpo; a distância foi escolhida para este projeto.
- `teleport_gone` é uma região vazia do atlas: o instante em que ele não aparece.
- **Vitória:** nenhum rip conferido tem uma sequência com esse nome, e Shadow não é jogável em Sonic Advance, de onde vêm as
  dos outros. `victory` reaproveita a sequência "Healing": olhos fechados, mão erguida.

- A folha não tem uma sequência de agachar: `crouch` usa a parte mais baixa do pouso. Também não há animação de tédio.
- A folha não informa os tempos; foram escolhidos para este projeto.
- Quais animações tocar e em que ritmo: `src/Game/Characters/ShadowMoveset.cs` e `RunnerMoveset.cs`.

## Formato

- Escala 2x nearest-neighbor; só a cor de fundo (0,112,112) virou transparência.
- Pivôs (`frame_offsets`), em pixels do atlas: no chão, a linha dos sapatos fica 34 px abaixo do pivô (as chamas podem
  passar um pouco dela). `x` é o centro dos sapatos no `idle` e no pouso; em `run`, `stop` e `brake`, acompanha o rosto,
  para o corpo não tremer com o tamanho das chamas.
- `hurtboxes`: cabeça e corpo. Luvas, pontas dos espinhos e chamas ficam de fora.
- `defeated`: quem toca a linha do chão é o tênis; costas e espinhos passam um pouco dela.
