using UnityEngine;
// La grille de la ville : elle découpe le sol en cases et retient ce qui est construit sur chacune.
// Le coin en bas à gauche de la grille est la position de ce GameObject.
public class GridManager : MonoBehaviour
{
    [Header("Taille de la grille")]
    [SerializeField] private int _width = 40;
    [SerializeField] private int _height = 40;
    [SerializeField] private float _cellSize = 1f;
    [Header("Affichage dans la vue Scene")]
    [SerializeField] private Color _gizmoColor = new Color(1f, 1f, 1f, 0.25f);
    // Un tableau à deux dimensions : _cells[x, y] contient l'objet posé sur la case, ou null si elle est vide
    private GameObject[,] _cells;
    private void Awake()
    {
        _cells = new GameObject[_width, _height];
    }
    public float GetCellSize()
    {
        return _cellSize;
    }
    // Position dans le monde -> case de la grille
    public Vector2Int WorldToCell(Vector3 worldPosition)
    {
        Vector3 localPosition = worldPosition - transform.position;
        int x = Mathf.FloorToInt(localPosition.x / _cellSize);
        int y = Mathf.FloorToInt(localPosition.z / _cellSize);
        return new Vector2Int(x, y);
    }
    // Case de la grille -> position du CENTRE de la case dans le monde
    public Vector3 CellToWorld(Vector2Int cell)
    {
        float x = (cell.x + 0.5f) * _cellSize;
        float z = (cell.y + 0.5f) * _cellSize;
        return transform.position + new Vector3(x, 0f, z);
    }
    // Les deux coins de la grille dans le monde (la caméra s'en sert pour rester au-dessus de la ville)
    public Vector3 GetWorldMin()
    {
        return transform.position;
    }
    public Vector3 GetWorldMax()
    {
        return transform.position + new Vector3(_width * _cellSize, 0f, _height * _cellSize);
    }
    public bool IsInside(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < _width && cell.y >= 0 && cell.y < _height;
    }
    public bool IsFree(Vector2Int cell)
    {
        return IsInside(cell) && _cells[cell.x, cell.y] == null;
    }
    public void SetObject(Vector2Int cell, GameObject placedObject)
    {
        _cells[cell.x, cell.y] = placedObject;
    }
    // Renvoie l'objet de la case, ou null si la case est vide ou hors de la grille
    public GameObject GetObject(Vector2Int cell)
    {
        if (!IsInside(cell))
        {
            return null;
        }
        return _cells[cell.x, cell.y];
    }
    public void RemoveObject(Vector2Int cell)
    {
        _cells[cell.x, cell.y] = null;
    }
    // Dessine la grille dans la vue Scene (seulement dans l'éditeur, jamais dans le jeu)
    private void OnDrawGizmos()
    {
        Gizmos.color = _gizmoColor;
        Vector3 origin = transform.position;
        for (int x = 0; x <= _width; x++)
        {
            Vector3 start = origin + new Vector3(x * _cellSize, 0f, 0f);
            Vector3 end = start + new Vector3(0f, 0f, _height * _cellSize);
            Gizmos.DrawLine(start, end);
        }
        for (int y = 0; y <= _height; y++)
        {
            Vector3 start = origin + new Vector3(0f, 0f, y * _cellSize);
            Vector3 end = start + new Vector3(_width * _cellSize, 0f, 0f);
            Gizmos.DrawLine(start, end);
        }
    }
}