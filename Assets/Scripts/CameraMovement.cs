using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private Camera _camera;
    [SerializeField] private Vector3 _positionModifier;

    private void Update()
    {
        if (_target)
        {
            //var targetPosition = new Vector3(_target.position.x, -_target.position.y, -_target.position.z);
            _camera.transform.position = _target.position + _positionModifier;
            _camera.transform.LookAt(_target);
        }
    }
}
