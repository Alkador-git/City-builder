using UnityEngine;
using UnityEngine.InputSystem;
// Construire à la souris. Pour commencer : un clic gauche pose un objet sur la case visée.
public class BuildManager : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private GridManager _grid;
    [SerializeField] private Camera _camera;
    [Tooltip("Le parent des bâtiments posés, pour garder la Hierarchy rangée")]
    [SerializeField] private Transform _buildingsParent;
    [Header("Ce qu'on construit")]
    [SerializeField] private GameObject _prefab;
    // Une case qui n'existe pas : on la renvoie quand la souris ne vise pas le sol
    private readonly Vector2Int _noCell = new Vector2Int(-1, -1);
    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            return;
        }
        if (mouse.leftButton.wasPressedThisFrame)
        {
            Place(GetMouseCell());
        }
    }
    private void Place(Vector2Int cell)
    {
        if (!_grid.IsFree(cell))
        {
            return;
        }
        GameObject placedObject = Instantiate(_prefab, _grid.CellToWorld(cell), Quaternion.identity, _buildingsParent);
        _grid.SetObject(cell, placedObject);
    }
    // On lance un rayon depuis la caméra, à travers la souris, jusqu'au sol (un plan horizontal à la hauteur de la grille)
    private Vector2Int GetMouseCell()
    {
        Ray ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane ground = new Plane(Vector3.up, _grid.transform.position);
        if (ground.Raycast(ray, out float distance))
        {
            return _grid.WorldToCell(ray.GetPoint(distance));
        }
        return _noCell;
    }
}