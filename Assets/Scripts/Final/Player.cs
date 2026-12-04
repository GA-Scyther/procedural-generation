using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Final
{
    public class Player : MonoBehaviour
    {

        [SerializeField] private InputActionReference breakAction;
        public Transform camera;
        public Game game;

        public LayerMask raycastMask;

        public float hitOffset = 0.1f;

        public float maxRange = 10f;

        private void OnEnable()
        {
            breakAction.action.Enable();
        }

        private void OnDisable()
        {
            breakAction.action.Disable();
        }

        private void Start()
        {
        }

        private void Update()
        {

            if (breakAction.action.WasPressedThisFrame())
            {
                RaycastHit hit;
                if (Physics.Raycast(camera.position, camera.forward, out hit, maxRange))
                {
                    Vector3 hitPoint = hit.point + (camera.forward * hitOffset);
                    Debug.Log(hitPoint);
                    game.world.SetBlock(Mathf.FloorToInt(hitPoint.x), Mathf.FloorToInt(hitPoint.y), Mathf.FloorToInt(hitPoint.z), 0);
                }

            }
        }
    }
}
