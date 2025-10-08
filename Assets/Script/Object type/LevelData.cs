using UnityEngine;

using System.Collections.Generic;

[System.Serializable]
public class BlockData
{
    public Vector2Int Position; // vị trí block trong grid
    public byte Type;
    public int BlockType;       // loại block (1..8)
    public List<JellySubShape> JellySubShapes = new();

}
[System.Serializable]
public class Target
{
    public int Number;
    public int BlockColor; // 0: cyan, 1: green, 2: white, 3: magenta, 4: yellow
    public Target Clone()
    {
        return new Target
        {
            Number = this.Number,
            BlockColor = this.BlockColor        
        };
    }
}

[CreateAssetMenu(fileName = "LevelData", menuName = "Jelly/LevelData")]
public class LevelData : ScriptableObject
{
    public int levelId;
    public Vector2Int gridSize;
    public List<BlockData> blocks; // danh sách các block trong level
    public List<Target> LevelTarget;
}
