using System.Collections.Generic;
using UnityEngine;

public class TreeManager : MonoBehaviour
{
    [Header("Prefaby segmentów")]
    public TreeSegment segmentLeftPrefab;
    public TreeSegment segmentRightPrefab;
    public TreeSegment segmentBothPrefab;

    [Header("Ustawienia drzewa")]
    public int initialSegments = 8;
    public float segmentHeight = 2.2f;
    public float startY = -4f;

    [Header("Bezpieczny start")]
    [Tooltip("Który segment od dołu (0 = najniższy) znajduje się przy starcie małpy. 2 = trzeci od dołu.")]
    public int monkeyStartSegmentIndex = 2;   // 0 = dół, 1 = drugi, 2 = trzeci

    private List<TreeSegment> segments = new List<TreeSegment>();

    private void Start()
    {
        RegenerateTree();
    }

    /// <summary>
    /// Usuwa stare segmenty i generuje drzewo od nowa (używane przy starcie i restarcie gry).
    /// </summary>
    public void RegenerateTree()
    {
        // usuń stare segmenty
        foreach (var s in segments)
        {
            if (s != null)
                Destroy(s.gameObject);
        }
        segments.Clear();

        // wygeneruj od nowa
        float y = startY;
        for (int i = 0; i < initialSegments; i++)
        {
            BranchSide side;

            // 👇 TUTAJ ROBIMY BEZPIECZNY SEGMENT DLA MAŁPY
            if (i == monkeyStartSegmentIndex)
            {
                // losujemy TYLKO między Left i Both (żadnego Right)
                side = GetSafeMonkeyStartSide();
            }
            else
            {
                side = GetRandomBranchSide();
            }

            TreeSegment seg = SpawnSegment(side, y);
            segments.Add(seg);
            y += segmentHeight;
        }
    }

    TreeSegment SpawnSegment(BranchSide side, float y)
    {
        TreeSegment prefab = segmentLeftPrefab;

        switch (side)
        {
            case BranchSide.Left:
                prefab = segmentLeftPrefab;
                break;
            case BranchSide.Right:
                prefab = segmentRightPrefab;
                break;
            case BranchSide.Both:
                prefab = segmentBothPrefab;
                break;
            case BranchSide.None:
                prefab = segmentBothPrefab; // tymczasowo, jeśli nie masz pnia bez gałęzi
                break;
        }

        TreeSegment seg = Instantiate(prefab, new Vector3(0f, y, 0f), Quaternion.identity, transform);
        seg.branchSide = side;
        return seg;
    }

    // zwykłe losowanie: Left / Right / Both
    BranchSide GetRandomBranchSide()
    {
        int r = Random.Range(0, 3); // 0,1,2

        if (r == 0) return BranchSide.Left;
        if (r == 1) return BranchSide.Right;
        return BranchSide.Both;
    }

    // 👉 specjalne losowanie dla segmentu startowego małpy:
    // tylko Left albo Both (gałąź po lewej jest ZAWSZE)
    BranchSide GetSafeMonkeyStartSide()
    {
        // 0 = Left, 1 = Both
        int r = Random.Range(0, 2);
        return (r == 0) ? BranchSide.Left : BranchSide.Both;
    }

    public void AdvanceTree()
    {
        // wszystkie segmenty przesuwamy w dół
        foreach (TreeSegment seg in segments)
        {
            seg.transform.position += Vector3.down * segmentHeight;
        }

        // usuwamy najniższy
        TreeSegment bottom = segments[0];
        segments.RemoveAt(0);
        Destroy(bottom.gameObject);

        // dodajemy nowy na górze (tam już może być dowolny układ gałęzi)
        TreeSegment top = segments[segments.Count - 1];
        float newY = top.transform.position.y + segmentHeight;
        BranchSide newSide = GetRandomBranchSide();
        TreeSegment newSeg = SpawnSegment(newSide, newY);
        segments.Add(newSeg);
    }

    public TreeSegment GetSegmentAtMonkeyLevel(float monkeyY)
    {
        TreeSegment closest = null;
        float minDist = Mathf.Infinity;

        foreach (TreeSegment seg in segments)
        {
            float d = Mathf.Abs(seg.transform.position.y - monkeyY);
            if (d < minDist)
            {
                minDist = d;
                closest = seg;
            }
        }

        return closest;
    }
}
