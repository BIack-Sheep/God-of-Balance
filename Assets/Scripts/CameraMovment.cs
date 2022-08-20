using UnityEngine;

public class CameraMovment : MonoBehaviour
{
    public Camera cam;
    public Transform target;
    public float speedX = 360;
    public float speedY = 240;
    public float limitY = 40f;
    public float minDistanse = 1.5f;
    public float hideDistanse = 2f;
    public LayerMask obstacles;
    public LayerMask noPlayer;
    private float _maxDistanse;
    private Vector3 _localPosition;
    private float _currentYRotation;
    private LayerMask _camOrigin;

    private Vector3 _position
    {
        get { return transform.position; }
        set { transform.position = value; }
    }

    void Start()
    {
        _localPosition = target.InverseTransformPoint(_position);
        _maxDistanse = Vector3.Distance(_position, target.position);
        _camOrigin = cam.cullingMask;
    }

    void LateUpdate()
    {
        _position = target.TransformPoint(_localPosition);
        CameraRotation();
        ObstaclesReact();
        PlayerReact();
        _localPosition = target.InverseTransformPoint(_position);
    }

    void CameraRotation()
    {
        var mx = Input.GetAxis("Mouse X");
        var my = Input.GetAxis("Mouse Y");

        if(my != 0)
        {
            var tmp = Mathf.Clamp(_currentYRotation + my * speedY * Time.deltaTime, -limitY, limitY);
            if (tmp != _currentYRotation)
            {
                var rot = tmp - _currentYRotation;
                transform.RotateAround(target.position, transform.right, rot);
                _currentYRotation = tmp;
            }
        }
        if(mx != 0)
        {
            transform.RotateAround(target.position, Vector3.up, mx * speedX * Time.deltaTime);
        }

        transform.LookAt(target);
    }
    void ObstaclesReact()
    {
        var distance = Vector3.Distance(_position, target.position);
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.position - target.position, out hit, _maxDistanse, obstacles))
        {
            _position = hit.point; 
        }
        else if (distance < _maxDistanse && !Physics.Raycast(_position, -transform.forward, .1f, obstacles))
        {
            _position -= transform.forward * .05f;
        }
    }

    void PlayerReact()
    {
        var distance = Vector3.Distance(_position, target.position);
        if (distance < hideDistanse)
            cam.cullingMask = noPlayer;
        else
            cam.cullingMask = _camOrigin;
    }
}
