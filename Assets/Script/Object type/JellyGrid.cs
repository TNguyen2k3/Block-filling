using System.Collections.Generic;
using UnityEngine;

public enum JellyShape
{
    OneByOne,
    OneByTwoHorizontal,
    OneByTwoVertical,
    TwoByTwo
}
[System.Serializable]
public class JellyGrid
{
    public int Width;
    public int Height;
    public JellyBlock[,] Blocks; // 2 dimension matrix
    public JellyGrid(int width, int height)
    {
        Width = width;
        Height = height;
        Blocks = new JellyBlock[height, width];

        for (int x = 0; x < height; x++)
        {
            for (int y = 0; y < width; y++)
            {
                Blocks[x, y] = new JellyBlock();
            }
        }
    }
    public void AddBlock(JellyBlock block, Vector2Int index)
    {
        if (index.x < 0 || index.x >= Width || index.y < 0 || index.y >= Height) return;
        Blocks[index.y, index.x] = block; // row = y, col = x
    }
}

public class JellySubShape
{
    public JellyShape Shape;   // 1x1, 1x2H, 1x2V, 2x2
    public Color ShapeColor;    // màu jelly
    public Vector2Int Offset;  // offset so với Position (theo subcell)
    public JellyBlock ParentBlock; // thêm dòng này
    public List<Vector2Int> Cells;
    public JellySubShape(JellyShape shape, Vector2Int pos, List<Color> colors)
    {
        // Debug.Log($"Before pick: colors={colors.Count}");
        Shape = shape;
        Offset = pos;
        int randomColor = Random.Range(0, colors.Count);
        ShapeColor = colors[randomColor];
        colors.RemoveAt(randomColor);
        // Debug.Log($"After pick: colors={colors.Count}");

    }
    public List<Vector2Int> GetCells()
    {
        List<Vector2Int> cells = new();
        switch (Shape)
        {
            case JellyShape.OneByOne:
                cells.Add(Offset);
                break;
            case JellyShape.OneByTwoHorizontal:
                cells.Add(Offset);
                cells.Add(Offset + new Vector2Int(1, 0));
                break;
            case JellyShape.OneByTwoVertical:
                cells.Add(Offset);
                cells.Add(Offset + new Vector2Int(0, 1));
                break;
            case JellyShape.TwoByTwo:
                cells.Add(Offset);
                cells.Add(Offset + new Vector2Int(1, 0));
                cells.Add(Offset + new Vector2Int(0, 1));
                cells.Add(Offset + new Vector2Int(1, 1));
                break;
        }
        return cells;
    }
}

public static class ColorPool
{
    public static List<Color> allColors = new()
    {
        Color.cyan, Color.green, Color.white, Color.magenta, Color.yellow
    };
}

public class JellyBlock
{
    public Vector2Int Position; // tọa độ ô lớn trong grid
    public List<JellySubShape> SubShapes = new List<JellySubShape>();
    public byte Status; // 0 is empty, 1 is filled, 2 is blocked
    public int BlockType;
    public JellyBlock(byte type, List<JellySubShape> subShapes = null)
    {
        Status = type;
        SubShapes = subShapes;
    }

    public JellyBlock(Vector2Int pos)
    {
        Position = pos;
    }
    public JellyBlock()
    {
        Status = 0;
    }

    public JellyBlock(byte type, int blockType)
    {
        Status = type;
        BlockType = blockType;
        SubShapes = new List<JellySubShape>();
        if (type != 1) return;
        List<Color> allColors = new List<Color>(ColorPool.allColors);
        switch (blockType)
        {
            case 1:
                SubShapes.Add(new JellySubShape(JellyShape.OneByOne, new Vector2Int(0, 0), allColors));
                // Debug.Log($"Add 1: {SubShapes.Count}");
                SubShapes.Add(new JellySubShape(JellyShape.OneByOne, new Vector2Int(0, 1), allColors));
                // Debug.Log($"Add 2: {SubShapes.Count}");
                SubShapes.Add(new JellySubShape(JellyShape.OneByOne, new Vector2Int(1, 0), allColors));
                // Debug.Log($"Add 3: {SubShapes.Count}");
                SubShapes.Add(new JellySubShape(JellyShape.OneByOne, new Vector2Int(1, 1), allColors));
                // Debug.Log($"Add 4: {SubShapes.Count}");
                break;
            case 2:
                // 1x 2x2
                SubShapes.Add(new JellySubShape(JellyShape.TwoByTwo, new Vector2Int(0, 0), allColors));
                break;
            case 3:
                // 1x 1x2H(bot), 2x 1x1
                SubShapes.Add(new JellySubShape(JellyShape.OneByTwoHorizontal, new Vector2Int(0, 0), allColors));
                SubShapes.Add(new JellySubShape(JellyShape.OneByOne, new Vector2Int(0, 1), allColors));
                SubShapes.Add(new JellySubShape(JellyShape.OneByOne, new Vector2Int(1, 1), allColors));
                break;
            case 4:
                // 2x 1x1, 1x 1x2H(top)
                SubShapes.Add(new JellySubShape(JellyShape.OneByOne, new Vector2Int(0, 0), allColors));
                SubShapes.Add(new JellySubShape(JellyShape.OneByOne, new Vector2Int(1, 0), allColors));
                SubShapes.Add(new JellySubShape(JellyShape.OneByTwoHorizontal, new Vector2Int(0, 1), allColors));
                break;
            case 5:
                // 2x 1x2H
                SubShapes.Add(new JellySubShape(JellyShape.OneByTwoHorizontal, new Vector2Int(0, 0), allColors));
                SubShapes.Add(new JellySubShape(JellyShape.OneByTwoHorizontal, new Vector2Int(0, 1), allColors));
                break;
            case 6:
                // 1x 1x2V left, 2x 1x1
                SubShapes.Add(new JellySubShape(JellyShape.OneByTwoVertical, new Vector2Int(0, 0), allColors));
                SubShapes.Add(new JellySubShape(JellyShape.OneByOne, new Vector2Int(1, 0), allColors));
                SubShapes.Add(new JellySubShape(JellyShape.OneByOne, new Vector2Int(1, 1), allColors));
                break;
            case 7:
                // 1x 1x2V right, 2x 1x1
                SubShapes.Add(new JellySubShape(JellyShape.OneByTwoVertical, new Vector2Int(1, 0), allColors));
                SubShapes.Add(new JellySubShape(JellyShape.OneByOne, new Vector2Int(0, 0), allColors));
                SubShapes.Add(new JellySubShape(JellyShape.OneByOne, new Vector2Int(0, 1), allColors));
                break;
            case 8:
                // 2x 1x2V
                SubShapes.Add(new JellySubShape(JellyShape.OneByTwoVertical, new Vector2Int(0, 0), allColors));
                SubShapes.Add(new JellySubShape(JellyShape.OneByTwoVertical, new Vector2Int(1, 0), allColors));
                break;
        }
        // Gán ParentBlock cho từng subshape
        foreach (var sub in SubShapes)
        {
            sub.ParentBlock = this;
        }
    }
}