using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Linq;
using System.Collections;
using System;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
    }
    [Header("Prefabs / Parents")]
    [SerializeField] private GameObject _jellyPrefab;
    [SerializeField] private Transform _parent;
    [SerializeField] private Transform _blockParent;
    [SerializeField] private Sprite _emptyCellSprite;
    [SerializeField] private Sprite _prohibitedCellSprite;
    

    [Header("Layout")]
    [SerializeField] private float _cellSize = 2f;      // unused in this version, kept for compat
    [SerializeField] private float _subCellSize = 1f;
    public float cellStep = 2.1f;
    public Vector3 origin = Vector3.zero;

    // maps: key = grid cell (x = col, y = row)
    public Dictionary<Vector2Int, Transform> _visualMap = new();
    public Dictionary<Vector2Int, JellySubShape> _subshapeMap = new();

    public JellyGrid Grid;
    [SerializeField] private LevelData _levelData;
    public LevelData LevelData => _levelData;
    [Header("Animations")]
    private const float explosionDuration = 0.25f;
    private const float expandDuration = 0.28f;
    [Header("Actions")]
    public Action<JellySubShape> UpdateTargets;
    [SerializeField] private int _numberOfBlockInCell = 0;

    void Start()
    {
        _levelData = Resources.Load<LevelData>($"LevelData/Level_{PlayerPrefs.GetInt("CurrentLevel", 1)}");
        if (_levelData == null)
        {
            SceneManager.LoadScene("FinishAllLevels");
            return;
        }
        gameObject.transform.position = new Vector3(_levelData.gridSize.x,_levelData.gridSize.y, gameObject.transform.position.z)/2 * cellStep;
        SpawnGrid(_levelData);
    }

    // ---------- helpers to avoid index confusion ----------
    private JellyBlock GetBlock(Vector2Int pos)
    {
        // safe accessor: Grid.Blocks is [row, col] => [y, x]
        return Grid.Blocks[pos.y, pos.x];
    }

    private void SetBlock(Vector2Int pos, JellyBlock block)
    {
        
        Grid.Blocks[pos.y, pos.x] = block;
    }

    private bool InBounds(Vector2Int p)
    {
        // Vector2Int: x = columns (width), y = rows (height)
        return p.x >= 0 && p.x < Grid.Width * 2 && p.y >= 0 && p.y < Grid.Height * 2;
    }

    // ---------- spawn / grid init ----------
    void SpawnGrid(LevelData levelData)
    {
        // assume JellyGrid constructor signature: JellyGrid(rows, cols)
        Grid = new JellyGrid(levelData.gridSize.y, levelData.gridSize.x);

        // Fill all cells (row-major loops but create Vector2Int(col,row))
        for (int row = 0; row < levelData.gridSize.y; row++)
        {
            for (int col = 0; col < levelData.gridSize.x; col++)
            {
                JellyBlock newBlock = new JellyBlock((byte)0, 1); // empty block
                var pos = new Vector2Int(col, row); // x=col, y=row => real position
                newBlock.Position = pos;
                SetBlock(pos, newBlock);
                SpawnBlock(newBlock);
            }
        }

        // Place explicit blocks from levelData.blocks (assume their Position uses same convention: x=col, y=row)
        for (int i = 0; i < levelData.blocks.Count; i++)
        {
            var binfo = levelData.blocks[i];
            var pos = new Vector2Int(binfo.Position.x, binfo.Position.y);
            JellyBlock newBlock = new JellyBlock(binfo.Type, binfo.BlockType);
            newBlock.Position = pos;
            SetBlock(pos, newBlock);
            SpawnBlock(newBlock);
            UpdateNumberOfBlockInCell(1);
        }
    }

    GameObject SpawnShape(Vector3 position, JellyShape shape, Transform parent)
    {
        GameObject obj = Instantiate(_jellyPrefab, position, Quaternion.identity, parent);

        switch (shape)
        {
            case JellyShape.OneByOne:
                obj.transform.localScale = new Vector3(1, 1, 1);
                break;
            case JellyShape.OneByTwoHorizontal:
                obj.transform.localScale = new Vector3(2, 1, 1);
                break;
            case JellyShape.OneByTwoVertical:
                obj.transform.localScale = new Vector3(1, 2, 1);
                break;
            case JellyShape.TwoByTwo:
                obj.transform.localScale = new Vector3(2, 2, 1);
                break;
        }

        return obj;
    }

    void UpdateNumberOfBlockInCell(int delta)
    {
        _numberOfBlockInCell += delta;
        Debug.Log("Number of blocks in cell: " + _numberOfBlockInCell);
        if (_numberOfBlockInCell == Grid.Width * Grid.Height)
        {
            StartCoroutine(WaitingIfThereIsAnExplosion());
            // You can add more logic here for when all cells are filled
        }
        if (_numberOfBlockInCell < 0) _numberOfBlockInCell = 0;
    }

    IEnumerator WaitingIfThereIsAnExplosion()
    {
        // chờ một khoảng thời gian để chắc chắn không có vụ nổ nào đang diễn ra
        yield return new WaitForSeconds(2.0f);
        if (_numberOfBlockInCell == Grid.Width * Grid.Height)
        {
            Debug.Log("All cells are filled! Game Over!");
            PlayerPrefs.SetString("Result", "Lose");
            PlayerPrefs.Save();
            SceneManager.LoadScene("FinishLevel");
            
            // You can add more logic here for when all cells are filled
        }
    }

    void SpawnBlock(JellyBlock block)
    {
        
        // base world position from block.Position (x=col, y=row)
        Vector3 basePos = GridToWorld(block.Position);
        Transform blockContainer = Instantiate(_blockParent, basePos, Quaternion.identity, _parent);
        Debug.Log("Block at " + block.Position + " has status " + block.Status);
        if (block.Status == 0) blockContainer.gameObject.transform.GetChild(0).GetChild(0).GetComponent<Image>().sprite = _emptyCellSprite;
        else if (block.Status == 2) blockContainer.gameObject.transform.GetChild(0).GetChild(0).GetComponent<Image>().sprite = _prohibitedCellSprite;
        for (int i = 0; i < block.SubShapes.Count; i++)
        {
            var sub = block.SubShapes[i];
            // ensure sub knows its parent block
            sub.ParentBlock = block;

            Vector3 spawnPos = basePos + new Vector3(sub.Offset.x * _subCellSize, sub.Offset.y * _subCellSize, 0f);
            GameObject obj = SpawnShape(spawnPos, sub.Shape, blockContainer);

            Vector3 localOffsetPos = new Vector3(sub.Offset.x * _subCellSize, sub.Offset.y * _subCellSize, 0f);

            // đảm bảo object là con của blockContainer và có localPosition chính xác
            obj.transform.SetParent(blockContainer, true);
            obj.transform.localPosition = localOffsetPos;
            // màu
            Renderer r = obj.transform.GetChild(0).GetComponent<Renderer>();
            if (r != null) r.material.color = sub.ShapeColor;
            // map mỗi ô thực tế của subshape về cùng 1 Transform + sub
            foreach (var localCell in sub.GetCells())
            {
                Vector2Int cellPos = block.Position * 2 + localCell;
                _visualMap[cellPos] = obj.transform;
                _subshapeMap[cellPos] = sub;
            }
        }
        ResolvePlacement(block);
    }

    // ---------- coordinate conversions ----------
    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        Vector3 local = worldPos - origin;
        int col = Mathf.RoundToInt(local.x / cellStep);
        int row = Mathf.RoundToInt(local.y / cellStep);
        return new Vector2Int(col, row); // x=col, y=row
    }

    public Vector3 GridToWorld(Vector2Int gridPos)
    {
        return origin + new Vector3(gridPos.x * cellStep, gridPos.y * cellStep, 0f);
    }

    public bool IsSlotAvailable(Vector2Int gridPos)
    {
        if (!InBounds(2 * gridPos)) return false;
        var b = GetBlock(gridPos);
        return b == null || b.Status == 0;
    }

    public bool CheckValidDrop(JellyBlock block, Vector2Int gridPos)
    {
        if (!InBounds(2 * gridPos)) return false;

        var slot = GetBlock(gridPos);
        if (slot != null && slot.Status == 1) return false;
        if (slot != null && slot.Status == 2) return false;

        return true;
    }

    public void PlaceBlock(JellyBlock block, Vector2Int gridPos, GameObject blockGO)
    {
        
        // Debug.Log($"At PlaceBlock: {block.SubShapes.Count} subshapes, instanceID={block.GetHashCode()}");
        if (!CheckValidDrop(block, gridPos))
        {
            Debug.LogWarning("PlaceBlock: invalid pos " + gridPos);
            return;
        }
        UpdateNumberOfBlockInCell(1);
        block.Position = gridPos;
        SetBlock(gridPos, block);

        // set parent reference for subshapes
        foreach (var sub in block.SubShapes)
            sub.ParentBlock = block;

        Vector3 target = GridToWorld(gridPos);
        blockGO.transform.DOMove(target, 0.2f).SetEase(DG.Tweening.Ease.OutBack);
        blockGO.transform.SetParent(this.transform, true);

        for (int i = 0; i < block.SubShapes.Count; i++)
        {
            var sub = block.SubShapes[i];
            Vector2Int cellPos = gridPos * 2 + sub.Offset; // must fix
            Transform child = blockGO.transform.GetChild(i);
            // Debug.Log($"Mapping cell {cellPos} to visual {child.name} and subshape color={sub.ShapeColor}");
            _visualMap[cellPos] = child; 
            _subshapeMap[cellPos] = sub;
        }

        // debug: optional print
        // DebugMapping();

        // Debug.Log($"==== Before Resolve: {_subshapeMap.Count} cells ====");
        // foreach (var kv in _subshapeMap)
        // {
        //     Debug.Log($"Cell {kv.Key} belongs to block {kv.Value.ParentBlock.Position}");
        // }

        ResolvePlacement(block);

        // Debug.Log($"==== After Resolve: {_subshapeMap.Count} cells ====");
        // foreach (var kv in _subshapeMap)
        // {
        //     // Debug.Log($"Cell {kv.Key} belongs to block {kv.Value.ParentBlock.Position}");
        // }
    }

    // ---------- matching / floodfill / explode ----------
    public void ResolvePlacement(JellyBlock placedBlock)
    {
        // snapshot để tránh thay đổi map trong lúc tính cluster (race condition)
        var snapshot = new Dictionary<Vector2Int, JellySubShape>(_subshapeMap);

        var allExplodes = new HashSet<JellySubShape>();
        var affectedBlocks = new HashSet<JellyBlock>();

        foreach (var sub in placedBlock.SubShapes.ToList())
        {
            // start from the sub's base offset (ổn định hơn so với iterate hết cell)
            Vector2Int startCell = placedBlock.Position * 2 + sub.Offset;
            if (!snapshot.ContainsKey(startCell)) continue;

            var cluster = FloodFillCluster(startCell, sub.ShapeColor, snapshot);
            bool containsPlaced = cluster.Exists(s => s.ParentBlock == placedBlock);

            if (cluster.Count >= 2 && containsPlaced)
            {
                foreach (var s in cluster)
                {
                    if (allExplodes.Add(s))
                        affectedBlocks.Add(s.ParentBlock);
                }
            }
        }

        // explode each subshape once (không explode per-cell)
        foreach (var s in allExplodes)
            ExplodeSubshape(s);

        // start delayed expand once per affected block (chờ animation nổ kết thúc)
        foreach (var b in affectedBlocks)
            StartCoroutine(DelayedExpand(b));
    }

    /// <summary>
    /// Flood-fill các subshape liền kề cùng màu
    /// </summary>
    List<JellySubShape> FloodFillCluster(Vector2Int startCell, Color color, IDictionary<Vector2Int, JellySubShape> map)
    {
        var result = new List<JellySubShape>();
        var visited = new HashSet<JellySubShape>();
        var queue = new Queue<JellySubShape>();

        if (!map.TryGetValue(startCell, out var startSub))
            return result;
        if (startSub.ShapeColor != color)
            return result;

        queue.Enqueue(startSub);
        visited.Add(startSub);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            result.Add(current);

            var currentCells = current.GetCells()
                .Select(c => current.ParentBlock.Position * 2 + c)
                .ToList();

            foreach (var kvp in map)
            {
                var neighbor = kvp.Value;
                if (visited.Contains(neighbor)) continue;
                if (neighbor.ShapeColor != color) continue;

                var neighborCells = neighbor.GetCells()
                    .Select(c => neighbor.ParentBlock.Position * 2 + c);

                bool adjacent = currentCells.Any(a =>
                    neighborCells.Any(b =>
                        Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) == 1));

                if (adjacent)
                {
                    queue.Enqueue(neighbor);
                    visited.Add(neighbor);
                }
            }
        }

        return result;
    }
    IEnumerator DelayedExpand(JellyBlock block)
    {
        // chờ cho animation nổ xong (cộng ít cushion)
        yield return new WaitForSeconds(explosionDuration + 0.05f);

        ExpandAfterExplosion(block);

        // chờ cho animation expand hoàn tất trước khi tiếp tục một vòng resolve mới
        yield return new WaitForSeconds(expandDuration + 0.05f);

        // sau khi expand xong: check tiếp cho chain explosions
        ResolvePlacement(block);
    }

    void ExplodeCell(Vector2Int pos)
    {
        // backward-compatible: nếu gọi theo cell, tìm subshape và explode once
        if (!_subshapeMap.TryGetValue(pos, out JellySubShape target)) return;
        ExplodeSubshape(target);
    }

    void ExplodeSubshape(JellySubShape sub)
    {
        GameEffects.Instance.PlayExplosionSfx();
        UpdateTargets?.Invoke(sub);
        if (sub == null) return;
        var parentBlock = sub.ParentBlock;
        if (parentBlock == null) return;
        var block = GetBlock(parentBlock.Position);

        // tìm visual transform (dùng base offset nhất quán)
        Vector2Int baseCell = parentBlock.Position * 2 + sub.Offset;
        _visualMap.TryGetValue(baseCell, out Transform visual);

        // collect all local cells for removal
        var localCells = sub.GetCells().ToList();
        foreach (var lc in localCells)
        {
            Vector2Int cell = parentBlock.Position * 2 + lc;
            _visualMap.Remove(cell);
            _subshapeMap.Remove(cell);
        }

        // animate visual (nếu có) -> scale to zero then destroy
        if (visual != null)
        {
            visual.DOScale(Vector3.zero, explosionDuration).SetEase(Ease.InBack).OnComplete(() =>
            {
                if (visual != null && visual.gameObject != null)
                    Destroy(visual.gameObject);
            });
        }

        // remove sub from block model
        if (block != null)
        {
            block.SubShapes.Remove(sub);

            if (block.SubShapes.Count == 0)
            {
                UpdateNumberOfBlockInCell(-1);
                // remove empty block from grid
                SetBlock(parentBlock.Position, new JellyBlock());
            }
        }
    }

    IEnumerator DelayedExpand(JellyBlock block, JellySubShape exploded)
    {
        // chờ 1 frame để map và removal hoàn tất (ExplodeCell đã remove subshape khỏi block.SubShapes)
        yield return null;
        ExpandAfterExplosion(block, exploded);
    }

    void ExpandAfterExplosion(JellyBlock block, JellySubShape exploded = null)
    {
        const int BLOCK_SIZE = 2;
        var occupied = new HashSet<Vector2Int>();
        foreach (var s in block.SubShapes)
            foreach (var c in s.GetCells())
                occupied.Add(c);

        bool IsInBlock(Vector2Int off) => off.x >= 0 && off.x < BLOCK_SIZE && off.y >= 0 && off.y < BLOCK_SIZE;
        bool IsEmpty(Vector2Int off) => IsInBlock(off) && !occupied.Contains(off);

        bool anyExpanded = false;

        // helper to animate and remap a subshape in-place
        void ApplyExpansion(JellySubShape s, JellyShape newShape, Vector2Int newOffset)
        {
            // find visual transform from old base
            Vector2Int oldBase = s.ParentBlock.Position * 2 + s.Offset;
            _visualMap.TryGetValue(oldBase, out Transform visual);

            // old cells
            var oldLocalCells = s.GetCells().ToList();

            // update model
            s.Offset = newOffset;
            s.Shape = newShape;

            // new cells
            var newLocalCells = s.GetCells().ToList();

            // remove old map entries
            foreach (var old in oldLocalCells)
            {
                var cell = s.ParentBlock.Position * 2 + old;
                _visualMap.Remove(cell);
                _subshapeMap.Remove(cell);
            }

            // assign new map entries to same visual
            foreach (var nw in newLocalCells)
            {
                var cell = s.ParentBlock.Position * 2 + nw;
                _visualMap[cell] = visual;
                _subshapeMap[cell] = s;
                occupied.Add(nw);
            }

            // animate visual: move to new local pos + scale to new size
            if (visual != null)
            {
                Vector3 targetLocal = new Vector3(s.Offset.x * _subCellSize, s.Offset.y * _subCellSize, 0f);
                Vector3 targetScale = Vector3.one;
                switch (s.Shape)
                {
                    case JellyShape.OneByOne: targetScale = new Vector3(1, 1, 1); break;
                    case JellyShape.OneByTwoHorizontal: targetScale = new Vector3(2, 1, 1); break;
                    case JellyShape.OneByTwoVertical: targetScale = new Vector3(1, 2, 1); break;
                    case JellyShape.TwoByTwo: targetScale = new Vector3(2, 2, 1); break;
                }

                // nhẹ rung / overshoot để "núng nính"
                Sequence seq = DOTween.Sequence();
                seq.Join(visual.DOLocalMove(targetLocal, expandDuration).SetEase(Ease.OutBack));
                seq.Join(visual.DOScale(targetScale, expandDuration).SetEase(Ease.OutBack));
            }
        }

        // PASS 1: 1x1 -> 1x2 (ưu tiên ngang)
        foreach (var s in block.SubShapes.ToList())
        {
            var cells = s.GetCells();
            if (cells.Count != 1) continue;

            var baseCell = cells[0];

            if (IsEmpty(baseCell + Vector2Int.right))
            {
                ApplyExpansion(s, JellyShape.OneByTwoHorizontal, baseCell);
                anyExpanded = true;
                continue;
            }
            if (IsEmpty(baseCell + Vector2Int.left))
            {
                ApplyExpansion(s, JellyShape.OneByTwoHorizontal, baseCell + Vector2Int.left);
                anyExpanded = true;
                continue;
            }
            if (IsEmpty(baseCell + Vector2Int.up))
            {
                ApplyExpansion(s, JellyShape.OneByTwoVertical, baseCell);
                anyExpanded = true;
                continue;
            }
            if (IsEmpty(baseCell + Vector2Int.down))
            {
                ApplyExpansion(s, JellyShape.OneByTwoVertical, baseCell + Vector2Int.down);
                anyExpanded = true;
                continue;
            }
        }

        // PASS 2: 1x2 -> 2x2
        foreach (var s in block.SubShapes.ToList())
        {
            var cells = s.GetCells();
            if (cells.Count != 2) continue;

            var a = cells[0];
            var b = cells[1];

            if (a.y == b.y) // horizontal
            {
                var baseCell = a.x <= b.x ? a : b;

                var up1 = baseCell + Vector2Int.up;
                var up2 = baseCell + Vector2Int.up + Vector2Int.right;
                if (IsEmpty(up1) && IsEmpty(up2))
                {
                    ApplyExpansion(s, JellyShape.TwoByTwo, baseCell);
                    anyExpanded = true;
                    continue;
                }

                var down1 = baseCell + Vector2Int.down;
                var down2 = baseCell + Vector2Int.down + Vector2Int.right;
                if (IsEmpty(down1) && IsEmpty(down2))
                {
                    ApplyExpansion(s, JellyShape.TwoByTwo, baseCell + Vector2Int.down);
                    anyExpanded = true;
                    continue;
                }
            }
            else if (a.x == b.x) // vertical
            {
                var baseCell = a.y <= b.y ? a : b;

                var right1 = baseCell + Vector2Int.right;
                var right2 = baseCell + Vector2Int.right + Vector2Int.up;
                if (IsEmpty(right1) && IsEmpty(right2))
                {
                    ApplyExpansion(s, JellyShape.TwoByTwo, baseCell);
                    anyExpanded = true;
                    continue;
                }

                var left1 = baseCell + Vector2Int.left;
                var left2 = baseCell + Vector2Int.left + Vector2Int.up;
                if (IsEmpty(left1) && IsEmpty(left2))
                {
                    ApplyExpansion(s, JellyShape.TwoByTwo, baseCell + Vector2Int.left);
                    anyExpanded = true;
                    continue;
                }
            }
        }

        if (anyExpanded)
        {
            Debug.Log($"ExpandAfterExplosion: block {block.Position} expanded in-place");
        }
    }
}
