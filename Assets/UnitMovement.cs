using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class UnitMovement : MonoBehaviour
{
    Camera _camera;
    NavMeshAgent _agent;
    public LayerMask ground;
    public Animator _animator;
    private bool _isMoving = false;
    private void Start()
    {
        _camera = Camera.main;
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        { 
          RaycastHit hit;
            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, ground))
            {
                _agent.SetDestination(hit.point);
                _animator.Play("Running_New");
            }
        
        }
        bool isMovingNow = IsAgentMoving();

        if (isMovingNow != _isMoving)
        {
            _isMoving = isMovingNow;

            if (_isMoving)
            {
                // Начали движение - включаем бег
                _animator.Play("Running_New");
            }
            else
            {
                // Остановились - включаем покой
                _animator.Play("Idle");
            }
        }
    }
    private bool IsAgentMoving()
    {
        // Если у агента нет пути - он стоит
        if (!_agent.hasPath)
            return false;

        // Если путь не завершен или агент не дошел до цели
        if (_agent.remainingDistance > _agent.stoppingDistance)
            return true;

        // Дополнительная проверка скорости (на случай, если застрял)
        if (_agent.velocity.magnitude > 0.1f)
            return true;

        return false;
    }

}
