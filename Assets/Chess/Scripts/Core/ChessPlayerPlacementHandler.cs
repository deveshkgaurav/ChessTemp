using System;
using System.Drawing;
using UnityEngine;

namespace Chess.Scripts.Core {
    public class ChessPlayerPlacementHandler : MonoBehaviour
    {
        [SerializeField] public int row, column;


        private static readonly Vector2Int[] RookDirections = {
            new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(-1, 0)
        };
        private static readonly Vector2Int[] BishopDirections = {
            new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
        };
        private static readonly Vector2Int[] QueenDirections = {
            new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(-1, 0),
            new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
        };
        private static readonly Vector2Int[] KnightMoves = {
            new Vector2Int(1, 2), new Vector2Int(-1, 2), new Vector2Int(1, -2), new Vector2Int(-1, -2),
            new Vector2Int(2, 1), new Vector2Int(-2, 1), new Vector2Int(2, -1), new Vector2Int(-2, -1)
        };
        private static readonly Vector2Int[] KingMoves = {
            new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(-1, 0),
            new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
        };

        private void Start()
        {
            transform.position = ChessBoardPlacementHandler.Instance.GetTile(row, column).transform.position;
            ChessBoardPlacementHandler.Instance.Mark(this, row, column);
        }

        private void OnMouseDown()
        {
            string myColor = gameObject.transform.parent.name;
            ChessBoardPlacementHandler.Instance.ClearHighlights();


            switch (gameObject.tag)
            {
                case "Pawn":
                    HandlePawnMoves(myColor);
                    break;
                case "Rook":
                    HighlightMoves(RookDirections, myColor);
                    break;
                case "Bishop":
                    HighlightMoves(BishopDirections, myColor);
                    break;
                case "Queen":
                    HighlightMoves(QueenDirections, myColor);
                    break;
                case "Knight":
                    HighlightSingleStepMoves(KnightMoves, myColor);
                    break;
                case "King":
                    HighlightSingleStepMoves(KingMoves, myColor);
                    break;
            }
        }

        private void HandlePawnMoves(string myColor)
        {
            int moveDirection = (myColor == "White") ? -1 : 1;
            int startRow = (myColor == "White") ? 6 : 1;

            int oneStepRow = row + moveDirection;
            if (oneStepRow >= 0 && oneStepRow < 8 && !ChessBoardPlacementHandler.Instance.IsPresent(oneStepRow, column))
            {
                ChessBoardPlacementHandler.Instance.Highlight(oneStepRow, column);

                if (row == startRow)
                {
                    int twoStepsRow = row + (2 * moveDirection);
                    if (!ChessBoardPlacementHandler.Instance.IsPresent(twoStepsRow, column))
                    {
                        ChessBoardPlacementHandler.Instance.Highlight(twoStepsRow, column);
                    }
                }
            }
        }


        private void HighlightMoves(Vector2Int[] directions, string myColor)
        {
            foreach (var dir in directions)
            {
                for (int i = 1; i < 8; i++)
                {
                    int nextRow = row + (i * dir.y);
                    int nextCol = column + (i * dir.x);

                    if (nextRow < 0 || nextRow >= 8 || nextCol < 0 || nextCol >= 8) break;

                    if (ChessBoardPlacementHandler.Instance.IsPresent(nextRow, nextCol))
                    {
                        if (ChessBoardPlacementHandler.Instance.Color(nextRow, nextCol) != myColor)
                        {
                            ChessBoardPlacementHandler.Instance.EnemyHighlight(nextRow, nextCol);
                        }
                        break;
                    }
                    else
                    {
                        ChessBoardPlacementHandler.Instance.Highlight(nextRow, nextCol);
                    }
                }
            }
        }

        private void HighlightSingleStepMoves(Vector2Int[] moves, string myColor)
        {
            foreach (var move in moves)
            {
                int targetRow = row + move.y;
                int targetCol = column + move.x;

                if (targetRow < 0 || targetRow >= 8 || targetCol < 0 || targetCol >= 8)
                {
                    continue;
                }

                if (ChessBoardPlacementHandler.Instance.IsPresent(targetRow, targetCol))
                {
                    if (ChessBoardPlacementHandler.Instance.Color(targetRow, targetCol) != myColor)
                    {
                        ChessBoardPlacementHandler.Instance.EnemyHighlight(targetRow, targetCol);
                    }
                }
                else
                {
                    ChessBoardPlacementHandler.Instance.Highlight(targetRow, targetCol);
                }
            }
        }
    }
}