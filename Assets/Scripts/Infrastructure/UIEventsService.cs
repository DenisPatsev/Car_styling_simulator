using UnityEngine;
using UnityEngine.UIElements;

namespace Infrastructure
{
    public class UIEventsService : MonoBehaviour
    {
        [SerializeField] GarageScrollView _garageScrollView;
        public GarageScrollView garageScrollView => _garageScrollView;
        
        
        [SerializeField] private UIDocument _garageMenuDocument;
        public UIDocument GarageMenuDocument => _garageMenuDocument;

        public void ChangeUIVisibleState(VisualElement root, bool isVisible)
        {
            root.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}