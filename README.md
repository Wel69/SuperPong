# SuperPong

SuperPong é um Pong clássico construído com Unity URP e o novo Input System. O objetivo é recriar o gameplay arcade das partidas de tênis de mesa contrastando com regras simples, controles individuais para cada paddle e HUD de pontuação usando TextMesh Pro.

## Visão Geral
- Cena principal: `Assets/Scenes/Game.unity`.
- Scripts centrais:
  - `GameManager`: controla o singleton do jogo, instancia a bola e atualiza o placar na UI.
  - `Ball`: aplica física 2D à bola, lida com colisões contra paddles e paredes e mantém velocidade mínima.
  - `Paddle`: lê o `Keyboard.current` do Input System para mover o paddle verticalmente.
  - `Goal`: detecta quando a bola entra em uma das metas e aciona a pontuação.
- Recursos: URP (render pipeline universal), TextMesh Pro para textos e um prefab da bola em `Assets/Prefab`.

## Requisitos
1. Unity 2023.1.0 ou compatível com o `ProjectVersion` registrado (`m_EditorVersion: 6000.3.10f1`).
2. Pacote Universal Render Pipeline + TextMesh Pro.
3. Ative o Input System no Player Settings antes de abrir a cena.

## Como abrir e testar
1. Abra o projeto no Unity Hub (escolha a versão correspondente ao `ProjectVersion` acima).
2. Abra a cena `Assets/Scenes/Game.unity`.
3. Configure o overlay do HUD (referências `scoreLeftText` / `scoreRightText`) no GameManager.
4. Pressione **Play**.
5. Os paddles respondem às teclas definidas no script: `W/S` para um jogador, `UpArrow/DownArrow` (ou outras) podem ser atribuídas em instâncias separadas.

## Controles padrão
- Paddle esquerdo: `W` sobe, `S` desce.
- Paddle direito: configure outra instância do script `Paddle` com chaves diferentes (ex.: `UpArrow` e `DownArrow`).
- A bola é reiniciada automaticamente toda vez que um ponto é marcado.

## Estruturação do código
- Scripts estão em `Assets/scrip/`.
- Prefabs e cenas utilizam URP; mantenha o mesmo pipeline ao abrir o projeto.
- A bola usa `Rigidbody2D` com `ForceMode2D.Impulse` para o lançamento inicial e rebotes com velocidade mínima.

## Próximos passos sugeridos
1. Validar referências obrigatórias do `GameManager` (prefab da bola, textos, instância única) e adicionar mensagens claras ao carregar a cena.
2. Substituir o uso de `name.Contains` por `tags` ou camadas para identificar paddles/paredes com mais tolerância.
3. Limitar movimentos dos paddles dentro dos limites da quadra e suportar entrada configurável por `InputActionAsset`.
4. Implementar estados de partida (preparação, jogando, fim de jogo) e conditição de vitória (ex.: primeiro a 10 pontos).
5. Adicionar sons e feedback visual para marcar pontos ou reiniciar partidas.

## Git
- Branch padrão: `main`.
- Commit inicial já realizado no repositório local.
- Use `git push origin main` quando houver conectividade com o GitHub.
