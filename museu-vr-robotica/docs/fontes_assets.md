# Fontes de Assets e Imagens

**Projeto:** Museu VR da Evolução da Robótica  
**Aluno:** Alanio Ferreira de Lima | Residência em TIC 29

Todos os assets utilizados são gratuitos, de domínio público ou licenciados
sob Creative Commons, compatíveis com uso acadêmico.

---

## Imagens para Painéis Expositivos (Texturas das paredes)

| Sala | Item | URL | Busca | Licença |
|------|------|-----|-------|---------|
| Hall | Linha do tempo robótica | https://commons.wikimedia.org | "Timeline of robotics history" | CC-BY |
| Sala 1 | Autômato The Writer (1774) | https://commons.wikimedia.org | "Jaquet-Droz writer automaton" | Domínio público |
| Sala 1 | Tear de Jacquard (1804) | https://www.si.edu/openaccess | "Jacquard loom mechanism" | CC0 |
| Sala 2 | Unimate na GM (1961) | https://commons.wikimedia.org | "Unimate robot General Motors 1961" | Domínio público |
| Sala 2 | PUMA robótico | https://commons.wikimedia.org | "PUMA industrial robot arm" | CC-BY |
| Sala 3 | ASIMO Honda | https://commons.wikimedia.org | "ASIMO Honda humanoid robot" | CC-BY |
| Sala 3 | Roomba iRobot 2002 | https://commons.wikimedia.org | "iRobot Roomba first generation" | CC-BY |
| Sala 3 | BigDog Boston Dynamics | https://commons.wikimedia.org | "BigDog robot quadruped" | CC-BY |
| Sala 4 | Spot Boston Dynamics | https://bostondynamics.com/spot | Press Media Kit | Press use |
| Sala 4 | Cobot Universal Robots | https://www.universal-robots.com/media | Press Media | Press use |
| Sala 4 | Atlas Elétrico 2024 | https://bostondynamics.com/atlas | Press Media Kit | Press use |
| Sala 5 | Tesla Optimus | https://tesla.com/AI | Press release | Press use |
| Sala 5 | Nanobôs conceitual | https://images.nasa.gov | "nanorobot medical concept" | Domínio público |

---

## Assets 3D

| Asset | Fonte | URL | Licença |
|-------|-------|-----|---------|
| Robot Arm | Unity Asset Store | https://assetstore.unity.com | Gratuito |
| Humanoid Robot | Mixamo (Adobe) | https://www.mixamo.com | Gratuito (uso Unity) |
| ASIMO model | Sketchfab | https://sketchfab.com/search?q=asimo | CC-BY |
| Spot robot | Sketchfab | https://sketchfab.com/search?q=spot+robot | CC-BY |
| Loom Jacquard | Sketchfab | https://sketchfab.com/search?q=jacquard+loom | CC0 |

---

## Áudio

| Asset | Fonte | URL | Licença |
|-------|-------|-----|---------|
| Museum Ambience | Mixkit | https://mixkit.co/free-sound-effects/museum | Gratuito |
| Footsteps | Mixkit | https://mixkit.co/free-sound-effects/footsteps | Gratuito |

---

## Skybox

| Asset | Fonte | URL | Licença |
|-------|-------|-----|---------|
| HDRI Sky (céu azul) | Unity Asset Store | Buscar: "HDRI Sky Free" | Gratuito |
| Procedural Skybox | Built-in Unity | Nativo do Unity | Incluso |

---

## Como usar imagens no Unity como painéis

```
1. Baixar imagem JPG/PNG (res. recomendada: 1024×1024)
2. Assets → Import → arrastar para Assets/Textures/Paineis/
3. Criar GameObject > 3D Object > Quad na parede da sala
4. Criar Material com Shader: Unlit/Texture
5. Aplicar textura ao Material
6. Ajustar escala do Quad proporcional à imagem
7. Adicionar TextMeshPro abaixo com nome e ano do robô
```
