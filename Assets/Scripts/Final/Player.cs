using UnityEngine;
using UnityEngine.InputSystem;

namespace Final
{
    public class Player : MonoBehaviour
    {

        [SerializeField] private InputActionReference breakAction;
        [SerializeField] private InputActionReference placeAction;

        [SerializeField] private InputActionReference block1;
        [SerializeField] private InputActionReference block2;
        [SerializeField] private InputActionReference block3;
        [SerializeField] private InputActionReference block4;
        [SerializeField] private InputActionReference block5;
        [SerializeField] private InputActionReference block6;
        [SerializeField] private InputActionReference block7;
        [SerializeField] private InputActionReference block8;
        [SerializeField] private InputActionReference block9;
        [SerializeField] private InputActionReference block10;

        private byte selectedBlock = 1;

        public Transform camera;
        public Game game;

        public LayerMask raycastMask;

        public float hitOffset = 0.1f;

        public float maxRange = 10f;

        private void OnEnable()
        {
            breakAction.action.Enable();
            placeAction.action.Enable();
        }

        private void OnDisable()
        {
            breakAction.action.Disable();
            placeAction.action.Disable();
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
                    game.world.SetBlock(Mathf.FloorToInt(hitPoint.x), Mathf.FloorToInt(hitPoint.y), Mathf.FloorToInt(hitPoint.z), 0);
                }
            }
            if (placeAction.action.WasPressedThisFrame())
            {
                RaycastHit hit;
                if (Physics.Raycast(camera.position, camera.forward, out hit, maxRange))
                {
                    if (hit.distance > 1.5f)
                    {
                        Vector3 hitPoint = hit.point + (-camera.forward * hitOffset);
                        game.world.SetBlock(Mathf.FloorToInt(hitPoint.x), Mathf.FloorToInt(hitPoint.y), Mathf.FloorToInt(hitPoint.z), selectedBlock);
                    }
                }
            }

            if (block1.action.WasPressedThisFrame()) selectedBlock = 1;
            if (block2.action.WasPressedThisFrame()) selectedBlock = 2;
            if (block3.action.WasPressedThisFrame()) selectedBlock = 3;
            if (block4.action.WasPressedThisFrame()) selectedBlock = 4;
            if (block5.action.WasPressedThisFrame()) selectedBlock = 5;
            if (block6.action.WasPressedThisFrame()) selectedBlock = 6;
            if (block7.action.WasPressedThisFrame()) selectedBlock = 7;
            if (block8.action.WasPressedThisFrame()) selectedBlock = 8;
            if (block9.action.WasPressedThisFrame()) selectedBlock = 9;
            if (block10.action.WasPressedThisFrame()) selectedBlock = 10;
        }
    }
}
