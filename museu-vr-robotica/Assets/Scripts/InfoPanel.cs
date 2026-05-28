// ============================================================
//  InfoPanel.cs
//  Museu VR da Evolução da Robótica
//  Aluno: Alanio Ferreira de Lima | Residência em TIC 29
//
//  Descrição:
//  Detecta quando o jogador olha para uma placa (Raycast)
//  e exibe um painel com informações do robô.
//  Funciona tanto no PC (modo Editor) quanto no Meta Quest.
//
//  Como usar:
//  1. Adicione este script ao GameObject da placa de cada robô.
//  2. Preencha os campos no Inspector.
//  3. Crie um Canvas WorldSpace com o painel e atribua em "painelInfo".
// ============================================================

using UnityEngine;
using TMPro;

public class InfoPanel : MonoBehaviour
{
    // ── Dados do robô (preencher no Inspector) ───────────────

    [Header("Informações do Robô")]
    [Tooltip("Nome do robô exibido no painel")]
    public string nomeRobo = "Unimate";

    [Tooltip("Ano de criação / apresentação")]
    public string anoRobo = "1961";

    [Tooltip("Descrição breve do robô")]
    [TextArea(3, 6)]
    public string descricaoRobo =
        "Primeiro robô industrial da história.\n" +
        "Instalado na linha de montagem da General Motors.\n" +
        "Realizava soldagem e manipulação de peças fundidas.";

    [Tooltip("Criador / empresa")]
    public string criador = "George Devol & Joseph Engelberger";

    // ── Referências de UI ─────────────────────────────────────

    [Header("Painel de Informações (Canvas WorldSpace)")]
    [Tooltip("Objeto do painel a exibir/ocultar")]
    public GameObject painelInfo;

    [Tooltip("Texto do nome do robô (TextMeshPro)")]
    public TextMeshPro textoNome;

    [Tooltip("Texto da descrição (TextMeshPro)")]
    public TextMeshPro textoDescricao;

    // ── Configurações de detecção ─────────────────────────────

    [Header("Configurações de Detecção")]
    [Tooltip("Distância máxima do Raycast para ativar o painel (metros)")]
    public float distanciaAtivacao = 3.0f;

    [Tooltip("Segundos olhando para a placa antes de abrir o painel (modo Gaze)")]
    public float tempoGaze = 1.5f;

    // ── Variáveis internas ────────────────────────────────────
    private bool  _painelAberto   = false;
    private float _tempoOlhando   = 0f;
    private Camera _camera;

    // ── Inicialização ─────────────────────────────────────────
    private void Start()
    {
        _camera = Camera.main;

        // Preenche os textos do painel com os dados do Inspector
        if (textoNome != null)
            textoNome.text = $"{nomeRobo}  ({anoRobo})";

        if (textoDescricao != null)
            textoDescricao.text = $"{descricaoRobo}\n\n<size=60%>Criador: {criador}</size>";

        // Garante que o painel começa oculto
        if (painelInfo != null)
            painelInfo.SetActive(false);
    }

    // ── Loop principal ────────────────────────────────────────
    private void Update()
    {
        DetectarOlhar();

        // Tecla E também abre/fecha o painel (conveniência no PC)
        if (Input.GetKeyDown(KeyCode.E) && _EstaOlhando())
            AlternarPainel();
    }

    // ── Detecção por Raycast (Gaze) ───────────────────────────
    private void DetectarOlhar()
    {
        if (_EstaOlhando())
        {
            _tempoOlhando += Time.deltaTime;

            // Abre automaticamente após tempoGaze segundos olhando
            if (_tempoOlhando >= tempoGaze && !_painelAberto)
                AbrirPainel();
        }
        else
        {
            _tempoOlhando = 0f;

            // Fecha o painel se o jogador desviar o olhar
            if (_painelAberto)
                FecharPainel();
        }
    }

    // ── Verifica se o jogador está olhando para esta placa ────
    private bool _EstaOlhando()
    {
        if (_camera == null) return false;

        // Raycast do centro da câmera para frente
        Ray ray = new Ray(_camera.transform.position,
                          _camera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, distanciaAtivacao))
            return hit.collider.gameObject == gameObject;

        return false;
    }

    // ── Controle do painel ────────────────────────────────────
    public void AbrirPainel()
    {
        _painelAberto = true;
        if (painelInfo != null) painelInfo.SetActive(true);
        Debug.Log($"[InfoPanel] Painel aberto: {nomeRobo}");
    }

    public void FecharPainel()
    {
        _painelAberto = false;
        if (painelInfo != null) painelInfo.SetActive(false);
    }

    public void AlternarPainel()
    {
        if (_painelAberto) FecharPainel();
        else               AbrirPainel();
    }
}
