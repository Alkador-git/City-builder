using UnityEngine;
using UnityEngine.InputSystem;
// Construire à la souris. Clic gauche : poser. R : tourner.
public class BuildManager : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private GridManager _grid;
    [SerializeField] private BuildPreview _preview;
    [SerializeField] private Camera _camera;
    [Tooltip("Le parent des bâtiments posés, pour garder la Hierarchy rangée")]
    [SerializeField] private Transform _buildingsParent;
    [Header("Ce qu'on construit")]
    [SerializeField] private GameObject _prefab;
    private int _rotationSteps;
    // Une case qui n'existe pas : on la renvoie quand la souris ne vise pas le sol
    private readonly Vector2Int _noCell = new Vector2Int(-1, -1);
    private void Update()
    {
        Mouse mouse = Mouse.current;
        Keyboard keyboard = Keyboard.current;
        if (mouse == null || keyboard == null)
        {
            return;
        }
        if (keyboard.rKey.wasPressedThisFrame)
        {
            _rotationSteps = (_rotationSteps + 1) % 4;
        }
        Vector2Int cell = GetMouseCell();
        if (!_grid.IsInside(cell))
        {
            _preview.SetVisible(false);
            return;
        }
        UpdatePreview(cell);
        if (mouse.leftButton.wasPressedThisFrame)
        {
    Place(cell);
}
    }
    private void UpdatePreview(Vector2Int cell)
{
    bool canAct = _grid.IsFree(cell);
    _preview.SetVisible(true);
    _preview.SetPosition(_grid.CellToWorld(cell));
    _preview.SetValid(canAct);
}
private void Place(Vector2Int cell)
{
    if (!_grid.IsFree(cell))
    {
        return;
    }
    GameObject placedObject = Instantiate(_prefab, _grid.CellToWorld(cell), GetRotation(), _buildingsParent);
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
private Quaternion GetRotation()
{
    return Quaternion.Euler(0f, _rotationSteps * 90f, 0f);
}
}