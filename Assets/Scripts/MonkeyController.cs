using System.Collections;
using UnityEngine;

public class MonkeyController : MonoBehaviour
{
    public float leftX = -1.5f;
    public float rightX = 1.5f;
    public float monkeyY = -2f;

    public enum MonkeySide { Left, Right }
    public MonkeySide currentSide = MonkeySide.Left;

    [Header("Drzewo")]
    public TreeManager treeManager;

    [Header("Gameplay")]
    public int score = 0;

    [Header("Grafika postaci")]
    public SpriteRenderer spriteRenderer;

    [Header("Animacja skoku")]
    public float jumpDuration = 0.15f;   // czas skoku lewo/prawo
    public float hopHeight = 0.25f;    // jak wysoko ma³pa siê „unosi”

    private bool isAlive = true;
    private bool isDying = false;
    private bool controlEnabled = false;

    // wewnêtrzne rzeczy do animacji skoku
    private Coroutine jumpCoroutine;
    private bool isJumping = false;
    private float baseY;                 // bazowa wysokoœæ (monkeyY)

    private GameManager gameManager;

    void Start()
    {
        if (treeManager == null)
            treeManager = FindObjectOfType<TreeManager>();

        gameManager = FindObjectOfType<GameManager>();

        baseY = monkeyY;
        SetPosition(currentSide);

        // na wszelki wypadek jeszcze raz wy³¹czamy sterowanie
        controlEnabled = false;

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!controlEnabled || !isAlive || isDying) return;

        // podczas animacji podskoku ignorujemy kolejne klikniêcia
        if (isJumping) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            MonkeySide targetSide = (worldPos.x < 0f) ? MonkeySide.Left : MonkeySide.Right;

            TryJump(targetSide);
        }
    }

    /// <summary>
    /// W³¹cz/wy³¹cz sterowanie skokami (u¿ywane przez GameManager).
    /// </summary>
    public void EnableControl(bool enabled)
    {
        controlEnabled = enabled;
    }

    /// <summary>
    /// Reset stanu ma³py na pocz¹tek nowej gry.
    /// </summary>
    public void ResetForNewGame()
    {
        isAlive = true;
        isDying = false;
        score = 0;
        currentSide = MonkeySide.Left;
        transform.rotation = Quaternion.identity;

        baseY = monkeyY;

        // jeœli jakaœ animacja skoku jeszcze lecia³a – ucinamy
        if (jumpCoroutine != null)
        {
            StopCoroutine(jumpCoroutine);
            jumpCoroutine = null;
        }
        isJumping = false;

        SetPosition(currentSide);
    }

    void SetPosition(MonkeySide side)
    {
        float x = (side == MonkeySide.Left) ? leftX : rightX;
        transform.position = new Vector3(x, monkeyY, 0f);
    }

    void TryJump(MonkeySide targetSide)
    {
        TreeSegment seg = treeManager.GetSegmentAtMonkeyLevel(monkeyY);
        if (seg == null)
        {
            StartDeath(targetSide);
            return;
        }

        bool hasBranchThere = false;

        if (seg.branchSide == BranchSide.Both)
        {
            hasBranchThere = true;
        }
        else if (seg.branchSide == BranchSide.Left && targetSide == MonkeySide.Left)
        {
            hasBranchThere = true;
        }
        else if (seg.branchSide == BranchSide.Right && targetSide == MonkeySide.Right)
        {
            hasBranchThere = true;
        }

        if (!hasBranchThere)
        {
            StartDeath(targetSide);
            return;
        }

        // poprawny skok
        currentSide = targetSide;

        // odpalamy animacjê „hop” zamiast teleportu
        if (jumpCoroutine != null)
        {
            StopCoroutine(jumpCoroutine);
        }
        jumpCoroutine = StartCoroutine(JumpWithHop(currentSide));

        // logika gry zostaje taka jak by³a
        score++;
        treeManager.AdvanceTree();
    }

    void StartDeath(MonkeySide jumpDirection)
    {
        if (isDying) return;

        isAlive = false;
        isDying = true;
        controlEnabled = false;

        // na wszelki wypadek ucinamy animacjê skoku
        if (jumpCoroutine != null)
        {
            StopCoroutine(jumpCoroutine);
            jumpCoroutine = null;
        }
        isJumping = false;

        StartCoroutine(DeathAnimation(jumpDirection));
    }

    IEnumerator DeathAnimation(MonkeySide jumpDirection)
    {
        float dirSign = (jumpDirection == MonkeySide.Left) ? -1f : 1f;

        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;

        Vector3 midPos = startPos + new Vector3(dirSign * 0.5f, 1.0f, 0f);
        Quaternion midRot = Quaternion.Euler(0f, 0f, 20f * dirSign);

        float camBottom = -Camera.main.orthographicSize;
        float endY = camBottom - 2f;
        Vector3 endPos = new Vector3(startPos.x + dirSign * 1.5f, endY, 0f);
        Quaternion endRot = Quaternion.Euler(0f, 0f, 60f * dirSign);

        float upDuration = 0.25f;
        float downDuration = 0.6f;

        float t = 0f;

        // faza 1 – lekki podskok do góry z przechy³em
        while (t < upDuration)
        {
            t += Time.deltaTime;
            float lerp = t / upDuration;
            transform.position = Vector3.Lerp(startPos, midPos, lerp);
            transform.rotation = Quaternion.Lerp(startRot, midRot, lerp);
            yield return null;
        }

        t = 0f;

        // faza 2 – spadanie poza dó³ ekranu
        while (t < downDuration)
        {
            t += Time.deltaTime;
            float lerp = t / downDuration;
            transform.position = Vector3.Lerp(midPos, endPos, lerp);
            transform.rotation = Quaternion.Lerp(midRot, endRot, lerp);
            yield return null;
        }

        if (gameManager != null)
        {
            gameManager.OnMonkeyDeathFinished();
        }
    }

    public void SetSkinSprite(Sprite sprite)
    {
        if (spriteRenderer != null && sprite != null)
        {
            spriteRenderer.sprite = sprite;
        }
    }

    /// <summary>
    /// Animacja poprawnego skoku: przesuniêcie w bok + delikatny „hop” w górê.
    /// </summary>
    private IEnumerator JumpWithHop(MonkeySide targetSide)
    {
        isJumping = true;

        float startX = transform.position.x;
        float targetX = (targetSide == MonkeySide.Left) ? leftX : rightX;

        float t = 0f;
        baseY = monkeyY; // baza wysokoœci – ca³y czas ta sama

        while (t < 1f)
        {
            t += Time.deltaTime / jumpDuration;
            float lerp = Mathf.Clamp01(t);

            float x = Mathf.Lerp(startX, targetX, lerp);
            float yOffset = Mathf.Sin(lerp * Mathf.PI) * hopHeight; // maks na œrodku skoku

            transform.position = new Vector3(x, baseY + yOffset, 0f);

            yield return null;
        }

        // dopinamy idealnie pozycjê koñcow¹
        transform.position = new Vector3(targetX, baseY, 0f);

        isJumping = false;
        jumpCoroutine = null;
    }
}
