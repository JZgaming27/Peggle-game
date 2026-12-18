using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private float forcebuild = 20f;
    [SerializeField] private float MaximumHoldTime = 5f;
    [SerializeField] private float LineSpeed = 10f;
    private LineRenderer _Line;

    private float _Presstimer = 0f;
    private float _LaunchForce = 0f;
    private bool _lineActive = false;
   

    private void Start()
    {
       _Line = GetComponent<LineRenderer>();
        _Line.SetPosition(1, Vector3.zero);
    }
    private void Update()
    {
        HandleShot();
    }
    private void HandleShot()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _Presstimer = 0;
        }

        if (Input.GetMouseButtonUp(0))
        {
            _LaunchForce = _Presstimer * forcebuild;

            GameObject Bullet = Instantiate(prefab, transform.parent);

            Bullet.transform.rotation = transform.rotation;

            Bullet.GetComponent<Rigidbody2D>().AddForce(Bullet.transform.right * _LaunchForce, ForceMode2D.Impulse);

            Bullet.transform.position = transform.position;

        }

        if(_Presstimer < MaximumHoldTime)
        {
            _Presstimer += Time.deltaTime;
        }

        if (Input.GetMouseButtonDown(0))
        {
            _Presstimer = 0f;
            _lineActive = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            _lineActive = false;
            _Line.SetPosition(1,Vector3.zero);
        }

        if (_lineActive)
        {
            _Line.SetPosition(1, Vector3.right * _Presstimer * LineSpeed);
        }

    }
}
