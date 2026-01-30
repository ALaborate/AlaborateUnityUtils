using UnityEngine;
using UnityEngine.InputSystem;

namespace ALaborateUnityUtils
{
    public class InputRef : MonoBehaviour
    {
        [SerializeField] InputActionAsset defaultActionsAsset;


        private void Awake()
        {
            Instance = this;
        }

        public static InputActionAsset DefaultActionAsset => Instance.defaultActionsAsset;
        public static InputRef Instance { get; private set; }

    }

}