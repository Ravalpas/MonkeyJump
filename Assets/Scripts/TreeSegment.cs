using UnityEngine;

public enum BranchSide
{
    None,
    Left,
    Right,
    Both
}

public class TreeSegment : MonoBehaviour
{
    public BranchSide branchSide = BranchSide.None;
}
