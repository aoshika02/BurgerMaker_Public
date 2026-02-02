using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(MeshCollider))]
public class FoodObj : MonoBehaviour, IPool
{
    public FoodType FoodType;
    [SerializeField] private Rigidbody _rigidbody;
    public bool IsGenericUse { get; set; }

    public void SetKinematic(bool isKinematic)
    {
        _rigidbody.isKinematic = isKinematic;
    }
    public void OnReuse()
    {
        gameObject.SetActive(true);
    }
    public void OnRelease()
    {
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        _rigidbody.isKinematic = true;
        gameObject.SetActive(false);
    }
    private void Reset()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
}
