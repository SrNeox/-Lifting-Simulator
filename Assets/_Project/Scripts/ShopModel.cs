using UnityEngine;

namespace _Project.Scripts
{
    public class ShopModel : MonoBehaviour
    {
        [SerializeField] private Tool[] _tools;

        private int _currentTool;
    }
}