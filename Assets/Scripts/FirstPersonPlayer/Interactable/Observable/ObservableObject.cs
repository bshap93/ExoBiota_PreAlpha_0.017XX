using FirstPersonPlayer.Interface;
using FirstPersonPlayer.ScriptableObjects.Hoverables;
using Helpers.Events;
using Manager;
using SharedUI.Interface;
using UnityEngine;

namespace FirstPersonPlayer.Interactable.Observable
{
    public abstract class ObservableObject : MonoBehaviour, IBillboardable, IHoverable, IInteractable
    {
        [SerializeField] protected ObservableDefinition observableDefinition;

        SceneObjectData _sceneObjectData;

        public string GetName()
        {
            return observableDefinition.Name;
        }
        public Sprite GetIcon()
        {
            return observableDefinition.Icon;
        }
        public abstract string ShortBlurb();

        public Sprite GetActionIcon()
        {
            return ExaminationManager.Instance.iconRepository.observeIcon;
        }
        public string GetActionText()
        {
            return "Observe";
        }
        public bool OnHoverStart(GameObject go)
        {
            _sceneObjectData = SceneObjectData.Empty();

            _sceneObjectData.ActionIcon = GetActionIcon();
            _sceneObjectData.ActionText = GetActionText();
            _sceneObjectData.Name = GetName();
            _sceneObjectData.ShortBlurb = ShortBlurb();
            _sceneObjectData.Icon = GetIcon();

            BillboardEvent.Trigger(_sceneObjectData, BillboardEventType.Show);


            return true;
        }
        public bool OnHoverStay(GameObject go)
        {
            return true;
        }
        public bool OnHoverEnd(GameObject go)
        {
            if (_sceneObjectData == null) _sceneObjectData = SceneObjectData.Empty();

            BillboardEvent.Trigger(_sceneObjectData, BillboardEventType.Hide);

            return true;
        }
        public void Interact()
        {
            
        }
        public void Interact(string param)
        {
            Interact();
        }
        public void OnInteractionStart()
        {
        }
        public void OnInteractionEnd(string param)
        {
        }
        public bool CanInteract()
        {
            return true;
        }
        public bool IsInteractable()
        {
            return CanInteract();
        }
        public void OnFocus()
        {
        }
        public void OnUnfocus()
        {
        }
        public float GetInteractionDistance()
        {
            return observableDefinition.InteractionDistance;
        }
    }
}
