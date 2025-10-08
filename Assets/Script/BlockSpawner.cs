using UnityEngine;
using System.Collections.Generic;

public class BlockSpawner : MonoBehaviour
{
    [SerializeField] private Transform _spawnParent;   // nơi để hiển thị 3 block cho player
    [SerializeField] private GameObject _jellyPrefab;  // prefab cơ bản (cube jelly)
    [SerializeField] private int _maxBlocks = 3;
    private List<GameObject> _spawnedBlocks;
    [SerializeField] GameManager _jellySpawner;

    void Start()
    {
        _spawnedBlocks = new List<GameObject>(3);
        for (int i = 0; i < _maxBlocks; i++)
        {
            _spawnedBlocks.Add(null);
        }
        SpawnInitialBlocks();
    }
    public void SpawnInitialBlocks()
    {
        for (int i = 0; i < _maxBlocks; i++)
        {
            SpawnRandomBlock();
        }
    }

    public void SpawnRandomBlock()
    {
        
        for (int i = 0; i < _spawnedBlocks.Count; i++)
        {
            // random block type (ví dụ 1x1, 1x2, 2x2...)
            int blockType = Random.Range(1, 9);

            JellyBlock newBlock = new JellyBlock((byte)1, blockType);
            // Debug.Log("There are " + newBlock.SubShapes.Count + " subshapes in this block");
            if (_spawnedBlocks[i] == null)
            {
                Vector3 spawnPos = _spawnParent.position + new Vector3(i * 3f, -4, 0);

                GameObject blockObj = BuildBlockObject(newBlock, spawnPos, _spawnParent);
                _spawnedBlocks[i] = blockObj;
            }
        }  
    }

    public void OnBlockPlaced(GameObject block)
    {
        
        for (int i = 0; i < _spawnedBlocks.Count; i++)
        {
            if (_spawnedBlocks[i] == block) _spawnedBlocks[i] = null;
        }
        SpawnRandomBlock();
    }

    /// <summary>
    /// Tạo block từ JellyBlock (dựa trên subShapes)
    /// </summary>
    GameObject BuildBlockObject(JellyBlock block, Vector3 basePos, Transform parent)
    {
        GameObject container = new GameObject("Block_" + block.BlockType);
        container.transform.SetParent(parent);
        container.transform.position = basePos;
        // Debug.Log($"There are {block.SubShapes.Count} subshapes in this block while building, instanceID={block.GetHashCode()}");
        foreach (var sub in block.SubShapes)
        {
            Vector3 spawnPos = basePos + new Vector3(sub.Offset.x, sub.Offset.y, 0);
            GameObject obj = Instantiate(_jellyPrefab, spawnPos, Quaternion.identity, container.transform);

            obj.transform.localScale = GetShapeScale(sub.Shape);

            // tô màu
            Renderer r = obj.transform.GetChild(0).GetComponent<Renderer>();
            if (r != null)
                r.material.color = sub.ShapeColor;
        }
        container.AddComponent<DragDropBlock>(); // thêm script drag & drop
        container.GetComponent<DragDropBlock>().GridManager = _jellySpawner;
        container.GetComponent<DragDropBlock>().BlockSpawner = this;
        container.GetComponent<DragDropBlock>().BlockData = block;
        return container;
    }

    Vector3 GetShapeScale(JellyShape shape)
    {
        switch (shape)
        {
            case JellyShape.OneByOne: return new Vector3(1, 1, 1);
            case JellyShape.OneByTwoHorizontal: return new Vector3(2, 1, 1);
            case JellyShape.OneByTwoVertical: return new Vector3(1, 2, 1);
            case JellyShape.TwoByTwo: return new Vector3(2, 2, 1);
        }
        return Vector3.one;
    }
}
