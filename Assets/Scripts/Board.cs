using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Board : MonoBehaviour
{
    public TetronimoData[] tetronimos;
 
    public Piece prefabPiece;
    
    Piece activePiece;

    public Tilemap tilemap;

    public Vector2Int boardSize;
    public Vector2Int startPosition;

    public TetrisManager tetrisManager;

    public float dropInterval = 0.5f;

    float dropTime = 0.0f;

    int currentPiece = 0;
    List<Tetronimo> sequenceTetronimos = new List<Tetronimo> { Tetronimo.J, Tetronimo.D, Tetronimo.I, 
        Tetronimo.I, Tetronimo.T, Tetronimo.T, Tetronimo.O, Tetronimo.I, Tetronimo.J, Tetronimo.T, 
        Tetronimo.I, Tetronimo.L, Tetronimo.I, Tetronimo.J, Tetronimo.J, Tetronimo.I };
    

    int left
    {
        get {  return -boardSize.x / 2; }   
    }

    int right
    {
        get { return boardSize.x / 2; }
    }
   
    int bottom
    {
        get { return -boardSize.y / 2; }
    }

    int top
    {
        get { return boardSize.y / 2; }
    }

    private void Update()
    {
        if (tetrisManager.gameOver) return;
        
        dropTime += Time.deltaTime;
        
        if (dropTime >= dropInterval)
        {
            dropTime = 0.0f;

            Clear(activePiece);
            bool moveResult = activePiece.Move(Vector2Int.down);
            Set(activePiece);

            // if the move fails, that means the piece is stuck
            // so that ends the placement
            if (!moveResult)
            {
                activePiece.freeze = true;

                CheckBoard();
                SpawnPiece();
            }
        }
    }

    public void SpawnPiece()
    {
        if (currentPiece == sequenceTetronimos.Count - 1)
            tetrisManager.SetGameOver(true);

        activePiece = Instantiate(prefabPiece);

        //Tetronimo t = (Tetronimo)Random.Range(0, tetronimos.Length);
        Tetronimo t = sequenceTetronimos[currentPiece];
        
        
        activePiece.Initialize(this, t);

        CheckEndGame();

        Set(activePiece);
        currentPiece++;
    }

    void CheckEndGame()
    {
        if (!IsPositionValid(activePiece, activePiece.position))
        {
            // if there is not a valid position for the newly placed piece
            // game over
            tetrisManager.SetGameOver(true);
        }
    }

    public void UpdateGameOver()
    {
        // gameOver being false means we either started a new game
        // or reset the game
        if (!tetrisManager.gameOver)
        {
            ResetBoard();
        }
    }

    void ResetBoard()
    {
        // clear the gameObjects
        Piece[] foundPieces = FindObjectsByType<Piece>(FindObjectsSortMode.None);
        foreach (Piece piece in foundPieces) Destroy(piece.gameObject);

        activePiece = null;

        //tilemap.ClearAllTiles();

        SpawnPiece();
    }

    public void Clear(Piece piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int cellPosition = (Vector3Int)(piece.cells[i] + piece.position);
            tilemap.SetTile(cellPosition, null);
        }
    }

    // Color piece tiles
    public void Set(Piece piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int cellPosition = (Vector3Int)(piece.cells[i] + piece.position);
            tilemap.SetTile(cellPosition, piece.data.tile);
        }
    }

    public bool IsPositionValid(Piece piece, Vector2Int position)
    {

        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int cellPosition = (Vector3Int)(piece.cells[i] + position);

            // Bounds check
            if (cellPosition.x < left || cellPosition.x >= right ||
                cellPosition.y < bottom || cellPosition.y >= top)
                return false;

            // Return false if this position is invalid
            if (tilemap.HasTile(cellPosition))
            {
                return false;
            }

        }

        return true;
    }

    bool IsLineFull(int y)
    {
        for (int x = left; x < right; x++)
        {
            Vector3Int cellPosition = new Vector3Int(x, y);
            if (!tilemap.HasTile(cellPosition)) return false;
        }

        return true;
    }

    void DestroyLine(int y)
    {
        Debug.Log($"Destroy line: {y}");    
        for (int x = left; x < right; x++)
        {
            Vector3Int cellPosition = new Vector3Int(x, y);
            tilemap.SetTile(cellPosition, null);
        }
        
    }


    void ShiftRowsDown(int clearedRow)
    {
        for (int y = clearedRow + 1; y < top;  y++)
        {
            Debug.Log($"Shift down {clearedRow + 1}");
            for (int x = left; x < right; x++)
            {
                Vector3Int cellPosition = new Vector3Int(x, y);


                // temp save the tile
                TileBase currentTile = tilemap.GetTile(cellPosition);

                // clear the tile
                tilemap.SetTile(cellPosition, null);

                // move the tile down
                cellPosition.y -= 1; 
                tilemap.SetTile(cellPosition, currentTile);

            }
        }
    }

    public void CheckBoard()
    {
        List<int> destroyedLines = new List<int>();
        
        // scan from bottom to top
        for (int y = bottom; y < top; y++)
        {
            if (IsLineFull(y))
            {
                DestroyLine(y);
                destroyedLines.Add(y);
            }
        }

        Debug.Log(destroyedLines);

        int rowsShiftDown = 0;
        foreach (int y in destroyedLines)
        {
            ShiftRowsDown(y - rowsShiftDown);
            rowsShiftDown++;
        }

        // update the score
        int score = tetrisManager.CalculateScore(destroyedLines.Count);
        tetrisManager.ChangeScore(score);

    }
}

