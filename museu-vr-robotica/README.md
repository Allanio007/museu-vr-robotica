# 🤖 Museu VR da Evolução da Robótica
### RoboMetaverso — Projeto Final | Web 3.0 · Residência em TIC 29

<div align="center">

![Unity](https://img.shields.io/badge/Unity-6000.0.13f1-black?logo=unity)
![Meta XR SDK](https://img.shields.io/badge/Meta%20XR%20SDK-Latest-blue?logo=meta)
![Platform](https://img.shields.io/badge/Platform-Android%20%7C%20Meta%20Quest-green)
![License](https://img.shields.io/badge/License-MIT-yellow)
![Status](https://img.shields.io/badge/Status-Em%20Desenvolvimento-orange)

**Aluno:** Alanio Ferreira de Lima  
**Turma:** Web 3.0 | Residência em TIC 29  
**Prof.:** Ana Beatriz  

</div>

---

## 📋 Sobre o Projeto

O **Museu VR da Evolução da Robótica** é uma experiência imersiva em Realidade Virtual desenvolvida em Unity 6 com Meta XR SDK, que permite ao visitante percorrer salas temáticas representando 300 anos de evolução da robótica — dos autômatos mecânicos do século XVIII até os humanoides autônomos do futuro.

> ⚠️ **Nota técnica:** O ambiente Unity completo está em desenvolvimento. A instalação do Unity 6000.0.13f1 está pendente por limitação de hardware (RAM e espaço em disco insuficientes na máquina atual). Este repositório contém a estrutura completa, scripts C# e documentação técnica do projeto.

---

## 🏛️ Estrutura do Museu — 5 Salas Temáticas

| Sala | Era | Robôs representados |
|------|-----|---------------------|
| 🕰️ **Sala 1** | Séc. XVIII–XIX — Autômatos | Relógio de Jaquet-Droz · Tear de Jacquard |
| 🏭 **Sala 2** | 1960–1980 — Industriais | Unimate (GM, 1961) · PUMA · Esteira |
| 🧠 **Sala 3** | 1990–2005 — IA e Sensores | ASIMO · Roomba · BigDog |
| 🤖 **Sala 4** | 2010–2024 — Modernos | Spot BD · Cobot UR10 · Drone |
| 🚀 **Sala 5** | 2025+ — Futuro | Tesla Optimus · Atlas Elétrico · Nanobôs |

---

## 🗂️ Estrutura do Repositório

```
museu-vr-robotica/
├── Assets/
│   ├── Scripts/
│   │   ├── PlayerMovement.cs      ← movimentação WASD + mouse (PC)
│   │   ├── InfoPanel.cs           ← exibe info ao olhar para a placa
│   │   └── GameManager.cs         ← controle geral da cena
│   ├── Prefabs/                   ← prefabs de cada sala (planejados)
│   ├── Materials/                 ← materiais URP do museu
│   ├── Textures/
│   │   └── Paineis/               ← imagens históricas dos robôs
│   └── Scenes/                    ← cena principal Unity
├── ProjectSettings/               ← configurações de build e XR
├── Packages/
│   └── manifest.json              ← dependências (Meta XR SDK)
├── docs/
│   ├── Relatorio_Tecnico.pdf      ← relatório técnico completo
│   ├── hierarquia_cena.md         ← descrição da hierarquia Unity
│   └── fontes_assets.md           ← fontes das imagens e assets
├── .gitignore                     ← ignora /Library /Temp /obj
└── README.md                      ← este arquivo
```

---

## ⚙️ Configuração Técnica Planejada

### Versão Unity
```
Unity 6000.0.13f1 (Unity 6 LTS)
```

### Meta XR SDK — Instalação
```
1. Edit → Project Settings → Package Manager
2. Adicionar scoped registry: https://npm.developer.oculus.com
3. Window → Package Manager → My Registries
4. Instalar: Meta XR All-in-One SDK
```

### Build Settings (Android / Meta Quest)
```
Platform:            Android
Texture Compression: ASTC
Min API Level:       Android 10 (Level 29)
Target Architecture: ARM64
Graphics API:        Vulkan
```

### XR Plugin Management
```
Plataforma Android → Oculus ✓
Stereo Rendering:  Multiview
Initialize XR:     On Startup ✓
```

---

## 🎮 Controles (PC / Editor)

| Tecla | Ação |
|-------|------|
| `W A S D` | Mover pelo museu |
| `Mouse` | Girar câmera |
| `Shift` | Correr |
| `E` | Interagir com placa |
| `ESC` | Pausar |

---

## 🏗️ Hierarquia da Cena Unity

```
Museu_Robotica [Scene]
├── [--- MANAGEMENT ---]
│   ├── EventSystem
│   └── GameManager
├── [--- PLAYER ---]
│   └── XR Origin (Action Based)
│       ├── Camera Offset
│       │   └── Main Camera
│       ├── LeftHand Controller
│       └── RightHand Controller
├── [--- ENVIRONMENT ---]
│   ├── Hall_Entrada
│   ├── Sala1_Automatos_SeculoXVIII
│   ├── Sala2_Robos_Industriais
│   ├── Sala3_IA_Sensores
│   ├── Sala4_Robotica_Moderna
│   ├── Sala5_Futuro
│   └── Corredores
├── [--- INTERACTABLES ---]
│   ├── Placa_Sala1 (XR Simple Interactable)
│   ├── Placa_Sala2
│   ├── Placa_Sala3
│   ├── Placa_Sala4
│   └── Placa_Sala5
├── [--- AUDIO ---]
│   └── AudioManager (Museu_Ambience loop)
└── [--- ILUMINAÇÃO ---]
    ├── Directional_Light
    └── Ambient_Light_Controller
```

---

## 📸 Fontes de Assets e Imagens

| Recurso | Fonte | Licença |
|---------|-------|---------|
| Autômato histórico | [Wikimedia Commons](https://commons.wikimedia.org) | CC-BY / Público |
| Tear de Jacquard | [Smithsonian Open Access](https://si.edu/openaccess) | CC0 |
| Unimate 1961 | [Wikimedia Commons](https://commons.wikimedia.org) | Domínio público |
| ASIMO Honda | [Wikimedia Commons](https://commons.wikimedia.org) | CC-BY |
| Spot / Atlas | [Boston Dynamics Press](https://bostondynamics.com) | Press use |
| Robot Arm (3D) | [Unity Asset Store](https://assetstore.unity.com) | Gratuito |
| Skybox HDRI | [Unity Asset Store](https://assetstore.unity.com) | Gratuito |
| Áudio ambiente | [Mixkit](https://mixkit.co) | Licença gratuita |

---

## 📄 Documentação

- 📋 [Relatório Técnico Completo](./docs/Relatorio_Tecnico.pdf)
- 🏗️ [Hierarquia Detalhada da Cena](./docs/hierarquia_cena.md)
- 🖼️ [Fontes e Créditos dos Assets](./docs/fontes_assets.md)

---

## 🚀 Melhorias Futuras

- [ ] Interação Gaze: olhar para objeto por 2s exibe informações
- [ ] Multiplayer com Photon PUN2
- [ ] Narração por Text-to-Speech (acessibilidade)
- [ ] WebXR para acesso via navegador
- [ ] Integração Web3 / NFT de visitante (alinhado à Residência TIC 29)

---

## 📚 Referências

- CRAIG, John J. *Introduction to Robotics*. Pearson, 2004.
- SICILIANO, Bruno et al. *Robotics: Modelling, Planning and Control*. Springer, 2009.
- NOCKS, Lisa. *The Robot: The Life Story of a Technology*. Greenwood, 2007.
- Unity Technologies. [Unity 6 Docs](https://docs.unity3d.com)
- Meta Platforms. [Meta XR SDK Docs](https://developer.oculus.com)

---

<div align="center">
<sub>Desenvolvido por <b>Alanio Ferreira de Lima</b> · Web 3.0 | Residência em TIC 29 · 2026</sub>
</div>
