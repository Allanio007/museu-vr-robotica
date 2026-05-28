// ============================================================
//  GameManager.cs
//  Museu VR da Evolução da Robótica
//  Aluno: Alanio Ferreira de Lima | Residência em TIC 29
//
//  Descrição:
//  Gerenciador central da cena. Controla:
//  - Áudio ambiente do museu
//  - Rastreamento de salas visitadas
//  - Estado geral da experiência VR
//
//  Padrão: Singleton (uma única instância na cena)
// ============================================================

using UnityEngine;

public class GameManager : MonoBehaviour
{
    // ── Singleton ─────────────────────────────────────────────
    public static GameManager Instance { get; private set; }

    // ── Configurações de Áudio ────────────────────────────────

    [Header("Áudio Ambiente")]
    [Tooltip("AudioSource com clip de ambiente de museu")]
    public AudioSource audioAmbiente;

    [Tooltip("Volume do áudio ambiente (0 a 1)")]
    [Range(0f, 1f)]
    public float volumeAmbiente = 0.3f;

    // ── Rastreamento de Progresso ─────────────────────────────

    [Header("Salas do Museu")]
    [Tooltip("Nomes das 5 salas (para rastreamento de visitas)")]
    public string[] nomesSalas = new string[]
    {
        "Hall de Entrada",
        "Sala 1 — Autômatos (Séc. XVIII)",
        "Sala 2 — Robôs Industriais (1961–1980)",
        "Sala 3 — IA e Sensores (1990–2005)",
        "Sala 4 — Robótica Moderna (2010–2024)",
        "Sala 5 — O Futuro da Robótica"
    };

    // ── Estado interno ────────────────────────────────────────
    private bool[] _salasVisitadas;
    private int    _totalSalasVisitadas = 0;

    // ── Inicialização ─────────────────────────────────────────
    private void Awake()
    {
        // Garante que só existe uma instância (Singleton)
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // persiste entre cenas

        // Inicializa array de controle de salas visitadas
        _salasVisitadas = new bool[nomesSalas.Length];
    }

    private void Start()
    {
        IniciarAudioAmbiente();
        Debug.Log("[GameManager] Museu VR iniciado. Bem-vindo à Evolução da Robótica!");
    }

    // ── Controle de Áudio ─────────────────────────────────────
    private void IniciarAudioAmbiente()
    {
        if (audioAmbiente == null)
        {
            Debug.LogWarning("[GameManager] AudioSource de ambiente não atribuído.");
            return;
        }

        audioAmbiente.volume = volumeAmbiente;
        audioAmbiente.loop   = true;
        audioAmbiente.Play();
    }

    public void SetarVolumeAmbiente(float volume)
    {
        volumeAmbiente = Mathf.Clamp01(volume);
        if (audioAmbiente != null)
            audioAmbiente.volume = volumeAmbiente;
    }

    // ── Rastreamento de Salas ─────────────────────────────────

    /// <summary>
    /// Registra que o jogador visitou uma sala.
    /// Chamar pelo trigger de cada sala (OnTriggerEnter).
    /// </summary>
    /// <param name="indiceSala">Índice da sala (0 = Hall, 1–5 = salas)</param>
    public void RegistrarVisitaSala(int indiceSala)
    {
        if (indiceSala < 0 || indiceSala >= _salasVisitadas.Length)
        {
            Debug.LogWarning($"[GameManager] Índice de sala inválido: {indiceSala}");
            return;
        }

        if (!_salasVisitadas[indiceSala])
        {
            _salasVisitadas[indiceSala] = true;
            _totalSalasVisitadas++;
            Debug.Log($"[GameManager] Visitou: {nomesSalas[indiceSala]} " +
                      $"({_totalSalasVisitadas}/{nomesSalas.Length} salas)");
        }
    }

    public int TotalSalasVisitadas()  => _totalSalasVisitadas;
    public bool SalaFoiVisitada(int i) => i >= 0 && i < _salasVisitadas.Length
                                         && _salasVisitadas[i];

    // ── Utilitários ───────────────────────────────────────────
    public void SairAplicacao()
    {
        Debug.Log("[GameManager] Encerrando experiência VR.");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
