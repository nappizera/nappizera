JESUS OPEN WORLD - Protótipo Jogável
======================================

COMO RODAR:
1. Instale Unity Hub + Unity 2022.3 LTS (ou 6000 LTS)
2. Abra Unity Hub → "Add project" → selecione esta pasta "JesusOpenWorld"
3. Abra o projeto (pode demorar na primeira vez)
4. No Editor: File → Build Settings → "Build and Run"
5. Escolha pasta de saída → gera o .exe jogável

CONTROLES:
- WASD: Mover
- Shift: Correr
- Espaço: Pular (Nível 7 túnica: segure para voar)
- Mouse: Olhar ao redor
- Click Esquerdo: Ataque básico (soco/chute alterna)
- Click Direito: Rajada de energia
- Q: Telecinese (segure em inimigo/objeto)
- E: Interagir / Comprar na loja
- M: Milagre (imortalidade 5s - custa 10 bênçãos)
- R: Ressuscitar (quando morto - custa 20 bênçãos ou 1 milagre)
- Tab: Inventário/Loja
- 1-5: Trocar arma equipada

SISTEMAS:
- Bênçãs: Mate inimigos para ganhar (1-5 por inimigo, 50 por chefão)
- Túnica: Melhora automaticamente ao atingir marcos de bênçãos
- Loja: Aproxime-se do NPC mercador (cubo dourado) e pressione E

NÍVEIS DA TÚNICA:
Nv1 (0 bênçãos): Túnica surrada - +10% defesa
Nv2 (50 bênçãos): +20% defesa, +15% agilidade
Nv3 (150 bênçãos): +35% defesa, +25% agilidade
Nv4 (300 bênçãos): +50% defesa, +35% agilidade
Nv5 (500 bênçãos): +65% defesa, +50% agilidade, furtividade (inimigos demoram 3x mais para detectar)
Nv6 (800 bênçãos): Nv5 + explosão de energia ao ficar <20% energia (afasta inimigos, 60s cooldown)
Nv7 (1200 bênçãos): Nv6 + VOO (segure Espaço)

ARMAS (compráveis na loja):
- Katana: 100 bênçãos
- AK-47: 200 bênçãos
- SCAR: 300 bênçãos
- Bazuca: 500 bênçãos
- Plasma Rifle (futurista): 800 bênçãos

ACESSÓRIOS (compráveis):
- Coroa de Espinhos: 150 bênçãos
- Coroa de Espinhos Dourada: 300 bênçãos
- Auréola Angelical: 500 bênçãos
- Coroa de Ouro Divina: 1000 bênçãos
- Óculos Ray-Ban: 200 bênçãos

INIMIGOS:
- Centurião Romano (corpo a corpo, 50 vida, 5 bênçãos)
- Demônio (ranged, 80 vida, 10 bênçãos)
- Soldado (arma de fogo, 60 vida, 8 bênçãos)
- Mago Satânico (teleporta, magia, 100 vida, 15 bênçãos)
- JUDAS ISCARIOTES (Chefão - 500 vida, 50 bênçãos)

MILAGRE: Pressione M → 5 segundos de imortalidade total (custa 10 bênçãos)
RESSURREIÇÃO: Ao morrer, pressione R → revive com 50% vida (custa 20 bênçãos)

PLACEHOLDERS: Todos modelos são primitivos coloridos (cubos, cápsulas, esferas).
Substitua por assets reais na pasta Assets/Models/ quando tiver.

PASTAS IMPORTANTES:
- Assets/Scripts/Player/ - Controlador, combate, túnica, milagre
- Assets/Scripts/Enemies/ - IA, tipos, chefões
- Assets/Scripts/Systems/ - Bênçãos, loja, save, UI
- Assets/Scripts/Items/ - Armas, acessórios
- Assets/Prefabs/ - Prefabs prontos para arrastar na cena
- Assets/Scenes/ - Cena principal (MainScene.unity)
- Assets/Materials/ - Materiais coloridos para identificar tipos

BUGS CONHECIDOS DO PROTÓTIPO:
- Animações são simples (apenas rotação/escala)
- NavMesh precisa ser rebakeado se mover objetos estáticos
- Som não implementado
- Partículas básicas apenas