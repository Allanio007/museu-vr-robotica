// ============================================================
//  PlayerMovement.cs
//  Museu VR da Evolução da Robótica
//  Aluno: Alanio Ferreira de Lima | Residência em TIC 29
//
//  Descrição:
//  Script de movimentação do jogador no PC (teclado + mouse).
//  Permite explorar o museu com WASD e rotação por mouse,
//  sem necessidade dos óculos Meta Quest (modo Editor/PC).
//
//  Referência Unity: CharacterController + Input System
// ============================================================

using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // ── Configurações expostas no Inspector ──────────────────

    [Header("Velocidade de Movimento")]
    [Tooltip("Velocidade normal de caminhada (m/s)")]
    public float velocidadeCaminhada = 3.0f;

    [Tooltip("Velocidade ao segurar Shift (m/s)")]
    public float velocidadeCorrida = 6.0f;

    [Header("Configurações de Câmera")]
    [Tooltip("Sensibilidade do mouse (0 a 5)")]
    [Range(0.5f, 5.0f)]
    public float sensibilidadeMouse = 2.0f;

    [Tooltip("Ângulo máximo de inclinação vertical da câmera")]
    public float limiteVertical = 80.0f;

    [Header("Referências")]
    [Tooltip("Transform da câmera principal (filho do Player)")]
    public Transform camera;

    // ── Variáveis internas ───────────────────────────────────
    private CharacterController _controller;
    private float _rotacaoVertical = 0f;
    private bool _cursorBloqueado   = false;

    // ── Inicialização ────────────────────────────────────────
    private void Start()
    {
        // Obtém o CharacterController obrigatório
        _controller = GetComponent<CharacterController>();

        if (_controller == null)
        {
            Debug.LogError("[PlayerMovement] CharacterController não encontrado! " +
                           "Adicione o componente ao mesmo GameObject.");
        }

        // Se câmera não foi atribuída, tenta encontrar automaticamente
        if (camera == null)
            camera = Camera.main?.transform;

        // Bloqueia e oculta o cursor ao iniciar
        BloquearCursor(true);
    }

    // ── Loop principal ───────────────────────────────────────
    private void Update()
    {
        // ESC desbloqueia o cursor (pause / menu)
        if (Input.GetKeyDown(KeyCode.Escape))
            BloquearCursor(!_cursorBloqueado);

        // Só processa movimento e câmera com cursor bloqueado
        if (_cursorBloqueado)
        {
            ProcessarMovimento();
            ProcessarRotacaoCamera();
        }
    }

    // ── Movimentação WASD ───────────────────────────────────
    private void ProcessarMovimento()
    {
        // Lê eixos de input horizontal (A/D) e vertical (W/S)
        float horizontal = Input.GetAxis("Horizontal"); // A/D
        float vertical   = Input.GetAxis("Vertical");   // W/S

        // Shift = corrida
        float velocidade = Input.GetKey(KeyCode.LeftShift)
            ? velocidadeCorrida
            : velocidadeCaminhada;

        // Calcula direção relativa ao forward do player
        Vector3 direcao = transform.right   * horizontal
                        + transform.forward * vertical;

        // Aplica gravidade simples
        direcao.y = -2.0f;

        // Move o CharacterController
        _controller.Move(direcao * velocidade * Time.deltaTime);
    }

    // ── Rotação da câmera com mouse ─────────────────────────
    private void ProcessarRotacaoCamera()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadeMouse;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadeMouse;

        // Rotação vertical (câmera — olhar para cima/baixo)
        _rotacaoVertical -= mouseY;
        _rotacaoVertical  = Mathf.Clamp(_rotacaoVertical, -limiteVertical, limiteVertical);
        camera.localRotation = Quaternion.Euler(_rotacaoVertical, 0f, 0f);

        // Rotação horizontal (corpo do player — girar esquerda/direita)
        transform.Rotate(Vector3.up * mouseX);
    }

    // ── Controle do cursor ───────────────────────────────────
    private void BloquearCursor(bool bloquear)
    {
        _cursorBloqueado = bloquear;
        Cursor.lockState = bloquear
            ? CursorLockMode.Locked
            : CursorLockMode.None;
        Cursor.visible = !bloquear;
    }
}
