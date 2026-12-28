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

- A folha não tem uma sequência de agachar: `crouch` usa a parte mais baixa do pouso. Também não há animação de tédio.
- A folha não informa os tempos; foram escolhidos para este projeto.
- Quais animações tocar e em que ritmo: `src/Game/Characters/ShadowMoveset.cs` e `RunnerMoveset.cs`.
- Ainda faltam golpes, `hurt`, KO e vitória; as sequências estão na mesma folha.

## Formato

- Escala 2x nearest-neighbor; só a cor de fundo (0,112,112) virou transparência.
- Pivôs (`frame_offsets`), em pixels do atlas: no chão, a linha dos sapatos fica 34 px abaixo do pivô (as chamas podem
  passar um pouco dela). `x` é o centro dos sapatos no `idle` e no pouso; em `run`, `stop` e `brake`, acompanha o rosto,
  para o corpo não tremer com o tamanho das chamas.
- `hurtboxes`: cabeça e corpo. Luvas, pontas dos espinhos e chamas ficam de fora.
