# Hierarquia Detalhada da Cena Unity

**Projeto:** Museu VR da Evolução da Robótica  
**Aluno:** Alanio Ferreira de Lima | Residência em TIC 29  
**Cena:** `Assets/Scenes/Museu_Principal.unity`

---

## Diagrama completo da Hierarchy Window

```
Museu_Robotica [Scene Root]
│
├── [--- MANAGEMENT ---]
│   ├── EventSystem                    (Canvas/Input)
│   └── GameManager                    (Script: GameManager.cs)
│
├── [--- PLAYER ---]
│   └── XR Origin (Action Based)       (Meta XR SDK)
│       ├── Camera Offset
│       │   └── Main Camera            (Camera + AudioListener)
│       ├── LeftHand Controller        (XR Controller)
│       └── RightHand Controller       (XR Controller)
│
├── [--- ENVIRONMENT ---]
│   │
│   ├── Hall_Entrada
│   │   ├── Chao_Hall                  (Plane | Mat_Chao_Museu)
│   │   ├── Parede_Norte               (Cube reescalado)
│   │   ├── Parede_Sul                 (Cube reescalado)
│   │   ├── Parede_Leste               (Cube reescalado)
│   │   ├── Parede_Oeste               (Cube reescalado)
│   │   ├── Teto_Hall                  (Plane invertido)
│   │   ├── Skybox_Controller          (Camera + Skybox Mat)
│   │   └── Painel_BemVindo            (Canvas WorldSpace)
│   │       └── Texto_BemVindo         (TextMeshPro)
│   │
│   ├── Sala1_Automatos_SeculoXVIII
│   │   ├── Chao_Sala1                 (Plane | Mat_Chao_Museu)
│   │   ├── Paredes_Sala1              (4x Cube)
│   │   ├── Relogio_Engrenagem         (Cylinder + Torus array)
│   │   │   └── Placa_Relogio          (XR Interactable | InfoPanel.cs)
│   │   ├── Boneco_Articulado          (Capsules + Spheres)
│   │   │   └── Placa_Boneco           (XR Interactable | InfoPanel.cs)
│   │   ├── Tear_Jacquard              (Cube frame + Planes)
│   │   │   └── Placa_Tear             (XR Interactable | InfoPanel.cs)
│   │   ├── Painel_Sala1               (Canvas WorldSpace | imagem histórica)
│   │   └── PointLight_Sala1           (cor: #A8C8FF, intensidade 0.8)
│   │
│   ├── Sala2_Robos_Industriais
│   │   ├── Chao_Sala2                 (Plane | Mat_Chao_Museu)
│   │   ├── Paredes_Sala2              (4x Cube)
│   │   ├── BracoRobotico_Unimate      (Asset gratuito / Cylinders)
│   │   │   ├── Base_Unimate
│   │   │   ├── Ombro_Unimate
│   │   │   ├── Cotovelo_Unimate
│   │   │   ├── Pulso_Unimate
│   │   │   └── Garra_Unimate
│   │   ├── Esteira_Industrial         (Plane + Cubes em sequência)
│   │   ├── Tocha_Soldagem             (Cylinder | Material emissivo)
│   │   ├── Placa_Unimate_1961         (XR Interactable | InfoPanel.cs)
│   │   ├── Painel_Sala2               (Canvas WorldSpace)
│   │   └── PointLight_Sala2           (cor: #FFE0A0, intensidade 1.0)
│   │
│   ├── Sala3_IA_Sensores
│   │   ├── Chao_Sala3                 (Plane)
│   │   ├── Paredes_Sala3              (4x Cube)
│   │   ├── Humanoide_ASIMO            (Mixamo / Sketchfab CC-BY)
│   │   │   └── Placa_ASIMO            (XR Interactable | InfoPanel.cs)
│   │   ├── Roomba_Robot               (Cylinder achatado)
│   │   │   └── Placa_Roomba           (XR Interactable | InfoPanel.cs)
│   │   ├── Camera_VisaoComputacional  (Cube + Sphere)
│   │   ├── Painel_Sala3               (Canvas WorldSpace)
│   │   └── PointLight_Sala3           (cor: #FFFFFF, intensidade 0.9)
│   │
│   ├── Sala4_Robotica_Moderna
│   │   ├── Chao_Sala4                 (Plane)
│   │   ├── Paredes_Sala4              (4x Cube)
│   │   ├── Spot_BostonDynamics        (Sketchfab CC-BY / Capsules)
│   │   │   └── Placa_Spot             (XR Interactable | InfoPanel.cs)
│   │   ├── Cobot_UR10                 (Asset Store / Cylinders)
│   │   │   └── Placa_Cobot            (XR Interactable | InfoPanel.cs)
│   │   ├── Drone_Industrial           (Spheres + Cylinders)
│   │   │   └── Placa_Drone            (XR Interactable | InfoPanel.cs)
│   │   ├── Exoesqueleto_Membro        (Capsules articuladas)
│   │   ├── Painel_Sala4               (Canvas WorldSpace)
│   │   └── PointLight_Sala4           (cor: #FFD080, intensidade 1.1)
│   │
│   ├── Sala5_Futuro
│   │   ├── Chao_Sala5                 (Plane | Mat especial)
│   │   ├── Paredes_Sala5              (4x Cube | Material futurista)
│   │   ├── TeslaBot_Humanoide         (Capsules + Spheres | cor prata)
│   │   │   └── Placa_TeslaBot         (XR Interactable | InfoPanel.cs)
│   │   ├── Atlas_Eletrico             (Sketchfab / Primitivos)
│   │   │   └── Placa_Atlas            (XR Interactable | InfoPanel.cs)
│   │   ├── Nanobos_Cluster            (Esferas 0.05 scale array)
│   │   ├── Interface_Neural           (Semiesfera + conectores)
│   │   ├── Painel_Sala5               (Canvas WorldSpace)
│   │   └── PointLight_Sala5           (cor: #80FFFF, intensidade 0.7)
│   │
│   └── Corredores
│       ├── Corredor_Principal         (Plane + 2x Cube paredes)
│       ├── Seta_Sala1                 (Quad | textura seta)
│       ├── Seta_Sala2                 (Quad | textura seta)
│       ├── Seta_Sala3                 (Quad | textura seta)
│       ├── Seta_Sala4                 (Quad | textura seta)
│       └── Seta_Sala5                 (Quad | textura seta)
│
├── [--- AUDIO ---]
│   └── AudioManager
│       └── Museu_Ambience             (AudioSource | loop | vol: 0.3)
│
└── [--- ILUMINAÇÃO ---]
    ├── Directional_Light              (Intensidade: 1.2 | Cor: #FFF5E0)
    └── Ambient_Light_Controller       (Environment Lighting: Skybox)
```

---

## Notas de implementação

- Todos os GameObjects seguem nomenclatura `NomePascalCase_Identificador`
- Prefabs de cada sala ficam em `Assets/Prefabs/`
- Materiais em `Assets/Materials/` com prefixo `Mat_`
- Texturas em `Assets/Textures/` com prefixo `Tex_`
