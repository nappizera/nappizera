# Como gerar o .exe do jogo via GitHub Actions (GRÁTIS, sem instalar Unity)

## 🎯 Resumo
Você sobe o projeto pro GitHub → a nuvem builda → você baixa o `.exe` pronto. **Zero instalação local.**

---

## 📋 Passo a passo (5 min)

### 1. Criar conta no GitHub (se não tem)
- Acesse: https://github.com/signup
- Grátis, público ou privado

### 2. Criar repositório novo
- No GitHub: **+** (canto superior direito) → **New repository**
- Name: `JesusOpenWorld` (ou o que quiser)
- **Public** ou **Private** (tanto faz)
- **NÃO** marque "Add README", ".gitignore", "license" — o projeto já tem
- Create repository

### 3. Subir os arquivos (escolha UMA opção)

#### Opção A: GitHub Desktop (mais fácil, visual)
1. Baixe: https://desktop.github.com/
2. Clone o repo vazio que criou
3. Copie **todo o conteúdo da pasta `JesusOpenWorld`** (Assets, ProjectSettings, .github, .gitignore) pra dentro da pasta do repo clonado
4. No GitHub Desktop: digite "Initial commit" → **Commit to main** → **Push origin**

#### Opção B: Linha de comando (se sabe Git)
```bash
cd "C:\Users\spana\OneDrive\Documentos\Projeto Padrão\JesusOpenWorld_Prototipo\JesusOpenWorld"
git init
git add .
git commit -m "Initial commit"
git branch -M main
git remote add origin https://github.com/SEU_USUARIO/JesusOpenWorld.git
git push -u origin main
```

#### Opção C: Upload direto no site (sem Git)
1. No repo no GitHub: **Add file** → **Upload files**
2. Arraste **todo o conteúdo** da pasta `JesusOpenWorld` (não a pasta em si, o conteúdo de dentro)
3. Commit changes

> ⚠️ **Importante**: Suba o conteúdo de `JesusOpenWorld/` (Assets, ProjectSettings, .github, .gitignore), não a pasta pai `JesusOpenWorld_Prototipo/`.

---

### 4. Rodar o build
1. No repo no GitHub: aba **Actions** (no topo)
2. Clique em **"Build Windows 64-bit"** (na sidebar esquerda)
3. Botão **Run workflow** (verde, lado direito) → **Run workflow** (verde, modal)
4. Aguarde ~10-15 minutos (ícone amarelo = rodando, verde = sucesso)

---

### 5. Baixar o jogo
1. Quando ficar **verde**, clique no workflow rodado
2. No final da página: **Artifacts** → **JesusOpenWorld-Windows64**
3. Baixa um `.zip` → extraia → rode `JesusOpenWorld.exe`

---

## 🔧 Se der erro

| Erro comum | Solução |
|------------|---------|
| "Unity license" | Vá em **Settings** (repo) → **Secrets and variables** → **Actions** → **New repository secret** → Name: `UNITY_LICENSE` → Value: sua licença Unity (grátis em id.unity.com) |
| "No scenes found" | O script `CIBuildSetup` cria a cena automaticamente. Se falhar, verifique logs na aba Actions |
| Build demora muito | Primeira vez baixa cache do Unity (~5GB). Próximas rodadas são rápidas (~2 min) |

---

## 🎮 Controles do jogo (igual ao README)
- WASD: Mover | Shift: Correr | Espaço: Pular/Voar (Nv7)
- Mouse: Olhar | Click Esq: Soco/Chute | Click Dir: Rajada
- Q: Telecinese | E: Interagir/Comprar | M: Milagre | R: Ressuscitar
- Tab: Inventário | 1-5: Trocar arma

---

## 📁 Estrutura que foi criada
```
JesusOpenWorld/
├── .github/workflows/build-windows.yml   # Pipeline do GitHub Actions
├── Assets/Editor/CIBuildSetup.cs         # Script que cria cena + builda no CI
├── Assets/Editor/BuildScript.cs          # Script original (menu Tools)
├── .gitignore                            # Ignora Library, Temp, Builds, etc.
└── ...resto do projeto...
```

---

## 💡 Dicas
- **Build automático**: Todo `push` na `main` roda build (pode desabilitar tirando `push:` do workflow)
- **Versão Unity**: Edite `UNITY_VERSION` no `.github/workflows/build-windows.yml` se quiser 2022.3 LTS (`2022.3.55f1`)
- **Licença Personal**: Grátis para receita < $200k/ano. Pegue em https://id.unity.com → License → Copy License Key

---

**Pronto!** Qualquer dúvida, me chama. 🕊️⚔️